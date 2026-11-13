"""Decode ETC1 mip chains in Unity-saved recovery assets to desktop RGBA32.

No resizing, regenerated mip levels, new compression, or color-space changes.
Only texture format, byte counts, and texel payload are edited. Native editor
bundle building/load testing is required after this lossless decode operation.
"""
import hashlib
import json
import re
from pathlib import Path
import UnityPy
import yaml
from UnityPy.export.Texture2DConverter import parse_image_data

root = Path(__file__).resolve().parents[1]
manifest = json.loads((root / 'Migration/native-bundle-recovery.json').read_text())
report_path = root / 'Migration/texture-format-recovery.json'
report = json.loads(report_path.read_text()) if report_path.exists() else {'rows': []}
converted = 0
for row in manifest['rows']:
    if row['main_name'] != 'fightscene_snow':
        continue
    path = root / row['asset']
    text = path.read_text()
    assert text.startswith('%YAML'), 'Run native material recovery first'
    original = UnityPy.load(str(root / 'Assets/StreamingAssets' / row['bundle']))
    original_objects = {o.path_id: o for o in original.objects}
    parts = re.split(r'(?=^--- !u!)', text, flags=re.M)
    rows = []
    for i, part in enumerate(parts):
        match = re.match(r'--- !u!28 &(\d+)\n', part)
        if not match:
            continue
        data = yaml.safe_load(part[match.end():])['Texture2D']
        if data['m_TextureFormat'] != 34:
            continue
        raw = bytes.fromhex(data['_typelessdata'])
        obj = original_objects[int(match[1])]
        assert obj.type.name == 'Texture2D'
        legacy = obj.read()
        assert legacy.get_image_data() == raw
        assert data['m_StreamData']['size'] == 0
        width, height = data['m_Width'], data['m_Height']
        offset, levels = 0, []
        for mip in range(data['m_MipCount']):
            size = max(1, (width + 3) // 4) * max(1, (height + 3) // 4) * 8
            image = parse_image_data(raw[offset:offset + size], width, height, 34,
                                     obj.version, obj.platform, flip=False).convert('RGBA')
            decoded = image.tobytes()
            assert len(decoded) == width * height * 4
            levels.append(decoded)
            offset += size
            width, height = max(1, width // 2), max(1, height // 2)
        assert offset == len(raw), (data['m_Name'], offset, len(raw))
        decoded = b''.join(levels)
        updated = part.replace('  m_TextureFormat: 34\n', '  m_TextureFormat: 4\n')
        for field in ('m_CompleteImageSize', 'image data'):
            updated, count = re.subn(r'^  ' + field + r': \d+$', '  ' + field + ': ' + str(len(decoded)), updated, flags=re.M)
            assert count == 1
        updated, count = re.subn(r'^  _typelessdata: [0-9a-f]+$', '  _typelessdata: ' + decoded.hex(), updated, flags=re.M)
        assert count == 1
        # Assert that no other texture fields changed.
        check = yaml.safe_load(updated[match.end():])['Texture2D']
        for key in data:
            if key not in ('m_TextureFormat', 'm_CompleteImageSize', 'image data', '_typelessdata'):
                assert data[key] == check[key], key
        parts[i] = updated
        rows.append({'asset': row['asset'], 'file_id': int(match[1]), 'texture': data['m_Name'],
                     'mip_levels': data['m_MipCount'], 'source_format': 'ETC1', 'format': 'RGBA32',
                     'source_sha256': hashlib.sha256(raw).hexdigest(),
                     'rgba_sha256': hashlib.sha256(decoded).hexdigest(), 'rgba_bytes': len(decoded)})
    if rows:
        backup = root / 'Migration/before-texture-recovery' / path.parent.name / path.name
        assert not backup.exists(), backup
        backup.parent.mkdir(parents=True, exist_ok=True)
        backup.write_text(text)
        path.write_text(''.join(parts))
        report['rows'].extend(rows)
        converted += len(rows)
report_path.write_text(json.dumps(report, indent=2) + '\n')
print('Converted ETC1 textures with original mip chains:', converted)
