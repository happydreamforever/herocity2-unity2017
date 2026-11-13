"""Recover previously identified GUIDs from original packages into unique paths."""
import hashlib
import json
import tarfile
from pathlib import Path
import UnityPy
import yaml
from convert_legacy_metadata import convert

root = Path(__file__).resolve().parents[1]
candidates = json.loads((root / 'Verification/missing-guid-package-search.json').read_text())
recovered = []
seen = set()
for row in candidates:
    guid = row['guid']
    if guid in seen:
        continue
    seen.add(guid)
    name = Path(row['pathname'].splitlines()[0].replace('\\', '/')).name
    dest = root / 'Assets/MigrationRecovered' / guid / name
    if dest.exists():
        raise SystemExit('Recovery destination already exists: ' + str(dest))
    with tarfile.open(row['package']) as tf:
        prefix = row['member'].rsplit('/', 1)[0]
        asset = tf.extractfile(prefix + '/asset').read()
        members = set(tf.getnames())
        meta_name = prefix + ('/asset.meta' if prefix + '/asset.meta' in members else '/metaData')
        raw = tf.extractfile(meta_name).read()
    env = UnityPy.load(raw)
    mt = next(o.read_typetree() for o in env.objects if o.type.name == 'AssetMetaData')
    actual = ''.join(f'{mt["guid"][f"data[{i}]"]:08x}'[::-1] for i in range(4))
    assert actual == guid, (actual, guid)
    obj = next(o for o in env.objects if o.type.name.endswith('Importer'))
    importer, settings = convert(obj.type.name, obj.read_typetree())
    dest.parent.mkdir(parents=True, exist_ok=True)
    dest.write_bytes(asset)
    dest.with_name(dest.name + '.meta').write_text(yaml.safe_dump(
        {'fileFormatVersion': 2, 'guid': guid, importer: settings}, sort_keys=False, allow_unicode=True))
    recovered.append({'asset': str(dest.relative_to(root)), 'guid': guid,
                      'package': row['package'], 'original_path': row['pathname'].splitlines()[0],
                      'sha256': hashlib.sha256(asset).hexdigest()})
(root / 'Migration/recovered-dependencies.json').write_text(json.dumps({'rows': recovered}, indent=2) + '\n')
p = root / 'Verification/import-audit-input.json'
data = json.loads(p.read_text())
data['rows'].extend({'asset': r['asset'], 'guid': r['guid']} for r in recovered)
p.write_text(json.dumps(data, indent=2) + '\n')
print('Recovered', len(recovered), 'dependencies; native verification still required')
