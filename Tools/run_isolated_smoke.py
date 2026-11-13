"""Run a Linux player or a Windows player under Wine on a private Xvfb display.

A captured splash or live process is an observation, not a gameplay pass.
Requires Xvfb, xauth and Pillow. Uses only the supplied private display (90-99).
"""
import argparse
import json
import os
from pathlib import Path
import secrets
import signal
import subprocess
import time
from private_session import read_record, write_record


def stop(process):
    if process is None or process.poll() is not None:
        return
    try:
        os.killpg(process.pid, signal.SIGTERM)
    except ProcessLookupError:
        return
    try:
        process.wait(timeout=8)
    except subprocess.TimeoutExpired:
        try:
            os.killpg(process.pid, signal.SIGKILL)
        except ProcessLookupError:
            return
        process.wait(timeout=5)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--player', required=True, type=Path)
    parser.add_argument('--session', required=True, type=Path, help='New evidence/cache directory, outside the Unity Assets tree')
    parser.add_argument('--display', type=int, default=90, choices=range(90, 100))
    parser.add_argument('--duration', type=int, default=120)
    parser.add_argument('--display-size', choices=('1280x800','1100x700'), default='1280x800', help='Private framebuffer geometry; exact original-client size avoids a Wine resize')
    parser.add_argument('--window-manager', choices=('none','xfwm4'), default='none', help='Own a private WM and separate D-Bus session for Wine dialogs')
    parser.add_argument('--isolate-audio', action='store_true', help='Route only this player to a temporary silent PulseAudio sink')
    parser.add_argument('--seed-profile', type=Path, help='Copy a stopped sibling test session profile to exercise cache upgrades without changing its evidence')
    parser.add_argument('--diagnose-input', action='store_true', help='Enable the development-only read-only pointer/collider trace')
    parser.add_argument('--snapshot-player', action='store_true', help='Copy the complete player output into this session before launch so later builds cannot change running game files')
    parser.add_argument('--wine', type=Path, help='Wine executable for a Windows player; creates a new private prefix')
    parser.add_argument('--wine-arch', choices=('win64', 'win32'), default='win64', help='Private Wine prefix architecture; win32 supports the original reference client')
    args = parser.parse_args()
    player = args.player.resolve()
    session = args.session.resolve()
    wine = args.wine.resolve() if args.wine else None
    wine_server = wine.parent / ('wineserver32' if args.wine_arch == 'win32' else 'wineserver64') if wine else None
    if wine and (not wine.is_file() or not os.access(wine, os.X_OK) or
                 not wine_server.is_file() or not os.access(wine_server, os.X_OK)):
        parser.error('Wine and the matching sibling wineserver must be installed executables.')
    if wine and player.suffix.lower() != '.exe':
        parser.error('Wine mode requires a Windows .exe player.')
    if not player.is_file() or (not wine and not os.access(player, os.X_OK)):
        parser.error('Player must be an existing executable.')
    if args.duration < 10 or args.duration > 3600:
        parser.error('Duration must be between 10 and 3600 seconds.')
    if 'Assets' in session.parts:
        parser.error('Evidence/cache directory must be outside Unity Assets.')
    display = ':' + str(args.display)
    socket = Path('/tmp/.X11-unix/X' + str(args.display))
    if socket.exists() or Path('/tmp/.X' + str(args.display) + '-lock').exists():
        parser.error('Private display is already occupied; it will not be replaced.')
    profile = None
    if args.seed_profile:
        profile = args.seed_profile.resolve()
        if profile.parent != session.parent or not (profile / 'session.json').is_file():
            parser.error('Seed profile must be a recorded sibling test session.')
        previous = read_record(profile / 'session.json')
        if previous.get('status') not in ('stopped', 'captured_for_review', 'player_exited') or Path(previous.get('player', '')).resolve() != player:
            parser.error('Seed profile must belong to this player and be stopped.')
        if wine:
            if (previous.get('wine_arch') != args.wine_arch or
                    Path(previous.get('wine_prefix', '')).resolve() != profile / 'wine-prefix' or
                    not (profile / 'wine-prefix').is_dir()):
                parser.error('Wine seed must be a stopped private prefix of the same architecture.')
        elif previous.get('wine') or not (profile / 'config').is_dir():
            parser.error('Linux seed must have a private Linux configuration directory.')
    session.mkdir(parents=True, exist_ok=False, mode=0o700)
    launched_player = player
    if args.snapshot_player:
        import shutil
        if player.parent in session.parents or session in player.parents:
            parser.error('Player snapshot and session must be in separate directory trees.')
        shutil.copytree(str(player.parent), str(session / 'player'))
        launched_player = session / 'player' / player.name
    if profile:
        import shutil
        if wine:
            # Preserve links (including Wine's Z: mapping); never dereference
            # them and accidentally copy host files into a private prefix.
            shutil.copytree(str(profile / 'wine-prefix'), str(session / 'wine-prefix'), symlinks=True)
        if (profile / 'config').is_dir():
            shutil.copytree(str(profile / 'config'), str(session / 'config'), symlinks=True)
        if (profile / 'cache').is_dir():
            shutil.copytree(str(profile / 'cache'), str(session / 'cache'), symlinks=True)
    auth = session / 'Xauthority'
    subprocess.run(['xauth', '-f', str(auth), 'add', display, '.', secrets.token_hex(16)], check=True, capture_output=True)
    auth.chmod(0o600)
    env = dict(os.environ, DISPLAY=display, XAUTHORITY=str(auth),
               XDG_CONFIG_HOME=str(session / 'config'),
               XDG_CACHE_HOME=str(session / 'cache'),
               XDG_DATA_HOME=str(session / 'data'),
               LIBGL_ALWAYS_SOFTWARE='1', LP_NUM_THREADS='2')
    result = {'player': str(player), 'display': display, 'display_size': args.display_size, 'session': str(session),
              'status': 'starting', 'screenshots': [], 'gameplay_verified': False,
              'launcher_pid': os.getpid(), 'launcher_session': os.getsid(0)}
    if args.snapshot_player:
        result['launched_player'] = str(launched_player)
        result['player_files_isolated_from_builds'] = True
    if wine:
        env.update(WINEPREFIX=str(session / 'wine-prefix'), WINEARCH=args.wine_arch, WINEDEBUG='-all',
                   WINEDLLOVERRIDES='winemenubuilder.exe=d')
        result.update(wine=str(wine), wine_prefix=env['WINEPREFIX'], wine_arch=args.wine_arch)
    if profile:
        result['seed_profile'] = str(profile)
    server = game = manager = None
    audio_module = None
    started = time.monotonic()
    def interrupted(signum, frame):
        result['stop_signal'] = signal.Signals(signum).name
        raise KeyboardInterrupt
    signal.signal(signal.SIGTERM, interrupted)
    signal.signal(signal.SIGINT, interrupted)
    try:
        if args.isolate_audio:
            sink = 'coh_migration_' + str(os.getpid())
            loaded = subprocess.run(['pactl', 'load-module', 'module-null-sink', 'sink_name=' + sink],
                                    capture_output=True, text=True, check=True)
            audio_module = int(loaded.stdout.strip())
            env['PULSE_SINK'] = sink
            result['private_audio_sink'] = sink
        with (session / 'display.log').open('w') as output:
            server = subprocess.Popen(['nice', '-n', '10', 'Xvfb', display, '-noreset',
                                       '-screen', '0', args.display_size + 'x24', '-nolisten', 'tcp', '-auth', str(auth)],
                                      stdout=output, stderr=subprocess.STDOUT, start_new_session=True)
        while not socket.exists():
            if server.poll() is not None or time.monotonic() - started > 10:
                raise RuntimeError('Private display did not start; see display.log.')
            time.sleep(0.1)
        if args.window_manager == 'xfwm4':
            manager_env = dict(env)
            for key in ('DBUS_SESSION_BUS_ADDRESS', 'SESSION_MANAGER', 'SM_CLIENT_ID'):
                manager_env.pop(key, None)
            with (session / 'window-manager.log').open('w') as output:
                manager = subprocess.Popen(['nice', '-n', '10', 'dbus-run-session', '--',
                    'xfwm4', '--sm-client-disable', '--compositor=off'], env=manager_env,
                    stdout=output, stderr=subprocess.STDOUT, start_new_session=True)
            result['private_window_manager_pid'] = manager.pid
            result['private_window_manager'] = 'xfwm4 with independent D-Bus session'
            ready_until = time.monotonic() + 15
            while True:
                check = subprocess.run(['xprop', '-root', '_NET_SUPPORTING_WM_CHECK'],
                    env=env, capture_output=True, text=True)
                if 'window id #' in check.stdout:
                    break
                if manager.poll() is not None or time.monotonic() > ready_until:
                    raise RuntimeError('Private window manager did not become ready.')
                time.sleep(0.1)
        with (session / 'stdout.log').open('w') as output:
            command = ['nice', '-n', '10'] + ([str(wine)] if wine else []) + [str(launched_player), '-screen-fullscreen', '0',
                                     '-screen-width', '1100', '-screen-height', '700',
                                     '-logFile', str(session / 'player.log')]
            if args.diagnose_input:
                command.append('-coh-migration-probe')
            game = subprocess.Popen(command, cwd=launched_player.parent,
                                    env=env, stdout=output, stderr=subprocess.STDOUT,
                                    start_new_session=True)
        result.update(status='running', player_pid=game.pid, display_pid=server.pid)
        # Pillow reads XAUTHORITY from this process, so explicitly set both.
        os.environ['DISPLAY'] = display
        os.environ['XAUTHORITY'] = str(auth)
        from PIL import ImageGrab
        next_capture = time.monotonic() + 10
        while time.monotonic() - started < args.duration:
            if server.poll() is not None:
                raise RuntimeError('Private display exited during the player test.')
            if game.poll() is not None:
                result.update(status='player_exited', player_exit_code=game.returncode)
                break
            if time.monotonic() >= next_capture:
                capture = ImageGrab.grab(xdisplay=display)
                if capture.size != tuple(map(int, args.display_size.split('x'))):
                    raise RuntimeError('Unexpected test display dimensions; refusing capture.')
                name = 'screen-' + str(len(result['screenshots'])).zfill(3) + '.png'
                capture.save(session / name)
                result['screenshots'].append(name)
                next_capture = time.monotonic() + 30
                print(json.dumps({'elapsed_seconds': int(time.monotonic() - started), 'screenshot': str(session / name)}), flush=True)
            write_record(session / 'session.json', result)
            time.sleep(1)
        if result['status'] == 'running':
            result['status'] = 'captured_for_review'
    except KeyboardInterrupt:
        result['status'] = 'stopped'
    except Exception as error:
        result.update(status='failed', error=str(error))
    finally:
        stop(game)
        if wine and (session / 'wine-prefix').is_dir():
            try:
                subprocess.run([str(wine_server), '-k'], env=env, capture_output=True, timeout=10, check=True)
            except (OSError, subprocess.SubprocessError) as error:
                result.update(status='failed', wine_cleanup_error=type(error).__name__)
        stop(manager)
        stop(server)
        if audio_module is not None:
            subprocess.run(['pactl', 'unload-module', str(audio_module)], capture_output=True)
        result['elapsed_seconds'] = int(time.monotonic() - started)
        write_record(session / 'session.json', result)
        print(json.dumps(result, indent=2), flush=True)
    return 1 if result['status'] in ('failed', 'player_exited') else 0


if __name__ == '__main__':
    raise SystemExit(main())
