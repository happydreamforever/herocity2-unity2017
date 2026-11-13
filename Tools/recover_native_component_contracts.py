"""Recover shipped model/city/book graphs where source root components differ."""
import gc
import hashlib
import json
from pathlib import Path
import re
import uuid
import UnityPy

ROOT = Path(__file__).resolve().parents[1]
original = ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets'
report_path = ROOT / 'Migration/native-component-contract-recovery.json'
assert not report_path.exists(), 'Review the existing recovery before applying again.'
audit = json.loads((ROOT / 'Verification/bundle-component-contracts.json').read_text())
planned = [r for r in audit['rows'] if not r['component_contract_matches'] and r['original_candidates']
           and r['bundle'].split('/')[0] in ('Role', 'City', 'MagicBook')]
assert len(planned) == 65, len(planned)
manifest_path = ROOT / 'Migration/bundles.json'
manifest = json.loads(manifest_path.read_text())
by_output = {r['output']: r for r in manifest['rows']}
input_path = ROOT / 'Verification/import-audit-input.json'
inputs = json.loads(input_path.read_text())
recipe_path = ROOT / 'Migration/material-shader-recovery.json'
recipe = json.loads(recipe_path.read_text())
default = UnityPy.load(str(ROOT.parent / 'coh2/extracted/full/fwd/HC2_neiwang/HeroCity2_Data/Resources/unity default resources'))
default_file = default.objects[0].assets_file
shader_paths = {}
for path in (ROOT / 'Assets').rglob('*.shader'):
    match = re.search(r'Shader\s+"([^"]+)"', path.read_text(errors='replace'))
    if match:
        shader_paths.setdefault(match[1], []).append(str(path.relative_to(ROOT)))


def shader_binding(file, pointer):
    owner = file
    if pointer['m_FileID']:
        external = file.externals[pointer['m_FileID'] - 1].path.lower()
        assert 'unity default resources' in external or 'unity_builtin_extra' in external, external
        owner = default_file
    tree = owner.objects[pointer['m_PathID']].read_typetree()
    match = re.search(r'Shader\s+"([^"]+)"', tree.get('m_Script', ''))
    assert match, tree.get('m_Name')
    name = match[1]
    paths = shader_paths.get(name, [])
    path = min(paths, key=lambda p: ('Migration' in p, not p.startswith('Assets/Shader/'), len(p), p)) if paths else ''
    return name, path


rows = []
for planned_row in planned:
    row = by_output[planned_row['bundle']]
    assert row['sources'] == [planned_row['source']]
    env = UnityPy.load(str(original / row['output']))
    bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
    file = bundle.assets_file
    assert file.header.version == 9
    pointer = bundle.read_typetree()['m_MainAsset']['asset']
    assert pointer['m_FileID'] == 0
    main = file.objects[pointer['m_PathID']]
    assert main.type.name == 'GameObject'
    tree = main.read_typetree()
    assert tree['m_Name'] == row['mainAssetName']
    expected = planned_row['original_candidates']
    assert len(expected) == 1
    clips = []
    for _, ref in tree['m_Component']:
        component = file.objects[ref['m_PathID']]
        if component.type.name == 'Animation':
            for clip in component.read_typetree()['m_Animations']:
                if clip['m_PathID']:
                    assert clip['m_FileID'] == 0
                    clips.append(file.objects[clip['m_PathID']].read_typetree()['m_Name'])
    raw = file.reader.bytes
    check = UnityPy.load(raw)
    assert len(check.objects) == len(file.objects)
    assert all(obj.get_raw_data() == file.objects[obj.path_id].get_raw_data() for obj in check.objects)
    identity = uuid.uuid5(uuid.NAMESPACE_URL, 'herocity2-native-component-contract:' + row['output']).hex
    dest = ROOT / 'Assets/MigrationRecoveredComponents' / identity / (tree['m_Name'] + '.asset')
    assert not dest.exists()
    dest.parent.mkdir(parents=True, exist_ok=True)
    dest.write_bytes(raw)
    Path(str(dest) + '.meta').write_text('fileFormatVersion: 2\nguid: ' + identity + '\nNativeFormatImporter:\n  mainObjectFileID: ' + str(main.path_id) + '\n  userData: \n')
    asset = str(dest.relative_to(ROOT))
    previous = row['sources'][0]
    row.update(sources=[asset], recoveredNativeGraph=True,
               rootContracts=[{'source': asset, 'components': expected[0]['components'], 'legacyClips': sorted(set(clips))}])
    inputs['rows'].append({'asset': asset, 'guid': identity, 'expectedType': 'GameObject', 'expectedName': tree['m_Name']})
    for obj in file.objects.values():
        if obj.type.name != 'Material':
            continue
        material = obj.read_typetree()
        if not material['m_Shader']['m_PathID']:
            continue
        shader_name, shader_path = shader_binding(file, material['m_Shader'])
        recipe['rows'].append({'asset': asset, 'material': material['m_Name'], 'materialFileId': obj.path_id,
                               'shader': shader_path, 'shaderName': shader_name, 'legacy_bundle': row['output'],
                               'source_sha256': hashlib.sha256((ROOT / shader_path).read_bytes()).hexdigest() if shader_path else 'builtin-resolved-by-editor'})
    rows.append({'bundle': row['output'], 'previous_source': previous, 'asset': asset, 'guid': identity,
                 'main_file_id': main.path_id, 'objects': len(file.objects), 'raw_payloads_equal': True,
                 'original_components': expected[0]['components'], 'root_legacy_clips': sorted(set(clips)),
                 'extracted_sha256': hashlib.sha256(raw).hexdigest()})
    print('Recovered', len(rows), row['output'], 'root clips', sorted(set(clips)), flush=True)
    del env, check
    gc.collect()
backup = ROOT / 'Migration/before-native-component-contract-recovery/bundles.json'
backup.parent.mkdir(parents=True, exist_ok=True)
assert not backup.exists()
backup.write_bytes(manifest_path.read_bytes())
manifest_path.write_text(json.dumps(manifest, indent=2) + '\n')
input_path.write_text(json.dumps(inputs, indent=2) + '\n')
recipe_path.write_text(json.dumps(recipe, indent=2) + '\n')
report_path.write_text(json.dumps({'rows': rows, 'native_verification_pending': True,
                                 'reason': 'Restore original legacy clip graphs and root components instead of incompatible same-name source variants'}, indent=2) + '\n')
print('Recovered', len(rows), 'complete native graphs; shader recipes', len(recipe['rows']), flush=True)
