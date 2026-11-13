"""Recover the exact missing 230016 mesh after verifying its ordered bone names."""
import hashlib
import json
import re
import uuid
from pathlib import Path
import UnityPy
from native_serialized import LegacyType
from repair_stale_avatar_references import yaml_objects

root = Path(__file__).resolve().parents[1]
source = root.parent / 'coh2/extracted/full/fwd/CreareAssetBundle/Library/metadata/ae/ae72cc6b95079634794975953e183e42'
target = root / 'Assets/MigrationSources/052482d130c6/230016.prefab'
env = UnityPy.load(str(source))
file = env.objects[0].assets_file
mesh = file.objects[4300000]
assert mesh.type.name == 'Mesh' and file.header.version == 9
tree = mesh.read_typetree()
assert tree['m_Name'] == '230016'

def assert_no_dependencies(value):
    if isinstance(value, dict):
        if set(value) == {'m_FileID', 'm_PathID'}:
            assert value == {'m_FileID': 0, 'm_PathID': 0}
        for child in value.values(): assert_no_dependencies(child)
    elif isinstance(value, (list, tuple)):
        for child in value: assert_no_dependencies(child)

assert_no_dependencies(tree)
cached = [o.read_typetree() for o in file.objects.values() if o.type.name == 'SkinnedMeshRenderer']
renderer = next(t for t in cached if t['m_Mesh'] == {'m_FileID': 0, 'm_PathID': mesh.path_id})
def cached_bone(pointer):
    transform = file.objects[pointer['m_PathID']].read_typetree()
    return file.objects[transform['m_GameObject']['m_PathID']].read_typetree()['m_Name']
expected_bones = [cached_bone(p) for p in renderer['m_Bones']]
before = target.read_text()
_, objects = yaml_objects(before)
renderers = [d for c, d, _ in objects.values() if c == 137 and d['m_Mesh'].get('guid') == source.name]
assert len(renderers) == 1 and renderers[0]['m_Mesh']['fileID'] == mesh.path_id
actual_bones = [objects[objects[p['fileID']][1]['m_GameObject']['fileID']][1]['m_Name'] for p in renderers[0]['m_Bones']]
assert actual_bones == expected_bones and len(tree['m_BindPose']) == len(actual_bones)
original_payload = mesh.get_raw_data()
file.types = [LegacyType(mesh)]
file.objects = {mesh.path_id: mesh}
file.externals = []
data = file.save()
check = UnityPy.load(data)
assert len(check.objects) == 1
assert check.objects[0].get_raw_data() == original_payload
assert check.objects[0].read_typetree() == tree
guid = uuid.uuid5(uuid.NAMESPACE_URL, 'herocity2:cached-mesh:' + source.name + ':4300000').hex
dest = root / 'Assets/MigrationRecoveredMeshes' / guid / '230016.asset'
assert not dest.exists()
dest.parent.mkdir(parents=True, exist_ok=True)
dest.write_bytes(data)
dest.with_name(dest.name + '.meta').write_text('fileFormatVersion: 2\nguid: ' + guid + '\nNativeFormatImporter:\n  mainObjectFileID: 4300000\n  userData: \n')
backup = root / 'Migration/before-cached-mesh-recovery' / target.relative_to(root)
assert not backup.exists()
backup.parent.mkdir(parents=True, exist_ok=True)
backup.write_text(before)
old_ref = '{fileID: 4300000, guid: ' + source.name + ', type: 3}'
new_ref = '{fileID: 4300000, guid: ' + guid + ', type: 2}'
assert before.count(old_ref) == 1
target.write_text(before.replace(old_ref, new_ref))
report = {'source': str(source), 'source_sha256': hashlib.sha256(source.read_bytes()).hexdigest(),
          'asset': str(dest.relative_to(root)), 'guid': guid, 'prefab': str(target.relative_to(root)),
          'vertices': tree['m_VertexData']['m_VertexCount'], 'ordered_bones': actual_bones,
          'bind_poses': len(tree['m_BindPose']), 'raw_mesh_payload_preserved': True,
          'native_verification_pending': True}
(root / 'Migration/cached-mesh-recovery.json').write_text(json.dumps(report, indent=2) + '\n')
path = root / 'Verification/import-audit-input.json'
audit = json.loads(path.read_text())
audit['rows'].append({'asset': report['asset'], 'guid': guid, 'expectedType': 'Mesh', 'expectedName': '230016'})
path.write_text(json.dumps(audit, indent=2) + '\n')
print('Recovered exact mesh:', report['vertices'], 'vertices;', len(actual_bones), 'verified bone bindings')
