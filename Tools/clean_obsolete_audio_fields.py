"""Remove obsolete prefab audio fields absent from source and shipped schema."""
import hashlib
import json
import re
from pathlib import Path
import UnityPy
from repair_stale_avatar_references import yaml_objects

root = Path(__file__).resolve().parents[1]
player = root.parent / 'coh2/extracted/full/fwd/HC2_neiwang/HeroCity2_Data/resources.assets'
env = UnityPy.load(str(player))
game_objects = [o for o in env.objects if o.type.name == 'GameObject' and o.read_typetree()['m_Name'] == 'AudioManager']
assert len(game_objects) == 1
go = game_objects[0]
file = go.assets_file
scripts = [file.objects[p['m_PathID']] for kind, p in go.read_typetree()['m_Component'] if kind == 114 and p['m_FileID'] == 0]
assert len(scripts) == 1
script = scripts[0]
header = script.read_typetree(check_read=False)
header_bytes = script.reader.Position - script.byte_start
assert header_bytes == script.byte_size == 24, 'Shipped controller has serialized custom fields; cleanup unsafe'
pointer = header['m_Script']
script_file = player.parent / Path(file.externals[pointer['m_FileID'] - 1].path).name
external = UnityPy.load(str(script_file))
class_name = external.objects[0].assets_file.objects[pointer['m_PathID']].read_typetree()['m_ClassName']
assert class_name == 'AudioManagerControl'
source = root / 'Assets/Scripts/AudioManager/AudioManagerControl.cs'
code = source.read_text()
prefab = root / 'Assets/Resources/Music/AudioManager.prefab'
before = prefab.read_text()
parts, objects = yaml_objects(before)
kind, component, index = objects[11400000]
assert kind == 114 and component['m_Script']['guid'] == 'b92f7fce65fa1b449a9e248bb53dd1c0'
header_fields = {'m_ObjectHideFlags', 'm_PrefabParentObject', 'm_PrefabInternal',
                 'm_GameObject', 'm_Enabled', 'm_EditorHideFlags', 'm_Script', 'm_Name'}
removed = {k: v for k, v in component.items() if k not in header_fields}
assert len(removed) == 19
for field, value in removed.items():
    assert isinstance(value, dict) and value['fileID'] == 8300000 and 'guid' in value
    assert not re.search(r'\b' + re.escape(field) + r'\b', code), field
    parts[index], count = re.subn(r'^  ' + re.escape(field) + r': \{[^\n]+\}\n', '', parts[index], flags=re.M)
    assert count == 1
after = ''.join(parts)
_, check = yaml_objects(after)
assert set(check) == set(objects)
for object_id, (kind, data, _) in objects.items():
    expected = {k: v for k, v in data.items() if object_id != 11400000 or k in header_fields}
    assert check[object_id][0] == kind and check[object_id][1] == expected
backup = root / 'Migration/before-obsolete-audio-cleanup' / prefab.name
assert not backup.exists()
backup.parent.mkdir(parents=True, exist_ok=True)
backup.write_text(before)
prefab.write_text(after)
(root / 'Migration/obsolete-audio-field-cleanup.json').write_text(json.dumps({
    'asset': str(prefab.relative_to(root)), 'removed_fields': removed,
    'shipped_player': str(player), 'shipped_component_id': script.path_id,
    'shipped_component_bytes': script.byte_size, 'shipped_header_bytes': header_bytes,
    'class_name': class_name, 'current_source_sha256': hashlib.sha256(source.read_bytes()).hexdigest(),
    'runtime_code_changed': False, 'native_verification_pending': True,
    'reason': 'All 19 fields are absent from current class; shipped controller contains only its MonoBehaviour header'}, indent=2) + '\n')
print('Removed 19 unused serialized audio fields; runtime code unchanged')
