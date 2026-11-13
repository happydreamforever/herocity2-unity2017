"""Compare archived clip variants against shipped runtime curve data, read-only."""
import json
import math
import re
from pathlib import Path
import yaml

root=Path(__file__).resolve().parents[1]
fields=['m_RotationCurves','m_CompressedRotationCurves','m_EulerCurves','m_PositionCurves','m_ScaleCurves','m_FloatCurves','m_PPtrCurves','m_SampleRate','m_WrapMode','m_Events']
def normalize(v):
 if isinstance(v,dict) and (v.get('fileID')==0 or v.get('m_PathID')==0):return {'null_pointer':True}
 if isinstance(v,dict):return {str(k):normalize(x) for k,x in v.items() if k not in ['serializedVersion','tangentMode','m_RotationOrder']}
 if isinstance(v,list):return [normalize(x) for x in v]
 if v is None:return ''
 return v
def signature(t):return normalize({k:t.get(k,[] if k not in ['m_SampleRate','m_WrapMode'] else 60 if k=='m_SampleRate' else 0) for k in fields})
def equal(a,b):
 if isinstance(a,(int,float)) and isinstance(b,(int,float)):return math.isclose(a,b,rel_tol=0.00001,abs_tol=0.000001)
 if type(a)!=type(b):return False
 if isinstance(a,dict):return a.keys()==b.keys() and all(equal(a[k],b[k]) for k in a)
 if isinstance(a,list):return len(a)==len(b) and all(equal(x,y) for x,y in zip(a,b))
 return a==b
def load(p):
 text=p.read_text();text=re.sub(r'^%.*\n','',text,flags=re.M);text=re.sub(r'^--- !u!\d+ &-?\d+.*$', '---',text,flags=re.M)
 return next(iter(yaml.safe_load(text).values()))
index=json.loads((root/'Verification/shipped-variant-animation-index.json').read_text())['rows']
for row in index:row['signature']=signature(row['data'])
groups=json.loads((root/'Migration/guid-reconciliation.json').read_text())['groups'];rows=[]
selection_path=root/'Migration/animation-variant-selection.json'
selected={r['previous_asset']:r['selected_asset'] for r in json.loads(selection_path.read_text())['rows']} if selection_path.exists() else {}
for group in groups:
 if Path(group['canonical']).suffix!='.anim':continue
 current_asset=selected.get(group['canonical'],group['canonical']);canonical=load(root/current_asset);cs=signature(canonical)
 for variant in group['versions']:
  if variant['identical_bytes']:continue
  archived=load(root/'Migration/duplicate-asset-versions'/variant['path']);vs=signature(archived)
  candidates=[r for r in index if r['data']['m_Name'] in [canonical['m_Name'],archived['m_Name']]]
  c=[r['bundle'] for r in candidates if equal(cs,r['signature'])];v=[r['bundle'] for r in candidates if equal(vs,r['signature'])]
  rows.append({'guid':group['guid'],'canonical':current_asset,'archive':variant['path'],'canonical_name':canonical['m_Name'],'archive_name':archived['m_Name'],
   'same_runtime_curves':equal(cs,vs),'canonical_matches_shipped_bundles':sorted(set(c)),'archive_matches_shipped_bundles':sorted(set(v)),
   'candidate_bundle_count':len(candidates),'needs_bundle_specific_variant':bool(v and not equal(cs,vs))})
(root/'Verification/animation-variant-review.json').write_text(json.dumps({'rows':rows,'all_curve_fields_compared':fields,'numeric_tolerance':'relative 1e-5, absolute 1e-6','bundle_specific_variants':sum(r['needs_bundle_specific_variant'] for r in rows)},indent=2)+'\n')
print('Reviewed',len(rows),'different archived clips; bundle-specific variants:',sum(r['needs_bundle_specific_variant'] for r in rows))
for r in rows:
 if r['needs_bundle_specific_variant']:print(r['canonical_name'],'vs',r['archive_name'],r['archive_matches_shipped_bundles'])
