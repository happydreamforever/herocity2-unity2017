"""Read-only structural/provenance checks. Does not replace a licensed Unity build."""
import argparse
import hashlib
import json
from collections import defaultdict
from pathlib import Path

p = argparse.ArgumentParser()
p.add_argument('--source-root', type=Path, help='Original coh2 workspace; verify protected input hashes')
p.add_argument('--require-complete', action='store_true', help='Fail on unresolved bundle inputs as well as structural errors')
a = p.parse_args()
root = Path(__file__).resolve().parents[1]
assert '2017.4.40f1' in (root / 'ProjectSettings/ProjectVersion.txt').read_text()
rows = json.loads((root / 'Migration/bundles.json').read_text())['rows']
assert rows and len({r['output'].lower() for r in rows}) == len(rows)
unresolved = []
for row in rows:
    assert not Path(row['output']).is_absolute() and '..' not in Path(row['output']).parts
    for source in row['sources']:
        assert source.startswith('Assets/') and '..' not in Path(source).parts
        assert (root / source).is_file(), source
    empty_contract = row.get('legacyEmpty') and row.get('mainAssetIsNull') and row.get('legacySha256')
    if row['unresolved'] or not (row['sources'] or row['generated'] or empty_contract):
        unresolved.append(row['output'])
if a.source_root:
    bases = {'original': a.source_root / 'coh2/extracted/full/Client',
             'previous_attempt': a.source_root / 'unity2017'}
    manifest = json.loads((root / 'Migration/source-manifest.json').read_text())
    for name, checksum in manifest.items():
        label, relative = name.split('/', 1)
        assert hashlib.sha256((bases[label] / relative).read_bytes()).hexdigest() == checksum, name
    print('Protected input hashes unchanged:', len(manifest))
guids = defaultdict(list)
binary_metadata = []
missing_metadata_guids = []
for meta in (root / 'Assets').rglob('*.meta'):
    import re
    raw = meta.read_bytes()
    if b'\0' in raw[:40]:
        binary_metadata.append(str(meta.relative_to(root)))
    m = re.search(rb'(?m)^guid: ([0-9a-f]{32})', raw)
    if m:
        guids[m[1].decode()].append(str(meta.relative_to(root)))
    else:
        missing_metadata_guids.append(str(meta.relative_to(root)))
duplicates = {k: v for k, v in guids.items() if len(v) > 1}
paths = defaultdict(list)
for path in (root / 'Assets').rglob('*'):
    paths[str(path.relative_to(root)).casefold()].append(str(path.relative_to(root)))
case_collisions = {k: v for k, v in paths.items() if len(v) > 1}
report = {'bundle_definitions': len(rows), 'unresolved_bundles': unresolved,
          'duplicate_guids': duplicates, 'binary_metadata': binary_metadata,
          'missing_metadata_guids': missing_metadata_guids, 'case_collisions': case_collisions,
          'unity_import_verified': False,
          'player_build_verified': False, 'gameplay_verified': False}
(root / 'Verification/structure.json').write_text(json.dumps(report, indent=2) + '\n')
print(json.dumps({'bundles': len(rows), 'unresolved_bundles': len(unresolved),
                  'duplicate_guids': len(duplicates), 'binary_metadata': len(binary_metadata),
                  'missing_metadata_guids': len(missing_metadata_guids),
                  'case_collisions': len(case_collisions)}, indent=2))
if duplicates or binary_metadata or missing_metadata_guids or case_collisions:
    raise SystemExit('Asset structure needs resolution; see Verification/structure.json.')
if a.require_complete:
    if unresolved:
        raise SystemExit('Bundle mappings remain unresolved; see Verification/structure.json.')
    references = json.loads((root / 'Verification/asset-reference-audit.json').read_text())
    scenes = json.loads((root / 'Verification/scene-prefab-audit.json').read_text())
    if references['required_missing_guids'] or not scenes.get('dependencyScopeAudited') or scenes.get('requiredFindings', 1) or scenes['errors']:
        raise SystemExit('Dependency/scene verification is incomplete; see Verification/*audit.json.')
