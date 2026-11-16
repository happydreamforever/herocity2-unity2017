"""Check reviewed UI IDs and execute exact tooltip source methods with value stubs.

Only the surrounding data/Unity types are stubbed; GetFullDesc and DescThird are
extracted from production source. This does not claim native/rendered acceptance.
"""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import tempfile
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
UNITY = Path('/home/dev/tools/unity/2017.4.40f1/Editor/Data')


def method(text, signature):
    begin = text.index(signature)
    offset = text.index('{', begin) + 1
    depth = 1
    while depth:
        depth += (text[offset] == '{') - (text[offset] == '}')
        offset += 1
    return text[begin:offset]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--report', type=Path)
    args = parser.parse_args()
    config = ROOT / 'Assets/Resources/Config/UI/UILabelText.xml'
    nodes = list(ET.parse(config).getroot())
    values = {n.get('Name'): n.get('Text') for n in nodes}
    overrides = json.loads((ROOT / 'Localization/en/ui-text-id-overrides.json').read_text())
    assert all(values.get(key) == value for key, value in overrides.items())
    assert values['ItemInfoEquipment'] == 'Equipment' and values['ItemInfoLevel'] == 'Level'
    assert json.loads((ROOT / 'Localization/en/system-ui.json').read_text())['装备'] == 'Equipment'
    equipment = ROOT / 'Assets/Scripts/Configure/XML/Entity/Equipment.cs'
    base = ROOT / 'Assets/Scripts/Configure/XML/Entity/BaseItem.cs'
    csharp_values = ',\n'.join('{' + json.dumps(key) + ',' + json.dumps(value) + '}' for key, value in values.items())
    source = r'''
using System; using System.Text; using System.Collections.Generic;
struct Color { public static Color white = new Color(); }
static class NGUITools { public static string EncodeColor(Color value) { return "FFFFFF"; } }
class UITextConfig { public static UITextConfig Instance = new UITextConfig(); public Dictionary<string,string> values = new Dictionary<string,string> { __VALUES__ }; public string GetUIText(string key) { string value; return values.TryGetValue(key,out value)?value:key; } }
class HeroInfo { public int Level=99; }
static class HeroListManager { public static List<HeroInfo> mHeroList = new List<HeroInfo> { new HeroInfo() }; }
static class HeroBackpackPanelControl { public static int GetCurrentHeroIndex() { return 0; } }
static class RoleInfo { public static int title=99; }
class Title { public string Name; }
class Titles { public Title GetTitleInfo(int id) { return new Title { Name="Town " + id }; } }
static class XMLManager { public static Titles Titles = new Titles(); }
class BaseItem {
 public enum Category { UnKnown,Equipment,ImageBook,Stuff,TaskProp,TreasureBox,ScriptProp }
 public Category sort=Category.Stuff; public string desc="Description"; public int sellMoney=100; public bool canSell=true; public string currency="Gold";
 public string ColorName { get { return "Sword"; } } public string SellMoneyDesc { get { return currency; } }
 protected static string EncodeColor(string value,string color) { return color+value+"[-]"; }
 __BASE_METHOD__
}
class Equipment : BaseItem { public int SellMoney { get { return sellMoney; } } public int UseLevel=1; public int RankLevel;
 __EQUIP_METHOD__
}
class Program {
 static int checks;
 static void Check(bool okay,string name) { if(!okay)throw new Exception(name); ++checks; }
 public static void Main() {
 var item=new Equipment(); Check(item.DescThird()=="Sale price: 100 Gold\nRequired level: 1","equipment price/currency/level spacing");
 item.currency="Wood";item.sellMoney=73;item.UseLevel=0;Check(item.DescThird()=="Sale price: 73 Wood","zero level omits requirement");
 item.currency="";Check(item.DescThird()=="Sale price: 73","empty currency has no trailing space");
 item.currency="Gold";item.UseLevel=10;HeroListManager.mHeroList[0].Level=1;Check(item.DescThird().EndsWith("Required level: [FF0000]10[-]"),"level warning encoding retained");
 item.RankLevel=2;RoleInfo.title=1;Check(item.DescThird().Contains("[FF0000]Town 2[-]"),"rank warning encoding retained");
 var basic=new BaseItem();Check(basic.GetFullDesc(0).EndsWith("Sale price: 100 Gold"),"base item price spacing");
 basic.currency="";Check(basic.GetFullDesc(0).EndsWith("Sale price: 100"),"base empty currency spacing");
 basic.canSell=false;Check(basic.GetFullDesc(0).EndsWith(UITextConfig.Instance.GetUIText("ItemInfoCanntSell")),"non-sellable state retained");
 Check(UITextConfig.Instance.GetUIText("ItemInfoEquipment")=="Equipment","equipment noun retained");
 Check(UITextConfig.Instance.GetUIText("ItemInfoLevel")=="Level","global Level token retained");
 Check(UITextConfig.Instance.GetUIText("ItemInfoButtonEquip")=="Equip","context action verb");
 Check(UITextConfig.Instance.GetUIText("TheResourceYield")=="Required resources:","context resource label");
 Console.WriteLine("PASS "+checks+" exact production-method checks");
 }
}
'''
    source = source.replace('__VALUES__', csharp_values).replace('__BASE_METHOD__', method(base.read_text(), 'public virtual string GetFullDesc(int enhancedLevel)')).replace('__EQUIP_METHOD__', method(equipment.read_text(), 'public string DescThird()'))
    with tempfile.TemporaryDirectory(prefix='coh-tooltip-copy-') as temporary:
        cs = Path(temporary) / 'TooltipCopy.cs'
        exe = cs.with_suffix('.exe')
        cs.write_text(source)
        compile_result = subprocess.run([str(UNITY / 'MonoBleedingEdge/bin/mono'), str(UNITY / 'MonoBleedingEdge/lib/mono/4.5/mcs.exe'), '-out:' + str(exe), str(cs)], text=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
        assert compile_result.returncode == 0, compile_result.stdout
        run = subprocess.run([str(UNITY / 'MonoBleedingEdge/bin/mono'), str(exe)], text=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
        assert run.returncode == 0, run.stdout
    report = {'passed': True, 'scope': 'Exact source-extracted tooltip methods with value stubs; UI ID catalog checked against authoritative resource XML. Native and rendered checks are separate.', 'checks': 12, 'context_ids_checked': overrides, 'source_sha256': {str(p.relative_to(ROOT)): hashlib.sha256(p.read_bytes()).hexdigest() for p in [equipment, base, config]}}
    if args.report:
        args.report.parent.mkdir(parents=True, exist_ok=True)
        args.report.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps(report, indent=2))


if __name__ == '__main__':
    main()
