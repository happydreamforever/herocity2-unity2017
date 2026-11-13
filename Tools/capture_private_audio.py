"""Measure only the recorded test player's owned silent PulseAudio sink.

Never uses a microphone, the default monitor, or another application's stream.
Signal presence establishes audio output, not gameplay or full audio parity.
"""
import argparse
import array
import json
from private_session import read_record
import math
import os
from pathlib import Path
import subprocess
import tempfile
import wave


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--session', required=True, type=Path)
    parser.add_argument('--name', required=True, help='New evidence basename within the private session')
    parser.add_argument('--seconds', type=float, default=4)
    args = parser.parse_args()
    session = args.session.resolve()
    state = read_record(session / 'session.json')
    assert state['status'] == 'running' and Path(state['session']).resolve() == session
    assert 1 <= args.seconds <= 30 and Path(args.name).name == args.name and args.name not in ('.', '..')
    os.kill(state['player_pid'], 0)
    command = Path('/proc/' + str(state['player_pid']) + '/cmdline').read_bytes().split(b'\0')
    assert os.fsencode(state.get('launched_player', state['player'])) in command
    sink_name = state['private_audio_sink']
    assert sink_name == 'coh_migration_' + str(state['launcher_pid'])

    def listing(kind):
        return json.loads(subprocess.check_output(['pactl', '-f', 'json', 'list', kind]))

    sink = next(s for s in listing('sinks') if s['name'] == sink_name)
    owned = [s for s in listing('sink-inputs')
             if s.get('properties', {}).get('application.process.id') == str(state['player_pid'])]
    assert len(owned) == 1 and owned[0]['sink'] == sink['index'], 'Player must own the recorded sink input'
    destination = session / (args.name + '.wav')
    report_path = session / (args.name + '.json')
    assert not destination.exists() and not report_path.exists(), 'Preserve existing evidence'
    # File output avoids filling a pipe and silently capturing only its first
    # fraction of a second while the parent waits for the recording duration.
    with tempfile.TemporaryFile(dir=str(session)) as output:
        recorder = subprocess.Popen(['nice', '-n', '10', 'parec', '--device=' + sink_name + '.monitor',
                                     '--format=s16le', '--rate=44100', '--channels=2', '--latency-msec=100'],
                                    stdout=output, stderr=subprocess.PIPE)
        try:
            _, error = recorder.communicate(timeout=args.seconds)
        except subprocess.TimeoutExpired:
            recorder.terminate()
            _, error = recorder.communicate(timeout=5)
        assert recorder.returncode == 0 and not error, 'Private audio recorder failed'
        output.seek(0)
        raw = output.read()
    assert raw and len(raw) % 4 == 0, 'No complete stereo samples were recorded'
    samples = array.array('h')
    samples.frombytes(raw)
    peak = max(map(abs, samples))
    rms = math.sqrt(sum(value * value for value in samples) / len(samples))
    with wave.open(str(destination), 'wb') as audio:
        audio.setnchannels(2)
        audio.setsampwidth(2)
        audio.setframerate(44100)
        audio.writeframes(raw)
    report = {'session': str(session), 'owned_player_pid': state['player_pid'],
              'private_sink': sink_name, 'sink_ownership_verified': True,
              'requested_seconds': args.seconds, 'sample_seconds': len(raw) / (44100 * 4),
              'pcm_bytes': len(raw), 'peak_amplitude': peak, 'rms_amplitude': round(rms, 3),
              'nonzero_samples': sum(value != 0 for value in samples),
              'nonzero_audio_observed': peak > 0, 'microphone_used': False, 'user_audio_used': False}
    report_path.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps(report, indent=2))


if __name__ == '__main__':
    main()
