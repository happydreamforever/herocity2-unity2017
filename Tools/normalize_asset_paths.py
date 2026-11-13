"""Merge case-only folders and retain distinct colliding assets under unique names.

Unity compares asset paths without case even on Linux. All moved assets retain
their own .meta GUID. No distinct asset is overwritten; redundant folder metadata
is archived outside Assets. Run only with the editor closed.
"""
import collections
import json
import re
import shutil
from pathlib import Path

root = Path(__file__).resolve().parents[1]
assets = root / 'Assets'
original = root.parent / 'coh2/extracted/full/Client'
original_paths = {str(p.relative_to(original)) for p in (original / 'Assets').rglob('*') if '.svn' not in p.parts}
directories = [assets] + sorted((p for p in assets.rglob('*') if p.is_dir()), key=lambda p: len(p.parts))
groups = collections.defaultdict(list)
for path in directories:
    groups[str(path.relative_to(root)).casefold()].append(path)
canonical = {str(assets.relative_to(root)).casefold(): Path('Assets')}
for key, group in sorted(groups.items(), key=lambda pair: len(Path(pair[0]).parts)):
    chosen = min(group, key=lambda p: (str(p.relative_to(root)) not in original_paths, str(p)))
    relative = chosen.relative_to(root)
    if relative == Path('Assets'):
        continue
    canonical[key] = canonical[str(relative.parent).casefold()] / chosen.name

moves, folders = {}, []
archive = root / 'Migration/case-alias-metadata'
files = [p for p in assets.rglob('*') if p.is_file() and p.suffix != '.meta']
files.sort(key=lambda p: (p.relative_to(root).parent != canonical[str(p.relative_to(root).parent).casefold()], str(p)))
for path in files:
    relative = path.relative_to(root)
    dest = root / canonical[str(relative.parent).casefold()] / path.name
    # Include filename case: a differently cased sibling is also a collision.
    siblings = [p for p in dest.parent.iterdir() if p.is_file() and p.name.casefold() == dest.name.casefold()] if dest.parent.exists() else []
    other = next((p for p in siblings if p != path), None)
    if path == dest and other:
        winner = min(siblings, key=lambda p: (str(p.relative_to(root)) not in original_paths, str(p)))
        if path == winner:
            continue
    if other:
        meta = path.with_name(path.name + '.meta')
        match = re.search(r'^guid: ([0-9a-f]{32})', meta.read_text(), re.M)
        if not match:
            raise SystemExit('Metadata conversion must finish first: ' + str(meta))
        dest = dest.with_name(dest.stem + '_legacy_' + match[1][:8] + dest.suffix)
        if dest.exists():
            raise SystemExit('Unique destination already exists: ' + str(dest))
    if path == dest:
        continue
    dest.parent.mkdir(parents=True, exist_ok=True)
    shutil.move(str(path), str(dest))
    meta = path.with_name(path.name + '.meta')
    if meta.exists():
        shutil.move(str(meta), str(dest.with_name(dest.name + '.meta')))
    moves[str(relative)] = str(dest.relative_to(root))

for path in sorted(directories, key=lambda p: len(p.parts), reverse=True):
    relative = path.relative_to(root)
    dest = root / canonical[str(relative).casefold()]
    if path == dest:
        continue
    meta = path.with_name(path.name + '.meta')
    target_meta = dest.with_name(dest.name + '.meta')
    if meta.exists():
        if target_meta.exists():
            backup = archive / meta.relative_to(root)
            backup.parent.mkdir(parents=True, exist_ok=True)
            shutil.move(str(meta), str(backup))
        else:
            target_meta.parent.mkdir(parents=True, exist_ok=True)
            shutil.move(str(meta), str(target_meta))
    if path.exists():
        path.rmdir()  # Refuse to hide unexpected remaining files.
    folders.append({'from': str(relative), 'to': str(dest.relative_to(root))})

for name in ['bundles.json', 'source-imports.json']:
    p = root / 'Migration' / name
    def remap(value):
        if isinstance(value, str):
            return moves.get(value, value)
        if isinstance(value, list):
            return [remap(x) for x in value]
        if isinstance(value, dict):
            return {k: remap(v) for k, v in value.items()}
        return value
    p.write_text(json.dumps(remap(json.loads(p.read_text())), indent=2) + '\n')
report = root / 'Migration/path-normalization.json'
prior = json.loads(report.read_text()) if report.exists() else {'assets': {}, 'folders': []}
prior['assets'].update(moves)
prior['folders'].extend(folders)
report.write_text(json.dumps(prior, indent=2) + '\n')
print('Moved assets:', len(moves), 'merged folder aliases:', len(folders))
