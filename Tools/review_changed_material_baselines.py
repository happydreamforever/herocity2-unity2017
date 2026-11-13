"""Compare changed material candidates with the shipped shader and properties."""
import contextlib,importlib.util,io,json,re,gc
from pathlib import Path
import UnityPy
root=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location('m',root/'Tools/review_material_variants.py');m=importlib.util.module_from_spec(spec)
with contextlib.redirect_stdout(io.StringIO()):spec.loader.exec_module(m)
manifest=json.loads((root/'Migration/bundles.json').read_text())['rows'];original=root.parent/'coh2/extracted/full/Client/Assets/StreamingAssets'
native={str(original/r['output']) for r in manifest if r.get('recoveredNativeGraph')}
rows=[r for r in m.rows if not r['equivalent_runtime_properties']]
source_paths=sorted({x['source'] for row in rows for x in m.index if x['name'] in [m.load(root/row['canonical'])['m_Name'],m.load(root/'Migration/duplicate-asset-versions'/row['archive'])['m_Name']]})
texture_names={}
needed={}
for row in rows:
 a=m.load(root/row['canonical']);b=m.load(root/'Migration/duplicate-asset-versions'/row['archive'])
 for source in m.index:
  if source['name'] not in [a['m_Name'],b['m_Name']]:continue
  for value in source['textures'].values():
   pointer=value['m_Texture']
   if pointer['m_PathID']:needed.setdefault(source['source'],set()).add(pointer['m_PathID'])
for path in source_paths:
 env=UnityPy.load(path)
 for obj in env.objects:
  if obj.path_id not in needed.get(path,set()) or obj.type.name not in ['Texture2D','Cubemap','RenderTexture']:continue
  texture_names[(path,obj.path_id)]=obj.read_typetree().get('m_Name','')
 del env;gc.collect()
def shader_name(material):
 p=m.guid_paths.get(material['m_Shader'].get('guid'))
 if not p:return 'unresolved-builtin'
 s=p.read_text(errors='replace');match=re.search(r'Shader\s+"([^"]+)"',s)
 return match[1] if match else 'unresolved-source'
def pointer_name(pointer):
 if pointer.get('fileID')==0:return ''
 if pointer.get('guid')=='f1026f4849efc614ea578d83f908c8ab':return 'xcq_tex_01'
 p=m.guid_paths.get(pointer.get('guid'));return p.stem if p else 'unresolved-guid'
def compare(material,shipped):
 diffs=[]
 if shader_name(material)!=shipped['shader']:diffs.append('shader')
 for field,kind in [('m_TexEnvs','textures'),('m_Floats','floats'),('m_Colors','colors')]:
  saved=m.properties(material['m_SavedProperties'].get(field))
  for name,expected in shipped[kind].items():
   if name not in saved:diffs.append(field+':'+name+':absent');continue
   actual=saved[name]
   if kind=='textures':
    p=expected['m_Texture'];texname='' if p['m_PathID']==0 else texture_names.get((shipped['source'],p['m_PathID']),'unresolved-external')
    if pointer_name(actual['m_Texture'])!=texname:diffs.append(name+':texture-name:'+pointer_name(actual['m_Texture'])+'!='+texname)
    for prop in ['m_Scale','m_Offset']:
     if not m.equal(actual[prop],expected[prop]):diffs.append(name+':'+prop)
   elif not m.equal(actual,expected):diffs.append(field+':'+name)
 return diffs
for row in rows:
 canonical=m.load(root/row['canonical']);archive=m.load(root/'Migration/duplicate-asset-versions'/row['archive'])
 candidates=[r for r in m.index if r['name'] in [canonical['m_Name'],archive['m_Name']]]
 row['baselines']=[{'source':r['source'],'native_graph':r['source'] in native,'name':r['name'],'canonical_differences':compare(canonical,r),'archive_differences':compare(archive,r)} for r in candidates]
 row['archive_matches_all_source_graphs']=bool(candidates) and all(not r['archive_differences'] or r['native_graph'] for r in row['baselines'])
(root/'Verification/changed-material-baseline-review.json').write_text(json.dumps({'rows':rows},indent=2)+'\n')
for row in rows:print(Path(row['canonical']).name,'archive matches all source graphs',row['archive_matches_all_source_graphs'],[(Path(x['source']).name,x['archive_differences']) for x in row['baselines'] if x['archive_differences'] and not x['native_graph']])
