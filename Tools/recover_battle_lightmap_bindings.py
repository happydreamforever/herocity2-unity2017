"""Preserve shipped renderer lightmap bindings lost by Unity's prefab importer.

Reads the immutable shipped bundles and checks every hierarchy against the
rebuilt Windows bundle before writing the player-side binding table. No bundle
or original asset is changed. Sibling indices disambiguate duplicate names.
"""
import hashlib
import json
from pathlib import Path
import UnityPy

ROOT = Path(__file__).resolve().parents[1]
ORIGINAL = ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets'


def graph(path, main_name):
    env = UnityPy.load(str(path))
    objects = {o.path_id: o for o in env.objects}
    trees = {n: o.read_typetree() for n, o in objects.items()
             if o.type.name in ('GameObject', 'Transform', 'MeshRenderer')}
    transforms = {t['m_GameObject']['m_PathID']: t for n, t in trees.items()
                  if objects[n].type.name == 'Transform'}
    roots = [g for g, t in transforms.items() if not t['m_Father']['m_PathID']
             and trees[g]['m_Name'].lower() == main_name.lower()]
    assert len(roots) == 1, (path, roots)
    rows = []

    def walk(go, indices):
        data = trees[go]
        renderers = []
        for component in data['m_Component']:
            pointer = component[1] if isinstance(component, (tuple, list)) else component['component']
            obj = objects[pointer['m_PathID']]
            if obj.type.name == 'MeshRenderer':
                renderers.append(trees[obj.path_id])
        for ordinal, renderer in enumerate(renderers):
            rows.append({'path': indices, 'name': data['m_Name'], 'renderer': ordinal,
                         'index': renderer['m_LightmapIndex'],
                         'scaleOffset': renderer['m_LightmapTilingOffset']})
        for index, pointer in enumerate(transforms[go]['m_Children']):
            child = trees[pointer['m_PathID']]['m_GameObject']['m_PathID']
            walk(child, indices + [index])

    walk(roots[0], [])
    return trees[roots[0]]['m_Name'], rows


def main():
    manifest = json.loads((ROOT / 'Migration/bundles.json').read_text())
    # Use the updater's hashed shipped payloads. Unhashed historical aliases
    # can contain older map revisions and are not the runtime catalog inputs.
    rows = [r for r in manifest['rows'] if r['output'].startswith('MapOfFight/')
            and not r['output'].split('/')[-1].startswith('herocity2')]
    table, evidence = [], []
    for row in rows:
        source = ORIGINAL / row['output']
        assert hashlib.sha256(source.read_bytes()).hexdigest() == row['legacySha256'], source
        original_name, original = graph(source, row['mainAssetName'])
        rebuilt = ROOT / 'Builds/StandaloneWindows64/Development/HeroCity2_Data/StreamingAssets' / row['output']
        rebuilt_name, current = graph(rebuilt, row['mainAssetName'])
        assert original_name.lower() == rebuilt_name.lower()
        identity = lambda r: (r['path'], r['name'], r['renderer'])
        assert list(map(identity, original)) == list(map(identity, current)), row['output']
        bound = [r for r in original if r['index'] != 255]
        assert bound and all(r['index'] == 0 for r in bound), row['output']
        for binding in bound:
            current_row = next(r for r in current if identity(r) == identity(binding))
            assert current_row['index'] == 65535, (row['output'], current_row)
        table.append({'name': row['mainAssetName'].lower(), 'renderers': bound})
        evidence.append({'bundle': row['output'], 'original_sha256': hashlib.sha256(source.read_bytes()).hexdigest(),
                         'rebuilt_sha256': hashlib.sha256(rebuilt.read_bytes()).hexdigest(),
                         'renderer_count': len(original), 'lost_lightmap_bindings': len(bound),
                         'hierarchy_verified': True})
    assert len(table) == 7
    table.sort(key=lambda item: item['name'])
    output = ROOT / 'Assets/Resources/MigrationBattleLightmaps.json'
    output.write_text(json.dumps({'maps': table}, indent=2) + '\n')
    report = {'table': str(output.relative_to(ROOT)), 'maps': len(table),
              'binding_count': sum(len(m['renderers']) for m in table), 'rows': evidence,
              'runtime_visual_verification': 'pending'}
    (ROOT / 'Migration/battle-lightmap-binding-recovery.json').write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps({'maps': len(table), 'bindings': report['binding_count'], 'hierarchies_verified': True}))


if __name__ == '__main__':
    main()
