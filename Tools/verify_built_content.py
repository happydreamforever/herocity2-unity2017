"""Verify target bundles/catalog in an installed tree, Android APK or Gradle export."""
import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
import xml.etree.ElementTree as ET
import zipfile


class ContentTree:
    """Read content without extracting an APK or changing a project."""
    def __init__(self, path):
        self.path = Path(path)
        self.archive = None
        self.duplicates = []
        if self.path.is_file():
            self.archive = zipfile.ZipFile(self.path)
            prefix = 'assets/'
            names = [n[len(prefix):] for n in self.archive.namelist()
                     if n.startswith(prefix) and not n.endswith('/')]
            self.duplicates = [name for name, count in Counter(names).items() if count > 1]
            self.files = set(names)
            self.root = None
        else:
            # Unity 2017 Gradle exports use src/main/assets; legacy/internal
            # project exports can use assets directly. Also accept the content root.
            candidates = [self.path, self.path / 'src/main/assets', self.path / 'assets']
            # Unity 2017 appends productName beneath the requested export path.
            # Search only direct project children, not Gradle build caches.
            for child in self.path.iterdir():
                if child.is_dir() and (child / 'build.gradle').is_file():
                    candidates.extend([child / 'src/main/assets', child / 'assets'])
            self.root = next((p for p in candidates if (p / 'ResVersion.xml').is_file()), self.path)
            self.files = {p.relative_to(self.root).as_posix() for p in self.root.rglob('*') if p.is_file()}

    def read(self, name):
        if name not in self.files:
            raise FileNotFoundError(name)
        return self.archive.read('assets/' + name) if self.archive else (self.root / name).read_bytes()

    def close(self):
        if self.archive:
            self.archive.close()


def verify(project, content, target):
    project, content = Path(project), Path(content)
    errors = []
    result = {'target': target, 'content': str(content), 'bundles_checked': 0,
              'catalog_entries_checked': 0, 'catalog_version': None, 'errors': errors, 'passed': False}
    tree = None
    try:
        rows = json.loads((project / 'Migration/bundles.json').read_text())['rows']
        build = json.loads((project / ('Verification/bundle-build-' + target + '.json')).read_text())
        checks = {row['output']: row for row in build.get('bundles', [])}
        expected = {row['output'] for row in rows}
        if len(expected) != len(rows):
            errors.append('Bundle manifest contains duplicate outputs.')
        if build.get('target') != target or not build.get('installed') or build.get('errors'):
            errors.append('The target build report does not record a successful installed rebuild.')
        if set(checks) != expected or len(build.get('bundles', [])) != len(rows):
            errors.append('Build verification does not cover the complete manifest exactly once.')
        tree = ContentTree(content)
        errors.extend('Duplicate packaged content filename: ' + name for name in sorted(tree.duplicates))
        digests = {}
        for output in sorted(expected):
            if output not in tree.files:
                errors.append('Missing exact bundle filename: ' + output)
                continue
            raw = tree.read(output)
            if raw.split(b'\0', 1)[0] != b'UnityFS':
                errors.append('Output is not a rebuilt UnityFS bundle: ' + output)
            check = checks.get(output, {})
            if hashlib.sha256(raw).hexdigest() != check.get('sha256'):
                errors.append('Installed SHA-256 differs from verified build: ' + output)
            if check.get('dependencyCount') != 0:
                errors.append('Output requires another bundle: ' + output)
            checksum = hashlib.md5(hashlib.md5(raw).digest()).digest()
            digests[output] = (''.join(format(byte, 'X') for byte in checksum), str((len(raw) + 1023) // 1024))
            result['bundles_checked'] += 1
        actual = {name for name in tree.files if Path(name).suffix.casefold() in ('.assetbundle', '.ab')}
        errors.extend('Unexpected bundle retained in installed content: ' + output for output in sorted(actual - expected))
        catalog = ET.fromstring(tree.read('ResVersion.xml'))
        catalog_files, catalog_identities = set(), set()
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
            if output not in digests:
                continue
            checksum, size = digests[output]
            # Preserve the original uppercase double-MD5 protocol without zero padding.
            if entry.get('Md5') != checksum:
                errors.append('Catalog double-MD5 mismatch: ' + output)
            if entry.get('Size') != size:
                errors.append('Catalog kilobyte size mismatch: ' + output)
        if len(entries) != build.get('resourceCatalogEntries'):
            errors.append('Catalog entry count differs from installed build report.')
        if catalog.get('Version') != build.get('resourceCatalogVersion'):
            errors.append('Catalog version differs from installed build report.')
        result.update(catalog_entries_checked=len(entries), catalog_version=catalog.get('Version'))
    except (OSError, ValueError, KeyError, ET.ParseError, zipfile.BadZipFile) as exc:
        errors.append(type(exc).__name__ + ': ' + str(exc))
    finally:
        if tree:
            tree.close()
    result['passed'] = not errors
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--target', required=True)
    source = parser.add_mutually_exclusive_group()
    source.add_argument('--content', type=Path, help='Installed content root or exported Gradle project directory.')
    source.add_argument('--artifact', type=Path, help='Android APK or exported Gradle project; reads packaged assets without extracting.')
    parser.add_argument('--report', type=Path)
    args = parser.parse_args()
    project = Path(__file__).resolve().parents[1]
    default = 'Builds/Android/Content/StreamingAssets' if args.target == 'Android' else 'Assets/StreamingAssets'
    content = (args.artifact or args.content or project / default).resolve()
    result = verify(project, content, args.target)
    if args.report:
        args.report.parent.mkdir(parents=True, exist_ok=True)
        args.report.write_text(json.dumps(result, indent=2) + '\n')
    print(json.dumps(result, indent=2))
    raise SystemExit(0 if result['passed'] else 1)


if __name__ == '__main__':
    main()
