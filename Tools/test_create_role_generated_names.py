"""Compile and exercise production role-name generation and the shipped XML loader.

This runs without Unity, networking, role creation, or database access. Generated
suggestions are checked against the retained server's seven UTF-16-unit limit;
name uniqueness and the live server's prohibited-word list remain authoritative.
"""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess


def method(source, signature):
    start = source.index(signature)
    opening = source.index('{', start)
    end, level = opening + 1, 1
    while level:
        if source[end] == '{':
            level += 1
        elif source[end] == '}':
            level -= 1
        end += 1
    return source[start:end]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--editor', type=Path, required=True)
    parser.add_argument('--output-dir', type=Path, required=True)
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[1]
    target = root / 'Assets/Scripts/UI/CreactRole/CreactRoleControl.cs'
    loader = root / 'Assets/Scripts/Configure/XML/Loader/RandomNameLoader.cs'
    names = root / 'Assets/Resources/Config/Games/RandomName.xml'
    signatures = [
        'private string RandomRoleName()',
        'private static string RandomNamePart(Dictionary<string, string> names)',
        'private static string FitGeneratedRoleName(string name)',
    ]
    source = target.read_text()
    harness = HARNESS.replace('__METHODS__', '\n'.join(method(source, s) for s in signatures))
    output = args.output_dir.resolve()
    output.mkdir(parents=True, exist_ok=True)
    harness_path = output / 'GeneratedRoleNames.cs'
    harness_path.write_text(harness)
    mono = args.editor / 'Data/MonoBleedingEdge/bin/mono'
    framework = args.editor / 'Data/MonoBleedingEdge/lib/mono/4.5'
    config = args.editor / 'Data/MonoBleedingEdge/etc/mono/config'
    executable = output / 'GeneratedRoleNames.exe'
    compile_run = subprocess.run([
        str(mono), '--config', str(config), str(framework / 'mcs.exe'),
        '-langversion:6', '-out:' + str(executable),
        str(harness_path), str(loader),
    ], capture_output=True, text=True)
    (output / 'compile.log').write_text(compile_run.stdout + compile_run.stderr)
    if compile_run.returncode:
        print(compile_run.stdout + compile_run.stderr)
        return compile_run.returncode
    run = subprocess.run([str(mono), '--config', str(config), str(executable), str(names)],
                         capture_output=True, text=True)
    (output / 'run.log').write_text(run.stdout + run.stderr)
    counts = {}
    for line in run.stdout.splitlines():
        if line.startswith('COUNT '):
            key, value = line[6:].split('=', 1)
            counts[key] = int(value)
    report = {
        'passed': run.returncode == 0,
        'scope': 'Actual production generator/helper bodies and complete production RandomNameLoader, compiled with bounded deterministic Unity Random and XMLManager doubles.',
        'methods': signatures,
        'counts': counts,
        'source_sha256': {str(p.relative_to(root)): hashlib.sha256(p.read_bytes()).hexdigest()
                          for p in [target, loader, names]},
        'test_tool_sha256': hashlib.sha256(Path(__file__).read_bytes()).hexdigest(),
        'coverage': [
            'Every shipped female/male first-name and family-name combination; UTF-16 length and intended server character set.',
            'Both first and last selection entries, sparse/non-numeric keys, singleton dictionaries, missing/null/empty dictionaries and loader.',
            'Seven/eight-unit ASCII and CJK boundaries, whitespace/punctuation/supplementary Unicode, null entries and every fallback random result.',
        ],
        'limitations': [
            'Does not submit a creation request or prove name uniqueness/prohibited-word acceptance.',
            'Manual input, role-creation protocol and server rules are unchanged; normal GUI creation and relogin require live verification.',
        ],
    }
    report_path = output / 'generated-role-names-regression.json'
    report_path.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps({'passed': report['passed'], 'counts': counts, 'report': str(report_path)}))
    if run.returncode:
        print(run.stdout + run.stderr)
    return run.returncode


HARNESS = r'''
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using Random = UnityEngine.Random;

namespace UnityEngine {
 public static class Random {
  private static Queue<int> values = new Queue<int>();
  public static void Reset(params int[] next) { values = new Queue<int>(next); }
  public static int Range(int min, int max) {
   if(values.Count == 0) throw new Exception("Unexpected random draw");
   int value = values.Dequeue();
   if(value < min || value >= max) throw new Exception("Random bounds or selected index invalid");
   return value;
  }
  public static bool Exhausted { get { return values.Count == 0; } }
 }
}
public class XMLBaseProcessor { public virtual void Open() {} public virtual void Close() {} }
public static class XMLManager {
 public static XmlDocument Document;
 public static RandomNameLoader RandomPlayerName;
 public static XmlDocument GetXMLContent(string name) {
  if(name != "RandomName") throw new Exception("Unexpected config request");
  return Document;
 }
}
public class CreactRoleControl {
 private enum RoleSexType { female = 0, male = 1 }
 private RoleSexType roleSex;
 __METHODS__
 public string Generate(bool female) { roleSex = female ? RoleSexType.female : RoleSexType.male; return RandomRoleName(); }
 public static string Fit(string name) { return FitGeneratedRoleName(name); }
 public static string Part(Dictionary<string,string> names) { return RandomNamePart(names); }
}
public static class Program {
 private static int assertions;
 private static readonly Regex Allowed = new Regex("^[0-9a-zA-Z\\u4e00-\\u9fa5]+$");
 private static void Check(bool ok, string label) { assertions++; if(!ok) throw new Exception(label); }
 private static void Valid(string name, string label) {
  Check(name != null && name.Length > 0 && name.Length <= 7, label + " length");
  Check(Allowed.IsMatch(name), label + " allowed characters");
  Check(Random.Exhausted, label + " random draw count");
 }
 private static void Load(string xml) {
  XMLManager.Document = new XmlDocument(); XMLManager.Document.LoadXml(xml);
  XMLManager.RandomPlayerName = new RandomNameLoader(); XMLManager.RandomPlayerName.Open();
 }
 private static string Groups(string family, string female, string male) {
  return "<RandomName><FamilyName>"+family+"</FamilyName><FemaleFirstName>"+female+
   "</FemaleFirstName><MaleFirstName>"+male+"</MaleFirstName></RandomName>";
 }
 private static string Entry(string key, string value) {
  return "<String id='"+key+"' Text='"+value+"'/>";
 }
 public static int Main(string[] args) { try {
  Load(System.IO.File.ReadAllText(args[0]));
  CreactRoleControl panel = new CreactRoleControl();
  var families = new List<string>(XMLManager.RandomPlayerName.GetFamilyName().Values);
  int combinations=0, legacyOverlength=0;
  foreach(bool female in new bool[]{false,true}) {
   var firstNames = new List<string>((female ? XMLManager.RandomPlayerName.GetFemalFirstName() : XMLManager.RandomPlayerName.GetMalFirstName()).Values);
   for(int family=0;family<families.Count;family++) for(int first=0;first<firstNames.Count;first++) {
    string combined = firstNames[first]+families[family];
    if(combined.Length > 7) legacyOverlength++;
    Random.Reset(family,first);
    string result=panel.Generate(female);
    Valid(result,"shipped combination");
    Check(result == combined.Substring(0,Math.Min(7,combined.Length)),"shipped combination order/content");
    combinations++;
   }
  }
  Check(combinations == 149040 && legacyOverlength == combinations,"all shipped legacy combinations exceeded retained server limit");
  Console.WriteLine("COUNT shipped_combinations="+combinations);
  Console.WriteLine("COUNT legacy_overlength_combinations="+legacyOverlength);
  Load(Groups(Entry("7","Fam")+Entry("other","Last"),Entry("0","Fae")+Entry("94","Zoe"),Entry("-5","Tim")+Entry("900","Max")));
  foreach(bool female in new bool[]{false,true}) for(int family=0;family<2;family++) for(int first=0;first<2;first++) {
   Random.Reset(family,first);string result=panel.Generate(female);Valid(result,"sparse keys");
   string expected=(female ? (first==0 ? "Fae" : "Zoe") : (first==0 ? "Tim" : "Max"))+(family==0 ? "Fam" : "Last");
   Check(result==expected,"sparse keys preserve selected first/family and include last");
  }
  Load(Groups(Entry("42","Fam"),Entry("42","Fae"),Entry("42","Tim")));
  foreach(bool female in new bool[]{false,true}) { Random.Reset(0,0);Valid(panel.Generate(female),"singleton tables"); }
  Load(Groups("",Entry("x","Female"),Entry("x","Male")));
  foreach(bool female in new bool[]{false,true}) { Random.Reset(0);string result=panel.Generate(female);Valid(result,"missing family");Check(result==(female?"Female":"Male"),"first name alone"); }
  Load(Groups(Entry("sparse","Family"),"",""));
  foreach(bool female in new bool[]{false,true}) { Random.Reset(0);string result=panel.Generate(female);Valid(result,"missing first name");Check(result=="Family","family alone"); }
  foreach(string[] pair in new string[][] {
   new string[]{"1234567","1234567"},new string[]{"12345678","1234567"},
   new string[]{"Name","Name"},new string[]{"  A-._B' C9  ","ABC9"},
   new string[]{"\u4e00\u4e01\u4e02\u4e03\u4e04\u4e05\u9fa5","\u4e00\u4e01\u4e02\u4e03\u4e04\u4e05\u9fa5"},
   new string[]{"\u4e00\u4e01\u4e02\u4e03\u4e04\u4e05\u9fa5\u4e06","\u4e00\u4e01\u4e02\u4e03\u4e04\u4e05\u9fa5"},
   new string[]{"\u4dff\u4e00\u9fa5\u9fa6","\u4e00\u9fa5"},
   new string[]{"A\ud83d\ude00BCDEFGH","ABCDEFG"},
   new string[]{"/09:@AZ[`az{","09AZaz"}
  }) { Random.Reset();string result=CreactRoleControl.Fit(pair[0]);Valid(result,"fitting boundary");Check(result==pair[1],"exact fitting boundary"); }
  foreach(string value in new string[]{null,"","   ","!@#$%^&*()","\ud83d\ude00"}) {
   Random.Reset(100);string result=CreactRoleControl.Fit(value);Valid(result,"invalid-only fallback");Check(result=="Hero100","fallback lower boundary");
  }
  var nullEntries=new Dictionary<string,string>();nullEntries["absent"]=null;
  Random.Reset(0);Check(CreactRoleControl.Part(nullEntries)=="" && Random.Exhausted,"null table entry");
  Random.Reset();Check(CreactRoleControl.Part(null)=="" && Random.Exhausted,"null dictionary no draw");
  Random.Reset();Check(CreactRoleControl.Part(new Dictionary<string,string>())=="" && Random.Exhausted,"empty dictionary no draw");
  Load(Groups("","",""));
  foreach(bool female in new bool[]{false,true}) for(int suffix=100;suffix<1000;suffix++) {
   Random.Reset(suffix);string result=panel.Generate(female);Valid(result,"empty config fallback");Check(result=="Hero"+suffix,"fallback content");
  }
  XMLManager.RandomPlayerName.Close();
  foreach(bool female in new bool[]{false,true}) { Random.Reset(999);string result=panel.Generate(female);Valid(result,"closed/null tables");Check(result=="Hero999","fallback upper boundary"); }
  XMLManager.RandomPlayerName=null;
  foreach(bool female in new bool[]{false,true}) { Random.Reset(100);Valid(panel.Generate(female),"null loader"); }
  Console.WriteLine("COUNT fallback_results_both_sexes="+1800);
  Console.WriteLine("COUNT assertions="+assertions);
  return 0;
 } catch(Exception e) { Console.Error.WriteLine(e.ToString());return 1; } }
}
'''


if __name__ == '__main__':
    raise SystemExit(main())
