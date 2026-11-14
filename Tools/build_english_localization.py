"""Build the runtime English fallback table from reviewed translation sources."""
import argparse
import json
from pathlib import Path
import re

ROOT=Path(__file__).resolve().parents[1]
CJK=re.compile(r'[\u3400-\u9fff]')
FILES=['game-data.json','game-glossary.json','runtime-literals.json','ui-assets.json','ui-image-reviewed.json','serialized-labels-reviewed.json','system-ui.json']
CANONICAL={'金币':'Gold','木材':'Wood','矿石':'Ore','水晶':'Crystal','钻石':'Diamonds','英雄':'Hero','技能':'Skill','魔法':'Spell','主城':'City','行政大厅':'Town Hall','战争学院':'War Academy','魔法塔':'Magic Tower','城堡':'Castle','返回':'Back','确定':'Confirm','确认':'Confirm','取消':'Cancel','账号':'Account','密码':'Password','登录':'Log In','登陆':'Log In','注册':'Register','攻击':'Attack','防御':'Defend','撤退':'Retreat','回合':'Round','胜利':'Victory','失败':'Defeat','自动战斗':'Auto Battle','取消自动':'Manual Battle','长枪兵':'Pikeman','半人马':'Centaur','冰霜巨龙':'Frost Dragon','比蒙':'Behemoth'}


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--output',type=Path,default=ROOT/'Assets/Resources/Localization/EnglishGameText.json');a=p.parse_args()
    merged={};origins={};conflicts=[];counts={}
    for name in FILES:
        path=ROOT/'Localization/en'/name
        if not path.is_file():raise SystemExit('Missing reviewed translation file: '+str(path))
        values=json.loads(path.read_text())
        if not isinstance(values,dict):raise ValueError('Expected exact source/English object: '+name)
        counts[name]=len(values)
        for source,target in values.items():
            if name=='runtime-literals.json':
                source=json.loads('"'+source+'"');target=json.loads('"'+target+'"')
            if not isinstance(target,str) or not target.strip() or CJK.search(target):raise ValueError('Invalid English target in '+name+': '+source)
            if source in merged and merged[source]!=target:conflicts.append({'source':source,'previous':merged[source],'selected':target,'selected_from':name})
            merged[source]=target;origins[source]=name
    merged.update(CANONICAL)
    rows=[{'source':source,'target':target} for source,target in sorted(merged.items())]
    a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps({'language':'en','rows':rows},ensure_ascii=True,indent=2)+'\n')
    report={'language':'en','entries':len(rows),'reviewed_sources':counts,'canonical_term_overrides':CANONICAL,'contextual_translation_conflicts':conflicts,'all_targets_english':True,'source_keys_preserved':True,'output':str(a.output.relative_to(ROOT)),'scope':'Source table display values, serialized UILabel fallback, reviewed image captions and game-copy literals. User input/chat are intentionally preserved.'}
    (ROOT/'Verification/english-runtime-table.json').write_text(json.dumps(report,ensure_ascii=True,indent=2)+'\n');print(json.dumps({'entries':len(rows),'output':str(a.output.relative_to(ROOT)),'all_targets_english':True}))


if __name__=='__main__':main()
