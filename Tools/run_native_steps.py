"""Run a finite, sequential set of Unity batch methods with durable progress.

Run platforms sequentially, using an isolated copy for Android imports. Exit
codes, not log silence, determine success. This runner never activates licenses;
Unity receives the explicitly requested build target.
"""
import argparse
import json
import os
from pathlib import Path
import signal
import subprocess
import time
from private_session import write_record


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--project', type=Path, required=True)
    parser.add_argument('--target', choices=('StandaloneLinux64', 'StandaloneWindows64', 'Android'), required=True)
    parser.add_argument('--method', action='append', required=True)
    parser.add_argument('--report', type=Path, required=True)
    args = parser.parse_args()
    project, report = args.project.resolve(), args.report.resolve()
    assert (project / 'Assets').is_dir() and not report.exists()
    assert all(m.startswith('HeroCity2017') and m.replace('.', '').isalnum() for m in args.method)
    for entry in Path('/proc').glob('[0-9]*/cmdline'):
        try:
            command = entry.read_bytes().split(b'\0')
        except OSError:
            continue
        assert not (b'-projectPath' in command and os.fsencode(project) in command), 'Project already open in Unity'
    state = {'status': 'running', 'project': str(project), 'target': args.target,
             'launcher_pid': os.getpid(), 'steps': []}
    started = time.monotonic()
    child = None
    interrupted = False

    def stop(signum, frame):
        nonlocal interrupted
        interrupted = True
        if child is not None and child.poll() is None:
            child.terminate()

    signal.signal(signal.SIGTERM, stop)
    signal.signal(signal.SIGINT, stop)
    write_record(report, state)
    code = 1
    for index, method in enumerate(args.method):
        if interrupted:
            break
        log = report.with_name(report.stem + '-' + str(index) + '.log')
        command = ['nice', '-n', '10', '/home/dev/tools/unity/2017.4.40f1/unity2017',
                   '-batchmode', '-nographics', '-projectPath', str(project),
                   '-buildTarget', args.target, '-executeMethod', method, '-logFile', str(log)]
        with log.with_suffix('.launcher').open('w') as output:
            child = subprocess.Popen(command, stdout=output, stderr=subprocess.STDOUT)
            step = {'method': method, 'pid': child.pid, 'log': str(log)}
            state['steps'].append(step)
            write_record(report, state)
            code = child.wait()
        step['exit_code'] = code
        write_record(report, state)
        if code != 0:
            break
    state.update(status='interrupted' if interrupted else 'finished', exit_code=code,
                 elapsed_seconds=round(time.monotonic() - started, 1))
    write_record(report, state)
    return code


if __name__ == '__main__':
    raise SystemExit(main())
