"""Match an unresolved baked-probe link to the shipped scene's null setting."""
import json
import re
from pathlib import Path
import UnityPy
from repair_stale_avatar_references import yaml_objects

root=Path(__file__).resolve().parents[1]
player=root.parent/'coh2/extracted/full/fwd/HC2_neiwang/HeroCity2_Data'
settings=next(o.read_typetree() for o in UnityPy.load(str(player/'mainData')).objects if o.type.name=='BuildSettings')
assert settings['levels'][1]=='Assets/Scenes/1_GameRun.unity'
scene=next(o.read_typetree() for o in UnityPy.load(str(player/'level1')).objects if o.type.name=='LightmapSettings')
assert scene['m_LightProbes']=={'m_FileID':0,'m_PathID':0}
path=root/settings['levels'][1];before=path.read_text();parts,objects=yaml_objects(before)
matches=[(oid,d,i) for oid,(kind,d,i) in objects.items() if kind==157]
assert len(matches)==1
oid,data,index=matches[0]
assert data['m_LightProbes']=={'fileID':19700000,'guid':'dd5e29b2ef47a4e4a87f2e012b7327fe','type':2}
parts[index],count=re.subn(r'^  m_LightProbes: \{[^\n]+\}$','  m_LightProbes: {fileID: 0}',parts[index],flags=re.M)
assert count==1
backup=root/'Migration/before-light-probe-link-repair'/path.name;assert not backup.exists()
backup.parent.mkdir(parents=True,exist_ok=True);backup.write_text(before);path.write_text(''.join(parts))
(root/'Migration/light-probe-link-repair.json').write_text(json.dumps({'scene':str(path.relative_to(root)),
    'scene_object_id':oid,'original_scene':str(player/'level1'),'original_probes_null':True,
    'reason':'Shipped build scene mapping confirms 1_GameRun has no baked light probes; retain all other lighting settings',
    'native_verification_pending':True},indent=2)+'\n')
print('Aligned baked light-probe pointer with original scene')
