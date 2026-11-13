"""Find source-based bundle graphs affected by real GUID-collision variants."""
import gc,json,re
from collections import Counter
from pathlib import Path
import UnityPy
root=Path(__file__).resolve().parents[1]
manifest=json.loads((root/'Migration/bundles.json').read_text())['rows']
prefabs=json.loads((root/'Verification/prefab-variant-review.json').read_text())['rows']
materials=json.loads((root/'Verification/changed-material-baseline-review.json').read_text())['rows']
clips=json.loads((root/'Migration/animation-variant-selection.json').read_text())['rows']
variant_guids={r['guid'] for r in prefabs+materials+clips}
paths={};references={}
for meta in (root/'Assets').rglob('*.meta'):
 if 'MigrationGenerated' in meta.parts:continue
 match=re.search(rb'^guid: (\w+)',meta.read_bytes(),re.M)
 if match:paths[match[1].decode()]=Path(str(meta)[:-5])
for guid,path in paths.items():
 if not path.is_file() or path.suffix in ['.cs','.shader','.cginc','.dll'] or 'StreamingAssets' in path.parts:continue
 with path.open('rb') as f:
  if not f.read(10).startswith(b'%YAML'):continue
 references[guid]={g.decode() for g in re.findall(rb'guid: ([a-f0-9]{32})',path.read_bytes())}
path_to_guid={str(p.relative_to(root)):g for g,p in paths.items()}
def affected(row):
 visited=set();pending=[path_to_guid.get(s) for s in row['sources']]
 while pending:
  guid=pending.pop()
  if not guid or guid in visited:continue
  visited.add(guid);pending.extend(references.get(guid,[]))
 return sorted(visited&variant_guids)
shader_paths={}
for p in (root/'Assets').rglob('*.shader'):
 match=re.search(r'Shader\s+"([^"]+)"',p.read_text(errors='replace'))
 if match:shader_paths.setdefault(match[1],[]).append(str(p.relative_to(root)))
original=root.parent/'coh2/extracted/full/Client/Assets/StreamingAssets';rows=[];formats=Counter();scripts=Counter();shaders=Counter();external=Counter()
for row in manifest:
 if row.get('recoveredNativeGraph'):continue
 conflicts=affected(row)
 if not conflicts:continue
 env=UnityPy.load(str(original/row['output']));ab=next(o for o in env.objects if o.type.name=='AssetBundle');file=ab.assets_file
 assert file.header.version==9
 for e in file.externals:external[e.path]+=1
 mats=[]
 for obj in env.objects:
  if obj.type.name=='Texture2D':formats[obj.read_typetree()['m_TextureFormat']]+=1
  if obj.type.name=='MonoScript':scripts[obj.read_typetree().get('m_ClassName','')]+=1
  if obj.type.name!='Material':continue
  t=obj.read_typetree();p=t['m_Shader'];name='external-default'
  if p['m_FileID']==0 and p['m_PathID']:
   st=file.objects[p['m_PathID']].read_typetree();match=re.search(r'Shader\s+"([^"]+)"',st.get('m_Script',''));name=match[1] if match else st.get('m_Name','unknown')
  shaders[name]+=1;mats.append({'file_id':obj.path_id,'name':t['m_Name'],'shader_name':name,'source_candidates':shader_paths.get(name,[])})
 rows.append({'output':row['output'],'previous_sources':row['sources'],'affected_guids':conflicts,'materials':mats,'objects':len(file.objects),'main_file_id':ab.read_typetree()['m_MainAsset']['asset']['m_PathID']})
 del env;gc.collect();print('Planned',len(rows),row['output'],flush=True)
report={'rows':rows,'texture_formats':dict(formats),'mono_scripts':dict(scripts),'shaders':dict(shaders),'externals':dict(external)}
(root/'Verification/variant-graph-recovery-plan.json').write_text(json.dumps(report,indent=2)+'\n')
print('Graphs',len(rows),'formats',formats,'scripts',scripts,'shaders',shaders,'externals',external)
