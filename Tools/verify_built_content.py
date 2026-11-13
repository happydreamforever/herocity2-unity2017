"""Independently verify installed Unity 2017 bundles and the updater catalog."""
import argparse
import hashlib
import json
from pathlib import Path
import xml.etree.ElementTree as ET


def verify(project, content, target):
    rows = json.loads((project / 'Migration/bundles.json').read_text())['rows']
    build = json.loads((project / ('Verification/bundle-build-' + target + '.json')).read_text())
    errors = []
    checks = {row['output']: row for row in build.get('bundles', [])}
    expected = {row['output'] for row in rows}
    if build.get('target') != target or not build.get('installed') or build.get('errors'):
        errors.append('The target build report does not record a successful installed rebuild.')
    if set(checks) != expected or len(build.get('bundles', [])) != len(rows):
        errors.append('Build verification does not cover the complete manifest exactly once.')
    for output in sorted(expected):
        path = content / output
        if not path.is_file():
            errors.append('Missing exact bundle filename: ' + output)
            continue
        raw = path.read_bytes()
        if raw.split(b'\0', 1)[0] != b'UnityFS':
            errors.append('Output is not a rebuilt UnityFS bundle: ' + output)
        check = checks.get(output, {})
        if hashlib.sha256(raw).hexdigest() != check.get('sha256'):
            errors.append('Installed SHA-256 differs from verified build: ' + output)
        if check.get('dependencyCount') != 0:
            errors.append('Output requires another bundle: ' + output)
    actual = {str(p.relative_to(content)) for p in content.rglob('*')
              if p.is_file() and p.suffix.casefold() in ('.assetbundle', '.ab')}
    for output in sorted(actual - expected):
        errors.append('Unexpected bundle retained in installed content: ' + output)
    catalog = ET.parse(content / 'ResVersion.xml').getroot()
    catalog_files = set()
    catalog_identities = set()
    entries = catalog.findall('VersionAsset')
    for entry in entries:
        output = entry.get('File', '')
        if output not in expected:
            errors.append('Catalog does not name an exact rebuilt output: ' + output)
            continue
        identity = (entry.get('Path', ''), entry.get('ID', ''))
        if identity in catalog_identities or output in catalog_files:
            errors.append('Duplicate catalog identity or output: ' + output)
        catalog_identities.add(identity)
        catalog_files.add(output)
        path = content / output
        if not path.is_file():
            continue
        raw = path.read_bytes()
        digest = hashlib.md5(hashlib.md5(raw).digest()).digest()
        # The original protocol emits uppercase hexadecimal without zero padding.
        if entry.get('Md5') != ''.join(format(byte, 'X') for byte in digest):
            errors.append('Catalog double-MD5 mismatch: ' + output)
        if entry.get('Size') != str((len(raw) + 1023) // 1024):
            errors.append('Catalog kilobyte size mismatch: ' + output)
    if len(entries) != build.get('resourceCatalogEntries'):
        errors.append('Catalog entry count differs from installed build report.')
    if catalog.get('Version') != build.get('resourceCatalogVersion'):
        errors.append('Catalog version differs from installed build report.')
    return {'target': target, 'content': str(content), 'bundles_checked': len(expected),
            'catalog_entries_checked': len(entries), 'catalog_version': catalog.get('Version'),
            'errors': errors, 'passed': not errors}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--target', required=True)
    parser.add_argument('--content', type=Path, help='Defaults to project StreamingAssets; can also check a built player.')
    parser.add_argument('--report', type=Path)
    args = parser.parse_args()
    project = Path(__file__).resolve().parents[1]
    content = (args.content or project / 'Assets/StreamingAssets').resolve()
    result = verify(project, content, args.target)
    if args.report:
        args.report.write_text(json.dumps(result, indent=2) + '\n')
    print(json.dumps(result, indent=2))
    raise SystemExit(0 if result['passed'] else 1)


if __name__ == '__main__':
    main()
