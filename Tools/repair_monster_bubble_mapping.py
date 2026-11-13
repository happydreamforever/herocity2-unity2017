"""Select the shipped PVE bubble hierarchy instead of the UI prototype."""
import hashlib
import json
from pathlib import Path
import re
import UnityPy
from audit_bundle_component_contracts import original_root, source_root, yaml_objects

ROOT = Path(__file__).resolve().parents[1]
manifest_path = ROOT / 'Migration/bundles.json'
report_path = ROOT / 'Migration/monster-bubble-mapping-repair.json'
assert not report_path.exists(), 'Review existing bubble recovery before applying again.'
manifest = json.loads(manifest_path.read_text())
row = next(r for r in manifest['rows'] if r['output'] == 'PVE/Other/8816EF91F9A892D9FBD23048EDF59B34.assetBundle')
previous = 'Assets/Resources/UI/Prefab/MonsterTalkPanel.prefab'
desired = 'Assets/Resources/Prefabs/PVE/Single/monsterTalkPanel.prefab'
index = row['sources'].index(previous)
script = ROOT / 'Assets/Extends/NGUI/Scripts/UI/UIPanel.cs.meta'
guid = re.search(r'^guid: (\w+)', script.read_text(), re.M)[1]
current = source_root(ROOT / desired, {guid: 'UIPanel'})
env = UnityPy.load(str(ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets' / row['output']))
bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
file = bundle.assets_file
main = next(o for o in file.objects.values() if o.type.name == 'GameObject' and o.read_typetree()['m_Name'] == 'monsterTalkPanel')
expected = original_root(file, main)
assert current == expected
transform = next(file.objects[p['m_PathID']].read_typetree() for _, p in main.read_typetree()['m_Component'] if file.objects[p['m_PathID']].type.name == 'Transform')
children = sorted(file.objects[file.objects[p['m_PathID']].read_typetree()['m_GameObject']['m_PathID']].read_typetree()['m_Name'] for p in transform['m_Children'])
assert children == ['Background', 'Text']
objects = yaml_objects(ROOT / desired)
root_id = next(d['m_RootGameObject']['fileID'] for k, d in objects.values() if k == 1001)
text = (ROOT / desired).read_text()
transform_id = next(c[4]['fileID'] for c in objects[root_id][1]['m_Component'] if 4 in c)
body = re.search(r'^--- !u!4 &' + str(transform_id) + r'\n(.*?)(?=^--- !u!)', text, re.M | re.S)[1]
import yaml
tree = yaml.safe_load(body)['Transform']
source_children = []
for p in tree['m_Children']:
    child_body = re.search(r'^--- !u!4 &' + str(p['fileID']) + r'\n(.*?)(?=^--- !u!)', text, re.M | re.S)[1]
    child_transform = yaml.safe_load(child_body)['Transform']
    source_children.append(objects[child_transform['m_GameObject']['fileID']][1]['m_Name'])
assert sorted(source_children) == children
backup = ROOT / 'Migration/before-monster-bubble-mapping/bundles.json'
backup.parent.mkdir(parents=True)
backup.write_bytes(manifest_path.read_bytes())
row['sources'][index] = desired
row.setdefault('rootContracts', []).append({'source': desired, 'name': expected['name'], 'components': expected['components'], 'childPaths': children})
manifest_path.write_text(json.dumps(manifest, indent=2) + '\n')
report_path.write_text(json.dumps({'rows': [{'bundle': row['output'], 'previous_source': previous, 'selected_source': desired,
    'selected_source_sha256': hashlib.sha256((ROOT / desired).read_bytes()).hexdigest(), 'original_root': expected,
    'required_child_paths': children}], 'reason': 'Case-sensitive scene lookup requires monsterTalkPanel; runtime accesses Background/Text directly, while UI prototype has a different root name and an extra Offset parent',
    'rebuilt_validation_pending': True, 'runtime_retest_pending': True}, indent=2) + '\n')
print('Selected matching PVE bubble root, layer, components and direct child paths.')
