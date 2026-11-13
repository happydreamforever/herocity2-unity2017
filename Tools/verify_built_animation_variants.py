"""Compare original shipped animation curve data with native rebuilt bundles."""
import argparse, ast, json, math
from pathlib import Path
import UnityPy


def comparator(project):
    # Reuse the reviewed field set/tolerances without running the review script,
    # which otherwise rewrites source-selection evidence during import.
    tree=ast.parse((project/'Tools/review_animation_variants.py').read_text())
    nodes=[n for n in tree.body if isinstance(n,ast.FunctionDef) and n.name in ('normalize','signature','equal') or isinstance(n,ast.Assign) and any(isinstance(t,ast.Name) and t.id=='fields' for t in n.targets)]
    namespace={'math':math};exec(compile(ast.Module(body=nodes,type_ignores=[]),'animation-comparator','exec'),namespace)
    return namespace


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--content',required=True,type=Path)
    parser.add_argument('--target',required=True)
    parser.add_argument('--report',required=True,type=Path)
    args=parser.parse_args();project=Path(__file__).resolve().parents[1];comp=comparator(project)
    originals=json.loads((project/'Verification/shipped-variant-animation-index.json').read_text())['rows']
    review=json.loads((project/'Verification/animation-variant-review.json').read_text())
    names={v for row in review['rows'] for v in (row['canonical_name'],row['archive_name'])}
    expected=[r for r in originals if r['data']['m_Name'] in names]
    groups={}
    for row in expected:groups.setdefault(row['bundle'],[]).append(row)
    checks=[];errors=[]
    for bundle,rows in sorted(groups.items()):
        try:
            env=UnityPy.load(str(args.content/bundle));clips=[]
            for obj in env.objects:
                if obj.type.name=='AnimationClip':clips.append((obj.path_id,obj.read_typetree()))
            for row in rows:
                name=row['data']['m_Name'];signature=comp['signature'](row['data']);candidates=[(pid,t) for pid,t in clips if t['m_Name']==name]
                matching=[pid for pid,t in candidates if comp['equal'](signature,comp['signature'](t))]
                check={'bundle':bundle,'clip':name,'original_file_id':row['file_id'],'native_candidate_count':len(candidates),'matching_native_ids':matching,'passed':bool(matching)}
                checks.append(check)
                if not matching:
                    check['differing_fields']={str(pid):[k for k in comp['fields'] if not comp['equal'](comp['normalize'](row['data'].get(k,[])),comp['normalize'](t.get(k,[])))] for pid,t in candidates}
                    errors.append({'bundle':bundle,'clip':name,'issue':'Missing native clip' if not candidates else 'Native curve representation differs; review required'})
        except Exception as e:errors.append({'bundle':bundle,'issue':type(e).__name__+': '+str(e)})
    report={'target':args.target,'content':str(args.content.resolve()),'reviewed_source_variants':len(review['rows']),'bundle_specific_source_selections':review['bundle_specific_variants'],'original_runtime_clip_uses':len(expected),'bundles_checked':len(groups),'curve_fields':comp['fields'],'tolerance':'relative 1e-5, absolute 1e-6','checks':checks,'errors':errors,'passed':not errors and len(checks)==len(expected) and bool(expected)}
    args.report.write_text(json.dumps(report,indent=2)+'\n')
    print(json.dumps({k:report[k] for k in ('target','reviewed_source_variants','original_runtime_clip_uses','bundles_checked','passed')}));print('Errors:',len(errors))
    return 0 if report['passed'] else 1

if __name__=='__main__':raise SystemExit(main())
