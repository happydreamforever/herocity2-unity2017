"""Translate Unity 4 binary .meta files to their text equivalents, retaining GUIDs.

Run with the pinned migration Python environment. Defaults to a dry run. Source
metadata is archived separately before any write. Unity performs version upgrades
from the original text importer schema; we do not substitute new importer defaults.
"""
import argparse
import hashlib
import json
import tarfile
from pathlib import Path

import UnityPy
import yaml


def field_name(name):
    name = name[2:] if name.startswith('m_') else name
    return name[:1].lower() + name[1:]


def plain(value):
    if isinstance(value, bytes):
        return value.hex()
    if isinstance(value, bool):
        return int(value)
    if isinstance(value, dict):
        if set(value) == {'m_FileID', 'm_PathID'}:
            if value['m_FileID'] or value['m_PathID']:
                raise ValueError('Non-null importer pointer needs explicit resolution: ' + str(value))
            return {'instanceID': 0}
        return {field_name(k): plain(v) for k, v in value.items()}
    if isinstance(value, (list, tuple)):
        return [plain(v) for v in value]
    return value


def fields(tree, names):
    return {field_name(k): plain(tree[k]) for k in names if k in tree}


def convert(importer, tree):
    common = {'userData': tree.get('m_UserData', '')}
    if importer in ('NativeFormatImporter', 'DefaultImporter', 'ShaderImporter', 'DDSImporter'):
        return importer, common
    if importer == 'TextureImporter':
        result = {'serializedVersion': 2}
        result['mipmaps'] = fields(tree, ['m_MipMapMode', 'm_EnableMipMap', 'm_LinearTexture',
            'correctGamma', 'm_FadeOut', 'm_BorderMipMap', 'm_MipMapFadeDistanceStart', 'm_MipMapFadeDistanceEnd'])
        result['bumpmap'] = fields(tree, ['m_ConvertToNormalMap', 'm_ExternalNormalMap', 'm_HeightScale', 'm_NormalMapFilter'])
        result.update(fields(tree, ['m_IsReadable', 'm_GrayScaleToAlpha', 'm_GenerateCubemap', 'm_SeamlessCubemap',
            'm_TextureFormat', 'm_MaxTextureSize', 'm_TextureSettings', 'm_NPOTScale', 'm_Lightmap',
            'm_CompressionQuality', 'm_TextureType', 'm_BuildTargetSettings']))
        result.update(common)
        return importer, result
    if importer == 'FBXImporter':
        result = {'serializedVersion': 15,
                  'fileIDToRecycleName': {int(k): v for k, v in tree['m_FileIDToRecycleName']}}
        result['materials'] = fields(tree, ['m_ImportMaterials', 'm_MaterialName', 'm_MaterialSearch'])
        result['animations'] = fields(tree, ['m_LegacyGenerateAnimations', 'm_BakeSimulation',
            'm_AnimationCompression', 'm_AnimationRotationError', 'm_AnimationPositionError',
            'm_AnimationScaleError', 'm_AnimationWrapMode', 'm_ClipAnimations', 'm_IsReadable'])
        result['meshes'] = fields(tree, ['m_LODScreenPercentages', 'm_GlobalScale', 'm_MeshCompression',
            'm_AddColliders', 'm_ImportBlendShapes', 'swapUVChannels', 'generateSecondaryUV', 'm_UseFileUnits',
            'optimizeMeshForGPU', 'weldVertices', 'secondaryUVAngleDistortion', 'secondaryUVAreaDistortion',
            'secondaryUVHardAngle', 'secondaryUVPackMargin'])
        result['tangentSpace'] = fields(tree, ['normalSmoothAngle', 'splitTangentsAcrossUV',
                                              'normalImportMode', 'tangentImportMode'])
        result.update(fields(tree, ['m_ImportAnimation', 'm_CopyAvatar', 'm_HumanDescription',
            'm_LastHumanDescriptionAvatarSource', 'm_AdditionalBone', 'm_AnimationType']))
        result.update(common)
        return 'ModelImporter', result
    raise ValueError('Unsupported legacy importer: ' + importer)


def main():
    p = argparse.ArgumentParser()
    p.add_argument('--apply', action='store_true')
    p.add_argument('--limit', type=int)
    a = p.parse_args()
    root = Path(__file__).resolve().parents[1]
    backup = root / 'Migration/legacy-binary-metadata.tar.gz'
    rows, outputs = [], []
    for path in sorted((root / 'Assets').rglob('*.meta')):
        with path.open('rb') as f:
            head = f.read(40)
        if b'\0' not in head:
            continue
        env = UnityPy.load(str(path))
        metadata = next(o.read_typetree() for o in env.objects if o.type.name == 'AssetMetaData')
        # Unity GUID words are rendered with their hexadecimal nibbles reversed.
        guid = ''.join(f'{metadata["guid"][f"data[{i}]"]:08x}'[::-1] for i in range(4))
        importer = next(o for o in env.objects if o.type.name.endswith('Importer'))
        tree = importer.read_typetree()
        name, settings = convert(importer.type.name, tree)
        doc = {'fileFormatVersion': 2, 'guid': guid, name: settings}
        output = yaml.safe_dump(doc, sort_keys=False, allow_unicode=True, width=120)
        # Verify round-trip scalar types and the subasset ID table before writing.
        loaded = yaml.safe_load(output)
        assert loaded == doc, path
        if name == 'ModelImporter':
            assert loaded[name]['fileIDToRecycleName'] == dict(tree['m_FileIDToRecycleName'])
        rows.append({'asset': str(path.relative_to(root)).removesuffix('.meta'), 'guid': guid,
            'original_path': metadata['pathName'], 'original_importer': importer.type.name,
            'sha256_before': hashlib.sha256(path.read_bytes()).hexdigest(),
            'sha256_converted': hashlib.sha256(output.encode()).hexdigest(),
            'settings': settings})
        outputs.append((path, output))
        if len(rows) % 100 == 0:
            print('Parsed', len(rows), 'metadata files', flush=True)
        if a.limit and len(rows) >= a.limit:
            break
    if a.apply and outputs:
        if backup.exists():
            raise SystemExit('Backup already exists; inspect the prior conversion before proceeding.')
        with tarfile.open(backup, 'w:gz') as tf:
            for path, _ in outputs:
                tf.add(path, arcname=str(path.relative_to(root)), recursive=False)
        for path, output in outputs:
            path.write_text(output)
        (root / 'Migration/metadata-conversion.json').write_text(json.dumps({'rows': rows}, indent=2) + '\n')
    print(('Converted' if a.apply else 'Would convert'), len(rows), 'metadata files', flush=True)


if __name__ == '__main__':
    main()
