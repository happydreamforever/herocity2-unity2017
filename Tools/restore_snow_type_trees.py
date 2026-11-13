"""Restore stripped Unity 4.1.2 type descriptions, retaining every object payload.

Restricted to the two original version-9 snow bundles, which have no scripts.
UnityPy 1.25.4 supplies version-specific native type trees; its old recursive
type-tree writer is bypassed here. Native Unity import remains the acceptance
test, and this operation alone does not establish rendering parity.
"""
import hashlib
import json
from pathlib import Path

import UnityPy


from native_serialized import LegacyType


root = Path(__file__).resolve().parents[1]
manifest = json.loads((root / 'Migration/bundles.json').read_text())
report_path = root / 'Migration/snow-type-restoration.json'
previous = json.loads(report_path.read_text()) if report_path.exists() else {'rows': []}
previous_hashes = {r['asset']: r['asset_sha256'] for r in previous['rows']}
results = []
for row in manifest['rows']:
    if row.get('expectedMainName') != 'fightscene_snow':
        continue
    source = root / 'Assets/StreamingAssets' / row['output']
    env = UnityPy.load(str(source))
    file = env.objects[0].assets_file
    assert file.header.version == 9 and not file.types
    assert file.unity_version == '4.1.2f1\n1'
    assert all(o.type.name not in ('MonoBehaviour', 'MonoScript') for o in env.objects)
    originals = {o.path_id: o.get_raw_data() for o in env.objects}
    original_trees = {o.path_id: o.read_typetree() for o in env.objects}
    file.set_version('4.1.2f1')
    types = {}
    for obj in env.objects:
        types.setdefault(obj.type_id, LegacyType(obj))
    file.types = list(types.values())
    recovered = file.save()
    check = UnityPy.load(recovered)
    assert len(check.objects) == len(originals)
    for obj in check.objects:
        assert obj.get_raw_data() == originals[obj.path_id], obj.path_id
        assert obj.read_typetree() == original_trees[obj.path_id], obj.path_id
    dest = root / row['sources'][0]
    if dest.read_bytes() != recovered:
        old_hash = previous_hashes.get(row['sources'][0])
        if old_hash and hashlib.sha256(dest.read_bytes()).hexdigest() != old_hash:
            raise SystemExit('Recovered asset has later editor changes; refusing to overwrite: ' + str(dest))
        backup = root / 'Migration/snow-before-type-restoration' / dest.parent.name / dest.name
        backup.parent.mkdir(parents=True, exist_ok=True)
        if not backup.exists():
            backup.write_bytes(dest.read_bytes())
        dest.write_bytes(recovered)
    results.append({'bundle': row['output'], 'asset': row['sources'][0],
                    'objects_preserved': len(originals), 'types_restored': len(types),
                    'raw_payloads_equal': True, 'parsed_fields_equal': True,
                    'source_sha256': hashlib.sha256(source.read_bytes()).hexdigest(),
                    'asset_sha256': hashlib.sha256(recovered).hexdigest()})
report_path.write_text(json.dumps({
    'tool': 'UnityPy 1.25.4', 'type_tree_version': '4.1.2f1', 'rows': results,
    'native_import_verified': False}, indent=2) + '\n')
print('Restored type descriptions for', len(results), 'snow graphs')
