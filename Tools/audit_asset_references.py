"""Audit text asset GUIDs and optionally recover exact, unambiguous source files.

This scans all YAML, including source prefabs outside the package import list.
Binary/native subasset references still require the Unity editor audit.
Recovery refuses conflicting versions and never imports new scripts implicitly.
"""
import argparse
import hashlib
import json
import re
import tarfile
from collections import defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
GUID = re.compile(rb'guid: ([0-9a-f]{32})')


def sha(data):
    return hashlib.sha256(data).hexdigest()


def scan():
    guids, references, missing = {}, {}, defaultdict(list)
    for meta in (ROOT / 'Assets').rglob('*.meta'):
        match = re.search(rb'^guid: ([0-9a-f]{32})', meta.read_bytes(), re.M)
        if match:
            guids[match[1].decode()] = str(meta.relative_to(ROOT))[:-5]
    for asset in (ROOT / 'Assets').rglob('*'):
        if not asset.is_file() or asset.suffix == '.meta' or 'StreamingAssets' in asset.parts:
            continue
        with asset.open('rb') as stream:
            if not stream.read(10).startswith(b'%YAML'):
                continue
        path = str(asset.relative_to(ROOT))
        refs = sorted({g.decode() for g in GUID.findall(asset.read_bytes())
                       if not g.startswith(b'0000000000000000')})
        references[path] = refs
        for guid in refs:
            if guid not in guids:
                missing[guid].append(path)
    manifest = json.loads((ROOT / 'Migration/bundles.json').read_text())
    roots = {p for row in manifest['rows'] for p in row['sources']}
    roots.update(str(p.relative_to(ROOT)) for p in (ROOT / 'Assets').rglob('*')
                 if p.is_file() and 'Resources' in p.parts and p.suffix != '.meta')
    scenes = (ROOT / 'ProjectSettings/EditorBuildSettings.asset').read_text()
    roots.update(re.findall(r'enabled: 1\s+path: (.+)', scenes))
    visited, pending = set(), list(roots)
    while pending:
        path = pending.pop()
        if path in visited:
            continue
        visited.add(path)
        pending.extend(guids[g] for g in references.get(path, []) if g in guids)
    # Asset-level traversal follows editor prefab correspondence and whole FBX
    # files. Native object traversal distinguishes unused prototype materials
    # from the objects actually serialized into scenes/bundles/Resources.
    usage_path = ROOT / 'Verification/material-runtime-usage.json'
    usage = json.loads(usage_path.read_text()) if usage_path.exists() else {}
    scope_valid = usage.get('runtimeObjectScopeAudited') and not usage.get('errors') and usage.get('sceneCount') == len(re.findall(r'enabled: 1\s+path: (.+)', scenes))
    runtime_materials = set(usage.get('runtimeMaterials', []))
    excluded_materials = {}
    required = {}
    for guid, paths in missing.items():
        relevant = []
        for path in paths:
            if path not in visited: continue
            if scope_valid and path.endswith('.mat') and path not in runtime_materials:
                excluded_materials[path] = 'Absent from native runtime object graph; retained in complete missing-GUID inventory'
            else: relevant.append(path)
        if relevant: required[guid] = relevant
    return {'yaml_files': len(references), 'roots': len(roots), 'reachable_assets': len(visited),
            'missing_guids': dict(sorted(missing.items())), 'required_missing_guids': dict(sorted(required.items())),
            'material_runtime_scope_verified': bool(scope_valid), 'excluded_prototype_materials': excluded_materials,
            'binary_and_subasset_audit_complete': False}


def recover(source_root, report):
    from convert_legacy_metadata import convert
    import UnityPy
    import yaml

    needed = set(report['missing_guids'])
    candidates = defaultdict(list)
    for meta in sorted(source_root.rglob('*.meta')):
        asset = meta.with_suffix('')
        if not asset.is_file():
            continue
        raw = meta.read_bytes()
        match = re.search(rb'^guid: ([0-9a-f]{32})', raw, re.M)
        if match and match[1].decode() in needed:
            candidates[match[1].decode()].append((asset.read_bytes(), raw, str(asset), asset.name))
    # Only decompress packages when a direct source did not resolve the GUID.
    package_index = json.loads((ROOT / 'Verification/dependency-package-candidates.json').read_text())
    for guid in needed - candidates.keys():
        for row in package_index.get(guid, []):
            name = Path(row['path'].splitlines()[0].replace('\\', '/')).name
            if Path(name).suffix.lower() in ('.cs', '.js', '.boo', '.dll'):
                continue
            with tarfile.open(row['package']) as tf:
                prefix = row['prefix']
                names = set(tf.getnames())
                meta_name = prefix + ('/asset.meta' if prefix + '/asset.meta' in names else '/metaData')
                raw = tf.extractfile(meta_name).read()
                if b'\0' in raw[:40]:
                    env = UnityPy.load(raw)
                    data = next(o.read_typetree() for o in env.objects if o.type.name == 'AssetMetaData')
                    actual = ''.join(f'{data["guid"][f"data[{i}]"]:08x}'[::-1] for i in range(4))
                    assert actual == guid
                    obj = next(o for o in env.objects if o.type.name.endswith('Importer'))
                    importer, settings = convert(obj.type.name, obj.read_typetree())
                    raw = yaml.safe_dump({'fileFormatVersion': 2, 'guid': guid, importer: settings},
                                         sort_keys=False, allow_unicode=True).encode()
                candidates[guid].append((tf.extractfile(prefix + '/asset').read(), raw,
                                         row['package'] + ':' + prefix, name))
    provenance_path = ROOT / 'Migration/reference-recovery.json'
    provenance = json.loads(provenance_path.read_text()) if provenance_path.exists() else {'rows': []}
    rejected, added = [], []
    for guid, versions in sorted(candidates.items()):
        if len({(sha(a), sha(m)) for a, m, _, _ in versions}) != 1:
            rejected.append({'guid': guid, 'reason': 'Different source or metadata versions'})
            continue
        data, metadata, source, name = versions[0]
        if Path(name).suffix.lower() in ('.cs', '.js', '.boo', '.dll'):
            rejected.append({'guid': guid, 'reason': 'Script needs explicit identity/API review'})
            continue
        dest = ROOT / 'Assets/MigrationDependencies' / guid / name
        assert not dest.exists(), dest
        assert re.search(rb'^guid: ' + guid.encode() + rb'\b', metadata, re.M)
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_bytes(data)
        dest.with_name(dest.name + '.meta').write_bytes(metadata)
        added.append({'guid': guid, 'asset': str(dest.relative_to(ROOT)), 'source': source,
                      'equivalent_sources': len(versions), 'sha256': sha(data), 'metadata_sha256': sha(metadata)})
    provenance['rows'].extend(added)
    provenance['rejected'] = rejected
    provenance_path.write_text(json.dumps(provenance, indent=2) + '\n')
    audit_path = ROOT / 'Verification/import-audit-input.json'
    audit = json.loads(audit_path.read_text())
    audit['rows'].extend({'asset': row['asset'], 'guid': row['guid']} for row in added)
    audit_path.write_text(json.dumps(audit, indent=2) + '\n')
    return len(added)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--recover-from', type=Path)
    args = parser.parse_args()
    report = scan()
    if args.recover_from:
        added = recover(args.recover_from, report)
        print('Recovered exact source/metadata pairs:', added)
        report = scan()
    (ROOT / 'Verification/asset-reference-audit.json').write_text(json.dumps(report, indent=2) + '\n')
    imports = ROOT / 'Migration/source-imports.json'
    data = json.loads(imports.read_text())
    data['unresolved_guids'] = sorted(report['required_missing_guids'])
    data['full_dependency_audit_complete'] = False
    imports.write_text(json.dumps(data, indent=2) + '\n')
    print('Missing GUIDs:', len(report['missing_guids']),
          '; reachable from bundles/scenes/Resources:', len(report['required_missing_guids']))


if __name__ == '__main__':
    main()
