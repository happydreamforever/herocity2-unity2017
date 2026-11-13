"""Repair atlas/3D same-name mappings only when shipped sprite contracts agree."""
import hashlib
import json
from pathlib import Path
import re
import UnityPy
from audit_bundle_component_contracts import original_root, source_root

ROOT = Path(__file__).resolve().parents[1]
manifest_path = ROOT / 'Migration/bundles.json'
manifest = json.loads(manifest_path.read_text())
report_path = ROOT / 'Migration/sprite-bundle-mapping-repair.json'
assert not report_path.exists(), 'Review the existing repair report before applying again.'
sprite_meta = ROOT / 'Assets/Extends/NGUI/Scripts/UI/UISprite.cs.meta'
guid = re.search(r'^guid: (\w+)', sprite_meta.read_text(), re.M)[1]
scripts = {guid: 'UISprite'}
original = ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets'
repairs = []
for row in manifest['rows']:
    replacements = []
    if row['output'].startswith('PVE/HeroMove/') and row['sources']:
        assert len(row['sources']) == 1 and row['mainAssetType'] == 'GameObject'
        desired = 'Assets/Resources/Prefabs/PVE/Hero/' + row['mainAssetName'] + '.prefab'
        if row['sources'][0] != desired:
            replacements.append((0, desired))
    if row['output'].startswith('PVE/Other/'):
        for i, source in enumerate(row['sources']):
            if source == 'Assets/Resources/UI/Atlas/building/building.prefab':
                replacements.append((i, 'Assets/Resources/Prefabs/PVE/Single/building.prefab'))
    if not replacements:
        continue
    env = UnityPy.load(str(original / row['output']))
    bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
    file = bundle.assets_file
    data = bundle.read_typetree()
    for index, desired in replacements:
        assert (ROOT / desired).is_file(), desired
        current = source_root(ROOT / desired, scripts)
        assert current and current['components'] == ['Transform', 'UISprite'], desired
        matches = [o for o in file.objects.values() if o.type.name == 'GameObject'
                   and o.read_typetree()['m_Name'] == current['name']]
        assert len(matches) == 1, (row['output'], current['name'], len(matches))
        expected = original_root(file, matches[0])
        assert current == expected, (desired, current, expected)
        previous = row['sources'][index]
        row['sources'][index] = desired
        row.setdefault('rootContracts', []).append({'source': desired, 'components': expected['components']})
        repairs.append({'bundle': row['output'], 'previous_source': previous,
                        'selected_source': desired, 'original_root': expected,
                        'selected_source_sha256': hashlib.sha256((ROOT / desired).read_bytes()).hexdigest()})
assert len(repairs) == 10, len(repairs)
backup = ROOT / 'Migration/before-sprite-bundle-mapping/bundles.json'
backup.parent.mkdir(parents=True, exist_ok=True)
assert not backup.exists()
backup.write_bytes(manifest_path.read_bytes())
manifest_path.write_text(json.dumps(manifest, indent=2) + '\n')
report_path.write_text(json.dumps({'rows': repairs, 'native_verification_pending': True,
                                 'reason': 'Same object name had selected atlas or 3D prefabs instead of original UISprite roots'}, indent=2) + '\n')
print('Repaired', len(repairs), 'bundle source mappings; all original names, layers and component classes agree.')
