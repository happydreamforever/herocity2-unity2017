"""Compare shipped and rebuilt main GameObject paths without changing assets.

Root spelling is checked by the separate bundle contract gate. This audit uses
relative child names and active states, independent of sibling serialization order.
Differences are evidence for review, not permission to substitute another graph.
"""
import argparse
from collections import Counter
import gc
import hashlib
import json
from pathlib import Path
import UnityPy
from private_session import write_record

ROOT = Path(__file__).resolve().parents[1]
ORIGINAL = ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets'


def hierarchy(file, obj):
    nodes = []
    def visit(go, path):
        tree = go.read_typetree()
        nodes.append((path, bool(tree['m_IsActive'])))
        components = []
        for pair in tree['m_Component']:
            ptr = pair[1] if isinstance(pair, (list, tuple)) else pair['component']
            assert not ptr['m_FileID']
            components.append(file.objects[ptr['m_PathID']])
        transform = next(c for c in components if c.type.name in ('Transform', 'RectTransform')).read_typetree()
        for child in transform['m_Children']:
            assert not child['m_FileID']
            transform = file.objects[child['m_PathID']].read_typetree()
            child_go = file.objects[transform['m_GameObject']['m_PathID']]
            child_name = child_go.read_typetree()['m_Name']
            visit(child_go, path + '/' + child_name)
    visit(obj, '$')
    return Counter(nodes)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--content', type=Path, required=True)
    p.add_argument('--report', type=Path, required=True)
    p.add_argument('--bundle-prefix', default='', help='Optional reviewed bundle category, e.g. CityWall/')
    args = p.parse_args()
    assert not args.report.exists()
    result = {'status': 'running', 'content': str(args.content.resolve()), 'bundle_prefix': args.bundle_prefix,
              'rows': [], 'errors': [], 'differences': 0}
    write_record(args.report, result)
    manifest = json.loads((ROOT / 'Migration/bundles.json').read_text())['rows']
    for row in manifest:
        if not row['output'].startswith(args.bundle_prefix):
            continue
        if row.get('mainAssetType') != 'GameObject' or row.get('mainAssetIsNull'):
            continue
        try:
            source = ORIGINAL / row['output']
            assert hashlib.sha256(source.read_bytes()).hexdigest() == row['legacySha256']
            original = UnityPy.load(str(source))
            bundle = next(o for o in original.objects if o.type.name == 'AssetBundle')
            file = bundle.assets_file
            ptr = bundle.read_typetree()['m_MainAsset']['asset']
            expected = hierarchy(file, file.objects[ptr['m_PathID']])
            actual_path = args.content / row['output']
            current = UnityPy.load(str(actual_path))
            descriptors = []
            for obj in current.objects:
                if obj.type.name == 'MonoBehaviour':
                    tree = obj.read_typetree()
                    if tree.get('legacyPath') == row['output']:
                        descriptors.append((obj.assets_file, tree['mainAsset']))
            assert len(descriptors) == 1
            file, ptr = descriptors[0]
            assert not ptr['m_FileID']
            actual = hierarchy(file, file.objects[ptr['m_PathID']])
            missing, extra = expected - actual, actual - expected
            equal = not missing and not extra
            result['differences'] += not equal
            result['rows'].append({'bundle': row['output'], 'matches': equal,
                'original_nodes': sum(expected.values()), 'native_nodes': sum(actual.values()),
                'missing': [{'path': path, 'active': active, 'count': n} for (path, active), n in missing.items()],
                'extra': [{'path': path, 'active': active, 'count': n} for (path, active), n in extra.items()],
                'native_sha256': hashlib.sha256(actual_path.read_bytes()).hexdigest()})
            del original, current
            gc.collect()
        except Exception as error:
            result['errors'].append({'bundle': row['output'], 'error': type(error).__name__ + ': ' + str(error)})
        write_record(args.report, result)
    result['status'] = 'finished'
    write_record(args.report, result)
    print(json.dumps({'checked': len(result['rows']), 'differences': result['differences'], 'errors': len(result['errors'])}))
    return 1 if result['errors'] or result['differences'] else 0


if __name__ == '__main__':
    raise SystemExit(main())
