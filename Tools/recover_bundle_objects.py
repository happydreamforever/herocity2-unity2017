"""Recover exact native object graphs for unmapped legacy bundle roots.

Uses the original serialized-file bytes, preserving all object IDs and type trees.
It never serializes old formats through UnityPy's writer. Unity must validate and
rebuild these native assets; copied bundle bytes are never passed off as rebuilt.
"""
import hashlib
import json
import uuid
import struct
from pathlib import Path
import UnityPy

root = Path(__file__).resolve().parents[1]
p = root / 'Migration/bundles.json'
manifest = json.loads(p.read_text())
recovered, empty = [], []
for row in manifest['rows']:
    if not row.get('recoveredNativeGraph') and not row['unresolved'] and (row['sources'] or row['generated']):
        continue
    source = root / 'Assets/StreamingAssets' / row['output']
    env = UnityPy.load(str(source))
    bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
    pointer = bundle.read_typetree()['m_MainAsset']['asset']
    if not pointer['m_PathID']:
        empty.append({'output': row['output'], 'objects': len(env.objects),
                      'container_entries': len(bundle.read_typetree().get('m_Container', []))})
        row['legacyEmpty'] = True
        continue
    assert pointer['m_FileID'] == 0, row['output']
    file = bundle.assets_file
    assert all(e.path.lower() == 'library/unity default resources' for e in file.externals), row['output']
    raw = file.reader.bytes
    version_repaired = False
    if file.unity_version == '4.1.2f1\n1':
        # Two distributed snow bundles contain a malformed editor-version string.
        # Shrink only that metadata string; retain the original data offset and
        # every object payload by putting the removed bytes into metadata padding.
        assert file.header.version == 9
        metadata_size, file_size, version, data_offset = struct.unpack('>4I', raw[:16])
        old = b'4.1.2f1\n1\0'
        offset = raw.index(old, 16, 64)
        metadata = raw[:offset] + b'4.1.2f1\0' + raw[offset + len(old):data_offset]
        raw = struct.pack('>I', metadata_size - 2) + metadata[4:] + b'\0\0' + raw[data_offset:]
        assert len(raw) == file_size
        version_repaired = True
    reloaded = UnityPy.load(raw)
    assert len(reloaded.objects) == len(file.objects)
    for obj in reloaded.objects:
        assert obj.get_raw_data() == file.objects[obj.path_id].get_raw_data()
    primary = file.objects[pointer['m_PathID']]
    tree = primary.read_typetree()
    identity = uuid.uuid5(uuid.NAMESPACE_URL, 'herocity2-native-recovery:' + row['output']).hex
    dest = root / 'Assets/MigrationRecoveredBundles' / identity / (tree['m_Name'] + '.asset')
    dest.parent.mkdir(parents=True, exist_ok=True)
    if dest.exists():
        raise SystemExit('Existing recovered asset: ' + str(dest))
    dest.write_bytes(raw)
    dest.with_name(dest.name + '.meta').write_text('fileFormatVersion: 2\nguid: ' + identity +
        '\nNativeFormatImporter:\n  mainObjectFileID: ' + str(primary.path_id) + '\n  userData: \n')
    row['sources'] = [str(dest.relative_to(root))]
    row['unresolved'] = []
    row['recoveredNativeGraph'] = True
    row['expectedMainType'] = primary.type.name
    row['expectedMainName'] = tree.get('m_Name', '')
    recovered.append({'bundle': row['output'], 'asset': row['sources'][0], 'guid': identity,
                      'main_file_id': primary.path_id, 'main_type': primary.type.name,
                      'main_name': tree.get('m_Name', ''), 'objects': len(file.objects),
                      'sha256': hashlib.sha256(raw).hexdigest(), 'unity_version': file.unity_version,
                      'version_string_repaired': version_repaired,
                      'font_names': tree.get('m_FontNames', [])})
p.write_text(json.dumps(manifest, indent=2) + '\n')
(root / 'Migration/native-bundle-recovery.json').write_text(json.dumps({
    'rows': recovered, 'empty_legacy_bundles': empty, 'unity_rebuild_verified': False}, indent=2) + '\n')
p = root / 'Verification/import-audit-input.json'
audit = json.loads(p.read_text())
audit['rows'] = [row for row in audit['rows'] if not row['asset'].startswith('Assets/MigrationRecoveredBundles/')]
audit['rows'].extend({'asset': row['asset'], 'guid': row['guid'], 'expectedType': row['main_type'],
                     'expectedName': row['main_name']} for row in recovered)
p.write_text(json.dumps(audit, indent=2) + '\n')
print('Recovered native graphs:', len(recovered), 'empty original bundles:', len(empty))
