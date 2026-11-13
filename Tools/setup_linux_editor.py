"""Repair the stock Unity 2017 Linux audio encoder lookup without changing binaries."""
import argparse
import json
import math
import struct
import subprocess
import tempfile
import wave
from pathlib import Path

p = argparse.ArgumentParser()
p.add_argument('--editor', type=Path, required=True, help='Directory containing Unity and Data')
a = p.parse_args()
tools = a.editor.resolve() / 'Data/Tools/FSBTool'
# This editor's FSBTool literally requests ./"libvorbis".so (including quotes).
# Keep the shipped library and expose the exact requested name with a symlink.
source = tools / 'libvorbis.so'
alias = tools / '"libvorbis".so'
assert source.is_file(), source
if alias.is_symlink():
    assert alias.resolve() == source.resolve(), alias
elif alias.exists():
    raise SystemExit('Refusing to replace an existing encoder alias: ' + str(alias))
else:
    alias.symlink_to(source.name)

with tempfile.TemporaryDirectory(prefix='herocity-audio-check-') as tmp:
    tmp = Path(tmp)
    with wave.open(str(tmp / 'tone.wav'), 'wb') as w:
        w.setparams((1, 2, 22050, 0, 'NONE', 'not compressed'))
        w.writeframes(b''.join(struct.pack('<h', int(8000 * math.sin(2 * math.pi * 440 * i / 22050)))
                              for i in range(2205)))
    result = subprocess.run([str(tools / 'FSBTool'), '-i', str(tmp / 'tone.wav'),
                             '-o', str(tmp / 'tone.fsb'), '-l', str(tools),
                             '-h', str(tmp), '-c', 'vorbis'], capture_output=True, text=True)
    report = {'editor': str(a.editor.resolve()), 'encoder_alias': str(alias),
              'vorbis_encode_exit_code': result.returncode,
              'encoded_bytes': (tmp / 'tone.fsb').stat().st_size if (tmp / 'tone.fsb').exists() else 0,
              'output': result.stdout + result.stderr}
    root = Path(__file__).resolve().parents[1]
    (root / 'Verification/linux-audio-tool.json').write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps(report, indent=2))
    if result.returncode or not report['encoded_bytes']:
        raise SystemExit('Audio encoder check failed. Check 32-bit runtime dependencies with ldd.')
