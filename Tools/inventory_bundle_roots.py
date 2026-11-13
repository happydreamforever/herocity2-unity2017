"""Record the original main-object contract before rebuilding any bundle."""
import argparse
import hashlib
import json
from pathlib import Path
import UnityPy

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--original-streaming-assets', type=Path, required=True)
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
path = root / 'Migration/bundles.json'
manifest = json.loads(path.read_text())
for row in manifest['rows']:
    source = args.original_streaming_assets / row['output']
    env = UnityPy.load(str(source))
    bundle = next(o for o in env.objects if o.type.name == 'AssetBundle')
    data = bundle.read_typetree()
    pointer = data['m_MainAsset']['asset']
    assert pointer['m_FileID'] == 0
    main = bundle.assets_file.objects.get(pointer['m_PathID'])
    row['mainAssetIsNull'] = main is None
    row['mainAssetName'] = main.read_typetree().get('m_Name', '') if main else ''
    row['mainAssetType'] = main.type.name if main else ''
    # An AssetBundle wrapper alone is the precise empty legacy case.
    row['legacyEmpty'] = main is None and len(env.objects) == 1 and not data.get('m_Container')
    row['legacySha256'] = hashlib.sha256(source.read_bytes()).hexdigest()
path.write_text(json.dumps(manifest, indent=2) + '\n')
print('Inventoried', len(manifest['rows']), 'main-object contracts;',
      sum(r['mainAssetIsNull'] for r in manifest['rows']), 'null roots;',
      sum(r['legacyEmpty'] for r in manifest['rows']), 'empty bundles')
