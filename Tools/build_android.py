"""Build Android APKs and exported Gradle projects in an isolated Unity workspace.

The shared source remains a desktop Unity project. Android's Library, bundles,
temporary StreamingAssets, SDK preferences and build output stay isolated.
"""
import argparse
import fcntl
import hashlib
import json
import os
import re
from pathlib import Path
import shutil
import signal
import subprocess
import sys
import time

ROOT = Path(__file__).resolve().parents[1]
MARKER = '.herocity-android-workspace.json'


def record(path, value):
    path.parent.mkdir(parents=True, exist_ok=True)
    temporary = path.with_suffix(path.suffix + '.tmp')
    temporary.write_text(json.dumps(value, indent=2) + '\n')
    temporary.replace(path)


def preflight(unity, sdk, jdk):
    editor = unity.parent / 'Editor' if (unity.parent / 'Editor').is_dir() else unity.parent
    if unity.name == 'Unity':
        editor = unity.parent
    required = {
        'unity': unity,
        'android_module': editor / 'Data/PlaybackEngines/AndroidPlayer/UnityEditor.Android.Extensions.dll',
        'jdk_java': jdk / 'bin/java',
        'jdk_javac': jdk / 'bin/javac',
        'sdk_platform_27': sdk / 'platforms/android-27/android.jar',
        'sdk_aapt': sdk / 'build-tools/28.0.3/aapt',
        'sdk_dx': sdk / 'build-tools/28.0.3/dx',
        'sdk_zipalign': sdk / 'build-tools/28.0.3/zipalign',
        'sdk_legacy_tools': sdk / 'tools/source.properties',
        'sdk_adb': sdk / 'platform-tools/adb',
    }
    errors = ['Missing ' + name + ': ' + str(path)
              for name, path in required.items() if not path.is_file()]
    java_version = ''
    if required['jdk_java'].is_file():
        result = subprocess.run([str(required['jdk_java']), '-version'],
                                capture_output=True, text=True)
        java_version = (result.stderr or result.stdout).splitlines()[0]
        if result.returncode or '"1.8.' not in java_version:
            errors.append('Unity 2017 Android requires JDK 8.')
    if shutil.which('rsync') is None:
        errors.append('rsync is required for isolated source/output copies.')
    return {'passed': not errors, 'unity': str(unity), 'sdk': str(sdk),
            'jdk': str(jdk), 'java_version': java_version,
            'required_files': {name: str(path) for name, path in required.items()},
            'errors': errors}


def fingerprint(project):
    digest = hashlib.sha256()
    files = []
    for directory in ['Assets', 'ProjectSettings']:
        files.extend(p for p in (project / directory).rglob('*') if p.is_file())
    files.append(project / 'Migration/bundles.json')
    for path in sorted(files):
        digest.update(str(path.relative_to(project)).encode())
        digest.update(b'\0')
        with path.open('rb') as stream:
            while True:
                chunk = stream.read(1024 * 1024)
                if not chunk:
                    break
                digest.update(chunk)
    return digest.hexdigest()


def prepare_workspace(project, workspace):
    if workspace == project or workspace in project.parents:
        raise RuntimeError('Workspace must be separate from the source project.')
    if project in workspace.parents and project / 'Builds' not in workspace.parents:
        raise RuntimeError('A nested workspace must be inside the ignored Builds directory.')
    for entry in Path('/proc').glob('[0-9]*/cmdline'):
        try:
            command = entry.read_bytes().split(b'\0')
        except OSError:
            continue
        if b'-projectPath' in command and os.fsencode(workspace) in command:
            raise RuntimeError('The Android workspace is already open in Unity.')
    if workspace.exists():
        marker = workspace / MARKER
        if not marker.is_file() or json.loads(marker.read_text()).get('source') != str(project):
            raise RuntimeError('Refusing to synchronize an unmarked workspace: ' + str(workspace))
    else:
        workspace.mkdir(parents=True)
    record(workspace / MARKER, {'source': str(project)})
    # Exclusions preserve Android caches/content across subsequent builds. They
    # also prevent recursion when the workspace is under the source Builds/.
    command = ['rsync', '-a', '--delete', '--exclude=/.git/',
               '--exclude=/Library/', '--exclude=/Temp/', '--exclude=/Obj/',
               '--exclude=/Builds/', '--exclude=/Logs/', '--exclude=__pycache__/',
               '--exclude=*.log', '--exclude=*.launcher', '--exclude=*.stdout',
               '--exclude=/Verification/Assemblies/',
               '--exclude=/Verification/bundle-build-Android.json',
               '--exclude=/' + MARKER, str(project) + '/', str(workspace) + '/']
    subprocess.run(command, check=True)


def publish(project, workspace, variant, formats):
    source = workspace / 'Builds/Android'
    if source.is_dir():
        folders = [source / 'Content'] + [source / variant / ('APK' if fmt == 'apk' else 'Gradle') for fmt in formats]
        for child in folders:
            if child.is_dir():
                destination = project / 'Builds/Android' / child.relative_to(source)
                destination.mkdir(parents=True, exist_ok=True)
                subprocess.run(['rsync', '-a', '--delete', str(child) + '/',
                                str(destination) + '/'], check=True)
    reports = workspace / 'Verification'
    for pattern in ['*Android*.json', 'player-build-Android*.txt']:
        for path in reports.glob(pattern):
            shutil.copy2(str(path), str(project / 'Verification' / path.name))


def prepare_gradle(export):
    # All dependencies of the pinned AGP are available from these live official
    # repositories. Avoid falling through to the retired default repository.
    for path in export.rglob('build.gradle'):
        text = path.read_text()
        text = re.sub(r'(?m)^\s*jcenter\(\)\s*$', '', text)
        if 'mavenCentral()' not in text:
            text = text.replace('repositories {', 'repositories {\n        mavenCentral()')
        # Unity lists every StreamingAssets file as a separate argument. Large
        # games exceed Groovy/JVM's 255-argument call limit; AGP also supports
        # setNoCompress(Iterable), which preserves every original filename.
        text = re.sub(r'(?m)^(\s*noCompress)\s+(?![=(])([^\r\n]+)$',
                      lambda match: match[1] + ' = [' + match[2].rstrip() + ']', text)
        path.write_text(text)
    projects = [p.parent for p in export.rglob('build.gradle')
                if re.search(r"apply\s+plugin\s*:\s*['\"]com\.android\.application['\"]", p.read_text())]
    if len(projects) != 1:
        raise RuntimeError('Expected one Android application project in the Unity Gradle export.')
    return projects[0]


def assemble_gradle(project, export, unity, sdk, jdk, env, remember_process, variant):
    editor = unity.parent / 'Editor' if (unity.parent / 'Editor').is_dir() else unity.parent
    libraries = editor / 'Data/PlaybackEngines/AndroidPlayer/Tools/gradle/lib/*'
    cache = Path(env.get('HEROCITY_ANDROID_GRADLE_CACHE', str(project / 'Builds/Android/GradleCache')))
    gradle_env = dict(env, GRADLE_USER_HOME=str(cache.resolve()))
    log = project / 'Verification/android-gradle-assemble.log'
    command = [str(jdk / 'bin/java'), '-cp', str(libraries),
               'org.gradle.launcher.GradleMain', '-p', str(export), '--no-daemon',
               '--max-workers=2', '--console=plain',
               'assembleRelease' if variant == 'release' else 'assembleDebug']
    with log.open('w') as output:
        child = subprocess.Popen(command, env=gradle_env, stdout=output,
                                 stderr=subprocess.STDOUT, start_new_session=True)
        remember_process(child)
        code = child.wait()
    if code:
        raise RuntimeError('Exported Gradle project assembly failed; see ' + str(log))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--project', type=Path, default=ROOT)
    parser.add_argument('--unity', type=Path,
                        default=Path('/home/dev/tools/unity/2017.4.40f1/unity2017'))
    parser.add_argument('--sdk', type=Path, default=Path(os.environ.get(
        'HEROCITY_ANDROID_SDK_ROOT', '/home/dev/codes/coh/migration-runtime/toolchains/unity2017-android-sdk')))
    parser.add_argument('--jdk', type=Path, default=Path(os.environ.get(
        'HEROCITY_ANDROID_JDK_ROOT', '/home/dev/tools/java/jdk8')))
    parser.add_argument('--variant', choices=('development', 'release'), default='development')
    parser.add_argument('--format', choices=('apk', 'gradle', 'both'), default='both')
    parser.add_argument('--workspace', type=Path)
    parser.add_argument('--preflight-only', action='store_true')
    parser.add_argument('--reuse-content', action='store_true',
                        help='Require verified Android bundles from the identical source snapshot.')
    parser.add_argument('--assemble-gradle', action='store_true',
                        help='Also compile the exported Gradle project with the bundled Gradle/JDK8.')
    args = parser.parse_args()
    if args.assemble_gradle and args.format == 'apk':
        parser.error('--assemble-gradle requires --format gradle or --format both.')
    project = args.project.resolve()
    workspace = (args.workspace or project / 'Builds/Android/Workspace').resolve()
    report_path = project / ('Verification/android-preflight.json' if args.preflight_only else
                             'Verification/android-build-' + args.variant + '-process.json')
    state = {'status': 'preflight', 'passed': False, 'project': str(project),
             'launcher_pid': os.getpid(),
             'workspace': str(workspace), 'variant': args.variant, 'format': args.format,
             'preflight': preflight(args.unity.resolve(), args.sdk.resolve(), args.jdk.resolve()),
             'steps': [], 'errors': []}
    record(report_path, state)
    print(json.dumps(state['preflight'], indent=2), flush=True)
    if not state['preflight']['passed']:
        return 1
    if args.preflight_only:
        state.update(status='preflight_passed', passed=True, validation_scope='Toolchain preflight only; no APK build.')
        record(report_path, state)
        return 0
    began = time.monotonic()
    process = None
    workspace_lock = None
    def remember_process(child):
        nonlocal process
        process = child
    previous_term = signal.getsignal(signal.SIGTERM)
    def terminate(signum, frame):
        raise KeyboardInterrupt()
    signal.signal(signal.SIGTERM, terminate)
    try:
        lock_path = project / 'Builds/Android' / ('.workspace-' + hashlib.sha256(str(workspace).encode()).hexdigest()[:16] + '.lock')
        lock_path.parent.mkdir(parents=True, exist_ok=True)
        workspace_lock = lock_path.open('a')
        try:
            fcntl.flock(workspace_lock, fcntl.LOCK_EX | fcntl.LOCK_NB)
        except BlockingIOError:
            raise RuntimeError('Another Android launcher already owns this workspace.')
        source_hash = fingerprint(project)
        state['source_fingerprint'] = source_hash
        prepare_workspace(project, workspace)
        if fingerprint(workspace) != source_hash:
            raise RuntimeError('Sources changed during synchronization; retry with a stable source tree.')
        cache_record = workspace / 'Builds/Android/source-snapshot.json'
        if args.reuse_content:
            if not cache_record.is_file() or json.loads(cache_record.read_text()).get('fingerprint') != source_hash:
                raise RuntimeError('Source changed or Android content is unavailable; run without --reuse-content.')
        formats = ['apk', 'gradle'] if args.format == 'both' else [args.format]
        methods = []
        variant = args.variant.title()
        for index, output_format in enumerate(formats):
            reuse = args.reuse_content or index > 0
            suffix = ('PlayerOnly' if reuse else 'Build') if output_format == 'apk' else ('GradlePlayerOnly' if reuse else 'GradleExport')
            methods.append('HeroCity2017Build.BatchAndroid' + variant + suffix)
        env = dict(os.environ, HEROCITY_ANDROID_SDK_ROOT=str(args.sdk.resolve()),
                   HEROCITY_ANDROID_JDK_ROOT=str(args.jdk.resolve()),
                   JAVA_HOME=str(args.jdk.resolve()), ANDROID_HOME=str(args.sdk.resolve()),
                   ANDROID_SDK_ROOT=str(args.sdk.resolve()))
        state['status'] = 'building'
        record(report_path, state)
        for index, method in enumerate(methods):
            log = project / ('Verification/android-' + args.variant + '-' + str(index) + '.log')
            command = ['nice', '-n', '10', str(args.unity.resolve()), '-batchmode',
                       '-nographics', '-projectPath', str(workspace), '-buildTarget',
                       'Android', '-executeMethod', method, '-logFile', str(log)]
            step = {'method': method, 'log': str(log)}
            state['steps'].append(step)
            record(report_path, state)
            with log.with_suffix('.launcher').open('w') as output:
                process = subprocess.Popen(command, stdout=output, stderr=subprocess.STDOUT,
                                           env=env, start_new_session=True)
                step['pid'] = process.pid
                record(report_path, state)
                step['exit_code'] = process.wait()
            record(report_path, state)
            if step['exit_code']:
                raise RuntimeError('Unity method failed: ' + method + '; see the local build log.')
            record(cache_record, {'fingerprint': source_hash})
        for output_format in formats:
            artifact = workspace / 'Builds/Android' / variant / ('APK/HeroCity2.apk' if output_format == 'apk' else 'Gradle/HeroCity2')
            if output_format == 'gradle':
                gradle_project = prepare_gradle(artifact)
                if args.assemble_gradle:
                    assemble_gradle(project, gradle_project, args.unity.resolve(),
                                    args.sdk.resolve(), args.jdk.resolve(), env, remember_process, args.variant)
            check_report = project / ('Verification/android-' + args.variant + '-' + output_format + '-content.json')
            subprocess.run([sys.executable, str(workspace / 'Tools/verify_built_content.py'),
                            '--target', 'Android', '--artifact', str(artifact),
                            '--report', str(check_report)], check=True)
        publish(project, workspace, variant, formats)
        state.update(status='finished', passed=True)
    except KeyboardInterrupt:
        state.update(status='interrupted')
        state['errors'].append('Build interrupted; Unity child was stopped before releasing the workspace.')
    except (OSError, RuntimeError, subprocess.CalledProcessError) as error:
        state.update(status='failed')
        state['errors'].append(str(error))
    finally:
        if process is not None and (process.poll() is None or state['status'] == 'interrupted'):
            try:
                os.killpg(process.pid, signal.SIGTERM)
            except ProcessLookupError:
                pass
            try:
                process.wait(timeout=20)
            except subprocess.TimeoutExpired:
                os.killpg(process.pid, signal.SIGKILL)
                process.wait(timeout=10)
        signal.signal(signal.SIGTERM, previous_term)
        if workspace_lock is not None:
            workspace_lock.close()
        state['elapsed_seconds'] = round(time.monotonic() - began, 1)
        record(report_path, state)
    print(json.dumps({'status': state['status'], 'passed': state['passed'],
                      'report': str(report_path), 'errors': state['errors']}), flush=True)
    return 0 if state['passed'] else 1


if __name__ == '__main__':
    raise SystemExit(main())
