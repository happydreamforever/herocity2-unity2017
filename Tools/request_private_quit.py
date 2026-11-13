"""Request a normal window close from one owned private smoke-test player."""
import argparse
import ctypes as C
import os
from pathlib import Path
import subprocess
from private_session import read_record, write_record


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--session', required=True, type=Path)
    parser.add_argument('--window', required=True, type=int,
                        help='Inspected native window ID from this private display')
    args = parser.parse_args()
    session = args.session.resolve()
    state = read_record(session / 'session.json')
    assert Path(state['session']).resolve() == session and state['status'] == 'running'
    assert state['display'] in [':' + str(n) for n in range(90, 100)]
    for key in ('launcher_pid', 'player_pid', 'display_pid'):
        os.kill(state[key], 0)
    command = Path('/proc/%d/cmdline' % state['player_pid']).read_bytes().split(b'\0')
    assert os.fsencode(state.get('launched_player', state['player'])) in command
    command = Path('/proc/%d/cmdline' % state['display_pid']).read_bytes().split(b'\0')
    auth = session / 'Xauthority'
    assert b'Xvfb' in command and state['display'].encode() in command and os.fsencode(auth) in command
    env = dict(os.environ, DISPLAY=state['display'], XAUTHORITY=str(auth))
    # Wine exposes a guest PID. On its isolated display, require the exact game
    # title, known client geometry, and the validated host executable/prefix.
    search = ['--name', '^HeroCity_Client$'] if state.get('wine') else ['--pid', str(state['player_pid'])]
    if state.get('wine'):
        assert Path(state['wine_prefix']).resolve() == session / 'wine-prefix'
    owned = subprocess.run(['xdotool', 'search', '--onlyvisible'] + search,
                           env=env, check=True, capture_output=True, text=True)
    assert str(args.window) in owned.stdout.split()
    geometry = subprocess.run(['xdotool', 'getwindowgeometry', '--shell', str(args.window)],
                              env=env, check=True, capture_output=True, text=True).stdout
    fields = dict(line.split('=', 1) for line in geometry.splitlines() if '=' in line)
    assert fields['WIDTH'] == '1100' and fields['HEIGHT'] in ('680', '700')
    os.environ.update(DISPLAY=state['display'], XAUTHORITY=str(auth))
    x = C.CDLL('libX11.so.6')
    x.XOpenDisplay.argtypes = [C.c_char_p]
    x.XOpenDisplay.restype = C.c_void_p
    display = x.XOpenDisplay(state['display'].encode())
    assert display
    x.XInternAtom.argtypes = [C.c_void_p, C.c_char_p, C.c_int]
    x.XInternAtom.restype = C.c_ulong
    class Data(C.Union):
        _fields_ = [('l', C.c_long * 5)]
    class Message(C.Structure):
        _fields_ = [('type', C.c_int), ('serial', C.c_ulong), ('send_event', C.c_int),
                    ('display', C.c_void_p), ('window', C.c_ulong), ('message_type', C.c_ulong),
                    ('format', C.c_int), ('data', Data)]
    class Event(C.Union):
        _fields_ = [('message', Message), ('pad', C.c_long * 24)]
    event = Event()
    event.message = Message(33, 0, 1, display, args.window,
                            x.XInternAtom(display, b'WM_PROTOCOLS', 0), 32,
                            Data((x.XInternAtom(display, b'WM_DELETE_WINDOW', 0), 0, 0, 0, 0)))
    intent = session / 'shutdown-intent.json'
    assert not intent.exists(), 'Keep the previous close request evidence'
    write_record(intent, {'method': 'WM_DELETE_WINDOW', 'window': args.window,
                          'player_pid': state['player_pid'], 'normal_exit_verified': False})
    x.XSendEvent.argtypes = [C.c_void_p, C.c_ulong, C.c_int, C.c_long, C.POINTER(Event)]
    x.XFlush.argtypes = x.XCloseDisplay.argtypes = [C.c_void_p]
    assert x.XSendEvent(display, args.window, 0, 0, C.byref(event))
    x.XFlush(display)
    x.XCloseDisplay(display)
    print('Normal close requested on owned private player window; verify exit separately.')


if __name__ == '__main__':
    main()
