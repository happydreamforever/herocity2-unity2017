"""Restore source identities and archive duplicate package versions before import.

The original client wins, then materialized source inputs, then recovered package
paths. Differing variants remain recorded for fidelity review; they are not
silently declared equivalent. Every displaced file is retained outside Assets.
"""
import collections
import hashlib
import json
import re
import shutil
import tarfile
from pathlib import Path

root = Path(__file__).resolve().parents[1]
original = root.parent / 'coh2/extracted/full/Client'
mapping = json.loads((root / 'Migration/path-normalization.json').read_text())['assets']
expected = {}
baseline = root.parent.parent / 'migration-backups/2026-11-02-baseline/metadata-and-migration-code.tar.gz'
with tarfile.open(baseline) as tf:
    for member in tf.getmembers():
        if member.isfile() and member.name.startswith('Assets/') and member.name.endswith('.meta'):
            raw = tf.extractfile(member).read()
            match = re.search(rb'^guid: ([a-f0-9]{32})', raw, re.M)
            if match:
                path = member.name[:-5]
                expected[mapping.get(path, path)] = match[1].decode()
converted = json.loads((root / 'Migration/metadata-conversion.json').read_text())['rows']
for row in converted:
    expected[mapping.get(row['asset'], row['asset'])] = row['guid']
groups = collections.defaultdict(list)
for meta in (root / 'Assets').rglob('*.meta'):
    asset = str(meta.relative_to(root))[:-5]
    text = meta.read_text()
    match = re.search(r'^guid: ([a-f0-9]{32})', text, re.M)
    if not match:
        raise SystemExit('Missing text GUID: ' + str(meta))
    guid = expected.get(asset, match[1])
    if guid != match[1]:
        meta.write_text(text[:match.start(1)] + guid + text[match.end(1):])
    groups[guid].append(asset)

aliases, collisions = {}, []
archive = root / 'Migration/duplicate-asset-versions'
for guid, paths in sorted(groups.items()):
    if len(paths) < 2:
        continue
    winner = min(paths, key=lambda p: (not (original / p).exists(),
                 not p.startswith('Assets/MigrationSources/'), len(p), p))
    wp = root / winner
    if not wp.is_file():
        raise SystemExit('Unexpected duplicate directory GUID: ' + str(paths))
    whash = hashlib.sha256(wp.read_bytes()).hexdigest()
    row = {'guid': guid, 'canonical': winner, 'versions': []}
    for path in paths:
        if path == winner:
            continue
        source = root / path
        digest = hashlib.sha256(source.read_bytes()).hexdigest()
        dest = archive / path
        dest.parent.mkdir(parents=True, exist_ok=True)
        if dest.exists():
            raise SystemExit('Archive destination exists: ' + str(dest))
        shutil.move(str(source), str(dest))
        shutil.move(str(source) + '.meta', str(dest) + '.meta')
        aliases[path] = winner
        row['versions'].append({'path': path, 'sha256': digest, 'identical_bytes': digest == whash})
    collisions.append(row)

def remap(v):
    if isinstance(v, str): return aliases.get(v, v)
    if isinstance(v, list): return [remap(x) for x in v]
    if isinstance(v, dict): return {k: remap(x) for k, x in v.items()}
    return v
for name in ['Migration/bundles.json', 'Migration/source-imports.json', 'Verification/import-audit-input.json']:
    p = root / name
    p.write_text(json.dumps(remap(json.loads(p.read_text())), indent=2) + '\n')
(root / 'Migration/guid-reconciliation.json').write_text(json.dumps({
    'aliases': aliases, 'groups': collisions,
    'variant_fidelity_review_complete': False}, indent=2) + '\n')
print('Reconciled groups:', len(collisions), 'archived versions:', len(aliases))
