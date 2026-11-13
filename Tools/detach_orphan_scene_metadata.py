"""Clear orphan editor correspondence on an already detached scene object.

MoveArea and its components are fully serialized in the scene and have null
prefab-instance links. Preserve every runtime field, hierarchy and collider.
"""
import json
import re
from pathlib import Path
from repair_stale_avatar_references import yaml_objects

root = Path(__file__).resolve().parents[1]
scene = root / 'Assets/Scenes/2_GamePVE.unity'
missing = 'e5c64da86608fce41b6c6bde21cac6f1'
before = scene.read_text()
parts, objects = yaml_objects(before)
go = objects[1505102301][1]
assert go['m_Name'] == 'MoveArea'
assert go['m_Component'] == [{4: {'fileID': 1505102302}}, {65: {'fileID': 1505102303}}]
assert objects[1505102302][1]['m_GameObject'] == {'fileID': 1505102301}
assert objects[1505102303][1]['m_GameObject'] == {'fileID': 1505102301}
assert objects[1505102302][1]['m_Father']['fileID'] in objects
assert not any(re.search(r'^guid: ' + missing + r'$', p.read_text(), re.M)
               for p in (root / 'Assets').rglob('*.meta'))
rows = []
for object_id, expected_class, old_id in [(1505102301, 1, 100002), (1505102302, 4, 400002), (1505102303, 65, 6500002)]:
    kind, data, index = objects[object_id]
    assert kind == expected_class and data['m_PrefabInternal'] == {'fileID': 0}
    assert data['m_PrefabParentObject'] == {'fileID': old_id, 'guid': missing, 'type': 2}
    parts[index], count = re.subn(r'^  m_PrefabParentObject: \{[^}]+\}',
                                  '  m_PrefabParentObject: {fileID: 0}', parts[index], flags=re.M)
    assert count == 1
    rows.append({'scene_object_id': object_id, 'class_id': kind, 'old_correspondence': data['m_PrefabParentObject']})
after = ''.join(parts)
_, check = yaml_objects(after)
assert set(check) == set(objects)
for object_id, (kind, data, _) in objects.items():
    expected = dict(data)
    if object_id in (1505102301, 1505102302, 1505102303):
        expected['m_PrefabParentObject'] = {'fileID': 0}
    assert check[object_id][0] == kind and check[object_id][1] == expected
backup = root / 'Migration/before-orphan-scene-metadata' / scene.name
assert not backup.exists()
backup.parent.mkdir(parents=True, exist_ok=True)
backup.write_text(before)
scene.write_text(after)
(root / 'Migration/orphan-scene-metadata-repair.json').write_text(json.dumps({
    'scene': str(scene.relative_to(root)), 'game_object': 'Terrain/MoveArea', 'rows': rows,
    'all_runtime_fields_preserved': True, 'native_verification_pending': True,
    'reason': 'Fully serialized scene object already has null prefab-instance links; missing editor correspondence is orphan metadata'}, indent=2) + '\n')
print('Cleared three orphan correspondence fields; all runtime fields unchanged')
