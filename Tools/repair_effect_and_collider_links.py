"""Repair inert effect/collider links using explicit shipped-bundle evidence.

Only audited dangling references are candidates. Particle and animation pointers
must be null in every matching shipped object. Tree collider geometry must match
the previously verified empty MeshFilter, with no collider in the shipped tree.
"""
import hashlib
import json
import re
from pathlib import Path
import UnityPy
from repair_stale_avatar_references import yaml_objects

ROOT = Path(__file__).resolve().parents[1]
ORIGINAL = ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets'


def bundle_nodes(output):
    env = UnityPy.load(str(ORIGINAL / output))
    bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
    file = bundle.assets_file
    nodes = []
    def walk(go_id, parent):
        go = file.objects[go_id].read_typetree()
        path = parent + '/' + go['m_Name'] if parent else go['m_Name']
        components, children = {}, []
        for kind, pointer in go['m_Component']:
            if kind not in (4, 33, 64, 111, 198) or not pointer['m_PathID']: continue
            assert pointer['m_FileID'] == 0
            data = file.objects[pointer['m_PathID']].read_typetree()
            if kind == 4: children = data['m_Children']
            else: components.setdefault(kind, []).append(data)
        nodes.append((path, components))
        for pointer in children:
            transform = file.objects[pointer['m_PathID']].read_typetree()
            walk(transform['m_GameObject']['m_PathID'], path)
    walk(bundle.read_typetree()['m_MainAsset']['asset']['m_PathID'], '')
    return nodes


def main():
    manifest = json.loads((ROOT / 'Migration/bundles.json').read_text())
    audit = json.loads((ROOT / 'Verification/scene-prefab-audit.json').read_text())
    prior_trees = json.loads((ROOT / 'Migration/empty-tree-mesh-repair.json').read_text())['rows']
    targets = [r for r in audit['findings'] if r['component'] in ('UnityEngine.Animation', 'UnityEngine.MeshCollider', 'UnityEngine.ParticleSystem')]
    cache, plans, rows = {}, {}, []
    null = {'m_FileID': 0, 'm_PathID': 0}
    for asset in sorted({r['asset'] for r in targets}):
        before = (ROOT / asset).read_text()
        parts, objects = yaml_objects(before)
        transforms = {d['m_GameObject']['fileID']: d for k, d, _ in objects.values() if k == 4}
        def hierarchy(go_id):
            name = objects[go_id][1]['m_Name']
            parent = transforms[go_id]['m_Father']['fileID']
            return hierarchy(objects[parent][1]['m_GameObject']['fileID']) + '/' + name if parent else name
        active_paths = {(r['gameObject'], r['component']) for r in targets if r['asset'] == asset}
        for object_id, (kind, data, index) in objects.items():
            class_name = {111: 'UnityEngine.Animation', 198: 'UnityEngine.ParticleSystem', 64: 'UnityEngine.MeshCollider'}.get(kind)
            if not class_name: continue
            path = hierarchy(data['m_GameObject']['fileID'])
            if (path, class_name) not in active_paths: continue
            if kind == 64:
                prior = [r for r in prior_trees if r['asset'] == asset and r['hierarchy'] == path and r['old_reference'] == data['m_Mesh']]
                if len(prior) != 1: continue
                outputs = ['MapOfFight/herocity2_fightscene_caodi.assetBundle']
            else:
                outputs = [r['output'] for r in manifest['rows'] if r['mainAssetName'] == path.split('/')[0] and r['mainAssetType'] == 'GameObject']
            if not outputs: continue
            baselines = []
            for output in outputs:
                if output not in cache: cache[output] = bundle_nodes(output)
                matches = [components for p, components in cache[output] if p == path or (kind == 64 and p.endswith('/' + path))]
                assert matches, (asset, path, output)
                baselines.extend(matches)
            updated = parts[index]
            if kind == 64:
                assert all(not n.get(64) and n.get(33) and all(c['m_Mesh'] == null for c in n[33]) for n in baselines)
                assert any(k == 33 and d['m_GameObject'] == data['m_GameObject'] and d['m_Mesh'] == {'fileID': 0} for k, d, _ in objects.values())
                updated, count = re.subn(r'^  m_Mesh: \{[^\n]+\}$', '  m_Mesh: {fileID: 0}', updated, flags=re.M)
                assert count == 1
                fields, reason = ['m_Mesh'], 'Shipped tree has no collider and only null mesh filters; source collider matches the verified empty geometry'
            elif kind == 198:
                assert data['ShapeModule']['m_Mesh'].get('guid') == '4ab79e26d212d5a408128d2e3ee2ea67'
                assert all(n.get(198) and all(c['ShapeModule']['m_Mesh'] == null for c in n[198]) for n in baselines)
                # Scope replacement to ShapeModule; no emitter settings change.
                updated, count = re.subn(r'(^  ShapeModule:\n.*?^    m_Mesh:) \{[^\n]+\}', lambda m: m[1] + ' {fileID: 0}', updated, flags=re.M | re.S)
                assert count == 1
                fields, reason = ['ShapeModule.m_Mesh'], 'Every shipped matching particle system has a null shape mesh'
            else:
                assert data['m_Animation'].get('guid') == '6d5b0d4e3722be04295318676ba58c37'
                assert all(n.get(111) and all(c['m_Animation'] == null and c['m_Animations'] == [null] for c in n[111]) for n in baselines)
                old = '{fileID: 7400000, guid: 6d5b0d4e3722be04295318676ba58c37, type: 3}'
                assert updated.count(old) == 2
                updated = updated.replace(old, '{fileID: 0}')
                fields, reason = ['m_Animation', 'm_Animations.Array.data[0]'], 'Shipped animation has a null default clip and a single null clip entry'
            parts[index] = updated
            rows.append({'asset': asset, 'hierarchy': path, 'component_file_id': object_id, 'fields': fields,
                         'original_bundles': outputs, 'reason': reason})
        if ''.join(parts) != before:
            plans[asset] = (before, ''.join(parts))
    # All evidence checks finish before writing any prefab.
    report_path = ROOT / 'Migration/effect-collider-reference-repair.json'
    assert not report_path.exists(), 'This recovery was already recorded'
    for asset in plans:
        assert not (ROOT / 'Migration/before-effect-collider-repair' / asset).exists()
    for asset, (before, after) in plans.items():
        backup = ROOT / 'Migration/before-effect-collider-repair' / asset
        backup.parent.mkdir(parents=True, exist_ok=True)
        backup.write_text(before)
        (ROOT / asset).write_text(after)
    report_path.write_text(json.dumps({'rows': rows, 'fields_repaired': sum(len(r['fields']) for r in rows),
                                     'native_verification_pending': True}, indent=2) + '\n')
    print('Verified and repaired reference fields:', sum(len(r['fields']) for r in rows))


if __name__ == '__main__': main()
