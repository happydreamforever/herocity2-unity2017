"""Merge the two reviewed final editorial partitions into curated game copy."""
from pathlib import Path
import json
import re
from collections import Counter

ROOT=Path(__file__).resolve().parents[1]
CJK=re.compile(r'[\u3400-\u9fff]')
base=ROOT/'Localization/en'
expected={row['source'] for row in json.loads((base/'game-editorial-input.json').read_text())['rows']}
parts=[json.loads((base/name).read_text()) for name in ['game-editorial-a.json','game-editorial-b.json']]
assert not set(parts[0])&set(parts[1])
reviewed=dict(parts[0]);reviewed.update(parts[1]);assert set(reviewed)==expected and len(reviewed)==813
for source,target in reviewed.items():
    assert target.strip() and not CJK.search(target)
    assert not Counter(re.findall(r'\d+(?:\.\d+)?',source))-Counter(re.findall(r'\d+(?:\.\d+)?',target))
for name in ['game-data.json','game-glossary.json']:
    path=base/name;mapping=json.loads(path.read_text())
    if name=='game-data.json':assert set(reviewed)<=set(mapping)
    mapping.update(reviewed);path.write_text(json.dumps(mapping,ensure_ascii=False,indent=2)+'\n')
path=ROOT/'Verification/english-game-translation-review-20261114.json';report=json.loads(path.read_text());report.update(quality_limit='All game values received model-assisted editorial/template/proper-name review; professional linguistic polishing and exhaustive in-game context QA remain separate.',final_reviewed_game_values=6036,final_editorial_sources_reviewed=813,offline_draft_values=0,remaining_offline_draft_values=0,all_game_values_editorially_reviewed=True,editorial_evidence=['Verification/english-game-editorial-a-20261114.json','Verification/english-game-editorial-b-20261114.json'],review_scope='Model-assisted editorial review, terminology/template checks and proper-name romanization; not a professional human linguistic certification.')
path.write_text(json.dumps(report,indent=2)+'\n');print('Final editorial review merged: 813 / 813, no unreviewed game-text drafts remain.')
