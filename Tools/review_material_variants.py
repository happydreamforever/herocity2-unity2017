"""Compare saved runtime material data without discarding duplicate Unity map keys."""
import json,math,re
from pathlib import Path
import yaml
root=Path(__file__).resolve().parents[1]
class UnityLoader(yaml.SafeLoader):pass
def mapping(loader,node,deep=False):
 result={}
 for key,value in node.value:
  k=loader.construct_object(key,deep=True);v=loader.construct_object(value,deep=True)
  if k in result:
   if k!='data':raise ValueError('Unexpected duplicate YAML key '+str(k))
   if not isinstance(result[k],list):result[k]=[result[k]]
   result[k].append(v)
  else:result[k]=v
 return result
UnityLoader.add_constructor(yaml.resolver.BaseResolver.DEFAULT_MAPPING_TAG,mapping)
def load(path):
 text=path.read_text();text=re.sub(r'^%.*\n','',text,flags=re.M);text=re.sub(r'^--- !u!\d+ &-?\d+.*$','---',text,flags=re.M)
 materials=[d['Material'] for d in yaml.load_all(text,Loader=UnityLoader) if d and 'Material' in d]
 assert len(materials)==1,(path,len(materials))
 return materials[0]
def properties(v):
 if not v:return {}
 if isinstance(v,list):return {k:x for item in v for k,x in item.items()}
 data=v.get('data',[])
 if isinstance(data,dict):data=[data]
 return {item['first']['name']:item['second'] for item in data}
def equal(a,b):
 if isinstance(a,(int,float)) and isinstance(b,(int,float)):return math.isclose(a,b,rel_tol=1e-5,abs_tol=1e-6)
 if type(a)!=type(b):return False
 if isinstance(a,dict):return a.keys()==b.keys() and all(equal(a[k],b[k]) for k in a)
 if isinstance(a,list):return len(a)==len(b) and all(equal(x,y) for x,y in zip(a,b))
 return a==b
index=json.loads((root/'Verification/shipped-material-index.json').read_text())['rows']
guid_paths={}
for meta in (root/'Assets').rglob('*.meta'):
 if 'MigrationGenerated' in meta.parts:continue
 m=re.search(r'^guid: (\w+)',meta.read_text(),re.M)
 if m:guid_paths[m[1]]=Path(str(meta)[:-5])
rows=[]
for group in json.loads((root/'Migration/guid-reconciliation.json').read_text())['groups']:
 if Path(group['canonical']).suffix!='.mat':continue
 canonical=load(root/group['canonical']);shader_guid=canonical['m_Shader'].get('guid');shader=guid_paths.get(shader_guid)
 shader_source=shader.read_text(errors='replace') if shader and shader.suffix=='.shader' else ''
 for variant in group['versions']:
  if variant['identical_bytes']:continue
  archived=load(root/'Migration/duplicate-asset-versions'/variant['path']);matches=[r for r in index if r['name'] in [canonical['m_Name'],archived['m_Name']]]
  differences=[];ignored=[]
  for key in ['m_Name','m_Shader','m_CustomRenderQueue']:
   if not equal(canonical.get(key),archived.get(key)):differences.append(key)
  for prop,compiled in [('m_TexEnvs','textures'),('m_Floats','floats'),('m_Colors','colors')]:
   a=properties(canonical['m_SavedProperties'].get(prop));b=properties(archived['m_SavedProperties'].get(prop))
   for key in sorted(a.keys()|b.keys()):
    if key in a and key in b:
     if not equal(a[key],b[key]):differences.append(prop+':'+key)
    elif matches and all(key not in r[compiled] for r in matches) and shader_source and key not in shader_source:
     ignored.append(prop+':'+key)
    else:differences.append(prop+':'+key+':only-one-source')
  rows.append({'guid':group['guid'],'canonical':group['canonical'],'archive':variant['path'],'equivalent_runtime_properties':not differences,'differences':differences,'unused_upgrade_properties':ignored,'shipped_material_records':len(matches)})
(root/'Verification/material-variant-review.json').write_text(json.dumps({'rows':rows,'equivalent':sum(r['equivalent_runtime_properties'] for r in rows)},indent=2)+'\n')
print('Material variants',len(rows),'equivalent runtime properties',sum(r['equivalent_runtime_properties'] for r in rows))
for r in rows:
 if r['differences']:print(Path(r['canonical']).name,r['differences'])
