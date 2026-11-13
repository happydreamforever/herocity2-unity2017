"""Read-only check that first-run cached catalog/bundles match a verified player."""
import argparse
import hashlib
import json
from pathlib import Path
import xml.etree.ElementTree as ET


def catalog(root):
    xml = ET.parse(root / 'ResVersion.xml').getroot()
    entries = {}
    for row in xml.findall('VersionAsset'):
        identity = (row.get('Path'), row.get('ID'))
        if identity in entries:
            raise ValueError('Duplicate catalog identity: ' + str(identity))
        entries[identity] = dict(row.attrib)
    return xml.get('Version'), entries


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--cache', type=Path, required=True)
    parser.add_argument('--player-content', type=Path, required=True)
    parser.add_argument('--report', type=Path, required=True)
    args = parser.parse_args()
    cached_version, cached = catalog(args.cache)
    source_version, source = catalog(args.player_content)
    errors = []
    matched = 0
    if cached_version != source_version:
        errors.append('Cached catalog version does not match the player.')
    if set(cached) != set(source):
        errors.append('Cached catalog identities do not match the player.')
    for identity, entry in source.items():
        if cached.get(identity) != entry:
            errors.append('Cached catalog fields differ: ' + str(identity))
        relative = Path(entry.get('File', ''))
        if not entry.get('File') or relative.is_absolute() or '..' in relative.parts:
            errors.append('Unsafe/missing exact catalog filename: ' + str(identity))
            continue
        path = args.cache / relative
        if not path.is_file():
            errors.append('Cached bundle missing: ' + str(relative))
            continue
        raw = path.read_bytes()
        if hashlib.sha256(raw).digest() != hashlib.sha256((args.player_content / relative).read_bytes()).digest():
            errors.append('Cached bundle differs from the player: ' + str(relative))
            continue
        digest = hashlib.md5(hashlib.md5(raw).digest()).digest()
        if ''.join(format(byte, 'X') for byte in digest) != entry['Md5']:
            errors.append('Cached protocol checksum mismatch: ' + str(relative))
            continue
        matched += 1
    report = {'cache': str(args.cache.resolve()), 'player_content': str(args.player_content.resolve()),
              'catalog_version': cached_version, 'catalog_entries': len(source),
              'matching_cached_bundles': matched, 'errors': errors, 'passed': not errors}
    args.report.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps(report, indent=2))
    return 0 if report['passed'] else 1


if __name__ == '__main__':
    raise SystemExit(main())
