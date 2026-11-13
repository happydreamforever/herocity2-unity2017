"""Compare source root component classes with original shipped bundle objects."""
import gc
import json
from pathlib import Path
import re
import UnityPy
import yaml

ROOT = Path(__file__).resolve().parents[1]


def yaml_objects(path):
    text = path.read_text(errors='replace')
    objects = {}
    for chunk in re.split(r'(?=^--- !u!)', text, flags=re.M):
        match = re.match(r'--- !u!(\d+) &(-?\d+).*\n', chunk)
        if match:
            kind = int(match[1])
            body = chunk[match.end():]
            # Only ownership and script identities are needed. Parsing meshes,
            # texture blobs and thousands of atlas sprite fields wastes memory
            # and CPU without strengthening this component-identity check.
            if kind in (1, 1001):
                data = next(iter(yaml.safe_load(body).values()))
            elif kind == 114:
                script = re.search(r'^\s+m_Script: (.+)$', body, re.M)
                data = {'m_Script': yaml.safe_load(script[1]) if script else {}}
            elif kind == 115:
                name = re.search(r'^\s+m_ClassName: (.+)$', body, re.M)
                data = {'m_ClassName': yaml.safe_load(name[1]) if name else '<unresolved-script>'}
            else:
                data = {}
            objects[int(match[2])] = (kind, data)
    return objects


def source_root(path, scripts):
    objects = yaml_objects(path)
    if not objects:
        return None
    rootid = None
    for kind, data in objects.values():
        if kind == 1001:
            rootid = data.get('m_RootGameObject', {}).get('fileID')
    if rootid is None:
        meta = Path(str(path) + '.meta').read_text()
        match = re.search(r'mainObjectFileID: (-?\d+)', meta)
        if match:
            rootid = int(match[1])
    if rootid not in objects or objects[rootid][0] != 1:
        return None
    data = objects[rootid][1]
    components = []
    for item in data['m_Component']:
        ref = next(iter(item.values()))
        kind, component = objects[ref['fileID']]
        if kind == 114:
            script = component.get('m_Script', {})
            if not script.get('fileID'):
                continue
            if script.get('guid'):
                components.append(scripts.get(script['guid'], '<unresolved-script>'))
            elif script['fileID'] in objects and objects[script['fileID']][0] == 115:
                components.append(objects[script['fileID']][1]['m_ClassName'])
            else:
                components.append('<unresolved-script>')
        else:
            components.append(UnityPy.enums.ClassIDType(kind).name)
    return {'name': str(data['m_Name']), 'components': sorted(components), 'layer': data['m_Layer']}


def original_root(file, obj):
    data = obj.read_typetree()
    components = []
    for pair in data['m_Component']:
        ref = pair[1] if isinstance(pair, (tuple, list)) else pair['component']
        component = file.objects[ref['m_PathID']]
        kind = component.type.name
        if kind == 'MonoBehaviour':
            pointer = component.read_typetree()['m_Script']
            if not pointer['m_PathID']:
                continue
            if pointer['m_FileID'] != 0:
                kind = '<external-script>'
            else:
                kind = file.objects[pointer['m_PathID']].read_typetree()['m_ClassName']
        components.append(kind)
    return {'name': data['m_Name'], 'components': sorted(components), 'layer': data['m_Layer']}


def main():
    scripts = {}
    for path in (ROOT / 'Assets').rglob('*.cs.meta'):
        match = re.search(r'^guid: (\w+)', path.read_text(), re.M)
        if match:
            source = Path(str(path)[:-5])
            classes = re.findall(r'\bclass\s+(\w+)', source.read_text(errors='replace'))
            scripts[match[1]] = source.stem if source.stem in classes else classes[0] if classes else source.stem
    original = ROOT.parent / 'coh2/extracted/full/Client/Assets/StreamingAssets'
    rows = []
    source_cache = {}
    errors = []
    for row in json.loads((ROOT / 'Migration/bundles.json').read_text())['rows']:
        if rows and len(rows) % 50 == 0:
            print('Root contracts checked:', len(rows), flush=True)
        sources = []
        for source in row['sources']:
            path = ROOT / source
            if path.suffix not in ('.prefab', '.asset'):
                continue
            try:
                if source not in source_cache:
                    source_cache[source] = source_root(path, scripts)
                current = source_cache[source]
                if current:
                    sources.append((source, current))
            except Exception as error:
                errors.append({'source': source, 'error': str(error)})
        if not sources:
            continue
        env = UnityPy.load(str(original / row['output']))
        bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
        data = bundle.read_typetree()
        file = bundle.assets_file
        mainid = data['m_MainAsset']['asset']['m_PathID']
        for source, current in sources:
            if len(sources) == 1 and row.get('mainAssetType') == 'GameObject' and mainid:
                targets = [file.objects[mainid]]
            else:
                ids = {v['asset']['m_PathID'] for key, v in data['m_Container']
                       if v['asset']['m_FileID'] == 0 and v['asset']['m_PathID'] in file.objects
                       and file.objects[v['asset']['m_PathID']].type.name == 'GameObject'
                       and file.objects[v['asset']['m_PathID']].read_typetree()['m_Name'].casefold() == current['name'].casefold()}
                targets = [file.objects[i] for i in ids]
            expected = [original_root(file, target) for target in targets]
            matches = [e for e in expected if e['components'] == current['components']]
            runtime_name = current['name']
            # The reviewed build pipeline intentionally renames case-only
            # single-prefab aliases to their original main-object names.
            # Multi-root lookup dictionaries require each exact shipped name.
            if (len(row['sources']) == 1 and row.get('mainAssetType') == 'GameObject'
                    and source.endswith('.prefab')
                    and current['name'].casefold() == row['mainAssetName'].casefold()):
                runtime_name = row['mainAssetName']
            rows.append({'bundle': row['output'], 'source': source, 'actual': current,
                         'original_candidates': expected, 'component_contract_matches': bool(matches),
                         'staged_runtime_name': runtime_name,
                         'runtime_name_matches': any(e['name'] == runtime_name for e in matches)})
        del env
        gc.collect()
    report = {'rows': rows, 'errors': errors,
              'component_mismatches': sum(not r['component_contract_matches'] for r in rows),
              'runtime_name_mismatches': sum(not r['runtime_name_matches'] for r in rows)}
    (ROOT / 'Verification/bundle-component-contracts.json').write_text(json.dumps(report, indent=2) + '\n')
    print('Root contracts', len(rows), 'mismatches', report['component_mismatches'], 'parse errors', len(errors))
    print('Case-sensitive runtime root-name mismatches:', report['runtime_name_mismatches'])
    for row in rows:
        if not row['component_contract_matches']:
            print(row['bundle'], row['source'], row['actual']['components'],
                  [r['components'] for r in row['original_candidates']])


if __name__ == '__main__':
    main()
