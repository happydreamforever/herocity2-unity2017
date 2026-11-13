"""Inspect or operate only a recorded, running private smoke-test display.

Choose an action after inspecting the preceding screenshot. This helper does not
choose controls, skip tutorials, invoke game methods, or infer a gameplay pass.
"""
import argparse
import json
from private_session import read_record
import os
from pathlib import Path
import subprocess
import time


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--session', required=True, type=Path)
    parser.add_argument('--capture', default='current.png')
    parser.add_argument('--wait', type=float, default=1)
    parser.add_argument('--hold-ms', type=int, default=500, help='Mouse press duration for slow original-client frames')
    parser.add_argument('--drag-step-ms', type=int, default=250, help='Time between 12 normal drag points; increase for slow private software rendering')
    actions = parser.add_mutually_exclusive_group()
    actions.add_argument('--click', nargs=2, type=int, metavar=('X', 'Y'))
    actions.add_argument('--drag', nargs=4, type=int, metavar=('X1', 'Y1', 'X2', 'Y2'))
    actions.add_argument('--key', choices=('F8', 'Escape'))
    actions.add_argument('--text', help='Exact text for an inspected disposable test field; never echoed')
    parser.add_argument('--at', nargs=2, type=int, help='Field position for --text; clears legacy NGUI input with backspaces')
    parser.add_argument('--text-delay-ms', type=int, default=160, help='Per-character delay for slow original-client input')
    args = parser.parse_args()
    session = args.session.resolve()
    state = read_record(session / 'session.json')
    display = state['display']
    assert display in [':' + str(n) for n in range(90, 100)], 'Private displays only'
    assert state['status'] == 'running' and Path(state['session']).resolve() == session
    assert 500 <= args.hold_ms <= 3000
    assert 250 <= args.drag_step_ms <= 2000
    assert 0 <= args.wait <= 45 and Path(args.capture).name == args.capture and args.capture.endswith('.png')
    assert not args.at or args.text is not None
    for pid_name in ('launcher_pid', 'player_pid', 'display_pid'):
        os.kill(state[pid_name], 0)
    player_command = Path('/proc/' + str(state['player_pid']) + '/cmdline').read_bytes().split(b'\0')
    assert os.fsencode(state.get('launched_player', state['player'])) in player_command, 'Recorded player no longer owns this PID'
    display_command = Path('/proc/' + str(state['display_pid']) + '/cmdline').read_bytes().split(b'\0')
    assert b'Xvfb' in display_command and display.encode() in display_command
    auth = session / 'Xauthority'
    assert os.fsencode(auth) in display_command and auth.is_file()
    geometry = state.get('display_size', '1280x800')
    assert geometry in ('1280x800', '1100x700')
    width, height = map(int, geometry.split('x'))
    assert (geometry + 'x24').encode() in display_command
    env = dict(os.environ, DISPLAY=display, XAUTHORITY=str(auth))

    def run(*parts):
        subprocess.run(['xdotool', *map(str, parts)], env=env, check=True, capture_output=True)

    def point(x, y):
        assert 0 <= x < width and 0 <= y < height
        run('mousemove', x, y)

    def click(x, y):
        point(x, y)
        run('mousedown', 1)
        try:
            time.sleep(args.hold_ms / 1000.0)
        finally:
            run('mouseup', 1)

    action = 'capture'
    if args.click:
        action = 'click'
        click(*args.click)
    elif args.drag:
        action = 'drag'
        x1, y1, x2, y2 = args.drag
        point(x1, y1)
        assert 0 <= x2 < width and 0 <= y2 < height
        run('mousedown', 1)
        try:
            time.sleep(1)
            for i in range(1, 13):
                point(round(x1 + (x2-x1)*i/12), round(y1 + (y2-y1)*i/12))
                time.sleep(args.drag_step_ms / 1000.0)
            time.sleep(1)
        finally:
            run('mouseup', 1)
    elif args.key:
        action = 'key'
        run('keydown', args.key)
        try:
            time.sleep(0.5)
        finally:
            run('keyup', args.key)
    elif args.text is not None:
        action = 'text'
        assert len(args.text) <= 80 and 160 <= args.text_delay_ms <= 2000
        if args.at:
            click(*args.at)
            run('key', '--repeat', 90, '--delay', 60, 'BackSpace')
        # xdotool type consumes every trailing argument as text. Keep it in a
        # separate invocation, with no sleep/capture command appended.
        run('type', '--delay', args.text_delay_ms, '--clearmodifiers', '--', args.text)
    time.sleep(args.wait)
    os.environ['DISPLAY'] = display
    os.environ['XAUTHORITY'] = str(auth)
    from PIL import ImageGrab
    screenshot = ImageGrab.grab(xdisplay=display)
    assert screenshot.size == (width, height)
    destination = session / args.capture
    screenshot.save(destination)
    print(json.dumps({'action': action, 'display': display, 'screenshot': str(destination)}))


if __name__ == '__main__':
    main()
