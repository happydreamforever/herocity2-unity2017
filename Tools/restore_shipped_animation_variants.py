"""Select archived clip data only when it matches every source-based shipped use."""
import contextlib
import hashlib
import importlib.util
import io
import json
import re
import shutil
from pathlib import Path

root=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location('review',root/'Tools/review_animation_variants.py');review=importlib.util.module_from_spec(spec)
with contextlib.redirect_stdout(io.StringIO()):spec.loader.exec_module(review)
manifest=json.loads((root/'Migration/bundles.json').read_text());by_output={r['output']:r for r in manifest['rows']}
rows=[];moves={}
backup=root/'Migration/before-animation-variant-selection';assert not (root/'Migration/animation-variant-selection.json').exists()
for row in review.rows:
 if not row['needs_bundle_specific_variant']:continue
 original=root/row['canonical'];archive=root/'Migration/duplicate-asset-versions'/row['archive']
 canonical=review.load(original);archived=review.load(archive);signature=review.signature(archived)
 candidates=[r for r in review.index if r['data']['m_Name'] in [row['canonical_name'],row['archive_name']]]
 unmatched=sorted(set(r['bundle'] for r in candidates if not review.equal(signature,r['signature'])))
 assert all(by_output[b].get('recoveredNativeGraph') for b in unmatched),(row['canonical'],unmatched)
 assert candidates and row['archive_matches_shipped_bundles']
 meta=Path(str(original)+'.meta');guid=re.search(r'^guid: (\w+)',meta.read_text(),re.M)[1];assert guid==row['guid']
 dest=root/'Migration/before-animation-variant-selection'/row['canonical'];dest.parent.mkdir(parents=True,exist_ok=True)
 if dest.exists():assert dest.read_bytes()==original.read_bytes()
 else:shutil.copy2(original,dest);shutil.copy2(meta,Path(str(dest)+'.meta'))
 selected=original if original.stem==str(archived['m_Name']) else root/'Assets/MigrationSelectedVariants'/guid/(str(archived['m_Name'])+'.anim')
 if selected!=original:
  assert not selected.exists();selected.parent.mkdir(parents=True,exist_ok=True);original.unlink();meta.rename(Path(str(selected)+'.meta'));moves[row['canonical']]=str(selected.relative_to(root))
 selected.write_bytes(archive.read_bytes())
 assert review.equal(review.signature(review.load(selected)),signature)
 rows.append({'guid':guid,'previous_asset':row['canonical'],'selected_asset':str(selected.relative_to(root)),
  'archive':row['archive'],'selected_sha256':hashlib.sha256(selected.read_bytes()).hexdigest(),
  'matching_original_bundles':row['archive_matches_shipped_bundles'],'independent_native_graphs_retaining_different_variants':unmatched})
def remap(v):
 if isinstance(v,str):return moves.get(v,v)
 if isinstance(v,list):return [remap(x) for x in v]
 if isinstance(v,dict):return {k:remap(x) for k,x in v.items()}
 return v
for name in ['Migration/bundles.json','Migration/source-imports.json','Verification/import-audit-input.json']:
 p=root/name;p.write_text(json.dumps(remap(json.loads(p.read_text())),indent=2)+'\n')
(root/'Migration/animation-variant-selection.json').write_text(json.dumps({'rows':rows,'preserved_guids':len(rows),'renamed_paths':moves,'native_verification_pending':True},indent=2)+'\n')
print('Selected',len(rows),'shipped clip variants; preserved all GUIDs; renamed paths',len(moves))
