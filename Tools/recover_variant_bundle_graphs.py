"""Recover shipped per-bundle art variants without flattening colliding GUIDs.

Single-root bundles retain the original native graph. For multi-root bundles,
extract only affected prefab closures and retain every unaffected source root.
Raw object payloads and IDs are validated after reserialization.
"""
import gc,hashlib,json,re,uuid
from pathlib import Path
import UnityPy
from native_serialized import LegacyType
root=Path(__file__).resolve().parents[1]
plan=json.loads((root/'Verification/variant-graph-recovery-plan.json').read_text());manifest_path=root/'Migration/bundles.json';manifest=json.loads(manifest_path.read_text());by_output={r['output']:r for r in manifest['rows']}
original=root.parent/'coh2/extracted/full/Client/Assets/StreamingAssets'
default=UnityPy.load(str(root.parent/'coh2/extracted/full/fwd/HC2_neiwang/HeroCity2_Data/Resources/unity default resources'))
default_file=default.objects[0].assets_file
shader_paths={}
for p in (root/'Assets').rglob('*.shader'):
 match=re.search(r'Shader\s+"([^"]+)"',p.read_text(errors='replace'))
 if match:shader_paths.setdefault(match[1],[]).append(str(p.relative_to(root)))
def choose_shader(name):
 candidates=shader_paths.get(name,[])
 if not candidates:return ''
 # Prefer the original source location over package-recovery aliases.
 return min(candidates,key=lambda p:('Migration' in p,not p.startswith('Assets/Shader/'),len(p),p))
def shader_name(file,ptr):
 if not ptr['m_PathID']:raise ValueError('Null shader in shipped material')
 owner=file
 if ptr['m_FileID']:
  path=file.externals[ptr['m_FileID']-1].path.lower()
  assert 'unity default resources' in path or 'unity_builtin_extra' in path,path
  owner=default_file
 obj=owner.objects[ptr['m_PathID']];tree=obj.read_typetree();match=re.search(r'Shader\s+"([^"]+)"',tree.get('m_Script',''))
 assert match,(obj.type.name,obj.path_id,tree.get('m_Name'))
 return match[1]
def pointers(value):
 if isinstance(value,dict):
  if 'm_FileID' in value and 'm_PathID' in value:
   if not value['m_FileID'] and value['m_PathID']:yield value['m_PathID']
  else:
   for x in value.values():yield from pointers(x)
 elif isinstance(value,(list,tuple)):
  for x in value:yield from pointers(x)
def closure(file,first):
 selected=set();pending=[first]
 while pending:
  index=pending.pop()
  if index in selected:continue
  assert index in file.objects,index
  selected.add(index);pending.extend(pointers(file.objects[index].read_typetree()))
 return selected
prefabs={r['canonical'] for r in json.loads((root/'Verification/prefab-variant-review.json').read_text())['rows']}
audit_path=root/'Verification/import-audit-input.json';audit=json.loads(audit_path.read_text())
recipe_path=root/'Migration/material-shader-recovery.json';recipe=json.loads(recipe_path.read_text())
results=[]
for planned in plan['rows']:
 row=by_output[planned['output']];assert not row.get('recoveredNativeGraph')
 env=UnityPy.load(str(original/row['output']));bundle=next(o for o in env.objects if o.type.name=='AssetBundle');file=bundle.assets_file;container=bundle.read_typetree()['m_Container']
 targets=[]
 if len(row['sources'])==1:
  targets=[(0,row['sources'][0],planned['main_file_id'],closure(file,planned['main_file_id']))]
 else:
  for index,source in enumerate(row['sources']):
   if source not in prefabs:continue
   matches=[v['asset']['m_PathID'] for key,v in container if key.casefold() in [Path(source).name.casefold(),Path(source).stem.casefold()] and file.objects[v['asset']['m_PathID']].type.name=='GameObject']
   assert len(matches)==1,(source,matches)
   targets.append((index,source,matches[0],closure(file,matches[0])))
 assert targets,row['output']
 original_objects=dict(file.objects);original_types=file.types
 for index,source,main_id,selected in targets:
  main=original_objects[main_id];assert main.type.name=='GameObject'
  name=main.read_typetree()['m_Name'];identity=uuid.uuid5(uuid.NAMESPACE_URL,'herocity2-variant-graph:'+row['output']+':'+str(index)).hex
  dest=root/'Assets/MigrationRecoveredVariants'/identity/(name+'.asset')
  if selected is None:
   raw=file.reader.bytes;objects=original_objects
  else:
   objects={i:o for i,o in original_objects.items() if i in selected}
   assert not any(o.type.name=='MonoBehaviour' for o in objects.values()),source
   file.objects=objects;types={}
   for obj in objects.values():types.setdefault(obj.type_id,LegacyType(obj))
   file.types=list(types.values());raw=file.save()
  check=UnityPy.load(raw);assert len(check.objects)==len(objects)
  assert all(o.get_raw_data()==objects[o.path_id].get_raw_data() for o in check.objects)
  dest.parent.mkdir(parents=True,exist_ok=True)
  if dest.exists():assert dest.read_bytes()==raw,str(dest)
  else:dest.write_bytes(raw)
  Path(str(dest)+'.meta').write_text('fileFormatVersion: 2\nguid: '+identity+'\nNativeFormatImporter:\n  mainObjectFileID: '+str(main_id)+'\n  userData: \n')
  asset=str(dest.relative_to(root));row['sources'][index]=asset
  for obj in objects.values():
   if obj.type.name!='Material':continue
   tree=obj.read_typetree()
   if not tree['m_Shader']['m_PathID']:continue
   shader=shader_name(file,tree['m_Shader']);path=choose_shader(shader)
   recipe['rows'].append({'asset':asset,'material':tree['m_Name'],'materialFileId':obj.path_id,'shader':path,'shaderName':shader,
    'legacy_bundle':row['output'],'source_sha256':hashlib.sha256((root/path).read_bytes()).hexdigest() if path else 'builtin-resolved-by-editor'})
  audit['rows'].append({'asset':asset,'guid':identity,'expectedType':'GameObject','expectedName':name})
  results.append({'bundle':row['output'],'previous_source':source,'asset':asset,'guid':identity,'main_file_id':main_id,'main_name':name,'objects':len(objects),'raw_payloads_equal':True,'extracted_sha256':hashlib.sha256(raw).hexdigest(),'closure_only':selected is not None})
  file.objects=original_objects;file.types=original_types
 row['recoveredVariantGraph']=True
 if len(row['sources'])==1:row['recoveredNativeGraph']=True
 print('Recovered',len(results),row['output'],flush=True)
 del env;gc.collect()
manifest_path.write_text(json.dumps(manifest,indent=2)+'\n');audit_path.write_text(json.dumps(audit,indent=2)+'\n');recipe_path.write_text(json.dumps(recipe,indent=2)+'\n')
(root/'Migration/variant-graph-recovery.json').write_text(json.dumps({'rows':results,'native_verification_pending':True,'reason':'Per-bundle shipped art differs where historical source packages reused GUIDs'},indent=2)+'\n')
print('Recovered',len(results),'graphs; shader recipes',len(recipe['rows']))
