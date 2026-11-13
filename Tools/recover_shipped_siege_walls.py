"""Recover exact shipped siege graphs and record their native hierarchy contract."""
import gc
import argparse
import hashlib
import json
from pathlib import Path
import re
import shutil
import uuid
import UnityPy

ROOT = Path(__file__).resolve().parents[1]
ORIGINAL = ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets'


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--review', type=Path, help='Completed reviewed hierarchy audit; recover non-wall differences')
    args = parser.parse_args()
    suffix = 'hierarchy-graph-recovery' if args.review else 'siege-wall-graph-recovery'
    report = ROOT / ('Migration/' + suffix + '.json')
    assert not report.exists(), 'Preserve the existing recovery evidence'
    paths = ['Migration/bundles.json', 'Verification/import-audit-input.json',
             'Migration/material-shader-recovery.json']
    backup = ROOT / ('Migration/before-' + suffix)
    backup.mkdir(exist_ok=False)
    for path in paths:
        shutil.copy2(ROOT / path, backup / Path(path).name)
    manifest, inputs, recipe = [json.loads((ROOT / p).read_text()) for p in paths]
    if args.review:
        review = json.loads(args.review.read_text())
        assert review['status'] == 'finished' and not review['errors']
        selected = {r['bundle'] for r in review['rows'] if not r['matches'] and not r['bundle'].startswith('CityWall/')}
        assert selected
        rows = [r for r in manifest['rows'] if r['output'] in selected]
        assert len(rows) == len(selected) and all(not r.get('recoveredNativeGraph') for r in rows)
        assert all(len(r['sources']) == 1 and not r['generated'] for r in rows), 'Review multi-root closures separately'
    else:
        rows = [r for r in manifest['rows'] if r['output'].startswith('CityWall/')
                and any('wall_' in p for p in r['sources'])]
        assert len(rows) == 6
    default = UnityPy.load(str(ROOT.parent / 'coh2/extracted/full/fwd/HC2_neiwang/HeroCity2_Data/Resources/unity default resources'))
    default_file = default.objects[0].assets_file
    shaders = {}
    for path in (ROOT / 'Assets').rglob('*.shader'):
        match = re.search(r'Shader\s+"([^"]+)"', path.read_text(errors='replace'))
        if match:
            shaders.setdefault(match[1], []).append(str(path.relative_to(ROOT)))
    recovered = []
    for row in rows:
        source = ORIGINAL / row['output']
        assert hashlib.sha256(source.read_bytes()).hexdigest() == row['legacySha256']
        env = UnityPy.load(str(source))
        bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
        file = bundle.assets_file
        pointer = bundle.read_typetree()['m_MainAsset']['asset']
        assert file.header.version == 9 and not pointer['m_FileID']
        main = file.objects[pointer['m_PathID']]
        assert main.type.name == 'GameObject'
        if not args.review:
            assert not any(o.type.name == 'MonoBehaviour' for o in file.objects.values())
        name = main.read_typetree()['m_Name']
        assert name.casefold() == row['mainAssetName'].casefold()
        raw = file.reader.bytes
        check = UnityPy.load(raw)
        assert len(check.objects) == len(file.objects)
        assert all(o.get_raw_data() == file.objects[o.path_id].get_raw_data() for o in check.objects)
        kind = 'hierarchy' if args.review else 'siege-wall'
        identity = uuid.uuid5(uuid.NAMESPACE_URL, 'herocity2-shipped-' + kind + ':' + row['output']).hex
        folder = 'MigrationRecoveredHierarchies' if args.review else 'MigrationRecoveredSiegeWalls'
        dest = ROOT / 'Assets' / folder / identity / (name + '.asset')
        dest.parent.mkdir(parents=True, exist_ok=False)
        dest.write_bytes(raw)
        Path(str(dest) + '.meta').write_text('fileFormatVersion: 2\nguid: ' + identity +
            '\nNativeFormatImporter:\n  mainObjectFileID: ' + str(main.path_id) + '\n  userData: \n')
        asset = str(dest.relative_to(ROOT))
        previous = row['sources']
        row.update(sources=[asset], recoveredNativeGraph=True)
        row['recoveredHierarchyGraph' if args.review else 'recoveredSiegeGraph'] = True
        inputs['rows'].append({'asset': asset, 'guid': identity, 'expectedType': 'GameObject', 'expectedName': name})
        original_null_shader_materials = []
        for obj in file.objects.values():
            if obj.type.name != 'Material':
                continue
            tree = obj.read_typetree()
            ptr = tree['m_Shader']
            if not ptr['m_PathID']:
                original_null_shader_materials.append({'id': obj.path_id, 'name': tree['m_Name']})
                continue  # Preserve genuine shipped nulls; never invent a shader.
            owner = file
            if ptr['m_FileID']:
                external = file.externals[ptr['m_FileID'] - 1].path.lower()
                assert 'unity default resources' in external or 'unity_builtin_extra' in external
                owner = default_file
            shader = owner.objects[ptr['m_PathID']].read_typetree()
            match = re.search(r'Shader\s+"([^"]+)"', shader.get('m_Script', ''))
            assert match
            shader_name = match[1]
            choices = shaders.get(shader_name, [])
            path = min(choices, key=lambda p: ('Migration' in p, not p.startswith('Assets/Shader/'), len(p), p)) if choices else ''
            recipe['rows'].append({'asset': asset, 'material': tree['m_Name'], 'materialFileId': obj.path_id,
                'shader': path, 'shaderName': shader_name, 'legacy_bundle': row['output'],
                'source_sha256': hashlib.sha256((ROOT / path).read_bytes()).hexdigest() if path else 'builtin-resolved-by-editor'})
        nodes = []

        def visit(go, path):
            tree = go.read_typetree()
            components = [file.objects[p['m_PathID']] for _, p in tree['m_Component']]
            transform = next(c for c in components if c.type.name == 'Transform').read_typetree()
            nodes.append({'path': path, 'name': tree['m_Name'], 'active': bool(tree['m_IsActive'])})
            for index, child in enumerate(transform['m_Children']):
                assert not child['m_FileID']
                child_transform = file.objects[child['m_PathID']].read_typetree()
                child_go = file.objects[child_transform['m_GameObject']['m_PathID']]
                visit(child_go, path + '/' + str(index) if path else str(index))

        visit(main, '')
        recovered.append({'bundle': row['output'], 'previous_sources': previous, 'asset': asset,
            'main_file_id': main.path_id, 'main_name': name, 'objects': len(file.objects),
            'raw_payloads_equal': True, 'original_bundle_sha256': row['legacySha256'],
            'extracted_sha256': hashlib.sha256(raw).hexdigest(), 'nodes': nodes,
            'original_null_shader_materials': original_null_shader_materials})
        print('Recovered', row['output'], len(nodes), 'hierarchy nodes', flush=True)
        del env, check
        gc.collect()
    for path, value in zip(paths, [manifest, inputs, recipe]):
        (ROOT / path).write_text(json.dumps(value, indent=2) + '\n')
    report.write_text(json.dumps({'rows': recovered, 'native_verification_pending': True,
        'reason': 'Restore hash-verified shipped hierarchy names and active states instead of older source-prefab variants.'}, indent=2) + '\n')


if __name__ == '__main__':
    main()
