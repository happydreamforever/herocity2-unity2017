"""Independently check baked-lightmap programs in actual rebuilt runtime data.

Required shaders come from the hash-verified original updater map bundles.
Unlit shaders are not required to acquire lightmap variants. The player Resources
copy is checked separately because ReadyToFight assigns its T4M shader at runtime.
"""
import argparse
import gc
import hashlib
import json
import os
from pathlib import Path
import re
import UnityPy
from private_session import write_record

ROOT = Path(__file__).resolve().parents[1]
ORIGINAL = ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets'


def shader_programs(path):
    env = UnityPy.load(str(path))
    result = {}
    for obj in env.objects:
        if obj.type.name != 'Shader':
            continue
        shader = obj.read()
        # UnityPy's generic exporter treats legacy m_Script strings as bytes.
        # Unity 4 already stores the full textual program/keyword listing here.
        legacy_source = getattr(shader, 'm_Script', None)
        source = legacy_source if isinstance(legacy_source, str) and legacy_source else shader.export()
        name = re.search(r'Shader\s+"([^"]+)"', source)
        if name is None:
            continue
        name = name[1].removeprefix('Legacy Shaders/')
        variants = [set(re.findall(r'"([^"]+)"', block))
                    for block in re.findall(r'Keywords\s*\{([^}]*)\}', source)]
        plain = sum('LIGHTMAP_ON' in v and not any(k.startswith('DIRLIGHTMAP_') and not k.endswith('_OFF') for k in v)
                    and 'DYNAMICLIGHTMAP_ON' not in v for v in variants)
        result[name] = max(result.get(name, 0), plain)
    del env
    gc.collect()
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--content', type=Path, required=True)
    parser.add_argument('--player-resources', type=Path, required=True)
    parser.add_argument('--report', type=Path, required=True)
    args = parser.parse_args()
    assert not args.report.exists(), 'Use a new report to retain failed evidence'
    report = {'status': 'running', 'pid': os.getpid(), 'content': str(args.content.resolve()),
              'player_resources': str(args.player_resources.resolve()), 'maps': [], 'errors': [], 'passed': False}
    write_record(args.report, report)
    try:
        manifest = json.loads((ROOT / 'Migration/bundles.json').read_text())['rows']
        maps = [r for r in manifest if r['output'].startswith('MapOfFight/')
                and not r['output'].split('/')[-1].startswith('herocity2')]
        assert len(maps) == 7
        for row in maps:
            original = ORIGINAL / row['output']
            assert hashlib.sha256(original.read_bytes()).hexdigest() == row['legacySha256']
            required = {n for n, count in shader_programs(original).items() if count}
            assert any('T4M' in n for n in required), 'Original terrain lightmap baseline missing'
            current = shader_programs(args.content / row['output'])
            missing = sorted(n for n in required if current.get(n, 0) == 0)
            report['maps'].append({'bundle': row['output'], 'required_shaders': sorted(required),
                                   'retained_plain_variant_counts': {n: current.get(n, 0) for n in sorted(required)},
                                   'missing_plain_lightmap_shaders': missing})
            report['errors'].extend(row['output'] + ': missing baked variants for ' + n for n in missing)
            write_record(args.report, report)
        player = shader_programs(args.player_resources)
        terrain = {n: count for n, count in player.items() if 'T4M 4 Textures' in n}
        report['player_terrain_shader_variants'] = terrain
        if not terrain or not all(terrain.values()):
            report['errors'].append('Player Resources T4M shader has no baked non-directional program')
    except Exception as error:
        report['errors'].append(type(error).__name__ + ': ' + str(error))
    report['status'] = 'finished'
    report['passed'] = not report['errors'] and len(report['maps']) == 7
    write_record(args.report, report)
    print(json.dumps({'passed': report['passed'], 'maps_checked': len(report['maps']), 'errors': report['errors']}, indent=2))
    return 0 if report['passed'] else 1


if __name__ == '__main__':
    raise SystemExit(main())
