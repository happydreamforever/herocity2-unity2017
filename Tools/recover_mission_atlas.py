"""Recover the mission atlas graph; a GUI panel was previously mis-mapped to it."""
import hashlib
import json
import re
import uuid
from pathlib import Path
import UnityPy

root=Path(__file__).resolve().parents[1]
path=root/'Migration/bundles.json';manifest=json.loads(path.read_text())
row=next(r for r in manifest['rows'] if r['output']=='UIAsset/atlas/C4CE2DD103884302D4F1152ED83F0E2.assetBundle')
assert row['sources']==['Assets/Resources/UI/Prefab/WorldMap.prefab']
source=root.parent/'coh2/extracted/full/Client/Assets/StreamingAssets'/row['output']
env=UnityPy.load(str(source));bundle=next(o for o in env.objects if o.type.name=='AssetBundle');file=bundle.assets_file
pointer=bundle.read_typetree()['m_MainAsset']['asset'];assert pointer['m_FileID']==0
main=file.objects[pointer['m_PathID']];assert main.type.name=='GameObject' and main.read_typetree()['m_Name']=='mission'
assert not file.externals
guid=uuid.uuid5(uuid.NAMESPACE_URL,'herocity2-native-recovery:'+row['output']).hex
dest=root/'Assets/MigrationRecoveredBundles'/guid/'mission.asset';assert not dest.exists()
raw=file.reader.bytes;check=UnityPy.load(raw)
assert all(o.get_raw_data()==file.objects[o.path_id].get_raw_data() for o in check.objects)
shader=next(o.read_typetree() for o in env.objects if o.type.name=='Shader')
shader_name=re.search(r'Shader\s+"([^"]+)"',shader['m_Script'])[1]
assert shader_name=='Unlit/Transparent Colored'
shader_source='Assets/Extends/NGUI/Resources/Shaders/Unlit - Transparent Colored.shader'
assert re.search(r'Shader\s+"([^"]+)"',(root/shader_source).read_text())[1]==shader_name
dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(raw)
dest.with_name(dest.name+'.meta').write_text('fileFormatVersion: 2\nguid: '+guid+'\nNativeFormatImporter:\n  mainObjectFileID: '+str(main.path_id)+'\n  userData: \n')
row.update(sources=[str(dest.relative_to(root))],recoveredNativeGraph=True,expectedMainType='GameObject',expectedMainName='mission')
path.write_text(json.dumps(manifest,indent=2)+'\n')
path=root/'Verification/import-audit-input.json';audit=json.loads(path.read_text());audit['rows'].append({'asset':row['sources'][0],'guid':guid,'expectedType':'GameObject','expectedName':'mission'});path.write_text(json.dumps(audit,indent=2)+'\n')
path=root/'Migration/material-shader-recovery.json';recipe=json.loads(path.read_text());recipe['rows'].append({'asset':row['sources'][0],'material':'mission','shader':shader_source,'shaderName':shader_name});path.write_text(json.dumps(recipe,indent=2)+'\n')
(root/'Migration/mission-atlas-recovery.json').write_text(json.dumps({'bundle':row['output'],'asset':row['sources'][0],'guid':guid,
    'main_file_id':main.path_id,'objects':len(env.objects),'extracted_sha256':hashlib.sha256(raw).hexdigest(),
    'reason':'Original main object is a UIAtlas named mission, not the WorldMap GUI panel','native_verification_pending':True},indent=2)+'\n')
print('Recovered exact mission atlas:',len(env.objects),'objects')
