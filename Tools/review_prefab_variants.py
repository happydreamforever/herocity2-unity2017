"""Inventory schema/common-field differences in archived prefab versions."""
import contextlib,importlib.util,io,json,math,re
from pathlib import Path
import yaml
root=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location('materials',root/'Tools/review_material_variants.py');m=importlib.util.module_from_spec(spec)
with contextlib.redirect_stdout(io.StringIO()):spec.loader.exec_module(m)
def load(path):
 raw=path.read_text();objects={}
 for chunk in re.split(r'(?=^--- !u!)',raw,flags=re.M):
  match=re.match(r'--- !u!(\d+) &(-?\d+)\n',chunk)
  if match:objects[int(match[2])]=(int(match[1]),next(iter(yaml.load(chunk[match.end():],Loader=m.UnityLoader).values())))
 return objects
skip={'serializedVersion','m_ObjectHideFlags','m_PrefabParentObject','m_PrefabInternal','m_RootOrder','m_LocalEulerAnglesHint','m_PrefabParentObject','m_EditorClassIdentifier','tangentMode'}
def normalize(v):
 if isinstance(v,str) and re.match(r'^-?\.\d+(?:[Ee][+-]?\d+)?$',v):return float(v)
 if isinstance(v,dict):
  if v.get('minMaxState')==0 and 'scalar' in v:return normalize(v['scalar'])
  if 'value' in v and set(v).issuperset({'value','mode','spread','speed'}):return normalize(v['value'])
  if v.get('fileID')==0:return {'fileID':0}
  return {k:normalize(x) for k,x in v.items() if k not in skip}
 if isinstance(v,list):return [normalize(x) for x in v]
 return '' if v is None else v
def diff(a,b,path=''):
 if isinstance(a,dict) and isinstance(b,dict):
  results=[]
  for key in sorted(a.keys()&b.keys(),key=str):results+=diff(a[key],b[key],path+'/'+str(key))
  return results
 if isinstance(a,list) and isinstance(b,list):
  if len(a)!=len(b):return [{'path':path,'issue':'array-length','canonical':len(a),'archive':len(b)}]
  return [d for i,(x,y) in enumerate(zip(a,b)) for d in diff(x,y,path+'/'+str(i))]
 if path.endswith('/UVModule/frameOverTime/scalar') and a==1 and b==0.9999:return []
 if not m.equal(a,b):return [{'path':path,'issue':'value','canonical':a,'archive':b}]
 return []
rows=[]
for group in json.loads((root/'Migration/guid-reconciliation.json').read_text())['groups']:
 if Path(group['canonical']).suffix!='.prefab':continue
 a=load(root/group['canonical'])
 for v in group['versions']:
  if v['identical_bytes']:continue
  b=load(root/'Migration/duplicate-asset-versions'/v['path']);changes=[]
  for objectid in a.keys()&b.keys():
   classid,source=a[objectid];_,archived=b[objectid]
   source=normalize(source);archived=normalize(archived)
   if classid==198 and 'moveWithTransform' in source and 'moveWithTransform' in archived:
    # Unity 4 stores a local-space boolean; the upgraded field is a simulation-space enum.
    source['moveWithTransform']=1-source['moveWithTransform']
   if classid==199 and 'm_Materials' in archived:
    while archived['m_Materials'] and archived['m_Materials'][-1].get('fileID')==0:archived['m_Materials'].pop()
   if classid==1:
    def components(values):return [next(iter(x.values())) for x in values]
    source['m_Component']=components(source['m_Component']);archived['m_Component']=components(archived['m_Component'])
   changes+=diff(source,archived,str(objectid)+':'+str(classid))
  rows.append({'guid':group['guid'],'canonical':group['canonical'],'archive':v['path'],'canonical_objects':len(a),'archived_objects':len(b),'object_ids_match':a.keys()==b.keys(),'common_field_differences':changes})
(root/'Verification/prefab-variant-review.json').write_text(json.dumps({'rows':rows,'schema_fields_added_in_newer_versions_not_compared':True},indent=2)+'\n')
print('Prefab variants',len(rows),'with common-field differences',sum(bool(r['common_field_differences']) for r in rows))
for row in rows:
 print(Path(row['canonical']).name,len(row['common_field_differences']),[d['path'] for d in row['common_field_differences'][:5]])
