"""Clear unresolved atlas links already null in the verified shipped widgets."""
import json
import re
from pathlib import Path
from repair_stale_avatar_references import yaml_objects

root = Path(__file__).resolve().parents[1]
report_path = root / 'Migration/widget-atlas-reference-repair.json'
assert not report_path.exists()
previous = json.loads((root / 'Migration/widget-null-reference-repair.json').read_text())['rows']
baseline = json.loads((root / 'Verification/shipped-widget-baseline.json').read_text())
missing = json.loads((root / 'Verification/asset-reference-audit.json').read_text())['missing_guids']
plans, rows = [], []
for asset in sorted({r['asset'] for r in previous}):
    before = (root / asset).read_text()
    parts, objects = yaml_objects(before)
    recorded = {r['component_file_id']:r for r in previous if r['asset']==asset}
    for object_id,row in recorded.items():
        kind,data,index = objects[object_id]
        if 'mAtlas' not in data or data['mAtlas'].get('guid') not in missing: continue
        matches = [b for b in baseline[row['hierarchy']] if b['object_id']==row['shipped_object_id']]
        assert len(matches)==1 and matches[0]['class']=='UISprite' and matches[0]['mAtlas']==[0,0]
        assert matches[0]['mSpriteName']==data['mSpriteName']
        parts[index],count = re.subn(r'^  mAtlas: \{[^\n]+\}$','  mAtlas: {fileID: 0}',parts[index],flags=re.M)
        assert count==1
        rows.append({'asset':asset,'component_file_id':object_id,'hierarchy':row['hierarchy'],'old_reference':data['mAtlas'],
                     'shipped_object_id':row['shipped_object_id'],'reason':'Exact shipped widget has a null atlas and the same sprite name'})
    if ''.join(parts)!=before:
        backup = root / 'Migration/before-widget-atlas-repair' / asset
        assert not backup.exists();plans.append((asset,before,''.join(parts),backup))
for asset,before,after,backup in plans:
    backup.parent.mkdir(parents=True,exist_ok=True);backup.write_text(before);(root/asset).write_text(after)
report_path.write_text(json.dumps({'rows':rows,'native_verification_pending':True},indent=2)+'\n')
print('Verified null atlas links:',len(rows))
