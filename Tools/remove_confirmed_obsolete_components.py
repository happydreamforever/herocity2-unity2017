"""Remove empty missing-script records proven inert in the original player.

Requires identical hierarchy and surviving script order in both sources. This
does not remove unknown missing scripts, serialized custom fields, or scripts
which still had an implementation in the shipped player.
"""
import hashlib
import json
import re
from pathlib import Path
import yaml

root = Path(__file__).resolve().parents[1]
baseline = json.loads((root / 'Verification/original-player-component-baseline.json').read_text())
by_path = {row['path']: row for row in baseline['rows']}
audit = json.loads((root / 'Verification/scene-prefab-audit.json').read_text())
script_names = {}
for meta in (root / 'Assets').rglob('*.cs.meta'):
    match = re.search(r'^guid: (\w+)', meta.read_text(), re.M)
    source = Path(str(meta)[:-5])
    if match and re.search(r'^\s*(?:(?:public|internal|sealed|partial|abstract)\s+)*class\s+' + re.escape(source.stem) + r'\b', source.read_text(errors='replace'), re.M):
        script_names[match[1]] = meta.name[:-8]
known_inert = {'12cad356b27abb24da41b95b8e866257', '68a2d8d6b32e29444a132e8e588e6eb9',
              'be3b42cead4adcb47b77138a16181b3f'}
header_fields = {'m_ObjectHideFlags', 'm_PrefabParentObject', 'm_PrefabInternal',
                 'm_GameObject', 'm_Enabled', 'm_EditorHideFlags', 'm_Script',
                 'm_Name', 'm_EditorClassIdentifier'}
report_path = root / 'Migration/obsolete-component-cleanup.json'
report = json.loads(report_path.read_text()) if report_path.exists() else {'rows': []}
changed = 0
for asset in sorted({f['asset'] for f in audit['findings'] if f['issue'] == 'Missing script'}):
    path = root / asset
    original = path.read_text()
    parts = re.split(r'(?=^--- !u!)', original, flags=re.M)
    objects, indices = {}, {}
    for i, part in enumerate(parts):
        match = re.match(r'--- !u!(\d+) &(\d+)\n', part)
        if not match:
            continue
        objects[int(match[2])] = (int(match[1]), next(iter(yaml.safe_load(part[match.end():]).values())))
        indices[int(match[2])] = i
    transforms = {data['m_GameObject']['fileID']: data for cls, data in objects.values() if cls == 4}

    def hierarchy(go_id):
        name = objects[go_id][1]['m_Name']
        parent = transforms[go_id]['m_Father']['fileID']
        return hierarchy(objects[parent][1]['m_GameObject']['fileID']) + '/' + name if parent else name

    removed = []
    for object_id, (cls, data) in objects.items():
        if cls != 114 or data['m_Script'].get('guid') not in known_inert:
            continue
        assert set(data) <= header_fields and not data.get('m_Name') and not data.get('m_EditorClassIdentifier')
        go_id = data['m_GameObject']['fileID']
        node = hierarchy(go_id)
        expected = by_path[node]['scripts']
        scripts = []
        for component in objects[go_id][1]['m_Component']:
            for kind, pointer in component.items():
                if kind == 114:
                    guid = objects[pointer['fileID']][1]['m_Script'].get('guid')
                    scripts.append(script_names.get(guid))
        assert scripts == [s.get('script') for s in expected], (node, scripts, expected)
        assert sum(name is None for name in scripts) == 1
        original_missing = next(s for s in expected if s.get('script') is None)
        assert original_missing['script_pointer'] == {'m_FileID': 0, 'm_PathID': 0}
        go_index = indices[go_id]
        parts[go_index], count = re.subn(r'^  - 114: \{fileID: ' + str(object_id) + r'\}\n', '', parts[go_index], flags=re.M)
        assert count == 1
        parts[indices[object_id]] = ''
        removed.append({'asset': asset, 'hierarchy': node, 'component_file_id': object_id,
                        'script_guid': data['m_Script']['guid'], 'original_player_object': original_missing['object_id'],
                        'reason': 'No custom fields; identical surviving component order; original player script pointer is null'})
    if removed:
        backup = root / 'Migration/before-obsolete-component-cleanup' / asset
        assert not backup.exists()
        backup.parent.mkdir(parents=True, exist_ok=True)
        backup.write_text(original)
        path.write_text(''.join(parts))
        report['rows'].extend(removed)
        changed += len(removed)
report_path.write_text(json.dumps(report, indent=2) + '\n')
print('Removed verified inert legacy components:', changed)
