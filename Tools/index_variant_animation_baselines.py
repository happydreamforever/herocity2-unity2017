"""Index shipped animation curves for GUID-collision fidelity review."""
import gc
import json
from pathlib import Path
import UnityPy

root=Path(__file__).resolve().parents[1]
review=json.loads((root/'Migration/guid-reconciliation.json').read_text())
names={Path(p).stem for g in review['groups'] for p in [g['canonical']]+[v['path'] for v in g['versions']] if Path(p).suffix=='.anim'}
manifest=json.loads((root/'Migration/bundles.json').read_text())
original=root.parent/'coh2/extracted/full/Client/Assets/StreamingAssets'
rows=[]
fields=['m_Name','m_AnimationType','m_Legacy','m_RotationCurves','m_CompressedRotationCurves','m_EulerCurves','m_PositionCurves','m_ScaleCurves','m_FloatCurves','m_PPtrCurves','m_SampleRate','m_WrapMode','m_Events']
for i,row in enumerate(manifest['rows']):
 env=UnityPy.load(str(original/row['output']))
 for obj in env.objects:
  if obj.type.name!='AnimationClip':continue
  t=obj.read_typetree()
  if t.get('m_Name') in names:rows.append({'bundle':row['output'],'file_id':obj.path_id,'data':{k:t[k] for k in fields if k in t}})
 del env
 if i%50==0:gc.collect();print('Indexed',i+1,'bundles;',len(rows),'matching clips',flush=True)
(root/'Verification/shipped-variant-animation-index.json').write_text(json.dumps({'rows':rows},indent=2)+'\n')
print('Indexed',len(rows),'shipped clips with variant names')
