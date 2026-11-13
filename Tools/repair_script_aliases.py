"""Restore package script references only after an exact API-normalized match."""
import hashlib
import json
import re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = json.loads((root / 'Verification/missing-script-package-search.json').read_text())[0]
canonical = root / evidence['path']
assert canonical.read_text().strip() == re.sub(r'\brenderer\b', 'GetComponent<Renderer>()', evidence['code']).strip()
guid = re.search(r'^guid: (\w+)', Path(str(canonical) + '.meta').read_text(), re.M)[1]
report_path = root / 'Migration/script-guid-aliases.json'
report = json.loads(report_path.read_text()) if report_path.exists() else {'rows': []}
changed = 0
for asset in (root / 'Assets').rglob('*.prefab'):
    raw = asset.read_bytes()
    if not raw.startswith(b'%YAML') or evidence['guid'].encode() not in raw:
        continue
    path = str(asset.relative_to(root))
    backup = root / 'Migration/script-alias-originals' / hashlib.sha256(path.encode()).hexdigest() / asset.name
    assert not backup.exists()
    backup.parent.mkdir(parents=True)
    backup.write_bytes(raw)
    count = raw.count(evidence['guid'].encode())
    asset.write_bytes(raw.replace(evidence['guid'].encode(), guid.encode()))
    report['rows'].append({'old_guid': evidence['guid'], 'canonical_guid': guid,
        'script': evidence['path'], 'package': evidence['package'], 'asset': path,
        'verification': 'Exact source match after renderer API migration and surrounding whitespace normalization',
        'references': count, 'original_sha256': hashlib.sha256(raw).hexdigest()})
    changed += count
report_path.write_text(json.dumps(report, indent=2) + '\n')
print('Restored script references:', changed)
