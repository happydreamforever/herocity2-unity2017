"""Verify recovered pixels/settings after Unity upgrades binary assets to YAML."""
import hashlib
import json
from pathlib import Path
import UnityPy
from repair_stale_avatar_references import yaml_objects

root = Path(__file__).resolve().parents[1]
recovery = json.loads((root / 'Migration/cached-texture-recovery.json').read_text())
native = json.loads((root / 'Verification/native-assets-audit.json').read_text())
assets = {row['path']: row for row in native['assets']}
for row in recovery['rows']:
    source = next(o for o in UnityPy.load(row['source']).objects if o.type.name == 'Texture2D')
    old = source.read_typetree()
    assert hashlib.sha256(source.get_raw_data()).hexdigest() == row['native_payload_sha256']
    path = root / row['asset']
    if path.read_bytes().startswith(b'%YAML'):
        _, objects = yaml_objects(path.read_text())
        assert len(objects) == 1
        data = objects[row['main_file_id']][1]
        pixels = bytes.fromhex(data['_typelessdata'])
        for key in ('m_Width', 'm_Height', 'm_TextureFormat', 'm_IsReadable', 'm_ImageCount', 'm_TextureDimension', 'm_ColorSpace'):
            assert data[key] == old[key], key
        settings, prior = data['m_TextureSettings'], old['m_TextureSettings']
        for key in ('m_FilterMode', 'm_Aniso', 'm_MipBias'):
            assert settings[key] == prior[key], key
        assert all(settings[key] == prior['m_WrapMode'] for key in ('m_WrapU', 'm_WrapV', 'm_WrapW'))
    else:
        texture = UnityPy.load(str(path)).objects[0]
        assert texture.get_raw_data() == source.get_raw_data()
        pixels = texture.read().get_image_data()
    assert hashlib.sha256(pixels).hexdigest() == row['pixel_sha256']
    result = assets[row['asset']]
    assert result['width'] == row['width'] and result['height'] == row['height'] and result['textureFormat'] == 'DXT5'
    assert result['mipCount'] == (max(row['width'], row['height']).bit_length() if row['has_mipmaps'] else 1)
assert native['textureLinksChecked'] == 1
assert native['errors'] == ['Missing components: Assets/Prefabs/Maps/Terrain/Hero2_dixue_dimian13.prefab']
print('All 3 texture pixel hashes, settings, native mip counts and material binding verified')
