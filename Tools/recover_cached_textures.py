"""Recover missing texture GUIDs from exact original native import-cache data.

Preserves all compressed pixels, mip levels and texture settings. It does not
recreate uncompressed source art or substitute similarly named images.
"""
import hashlib
import json
from pathlib import Path
import UnityPy
from native_serialized import LegacyType

ROOT = Path(__file__).resolve().parents[1]


def assert_no_pointers(value):
    if isinstance(value, dict):
        if set(value) == {'m_FileID', 'm_PathID'}:
            assert value == {'m_FileID': 0, 'm_PathID': 0}
        for child in value.values(): assert_no_pointers(child)
    elif isinstance(value, (tuple, list)):
        for child in value: assert_no_pointers(child)


def main():
    candidates = json.loads((ROOT / 'Verification/missing-guid-cache-candidates.json').read_text())
    report_path = ROOT / 'Migration/cached-texture-recovery.json'
    assert not report_path.exists(), 'Recovery already recorded; refusing to replace provenance'
    plans, skipped = [], []
    for guid, paths in candidates.items():
        versions = []
        for source in paths:
            env = UnityPy.load(source)
            metadata = next(o.read_typetree() for o in env.objects if o.type.name == 'AssetMetaData')
            actual = ''.join(f'{metadata["guid"][f"data[{i}]"]:08x}'[::-1] for i in range(4))
            assert actual == guid
            textures = [o for o in env.objects if o.type.name == 'Texture2D']
            if len(textures) != 1:
                skipped.append({'guid': guid, 'source': source, 'reason': 'Cache contains no single recoverable Texture2D'})
                continue
            texture = textures[0]
            assert texture.path_id == 2800000 and texture.assets_file.header.version == 9
            tree = texture.read_typetree()
            assert_no_pointers(tree)
            pixels = texture.read().get_image_data()
            assert pixels and tree['m_Width'] > 0 and tree['m_Height'] > 0
            versions.append((source, texture, tree, pixels))
        if not versions: continue
        # Main working cache and SVN copy must contain exactly the same object.
        assert len({hashlib.sha256(t.get_raw_data()).hexdigest() for _, t, _, _ in versions}) == 1, guid
        source, texture, tree, pixels = versions[0]
        payload = texture.get_raw_data()
        file = texture.assets_file
        file.types = [LegacyType(texture)]
        file.objects = {texture.path_id: texture}
        file.externals = []
        native = file.save()
        check = UnityPy.load(native)
        assert len(check.objects) == 1 and check.objects[0].get_raw_data() == payload
        assert check.objects[0].read_typetree() == tree
        dest = ROOT / 'Assets/MigrationRecoveredTextures' / guid / (tree['m_Name'] + '.asset')
        assert not dest.exists()
        row = {'guid': guid, 'asset': str(dest.relative_to(ROOT)), 'source': source,
               'equivalent_cache_copies': len(versions), 'main_file_id': texture.path_id,
               'name': tree['m_Name'], 'width': tree['m_Width'], 'height': tree['m_Height'],
               'format': tree['m_TextureFormat'], 'has_mipmaps': tree['m_MipMap'],
               'pixel_sha256': hashlib.sha256(pixels).hexdigest(),
               'native_payload_sha256': hashlib.sha256(payload).hexdigest(),
               'source_sha256': hashlib.sha256(Path(source).read_bytes()).hexdigest(),
               'all_native_texture_fields_preserved': True}
        plans.append((dest, native, row))
    for dest, native, row in plans:
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_bytes(native)
        dest.with_name(dest.name + '.meta').write_text('fileFormatVersion: 2\nguid: ' + row['guid'] +
            '\nNativeFormatImporter:\n  mainObjectFileID: 2800000\n  userData: \n')
    report_path.write_text(json.dumps({'rows': [r for _, _, r in plans], 'skipped': skipped,
                                     'native_verification_pending': True}, indent=2) + '\n')
    path = ROOT / 'Verification/import-audit-input.json'
    audit = json.loads(path.read_text())
    audit['rows'].extend({'asset': r['asset'], 'guid': r['guid'], 'expectedType': 'Texture2D', 'expectedName': r['name'],
                         'expectedWidth': r['width'], 'expectedHeight': r['height'],
                         'expectedMipCount': max(r['width'], r['height']).bit_length() if r['has_mipmaps'] else 1}
                         for _, _, r in plans)
    path.write_text(json.dumps(audit, indent=2) + '\n')
    print('Recovered exact texture assets:', len(plans))


if __name__ == '__main__': main()
