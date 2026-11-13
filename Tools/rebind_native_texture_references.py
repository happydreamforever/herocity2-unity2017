"""Update image-importer PPtrs to native-asset PPtrs for recovered textures."""
import json
import re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
recovery = json.loads((root / 'Migration/cached-texture-recovery.json').read_text())
guids = {r['guid'] for r in recovery['rows']}
pattern = re.compile(r'\{fileID: 2800000,\s*guid: (' + '|'.join(sorted(guids)) + r'),\s*type: 3\}')
report_path = root / 'Migration/native-texture-reference-repair.json'
assert not report_path.exists()
plans = []
for file in (root / 'Assets').rglob('*'):
    if not file.is_file() or file.suffix == '.meta': continue
    with file.open('rb') as stream:
        if not stream.read(10).startswith(b'%YAML'): continue
    before = file.read_text()
    references = pattern.findall(before)
    if not references: continue
    after, count = pattern.subn(lambda m: '{fileID: 2800000, guid: ' + m[1] + ', type: 2}', before)
    assert count == len(references)
    plans.append((file, before, after, references))
for file, _, _, _ in plans:
    assert not (root / 'Migration/before-native-texture-reference-repair' / file.relative_to(root)).exists()
for file, before, after, refs in plans:
    backup = root / 'Migration/before-native-texture-reference-repair' / file.relative_to(root)
    backup.parent.mkdir(parents=True, exist_ok=True)
    backup.write_text(before)
    file.write_text(after)
report_path.write_text(json.dumps({'rows': [{'asset': str(f.relative_to(root)), 'texture_guids': refs}
                                           for f, _, _, refs in plans],
                                 'reason': 'Original image-importer references (type 3) must use native asset references (type 2); GUIDs and file IDs retained',
                                 'native_verification_pending': True}, indent=2) + '\n')
print('Updated reference kinds:', sum(len(refs) for _, _, _, refs in plans))
