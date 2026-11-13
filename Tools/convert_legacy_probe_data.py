"""Move legacy probe samples/topology into an engine-generated Unity 2017 carrier.

Retains original positions, tetrahedra, neighbor indices, hull rays and 972
coefficients. Only SH storage changes from interleaved RGB to channel-major.
The empty-scene bake supplies schema/probe-set metadata, not new lighting data.
"""
import hashlib
import json
import re
import struct
from pathlib import Path
import UnityPy
import yaml

root=Path(__file__).resolve().parents[1]
path=root/'Assets/Resources/Textures/LightProbes.asset'
old=yaml.safe_load(path.read_text().split('\n',3)[3])['LightProbes']
carrier=root/'Migration/probe-carrier-attempt-2/ProbeCarrier/LightingData.asset'
env=UnityPy.load(str(carrier));obj=next(o for o in env.objects if o.type.name=='LightProbes')
tree=obj.read_typetree();count=len(old['bakedPositions'])
assert count==36 and len(old['bakedCoefficients'])==count
assert tree['m_Data']['m_ProbeSets'][0]['m_Size']==count
assert len(tree['m_Data']['m_ProbeSets'])==1 and tree['m_Data']['m_ProbeSets'][0]['m_Offset']==0
assert not tree['m_Data']['m_NonTetrahedralizedProbeSetIndexMap']
assert set(old['tetrahedra'][0])==set(tree['m_Data']['m_Tetrahedralization']['m_Tetrahedra'][0])
assert set(old['tetrahedra'][0]['matrix'])==set(tree['m_Data']['m_Tetrahedralization']['m_Tetrahedra'][0]['matrix'])
def vector(v):return {k:float(x) for k,x in v.items()}
tree['m_Name']='LightProbes';tree['m_ObjectHideFlags']=0
tree['m_Data']['m_Positions']=[vector(v) for v in old['bakedPositions']]
tree['m_Data']['m_Tetrahedralization']['m_Tetrahedra']=[dict(t,matrix=vector(t['matrix'])) for t in old['tetrahedra']]
tree['m_Data']['m_Tetrahedralization']['m_HullRays']=[vector(v) for v in old['hullRays']]
for i,coefficients in enumerate(tree['m_BakedCoefficients']):
    for key in coefficients:
        index=int(re.search(r'\[\s*(\d+)\]',key)[1]);channel,coefficient=divmod(index,9)
        coefficients[key]=float(old['bakedCoefficients'][i][f'sh[{coefficient*3+channel}]'])
assert all(v['m_ProbeOcclusionLightIndex']==[-1]*4 and v['m_Occlusion']==[1.0]*4 for v in tree['m_BakedLightOcclusion'])
obj.save_typetree(tree)
file=obj.assets_file;typ=obj.serialized_type
file.objects={obj.path_id:obj};file.types=[typ];file.externals=[]
raw=file.save();check=UnityPy.load(raw);assert len(check.objects)==1
loaded=check.objects[0].read_typetree()
f32=lambda x:struct.unpack('<f',struct.pack('<f',float(x)))[0]
for actual,expected in zip(loaded['m_Data']['m_Positions'],old['bakedPositions']):
    assert actual=={k:f32(v) for k,v in expected.items()}
for i,coefficients in enumerate(loaded['m_BakedCoefficients']):
    for key,value in coefficients.items():
        index=int(re.search(r'\[\s*(\d+)\]',key)[1]);channel,coefficient=divmod(index,9)
        assert value==f32(old['bakedCoefficients'][i][f'sh[{coefficient*3+channel}]'])
backup=root/'Migration/before-light-probe-format-conversion/LightProbes.asset';assert not backup.exists()
backup.parent.mkdir(parents=True,exist_ok=True);backup.write_bytes(path.read_bytes());path.write_bytes(raw)
manifest_path=root/'Migration/bundles.json';manifest=json.loads(manifest_path.read_text())
row=next(r for r in manifest['rows'] if r['mainAssetType']=='LightProbesLegacy');row['runtimeMainType']='LightProbes'
manifest_path.write_text(json.dumps(manifest,indent=2)+'\n')
guid=re.search(r'^guid: (\w+)',Path(str(path)+'.meta').read_text(),re.M)[1]
audit_path=root/'Verification/import-audit-input.json';audit=json.loads(audit_path.read_text());audit['rows'].append({'asset':str(path.relative_to(root)),'guid':guid,'expectedType':'LightProbes','expectedName':'LightProbes'});audit_path.write_text(json.dumps(audit,indent=2)+'\n')
(root/'Migration/light-probe-format-conversion.json').write_text(json.dumps({'asset':str(path.relative_to(root)),'probes':count,
    'coefficients':count*27,'original_tetrahedra':len(old['tetrahedra']),'original_hull_rays':len(old['hullRays']),
    'positions_and_topology_preserved':True,'legacy_class_id':197,'runtime_class_id':258,'original_sha256':hashlib.sha256(backup.read_bytes()).hexdigest(),
    'carrier_source':str(carrier),'legacy_layout_source':'https://docs.unity3d.com/jp/460/ScriptReference/LightProbes-coefficients.html',
    'modern_layout_source':'https://docs.unity3d.com/2017.4/Documentation/ScriptReference/Rendering.SphericalHarmonicsL2.Index_operator.html',
    'native_verification_pending':True},indent=2)+'\n')
print('Converted 36 original probes, topology and 972 SH coefficients')
