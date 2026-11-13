"""Clear broken avatar links only when the shipped bundle has a null avatar.

Matches the complete GameObject hierarchy against every available original
bundle for that root. Leaves controllers, animations and all other fields intact.
Defaults to report-only; --apply archives each edited prefab first.
"""
import argparse
import hashlib
import json
import re
from collections import defaultdict
from pathlib import Path
import UnityPy
import yaml

ROOT = Path(__file__).resolve().parents[1]


def yaml_objects(text):
    parts = re.split(r'(?=^--- !u!)', text, flags=re.M)
    objects = {}
    for index, part in enumerate(parts):
        match = re.match(r'--- !u!(\d+) &(\d+)\n', part)
        if match:
            data = next(iter(yaml.safe_load(part[match.end():]).values()))
            objects[int(match[2])] = (int(match[1]), data, index)
    return parts, objects


def original_avatars(path):
    env = UnityPy.load(str(path))
    bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
    file = bundle.assets_file
    main = bundle.read_typetree()['m_MainAsset']['asset']
    result = defaultdict(list)

    def walk(go_id, parent):
        go = file.objects[go_id].read_typetree()
        name = parent + '/' + go['m_Name'] if parent else go['m_Name']
        children = []
        for kind, pointer in go['m_Component']:
            if kind not in (4, 95) or pointer['m_FileID'] or not pointer['m_PathID']:
                continue
            data = file.objects[pointer['m_PathID']].read_typetree()
            if kind == 4:
                children = data['m_Children']
            else:
                result[name].append({'avatar': data['m_Avatar'], 'controller': data['m_Controller']})
        for pointer in children:
            assert pointer['m_FileID'] == 0
            transform = file.objects[pointer['m_PathID']].read_typetree()
            walk(transform['m_GameObject']['m_PathID'], name)
    assert main['m_FileID'] == 0 and main['m_PathID']
    walk(main['m_PathID'], '')
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--original-streaming-assets', type=Path, required=True)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    audit = json.loads((ROOT / 'Verification/scene-prefab-audit.json').read_text())
    manifest = json.loads((ROOT / 'Migration/bundles.json').read_text())
    by_name = defaultdict(list)
    for row in manifest['rows']:
        if row['mainAssetType'] == 'GameObject':
            by_name[row['mainAssetName']].append(row['output'])
    findings = defaultdict(set)
    for row in audit['findings']:
        if row['component'] == 'UnityEngine.Animator' and row['property'] == 'm_Avatar':
            findings[row['asset']].add(row['gameObject'])
    candidates, skipped, cache = [], [], {}
    for asset, paths in sorted(findings.items()):
        file = ROOT / asset
        text = file.read_text()
        parts, objects = yaml_objects(text)
        transforms = {data['m_GameObject']['fileID']: data for kind, data, _ in objects.values() if kind == 4}

        def hierarchy(go_id):
            name = objects[go_id][1]['m_Name']
            parent = transforms[go_id]['m_Father']['fileID']
            return hierarchy(objects[parent][1]['m_GameObject']['fileID']) + '/' + name if parent else name

        changed = []
        for object_id, (kind, data, index) in objects.items():
            if kind != 95:
                continue
            path = hierarchy(data['m_GameObject']['fileID'])
            if path not in paths:
                continue
            outputs = by_name.get(path.split('/')[0], [])
            baselines = []
            for output in outputs:
                if output not in cache:
                    cache[output] = original_avatars(args.original_streaming_assets / output)
                baselines.append(cache[output].get(path, []))
            null = {'m_FileID': 0, 'm_PathID': 0}
            # Repeated sibling names are common in the original maps. A path
            # is safe only when every matching original node agrees on null.
            if not baselines or any(not rows or any(r['avatar'] != null or r['controller'] != null for r in rows) for rows in baselines):
                skipped.append({'asset': asset, 'hierarchy': path, 'reason': 'No unambiguous original null-avatar/controller baseline'})
                continue
            if data['m_Controller'] != {'fileID': 0}:
                skipped.append({'asset': asset, 'hierarchy': path, 'reason': 'Current controller is non-null'})
                continue
            parts[index], count = re.subn(r'^  m_Avatar: \{[^\n]+\}$', '  m_Avatar: {fileID: 0}', parts[index], flags=re.M)
            assert count == 1
            changed.append({'asset': asset, 'hierarchy': path, 'component_file_id': object_id,
                            'old_reference': data['m_Avatar'], 'original_bundles': outputs,
                            'reason': 'Every matching original bundle has a null avatar and null controller'})
        candidates.extend(changed)
        if changed and args.apply:
            backup = ROOT / 'Migration/before-avatar-reference-repair' / asset
            assert not backup.exists(), backup
            backup.parent.mkdir(parents=True, exist_ok=True)
            backup.write_text(text)
            file.write_text(''.join(parts))
    report = {'applied': args.apply, 'rows': candidates, 'skipped': skipped}
    destination = ROOT / ('Migration/avatar-reference-repair.json' if args.apply else 'Verification/avatar-reference-repair-preview.json')
    destination.write_text(json.dumps(report, indent=2) + '\n')
    print('Verified repairs:', len(candidates), 'unverified references retained:', len(skipped), 'applied:', args.apply)


if __name__ == '__main__':
    main()
