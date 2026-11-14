"""Apply reviewed English game/map XML text without changing IDs or schemas.

Read mappings from Localization/en/game-data.json and game-comments.json.
Original Chinese strings remain dictionary keys for server text fallback.
"""
import argparse
from collections import Counter
import hashlib
import html
import json
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
CJK = re.compile(r'[\u3400-\u9fff]')
ATTR = re.compile(r'(?P<head>\s[\w:-]+\s*=\s*)(?P<quote>[\"\x27])(?P<value>.*?)(?P=quote)', re.S)
COMMENTS = re.compile(r'<!--(.*?)-->', re.S)
NUMBER = re.compile(r'\d+(?:\.\d+)?')
TOKENS = re.compile(r'\{@(\d+):[^}]*\}|\{[^{}]+\}|\[[0-9a-fA-F]{6,8}\]|\[-\]|%[0-9.$+\-]*[dfsouxX]')


def canonical_tokens(value):
    return Counter(re.sub(r'\{@(\d+):[^}]*\}', r'{@\1:}', m.group()) for m in TOKENS.finditer(value))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--baseline', default='966a9eda6e38f32bd138341379824fda72874f96', help='Committed Chinese source for deterministic reapplication')
    args = parser.parse_args()
    mapping = json.loads((ROOT / 'Localization/en/game-data.json').read_text())
    comments = json.loads((ROOT / 'Localization/en/game-comments.json').read_text())
    changed = []
    pending = []
    value_changes = 0
    for folder in ['Games', 'Maps']:
        for path in sorted((ROOT / 'Assets/Resources/Config' / folder).glob('*.xml')):
            current = path.read_bytes()
            before = subprocess.check_output(['git', 'show', args.baseline + ':' + str(path.relative_to(ROOT))], cwd=ROOT)
            original = before.decode('utf-8-sig')
            newline = '\r\n' if '\r\n' in original else '\n'
            source = COMMENTS.sub(lambda m: '<!--' + comments.get(m.group(1).replace('\r\n', '\n').replace('\r', '\n'), m.group(1)).replace('--', '- -').replace('\r\n', '\n').replace('\n', newline) + '-->', original)
            def replace(m):
                value = html.unescape(re.sub(r'[\t\r\n]', ' ', m.group('value').replace('\r\n', '\n')))
                if not CJK.search(value):
                    return m.group()
                target = mapping[value]
                assert not CJK.search(target), value
                assert canonical_tokens(value) == canonical_tokens(target), ('format', value, target)
                raw = html.escape(target, quote=False)
                quote = m.group('quote')
                raw = raw.replace(quote, '&quot;' if quote == '"' else '&apos;')
                return m.group('head') + quote + raw + quote
            source = ATTR.sub(replace, source)
            assert not CJK.search(source), str(path)
            old_tree = ET.fromstring(original)
            new_tree = ET.fromstring(source)
            old_nodes, new_nodes = list(old_tree.iter()), list(new_tree.iter())
            assert len(old_nodes) == len(new_nodes)
            for old, new in zip(old_nodes, new_nodes):
                assert old.tag == new.tag and set(old.attrib) == set(new.attrib)
                for key, old_value in old.attrib.items():
                    value = new.attrib[key]
                    if CJK.search(old_value):
                        assert value == mapping[old_value]
                        assert not (Counter(NUMBER.findall(old_value)) - Counter(NUMBER.findall(value))), ('number', str(path), key, old_value, value)
                        value_changes += 1
                    else:
                        assert old_value == value, ('nontext', str(path), key)
                assert old.text == new.text and old.tail == new.tail
            output = source.encode('utf-8-sig' if before.startswith(b'\xef\xbb\xbf') else 'utf-8')
            if current != output:
                rel = str(path.relative_to(ROOT))
                changed.append({'path': rel, 'before_sha256': hashlib.sha256(before).hexdigest(), 'after_sha256': hashlib.sha256(output).hexdigest()})
                pending.append((path, output))
    for path, output in pending:
        path.write_bytes(output)
    result = {'passed': True, 'files_translated': len(changed), 'attribute_values_translated': value_changes,
              'unique_value_translations': len(mapping), 'comment_translations': len(comments),
              'remaining_chinese_in_owned_xml': 0, 'nontext_attributes_and_xml_schema_unchanged': True,
              'original_numeric_tokens_preserved': True, 'indexed_placeholder_annotations_translated': True,
              'placeholder_indices_and_markup_preserved': True, 'files': changed}
    (ROOT / 'Verification/english-game-data-20261114.json').write_text(json.dumps(result, indent=2) + '\n')
    print(json.dumps({k:v for k,v in result.items() if k!='files'}, indent=2))


if __name__ == '__main__':
    main()
