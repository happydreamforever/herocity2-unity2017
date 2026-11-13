"""Repair audited avatar links against exact original model/cache evidence."""
import hashlib
import json
import re
import uuid
from pathlib import Path
import UnityPy
import yaml
from native_serialized import LegacyType
from repair_stale_avatar_references import yaml_objects

ROOT = Path(__file__).resolve().parents[1]
REPORT = ROOT / 'Migration/model-avatar-reference-repair.json'


def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()


def no_pointers(value):
    if isinstance(value, dict):
        if set(value) == {'m_FileID', 'm_PathID'}: assert value == {'m_FileID': 0, 'm_PathID': 0}
        for child in value.values(): no_pointers(child)
    elif isinstance(value, (list, tuple)):
        for child in value: no_pointers(child)


def main():
    assert not REPORT.exists(), 'Recovery already recorded'
    index = {}
    for meta in (ROOT / 'Assets').rglob('*.meta'):
        match = re.search(r'^guid: (\w+)', meta.read_text(), re.M)
        if match: index[match[1]] = meta
    candidates = json.loads((ROOT / 'Verification/avatar-model-cache-candidates.json').read_text())
    verified, native_plans = {}, []
    for guid, paths in candidates['caches'].items():
        meta = index[guid]
        model = Path(str(meta)[:-5])
        current_type = yaml.safe_load(meta.read_text())['ModelImporter']['animationType']
        records = []
        for source in paths:
            env = UnityPy.load(source)
            metadata = next(o.read_typetree() for o in env.objects if o.type.name == 'AssetMetaData')
            actual = ''.join(f'{metadata["guid"][f"data[{i}]"]:08x}'[::-1] for i in range(4))
            assert actual == guid
            project = next(p.parent for p in Path(source).parents if p.name == 'Library')
            original_model = project / metadata['pathName']
            assert original_model.is_file() and sha(model) == sha(original_model), model
            importer = next(o.read_typetree() for o in env.objects if o.type.name == 'FBXImporter')
            avatars = [o for o in env.objects if o.type.name == 'Avatar']
            assert any(o.type.name == 'Mesh' for o in env.objects)
            records.append((source, env, avatars, importer['m_AnimationType']))
        if all(not avatars and mode == current_type and mode in (0, 1) for _, _, avatars, mode in records):
            verified[guid] = {'action': 'clear', 'model': str(model.relative_to(ROOT)),
                'model_sha256': sha(model), 'cache_sources': paths, 'animation_type': current_type,
                'reason': 'Exact model bytes and importer mode match original caches; no avatar exists in any cache'}
        else:
            assert guid == '40828f40a29d7764699d24af10e4e333'
            # The asset-creation project imported this model as Generic while
            # the client used Legacy. Recover its unique original Generic avatar
            # separately so the client's importer/legacy clips stay intact.
            available = [r for r in records if r[2]]
            assert available and all(len(avatars) == 1 and mode == 2 for _, _, avatars, mode in available)
            assert all(avatars or mode == current_type == 1 for _, _, avatars, mode in records)
            assert len({hashlib.sha256(avatars[0].get_raw_data()).hexdigest() for _, _, avatars, _ in available}) == 1
            source, env, avatars, _ = available[0]
            avatar = avatars[0]
            tree = avatar.read_typetree()
            assert avatar.path_id == 9000000 and tree['m_Name'] == model.stem + 'Avatar'
            no_pointers(tree)
            payload = avatar.get_raw_data()
            file = avatar.assets_file
            assert file.header.version == 9
            file.types, file.objects, file.externals = [LegacyType(avatar)], {avatar.path_id: avatar}, []
            raw = file.save()
            check = UnityPy.load(raw)
            assert len(check.objects) == 1 and check.objects[0].get_raw_data() == payload
            assert check.objects[0].read_typetree() == tree
            new_guid = uuid.uuid5(uuid.NAMESPACE_URL, 'herocity2:cached-avatar:' + guid).hex
            dest = ROOT / 'Assets/MigrationRecoveredAvatars' / new_guid / (tree['m_Name'] + '.asset')
            assert not dest.exists()
            native_plans.append((dest, raw, new_guid, tree['m_Name']))
            verified[guid] = {'action': 'restore', 'model': str(model.relative_to(ROOT)),
                'model_sha256': sha(model), 'cache_sources': paths, 'cached_animation_type': 2,
                'current_animation_type': current_type, 'asset': str(dest.relative_to(ROOT)),
                'cache_versions': [{'source': p, 'animation_type': mode, 'avatars': len(avatars)} for p, _, avatars, mode in records],
                'guid': new_guid, 'payload_sha256': hashlib.sha256(payload).hexdigest(),
                'reason': 'Recover original avatar from identical model bytes; preserve current importer settings'}
    # The one uncached model is an empty decorative tree. Every shipped instance
    # has no Animator or Animation; its empty geometry was verified earlier.
    original = ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets/MapOfFight/herocity2_fightscene_caodi.assetBundle'
    env = UnityPy.load(str(original))
    nodes = [o.read_typetree() for o in env.objects if o.type.name == 'GameObject' and o.read_typetree()['m_Name'] == 'Tree_bajiao_tc_01']
    assert nodes and all(not any(kind in (95, 111) for kind, _ in n['m_Component']) for n in nodes)
    verified['d7c62525c0afcff4989bd2995a136cb6'] = {'action': 'clear', 'original_bundle': str(original),
        'shipped_instances': len(nodes), 'reason': 'All shipped instances lack Animator/Animation; decorative geometry was already verified empty'}
    findings = json.loads((ROOT / 'Verification/scene-prefab-audit.json').read_text())['findings']
    targets = {(r['asset'], r['gameObject']) for r in findings if r['property'] == 'm_Avatar'}
    plans, rows = [], []
    for asset in sorted({p for p, _ in targets}):
        before = (ROOT / asset).read_text()
        parts, objects = yaml_objects(before)
        transforms = {d['m_GameObject']['fileID']: d for k, d, _ in objects.values() if k == 4}
        def hierarchy(go_id):
            name = str(objects[go_id][1]['m_Name'])
            parent = transforms[go_id]['m_Father']['fileID']
            return hierarchy(objects[parent][1]['m_GameObject']['fileID']) + '/' + name if parent else name
        for object_id, (kind, data, index) in objects.items():
            if kind != 95: continue
            path = hierarchy(data['m_GameObject']['fileID'])
            if (asset, path) not in targets: continue
            assert data['m_Controller'] == {'fileID': 0} and data['m_Avatar']['fileID'] == 9000000
            evidence = verified[data['m_Avatar']['guid']]
            replacement = {'fileID': 0} if evidence['action'] == 'clear' else {'fileID': 9000000, 'guid': evidence['guid'], 'type': 2}
            text = '{fileID: 0}' if replacement['fileID'] == 0 else '{fileID: 9000000, guid: ' + evidence['guid'] + ', type: 2}'
            parts[index], count = re.subn(r'^  m_Avatar: \{[^\n]+\}$', '  m_Avatar: ' + text, parts[index], flags=re.M)
            assert count == 1
            rows.append({'asset': asset, 'hierarchy': path, 'component_file_id': object_id,
                         'old_reference': data['m_Avatar'], 'replacement': replacement, 'evidence': evidence})
        after = ''.join(parts)
        assert before != after
        backup = ROOT / 'Migration/before-model-avatar-repair' / asset
        assert not backup.exists()
        plans.append((asset, before, after, backup))
    assert len(rows) == 21
    for dest, raw, guid, _ in native_plans:
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_bytes(raw)
        dest.with_name(dest.name + '.meta').write_text('fileFormatVersion: 2\nguid: ' + guid + '\nNativeFormatImporter:\n  mainObjectFileID: 9000000\n  userData: \n')
    for asset, before, after, backup in plans:
        backup.parent.mkdir(parents=True, exist_ok=True)
        backup.write_text(before)
        (ROOT / asset).write_text(after)
    REPORT.write_text(json.dumps({'rows': rows, 'native_verification_pending': True}, indent=2) + '\n')
    path = ROOT / 'Verification/import-audit-input.json'
    audit = json.loads(path.read_text())
    audit['rows'].extend({'asset': str(p.relative_to(ROOT)), 'guid': g, 'expectedType': 'Avatar', 'expectedName': n} for p, _, g, n in native_plans)
    path.write_text(json.dumps(audit, indent=2) + '\n')
    print('Avatar links repaired:', len(rows), '; original avatars recovered:', len(native_plans))


if __name__ == '__main__': main()
