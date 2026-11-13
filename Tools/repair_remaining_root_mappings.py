"""Recover four misidentified multi-root entries from their shipped graphs."""
import hashlib
import json
from pathlib import Path
import re
import uuid
import UnityPy
from audit_bundle_component_contracts import original_root
from native_serialized import LegacyType

ROOT = Path(__file__).resolve().parents[1]
report_path = ROOT / 'Migration/remaining-root-mapping-recovery.json'
assert not report_path.exists(), 'Review the existing recovery before applying again.'
manifest_path = ROOT / 'Migration/bundles.json'
manifest = json.loads(manifest_path.read_text())
inputs_path = ROOT / 'Verification/import-audit-input.json'
inputs = json.loads(inputs_path.read_text())
recipe_path = ROOT / 'Migration/material-shader-recovery.json'
recipe = json.loads(recipe_path.read_text())
original = ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets'
plan = {
    'PVE/Other/5118F41F3A8BA375C63AEE495A2148B.assetBundle': {
        'Assets/Prefabs/Effects/Skill/effect_yunwu.prefab': 'xcq_plan_side'},
    'UIAsset/UI/46696E696F9A5F3A72BFEA5A845491.assetBundle': {
        'Assets/Prefabs/Effects/Skill/effect_yunwu.prefab': 'xcq_plan_side'},
    'UIAsset/UI/721F8271958BFE61629D152EDDFA9.assetBundle': {
        'Assets/Prefabs/Effects/Skill/effect_yunwu.prefab': 'xcq_plan_side',
        'Assets/Resources/UI/Prefab/WorldMap.prefab': 'mission'},
}


def pointers(value):
    if isinstance(value, dict):
        if 'm_FileID' in value and 'm_PathID' in value:
            if not value['m_FileID'] and value['m_PathID']:
                yield value['m_PathID']
        else:
            for item in value.values():
                yield from pointers(item)
    elif isinstance(value, (tuple, list)):
        for item in value:
            yield from pointers(item)


rows = []
for row in manifest['rows']:
    if row['output'] not in plan:
        continue
    env = UnityPy.load(str(original / row['output']))
    bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
    file = bundle.assets_file
    original_objects = dict(file.objects)
    container = bundle.read_typetree()['m_Container']
    changes = []
    for previous, name in plan[row['output']].items():
        index = row['sources'].index(previous)
        candidates = {v['asset']['m_PathID'] for key, v in container
                      if key == name and not v['asset']['m_FileID']
                      and original_objects[v['asset']['m_PathID']].type.name == 'GameObject'}
        assert len(candidates) == 1, (row['output'], name, candidates)
        main_id = candidates.pop()
        file.objects = original_objects
        expected = original_root(file, original_objects[main_id])
        assert expected['name'] == name
        selected = set()
        pending = [main_id]
        while pending:
            identity = pending.pop()
            if identity in selected:
                continue
            assert identity in original_objects, identity
            selected.add(identity)
            pending.extend(pointers(original_objects[identity].read_typetree()))
        objects = {i: original_objects[i] for i in selected}
        assert not any(o.type.name == 'AssetBundle' for o in objects.values())
        file.objects = objects
        file.types = list({o.type_id: LegacyType(o) for o in objects.values()}.values())
        raw = file.save()
        check = UnityPy.load(raw)
        assert len(check.objects) == len(objects)
        assert all(o.get_raw_data() == objects[o.path_id].get_raw_data() for o in check.objects)
        guid = uuid.uuid5(uuid.NAMESPACE_URL, 'herocity2-root-mapping:' + row['output'] + ':' + name).hex
        dest = ROOT / 'Assets/MigrationRecoveredRootMappings' / guid / (name + '.asset')
        assert not dest.exists()
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_bytes(raw)
        Path(str(dest) + '.meta').write_text('fileFormatVersion: 2\nguid: ' + guid + '\nNativeFormatImporter:\n  mainObjectFileID: ' + str(main_id) + '\n  userData: \n')
        asset = str(dest.relative_to(ROOT))
        row['sources'][index] = asset
        clips = []
        for pair in original_objects[main_id].read_typetree()['m_Component']:
            ptr = pair[1] if isinstance(pair, (tuple, list)) else pair['component']
            component = original_objects[ptr['m_PathID']]
            if component.type.name == 'Animation':
                clips.extend(original_objects[c['m_PathID']].read_typetree()['m_Name']
                             for c in component.read_typetree()['m_Animations'] if c['m_PathID'])
        row.setdefault('rootContracts', []).append({'source': asset, 'components': expected['components'], 'legacyClips': sorted(set(clips))})
        inputs['rows'].append({'asset': asset, 'guid': guid, 'expectedType': 'GameObject', 'expectedName': name})
        for obj in objects.values():
            if obj.type.name != 'Material':
                continue
            material = obj.read_typetree()
            ptr = material['m_Shader']
            assert ptr['m_FileID'] == 0
            shader = original_objects[ptr['m_PathID']].read_typetree()
            shader_name = re.search(r'Shader\s+"([^"]+)"', shader['m_Script'])[1]
            paths = [p for p in (ROOT / 'Assets').rglob('*.shader')
                     if re.search(r'Shader\s+"' + re.escape(shader_name) + '"', p.read_text(errors='replace'))]
            source = min(paths, key=lambda p: ('Migration' in str(p), len(str(p)), str(p)))
            recipe['rows'].append({'asset': asset, 'material': material['m_Name'], 'materialFileId': obj.path_id,
                                   'shader': str(source.relative_to(ROOT)), 'shaderName': shader_name,
                                   'legacy_bundle': row['output'], 'source_sha256': hashlib.sha256(source.read_bytes()).hexdigest()})
        changes.append({'previous_source': previous, 'asset': asset, 'original_root': expected,
                        'objects': len(objects), 'raw_payloads_equal': True, 'root_legacy_clips': sorted(set(clips))})
    rows.append({'bundle': row['output'], 'changes': changes})

assert len(rows) == 3 and sum(len(r['changes']) for r in rows) == 4
backup = ROOT / 'Migration/before-remaining-root-mappings'
backup.mkdir()
(backup / 'bundles.json').write_bytes(manifest_path.read_bytes())
manifest_path.write_text(json.dumps(manifest, indent=2) + '\n')
inputs_path.write_text(json.dumps(inputs, indent=2) + '\n')
recipe_path.write_text(json.dumps(recipe, indent=2) + '\n')
report_path.write_text(json.dumps({'rows': rows, 'native_verification_pending': True}, indent=2) + '\n')
component_rows = json.loads((ROOT / 'Migration/native-component-contract-recovery.json').read_text())['rows']
(ROOT / 'Migration/reviewed-contract-repairs.json').write_text(json.dumps({'rows': component_rows + rows}, indent=2) + '\n')
print('Recovered four original roots in three bundles; combined reviewed rebuild:', len(component_rows + rows))
