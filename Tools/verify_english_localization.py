"""Check English copy against the committed Chinese baseline without changing assets."""
import argparse
from collections import Counter
import json
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
CJK = re.compile(r'[\u3400-\u9fff]')
NUMBERS = re.compile(r'\d+(?:\.\d+)?')
TOKENS = re.compile(r'\{@\d+:[^}]*\}|\{[^{}\r\n]+\}|\[[0-9A-Fa-f]{6,8}\]|\[-\]|\\[nrt]|%[0-9.$+\-]*[dfsouxX]')
INTERNAL = {'ID', 'Id', 'id', 'No', 'no', 'Path', 'path', 'File', 'file', 'Icon', 'icon', 'Prefab', 'prefab', 'Atlas', 'atlas', 'Texture', 'texture'}


def signature(text):
    return [re.sub(r'^(\{@\d+):[^}]*\}$', r'\1}', x) for x in TOKENS.findall(text)]


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--baseline', default='966a9eda6e38f32bd138341379824fda72874f96')
    p.add_argument('--report', type=Path, default=ROOT/'Verification/english-localization-audit.json')
    args = p.parse_args()
    report = {'baseline': args.baseline, 'xml_files': 0, 'translated_values': 0, 'unchanged_non_chinese_values': 0, 'internal_reference_exemptions': [], 'errors': [], 'scope': 'Config XML schema, exact non-language values, existing numeric parameters and formatting tokens; English runtime translation tables.'}
    for file in sorted((ROOT/'Assets/Resources/Config').rglob('*.xml')):
        path = str(file.relative_to(ROOT))
        proc = subprocess.run(['git','show',args.baseline+':'+path], cwd=ROOT, capture_output=True)
        if proc.returncode: continue
        try:
            before = list(ET.fromstring(proc.stdout).iter()); after = list(ET.parse(file).getroot().iter())
        except Exception as exc:
            report['errors'].append({'file': path, 'issue': 'XML parse failed', 'detail': str(exc)}); continue
        report['xml_files'] += 1
        if len(before) != len(after):
            report['errors'].append({'file':path,'issue':'XML element count changed'}); continue
        for index, (old, new) in enumerate(zip(before, after)):
            if old.tag != new.tag or old.attrib.keys() != new.attrib.keys():
                report['errors'].append({'file':path,'element':index,'issue':'XML schema changed'});continue
            pairs = [(key, value, new.attrib[key]) for key,value in old.attrib.items()]
            pairs += [('#text', old.text or '', new.text or '')]
            for key, original, english in pairs:
                where = {'file':path,'element':index,'attribute':key}
                if not CJK.search(original):
                    if original != english and original.strip() != english.strip():report['errors'].append(dict(where,issue='Non-language value changed'))
                    else:report['unchanged_non_chinese_values']+=1
                    continue
                if CJK.search(english):
                    if key in INTERNAL and original == english: report['internal_reference_exemptions'].append(where)
                    else: report['errors'].append(dict(where,issue='Chinese remains in translated display value'))
                elif not english.strip(): report['errors'].append(dict(where,issue='Translation is empty'))
                else: report['translated_values']+=1
                # StrUtil resolves arguments by explicit index; English may reorder them.
                controls = lambda value: [x for x in signature(value) if not x.startswith('{')]
                if Counter(signature(original))!=Counter(signature(english)) or controls(original)!=controls(english):report['errors'].append(dict(where,issue='Formatting tokens changed',before=signature(original),after=signature(english)))
                missing = Counter(NUMBERS.findall(original))-Counter(NUMBERS.findall(english))
                if missing:report['errors'].append(dict(where,issue='Existing numeric parameter missing',numbers=list(missing.elements())))
    for name in ['EnglishGameText','EnglishSpriteLabels']:
        file=ROOT/('Assets/Resources/Localization/'+name+'.json')
        if not file.exists():report['errors'].append({'file':str(file.relative_to(ROOT)),'issue':'Missing runtime English table'});continue
        table=json.loads(file.read_text(encoding='utf-8-sig'));rows=table.get('rows',[])
        if not rows:report['errors'].append({'file':str(file.relative_to(ROOT)),'issue':'Runtime English table is empty'})
        targets=[row.get('target','') for row in rows] if name=='EnglishGameText' else [region.get('target','') for row in rows for region in row.get('regions',[])]
        for index,target in enumerate(targets):
            if not target or CJK.search(target):report['errors'].append({'table':name,'target':index,'issue':'Missing or Chinese English target'})
        report[name+'_rows']=len(rows)
    report['passed']=not report['errors']
    args.report.parent.mkdir(parents=True,exist_ok=True);args.report.write_text(json.dumps(report,indent=2)+'\n')
    print(json.dumps({key:report[key] for key in ['xml_files','translated_values','unchanged_non_chinese_values','passed']},indent=2));print('Errors:',len(report['errors']))
    return 0 if report['passed'] else 1


if __name__=='__main__':raise SystemExit(main())
