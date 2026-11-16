"""Run the complete NPC speech controller and UnityTimer against native prefab data.

No Unity process, network, database, role, or game action is started. UnityPy
reads the shipped Single bundle's descriptor/root; controlled Unity doubles then
exercise the exact production controller, including stale delayed callbacks.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def native_fixture(bundle):
    import UnityPy
    env = UnityPy.load(str(bundle))
    entries = []
    for obj in env.objects:
        if obj.type.name == 'MonoBehaviour':
            data = obj.read_typetree()
            if data.get('m_Name') == '__herocity_bundle_entry':
                entries.append((obj, data))
    assert len(entries) == 1, 'Expected one explicit migration bundle descriptor'
    entry, descriptor = entries[0]
    assert descriptor['legacyPath'] == 'PVE/Other/8816EF91F9A892D9FBD23048EDF59B34.assetBundle'
    content = [entry.assets_file.objects[p['m_PathID']] for p in descriptor['contentAssets']]
    roots = [obj for obj in content if obj.type.name == 'GameObject' and obj.read().m_Name == 'monsterTalkPanel']
    assert len(roots) == 1, 'Expected one named NPC speech root in preload content'
    rows = []

    def walk(obj, path):
        go = obj.read()
        transforms = []
        scripts = []
        for pair in go.m_Component:
            comp = pair.component.deref()
            if comp.type.name == 'Transform':
                transforms.append(comp.read())
            elif comp.type.name == 'MonoBehaviour':
                data = comp.read_typetree()
                scripts.append(comp.assets_file.objects[data['m_Script']['m_PathID']].read().m_ClassName)
        assert len(transforms) == 1
        transform = transforms[0]
        rows.append({'path': path, 'name': go.m_Name, 'active': bool(go.m_IsActive),
                     'scripts': scripts, 'scale': {k: getattr(transform.m_LocalScale, k) for k in ['x', 'y', 'z']}})
        for child in transform.m_Children:
            child_transform = child.deref().read()
            child_go = child_transform.m_GameObject.deref()
            child_name = child_go.read().m_Name
            walk(child_go, (path + '/' if path else '') + child_name)

    walk(roots[0], '')
    by_path = {row['path']: row for row in rows}
    assert set(by_path) == {'', 'Background', 'Text'}
    assert by_path['']['name'] == 'monsterTalkPanel' and 'UIPanel' in by_path['']['scripts']
    assert 'UILabel' in by_path['Text']['scripts'] and 'UISprite' in by_path['Background']['scripts']
    return {'bundle_sha256': sha(bundle), 'legacy_path': descriptor['legacyPath'], 'rows': rows}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--editor', type=Path, default=Path('/home/dev/tools/unity/2017.4.40f1/Editor'))
    parser.add_argument('--bundle', type=Path, required=True)
    parser.add_argument('--output-dir', type=Path, required=True)
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[1]
    source = root / 'Assets/Scripts/UI/PveMaps/MonsterTalkPanelControl.cs'
    timer = root / 'Assets/Scripts/Tools/UnityTimer.cs'
    prefab = root / 'Assets/Resources/Prefabs/PVE/Single/monsterTalkPanel.prefab'
    fixture = native_fixture(args.bundle)
    names = re.findall(r'^  m_Name: (.+)$', prefab.read_text(), re.M)
    assert names == ['monsterTalkPanel', 'Background', 'Text'], 'Native/source speech names diverge'
    factory = ['GameObject root = new GameObject("monsterTalkPanel");']
    for i, row in enumerate(fixture['rows']):
        variable = 'root' if not row['path'] else 'node' + str(i)
        if row['path']:
            factory += ['GameObject ' + variable + ' = new GameObject(' + json.dumps(row['name']) + ');',
                        variable + '.transform.parent = root.transform;']
        scale = row['scale']
        factory.append(variable + '.transform.localScale = new Vector3(' + ','.join(str(float(scale[k])) + 'f' for k in ['x', 'y', 'z']) + ');')
        factory.append(variable + '.SetActive(' + str(row['active']).lower() + ');')
        if 'UILabel' in row['scripts']:
            factory.append(variable + '.AddComponent<UILabel>();')
    factory.append('return root;')
    output = args.output_dir.resolve()
    output.mkdir(parents=True, exist_ok=True)
    cs = output / 'MonsterTalkPanelLifecycle.cs'
    cs.write_text(HARNESS.replace('__NATIVE_FACTORY__', '\n'.join(factory)))
    (output / 'native-prefab-fixture.json').write_text(json.dumps(fixture, indent=2) + '\n')
    mono = args.editor / 'Data/MonoBleedingEdge/bin/mono'
    config = args.editor / 'Data/MonoBleedingEdge/etc/mono/config'
    compiler = args.editor / 'Data/MonoBleedingEdge/lib/mono/4.5/mcs.exe'
    exe = cs.with_suffix('.exe')
    compile_run = subprocess.run([str(mono), '--config', str(config), str(compiler), '-langversion:6',
                                  '-out:' + str(exe), str(cs), str(source), str(timer)], capture_output=True, text=True)
    (output / 'compile.log').write_text(compile_run.stdout + compile_run.stderr)
    if compile_run.returncode:
        print(compile_run.stdout + compile_run.stderr)
        return compile_run.returncode
    run = subprocess.run([str(mono), '--config', str(config), str(exe)], capture_output=True, text=True)
    (output / 'run.log').write_text(run.stdout + run.stderr)
    cases = [line[5:] for line in run.stdout.splitlines() if line.startswith('PASS ')]
    report = {
        'passed': run.returncode == 0, 'case_count': len(cases), 'passed_cases': cases,
        'scope': 'Complete unmodified production controller plus complete UnityTimer, deterministic scheduler delivering stale callbacks, and native descriptor-derived speech prefab names/scales/components.',
        'source_sha256': {str(p.relative_to(root)): sha(p) for p in [source, timer, prefab]},
        'test_tool_sha256': sha(Path(__file__)), 'native_prefab': fixture,
        'limitations': ['Unity native rendering/font/atlas validity and actual random NPC speech timing require live verification; doubles model component binding and destroyed-object lifetime semantics.'],
    }
    path = output / 'monster-talk-panel-lifecycle.json'
    path.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps({'passed': report['passed'], 'case_count': len(cases), 'report': str(path)}))
    if run.returncode:
        print(run.stdout + run.stderr)
    return run.returncode


HARNESS = r'''
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;
public delegate void Callback();
namespace UnityEngine {
 public class Object {
  public bool destroyed;
  private static bool Dead(Object value) { return object.ReferenceEquals(value,null) || value.destroyed ||
   (value is Component && !object.ReferenceEquals(((Component)value).gameObject,null) && ((Component)value).gameObject.destroyed); }
  public static bool operator ==(Object a,Object b) { bool x=Dead(a),y=Dead(b);return x||y ? x&&y : object.ReferenceEquals(a,b); }
  public static bool operator !=(Object a,Object b) { return !(a==b); }
  public static implicit operator bool(Object value) { return !Dead(value); }
  public override bool Equals(object other) { return object.ReferenceEquals(this,other); }
  public override int GetHashCode() { return base.GetHashCode(); }
  public static int instantiateCalls;
  public static Object Instantiate(Object original) { instantiateCalls++;return ((GameObject)original).Clone(); }
 }
 public struct Vector3 { public float x,y,z;public Vector3(float a,float b,float c){x=a;y=b;z=c;} }
 public struct Vector2 { public float x,y;public Vector2(float a,float b){x=a;y=b;} }
 public class Component:Object {
  public GameObject gameObject;public Transform transform { get { return gameObject.transform; } }
  public T GetComponent<T>() where T:class { return gameObject.GetComponent<T>(); }
 }
 public class MonoBehaviour:Component {
  public bool enabled=true;
  public bool isActiveAndEnabled { get { return enabled && gameObject!=null && gameObject.activeInHierarchy; } }
  public void StartCoroutine(IEnumerator iterator) { Scheduler.Start(iterator); }
 }
 public class GameObject:Object {
  public string name;public bool activeSelf=true;public Transform transform;public int activeWrites;
  public bool activeInHierarchy { get { return !destroyed && activeSelf && (transform.parent==null || transform.parent.gameObject.activeInHierarchy); } }
  private Dictionary<Type,Component> components=new Dictionary<Type,Component>();
  public GameObject(string name) { this.name=name;transform=new Transform{gameObject=this,localScale=new Vector3(1,1,1)}; }
  public T AddComponent<T>() where T:Component,new() { T value=new T{gameObject=this};components[typeof(T)]=value;return value; }
  public T GetComponent<T>() where T:class { Component value;return components.TryGetValue(typeof(T),out value) && value!=null ? value as T:null; }
  public void SetActive(bool value) { if(destroyed)throw new Exception("Accessed destroyed panel");activeWrites++;activeSelf=value; }
  public GameObject Clone() {
   GameObject copy=new GameObject(name);copy.activeSelf=activeSelf;copy.transform.localScale=transform.localScale;
   if(GetComponent<UILabel>()!=null)copy.AddComponent<UILabel>();
   foreach(var child in transform.children){if(child!=null){GameObject c=child.gameObject.Clone();c.transform.parent=copy.transform;}}
   return copy;
  }
 }
 public class Transform:Component {
  public Vector3 localPosition,localScale;private Transform owner;
  public List<Transform> children=new List<Transform>();
  public Transform parent { get{return owner;} set{if(owner!=null)owner.children.Remove(this);owner=value;if(owner!=null)owner.children.Add(this);} }
  public Transform Find(string path) { string[] parts=path.Split('/');Transform here=this;
   foreach(string part in parts){Transform next=null;foreach(var child in here.children)if(child!=null&&child.gameObject.name==part){next=child;break;}if(next==null)return null;here=next;}return here;
  }
 }
 public class WaitForSeconds { public float duration;public WaitForSeconds(float duration){this.duration=duration;} }
}
public static class Scheduler {
 public class Pending { public IEnumerator iterator;public double due; }
 public static List<Pending> pending=new List<Pending>();public static double now;public static int delivered;
 public static void Reset() { pending.Clear();now=0;delivered=0; }
 public static void Start(IEnumerator iterator) { Resume(iterator); }
 private static void Resume(IEnumerator iterator) { if(!iterator.MoveNext())return;WaitForSeconds wait=iterator.Current as WaitForSeconds;
  pending.Add(new Pending{iterator=iterator,due=now+(wait==null?0:Math.Max(0,wait.duration))}); }
 public static void Fire(Pending entry) { pending.Remove(entry);now=Math.Max(now,entry.due);delivered++;Resume(entry.iterator); }
 public static void Next() { Pending first=pending[0];foreach(var e in pending)if(e.due<first.due)first=e;Fire(first); }
 public static void Drain() { int count=0;while(pending.Count>0){if(++count>100)throw new Exception("Unbounded callbacks");Next();} }
}
public class UILabel:Component {
 public object font;public string text;public Vector2 relativeSize=new Vector2(3,2);
}
public class InitGame {
 public static InitGame Instance=new InitGame();public Object prefab;public int reads;
 public Object GetCurrentSceneAssetPrefabObjectType(string name){reads++;if(name!="monsterTalkPanel")throw new Exception("Wrong prefab lookup case");return prefab;}
}
public static class GlobalUI { public static object font=new object();public static object GetUIFont(){return font;} }
public static class GameObjectTools {
 public static void SetParent(GameObject child,GameObject owner,bool reset){child.transform.parent=owner.transform;if(reset)child.transform.localScale=new Vector3(1,1,1);}
}
public static class Test {
 static MonsterTalkPanelControl control;static GameObject owner;
 static void Check(bool ok,string why){if(!ok)throw new Exception(why);}
 static void Call(string method){typeof(MonsterTalkPanelControl).GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(control,null);}
 static GameObject NativePrefab(){__NATIVE_FACTORY__}
 static void Reset(bool available=true,bool awake=true){Scheduler.Reset();Object.instantiateCalls=0;InitGame.Instance=new InitGame();if(available)InitGame.Instance.prefab=NativePrefab();owner=new GameObject("npc");control=owner.AddComponent<MonsterTalkPanelControl>();if(awake)Call("Awake");}
 static GameObject Panel(){Transform t=owner.transform.Find("monsterTalkPanel");return t==null?null:t.gameObject;}
 static UILabel Label(){return Panel().transform.Find("Text").GetComponent<UILabel>();}
 static GameObject Background(){return Panel().transform.Find("Background").gameObject;}
 static void Disable(){control.enabled=false;Call("OnDisable");}
 static void Run(string name,Action action){action();Console.WriteLine("PASS "+name);}
 public static int Main(){try{
  Run("native prefab binds uppercase Text and Background",()=>{Reset();Check(Panel()!=null&&Label()!=null&&Background()!=null,"Native contract binding");Check(Panel().transform.Find("text")==null,"Case fixture");});
  Run("native prefab starts hidden at retained offset and scale",()=>{Reset();var p=Panel();Check(!p.activeSelf&&p.transform.localPosition.x==40&&p.transform.localPosition.y==60&&p.transform.localPosition.z==-1.5f&&p.transform.localScale.x==1,"Position/hidden");});
  Run("bind applies current global UI font",()=>{Reset();Check(object.ReferenceEquals(Label().font,GlobalUI.font),"Font");});
  Run("reuses existing exact-case child without duplicate",()=>{Reset(true,false);var p=NativePrefab();p.transform.parent=owner.transform;Call("Awake");Check(Panel()==p&&Object.instantiateCalls==0,"Existing child not reused");});
  Run("missing prefab Awake returns without timer or child",()=>{Reset(false);Check(Panel()==null&&Scheduler.pending.Count==0,"Absent Awake");});
  Run("non-GameObject cache value cannot instantiate",()=>{Reset(false,false);InitGame.Instance.prefab=new Object();Call("Awake");Check(Object.instantiateCalls==0&&Panel()==null,"Wrong cache type");});
  Run("valid speech is visible with exact content",()=>{Reset();control.SetData("[00FF00]NPC speech[-]",3);Check(Panel().activeSelf&&Label().text=="[00FF00]NPC speech[-]","Speech");});
  Run("background autosize retains label geometry plus padding",()=>{Reset();Label().relativeSize=new Vector2(5,4);control.SetData("speech",3);var s=Background().transform.localScale;Check(s.x==100&&s.y==104&&s.z==0,"Autosize");});
  Run("valid speech hides after requested duration",()=>{Reset();control.SetData("speech",3);Check(Scheduler.pending.Count==1&&Scheduler.pending[0].due==3,"Duration");Scheduler.Drain();Check(!Panel().activeSelf,"Hide");});
  Run("zero duration schedules next-frame hide safely",()=>{Reset();control.SetData("speech",0);Scheduler.Drain();Check(!Panel().activeSelf,"Zero duration");});
  Run("negative duration remains normal timer semantics",()=>{Reset();control.SetData("speech",-1);Scheduler.Drain();Check(!Panel().activeSelf,"Negative duration");});
  Run("null content is no-op",()=>{Reset(false);int reads=InitGame.Instance.reads;control.SetData(null,3);Check(Scheduler.pending.Count==0&&InitGame.Instance.reads==reads,"Null content");});
  Run("empty content is no-op",()=>{Reset();control.SetData("",3);Check(!Panel().activeSelf&&Scheduler.pending.Count==0,"Empty content");});
  Run("null content preserves currently displayed message",()=>{Reset();control.SetData("keep",3);control.SetData(null,1);Check(Label().text=="keep"&&Panel().activeSelf&&Scheduler.pending.Count==1,"Null replaced speech");});
  Run("nonempty whitespace retains previous content eligibility",()=>{Reset();control.SetData(" ",3);Check(Panel().activeSelf&&Label().text==" ","Whitespace");});
  Run("older hide cannot hide newer message",()=>{Reset();control.SetData("old",1);control.SetData("new",5);Scheduler.Next();Check(Panel().activeSelf&&Label().text=="new","Stale hide");Scheduler.Drain();Check(!Panel().activeSelf,"Latest hide");});
  Run("repeated identical message renews hide lifetime",()=>{Reset();control.SetData("same",1);control.SetData("same",5);Scheduler.Next();Check(Panel().activeSelf,"Renewal");Scheduler.Drain();Check(!Panel().activeSelf,"Renewed hide");});
  Run("late cached prefab retries and displays full duration",()=>{Reset(false);control.SetData("late",3);Check(Scheduler.pending.Count==1&&Scheduler.pending[0].due==0.25,"Retry delay");InitGame.Instance.prefab=NativePrefab();Scheduler.Next();Check(Panel().activeSelf&&Label().text=="late"&&Scheduler.pending[0].due==3.25,"Late binding");Scheduler.Drain();Check(!Panel().activeSelf,"Late hide");});
  Run("missing prefab retry is bounded",()=>{Reset(false);control.SetData("late",3);Scheduler.Drain();Check(Scheduler.delivered==8&&InitGame.Instance.reads==10&&Panel()==null,"Retry bound");});
  Run("later ordinary request recovers after exhausted retry",()=>{Reset(false);control.SetData("old",3);Scheduler.Drain();InitGame.Instance.prefab=NativePrefab();control.SetData("next",2);Check(Panel().activeSelf&&Label().text=="next","Future recovery");Scheduler.Drain();});
  Run("latest missing-prefab request invalidates prior retry",()=>{Reset(false);control.SetData("old",3);control.SetData("new",3);InitGame.Instance.prefab=NativePrefab();Scheduler.Next();Check(Panel()==null,"Old retry bound");Scheduler.Next();Check(Label().text=="new"&&Panel().activeSelf,"Latest retry");Scheduler.Drain();});
  Run("null pending content call does not invalidate real request",()=>{Reset(false);control.SetData("real",3);control.SetData(null,3);InitGame.Instance.prefab=NativePrefab();Scheduler.Next();Check(Label().text=="real","Pending null");Scheduler.Drain();});
  Run("disabled controller rejects new speech",()=>{Reset();Disable();control.SetData("ignored",3);Check(!Panel().activeSelf&&Scheduler.pending.Count==0,"Disabled SetData");});
  Run("inactive owner rejects new speech",()=>{Reset();owner.activeSelf=false;control.SetData("ignored",3);Check(Scheduler.pending.Count==0&&!Panel().activeSelf,"Inactive owner");});
  Run("disable hides current speech and invalidates hide",()=>{Reset();control.SetData("speech",3);Disable();int writes=Panel().activeWrites;Scheduler.Drain();Check(!Panel().activeSelf&&Panel().activeWrites==writes,"Disable stale hide");});
  Run("disable cancels pending binding without new callbacks",()=>{Reset(false);control.SetData("speech",3);Disable();InitGame.Instance.prefab=NativePrefab();Scheduler.Drain();Check(Panel()==null&&Scheduler.delivered==1,"Disabled retry");});
  Run("destroyed controller retry does not access owner",()=>{Reset(false);control.SetData("speech",3);control.destroyed=true;InitGame.Instance.prefab=NativePrefab();Scheduler.Drain();Check(Panel()==null,"Destroyed component retry");});
  Run("destroyed owner retry does not bind",()=>{Reset(false);control.SetData("speech",3);owner.destroyed=true;InitGame.Instance.prefab=NativePrefab();Scheduler.Drain();Check(Object.instantiateCalls==0,"Destroyed owner retry");});
  Run("destroyed owner hide does not touch panel",()=>{Reset();control.SetData("speech",3);int writes=Panel().activeWrites;owner.destroyed=true;Scheduler.Drain();Check(Panel().activeWrites==writes,"Destroyed owner hide");});
  Run("destroyed panel hide is safe",()=>{Reset();control.SetData("speech",3);Panel().destroyed=true;Scheduler.Drain();});
  Run("destroyed panel recreated on next ordinary request",()=>{Reset();control.SetData("old",1);var old=Panel();old.destroyed=true;control.SetData("new",5);Check(Panel()!=old&&Label().text=="new"&&Object.instantiateCalls==2,"Replacement");Scheduler.Next();Check(Panel().activeSelf,"Old panel timer");Scheduler.Drain();});
  Run("destroyed label rebinding finds replacement component",()=>{Reset();Label().destroyed=true;Panel().transform.Find("Text").gameObject.AddComponent<UILabel>();control.SetData("new",3);Check(Label().text=="new"&&Panel().activeSelf,"Label rebind");Scheduler.Drain();});
  Run("missing uppercase Text cannot dereference lowercase sibling",()=>{Reset(true,false);var p=NativePrefab();p.transform.Find("Text").gameObject.name="text";p.transform.parent=owner.transform;Call("Awake");control.SetData("case",3);Check(Scheduler.pending.Count==1,"Case mismatch retry");p.transform.Find("text").gameObject.name="Text";Scheduler.Next();Check(Label().text=="case","Correct-case late bind");Scheduler.Drain();});
  Run("missing Background can arrive before retry",()=>{Reset();var bg=Background();bg.transform.parent=null;control.SetData("late background",3);Check(Scheduler.pending.Count==1,"Missing background");bg.transform.parent=Panel().transform;Scheduler.Next();Check(Panel().activeSelf&&Label().text=="late background","Background recovery");Scheduler.Drain();});
  Run("missing UILabel can arrive before retry",()=>{Reset();Label().destroyed=true;control.SetData("late label",3);Check(Scheduler.pending.Count==1,"Missing label");Panel().transform.Find("Text").gameObject.AddComponent<UILabel>();Scheduler.Next();Check(Label().text=="late label","Label recovery");Scheduler.Drain();});
  Run("re-enabled controller ignores old retry and accepts new request",()=>{Reset(false);control.SetData("old",3);Disable();control.enabled=true;InitGame.Instance.prefab=NativePrefab();control.SetData("new",4);Scheduler.Next();Check(Label().text=="new"&&Panel().activeSelf,"Reenabled stale retry");Scheduler.Drain();});
  Run("scene cache cleared after binding keeps valid child speech",()=>{Reset();InitGame.Instance.prefab=null;control.SetData("retained",3);Check(Panel().activeSelf&&Label().text=="retained"&&Object.instantiateCalls==1,"Cache clear valid child");Scheduler.Drain();});
  Run("font refresh applies to reused current label",()=>{Reset();var old=GlobalUI.font;GlobalUI.font=new object();control.SetData("new font",3);Check(object.ReferenceEquals(Label().font,GlobalUI.font)&&!object.ReferenceEquals(Label().font,old),"Font refresh");Scheduler.Drain();});
  Run("destroyed controller OnDisable remains safe with dead panel",()=>{Reset();Panel().destroyed=true;Call("OnDisable");});
  return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
'''

if __name__ == '__main__':
    raise SystemExit(main())
