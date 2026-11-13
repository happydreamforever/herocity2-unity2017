"""Match empty tree MeshFilters to the shipped grassland bundle's null meshes."""
import json
import re
from pathlib import Path
import UnityPy
from repair_stale_avatar_references import yaml_objects

root = Path(__file__).resolve().parents[1]
report_path = root / 'Migration/empty-tree-mesh-repair.json'
previous = json.loads(report_path.read_text()) if report_path.exists() else {'rows': []}
original = root.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets/MapOfFight/herocity2_fightscene_caodi.assetBundle'
env = UnityPy.load(str(original))
bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
file = bundle.assets_file
baseline = []
def walk(go_id, parent):
    go = file.objects[go_id].read_typetree()
    path = parent + '/' + go['m_Name'] if parent else go['m_Name']
    children = []
    for kind, pointer in go['m_Component']:
        if kind not in (4, 33) or not pointer['m_PathID']: continue
        assert pointer['m_FileID'] == 0
        data = file.objects[pointer['m_PathID']].read_typetree()
        if kind == 4: children = data['m_Children']
        else: baseline.append((path, data['m_Mesh']))
    for pointer in children:
        transform = file.objects[pointer['m_PathID']].read_typetree()
        walk(transform['m_GameObject']['m_PathID'], path)
walk(bundle.read_typetree()['m_MainAsset']['asset']['m_PathID'], '')
audit = json.loads((root / 'Verification/scene-prefab-audit.json').read_text())
assets = {r['asset'] for r in audit['findings'] if r['component'] == 'UnityEngine.MeshFilter' and r['property'] == 'm_Mesh'}
rows = []
for asset in sorted(assets):
    target = root / asset
    before = target.read_text()
    parts, objects = yaml_objects(before)
    transforms = {d['m_GameObject']['fileID']: d for c, d, _ in objects.values() if c == 4}
    def hierarchy(go_id):
        name = objects[go_id][1]['m_Name']
        parent = transforms[go_id]['m_Father']['fileID']
        return hierarchy(objects[parent][1]['m_GameObject']['fileID']) + '/' + name if parent else name
    changes = []
    for object_id, (kind, data, index) in objects.items():
        if kind != 33 or data['m_Mesh'].get('guid') not in ('ca9b08147dc36e448b16535e130cc3c0', 'd7c62525c0afcff4989bd2995a136cb6'): continue
        path = hierarchy(data['m_GameObject']['fileID'])
        # Canonical map prefabs use their entire hierarchy; standalone trees
        # use their complete subtree suffix. Every original match must agree.
        matches = [(p, mesh) for p, mesh in baseline if p == path or p.endswith('/' + path)]
        if not matches or any(mesh != {'m_FileID': 0, 'm_PathID': 0} for _, mesh in matches): continue
        parts[index], count = re.subn(r'^  m_Mesh: \{[^\n]+\}$', '  m_Mesh: {fileID: 0}', parts[index], flags=re.M)
        assert count == 1
        changes.append({'asset': asset, 'hierarchy': path, 'component_file_id': object_id,
                        'old_reference': data['m_Mesh'], 'original_paths': [p for p, _ in matches]})
    if changes:
        backup = root / 'Migration/before-empty-tree-mesh-repair' / asset
        assert not backup.exists()
        backup.parent.mkdir(parents=True, exist_ok=True)
        backup.write_text(before)
        target.write_text(''.join(parts))
        rows.extend(changes)
report_path.write_text(json.dumps({
    'original_bundle': str(original), 'rows': previous['rows'] + rows,
    'reason': 'All matching original MeshFilters have null mesh references; no geometry was discarded',
    'native_verification_pending': bool(rows) or previous.get('native_verification_pending', False)}, indent=2) + '\n')
print('Aligned MeshFilter links with original empty geometry:', len(rows))
