"""Exercise production research-effect methods with a controlled coroutine scheduler.

The scheduler deliberately drops stopped iterators without disposing them, so
cleanup must come from the production refresh/disable paths. It neither launches
Unity nor accesses a player, network, account, database or game progression.
"""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / 'Assets/Scripts/UI/MagicTower/NewMagicTower/NewMagicTowerPoolControl.cs'


def method(source, signature):
    start = source.index(signature)
    end = source.index('{', start) + 1
    depth = 1
    while depth:
        depth += (source[end] == '{') - (source[end] == '}')
        end += 1
    return source[start:end]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--editor', type=Path, default=Path('/home/dev/tools/unity/2017.4.40f1/Editor'))
    parser.add_argument('--output-dir', type=Path, required=True)
    args = parser.parse_args()
    text = SOURCE.read_text()
    signatures = [
        'void OnDisable()', 'void OnDestroy()', 'private void CancelPoolWork()',
        'private void PrepareResearchEffect()', 'private bool CanShowResearchEffect()',
        'private void RestoreResearchEffect()', 'private void FinishPoolRefresh(SkillInfo info)',
        'void Update()', 'private void CancelHiddenResearchEffect()', 'private void RefreshResearchCounts()',
        'public void SpringMagicPoolPanel(bool isMove, Vector3 v)',
        'public void RefreshMagicPool(SkillInfo info)', 'private bool CheckUpMagicType(int line)',
        'private IEnumerator InitMagicPool(SkillInfo info)',
        'private IEnumerator DelayEffect(GameObject temp)',
        'private Vector3 PerfencePosition(Transform parent,Transform target)',
        'public void EquipSkillDarkShow(string skillNo, bool equip = true)',
        'public void ShowEffect()', 'private IEnumerator DelayShowEffect()',
        'private IEnumerator InitEffect(bool flag)',
    ]
    actual = '\n'.join(method(text, signature) for signature in signatures)
    harness = HARNESS.replace('__PRODUCTION_METHODS__', actual)
    output = args.output_dir.resolve()
    output.mkdir(parents=True, exist_ok=True)
    cs = output / 'MagicResearchEffectLifecycle.cs'
    cs.write_text(harness)
    mono = args.editor / 'Data/MonoBleedingEdge/bin/mono'
    config = args.editor / 'Data/MonoBleedingEdge/etc/mono/config'
    compiler = args.editor / 'Data/MonoBleedingEdge/lib/mono/4.5/mcs.exe'
    exe = cs.with_suffix('.exe')
    compile_result = subprocess.run([str(mono), '--config', str(config), str(compiler),
                                     '-langversion:6', '-out:' + str(exe), str(cs)],
                                    capture_output=True, text=True)
    (output / 'compile.log').write_text(compile_result.stdout + compile_result.stderr)
    if compile_result.returncode:
        print(compile_result.stdout + compile_result.stderr)
        return compile_result.returncode
    run = subprocess.run([str(mono), '--config', str(config), str(exe)], capture_output=True, text=True)
    (output / 'run.log').write_text(run.stdout + run.stderr)
    cases = [line[5:] for line in run.stdout.splitlines() if line.startswith('PASS ')]
    report = {
        'passed': run.returncode == 0, 'case_count': len(cases), 'passed_cases': cases,
        'scope': 'Exact production pool/effect/lifecycle method bodies, compiled with controlled Unity/UI types and a finite coroutine scheduler. Stopping work does not dispose iterators.',
        'source': str(SOURCE.relative_to(ROOT)),
        'source_sha256': hashlib.sha256(SOURCE.read_bytes()).hexdigest(),
        'methods': signatures,
        'limitations': ['Controlled scheduler and component values do not establish Unity callback/render timing, particles, clipping, pointer hit testing or real server-authoritative research. Native/live checks remain separate.'],
    }
    report_path = output / 'magic-research-effect-lifecycle.json'
    report_path.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps({'passed': report['passed'], 'case_count': len(cases), 'report': str(report_path)}))
    if run.returncode:
        print(run.stdout + run.stderr)
    return run.returncode


HARNESS = r'''
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace UnityEngine {
 public struct Vector2 { public float x,y; }
 public struct Vector3 {
  public float x,y,z; public Vector3(float a,float b,float c){x=a;y=b;z=c;}
  public static Vector3 zero {get{return new Vector3();}}
  public override bool Equals(object x){if(!(x is Vector3))return false;var a=(Vector3)x;return this.x==a.x&&y==a.y&&z==a.z;}
  public override int GetHashCode(){return x.GetHashCode()^y.GetHashCode()^z.GetHashCode();}
 }
 public struct Color {public Color(float r,float g,float b){} public static Color white {get{return new Color();}}}
 public class WaitForSeconds {public WaitForSeconds(float value){}}
 public class Coroutine {public IEnumerator iterator;}
 public class Component {
  public static implicit operator bool(Component value){return !object.ReferenceEquals(value,null);}
  public GameObject gameObject;public Transform transform{get{return gameObject.transform;}}
  public T GetComponent<T>() where T:class{return gameObject.GetComponent<T>();}
 }
 public class MonoBehaviour:Component {
  public bool enabled=true;
  public bool isActiveAndEnabled {get{return enabled&&gameObject.activeInHierarchy;}}
  public List<Coroutine> scheduled=new List<Coroutine>();
  public Coroutine StartCoroutine(IEnumerator iterator){
   var c=new Coroutine{iterator=iterator};if(iterator.MoveNext())scheduled.Add(c);return c;
  }
  // Unity cleanup must not depend on iterator finally running on cancellation.
  public void StopAllCoroutines(){scheduled.Clear();}
  public void Step(){foreach(var c in scheduled.ToArray()){if(!scheduled.Contains(c))continue;if(!c.iterator.MoveNext())scheduled.Remove(c);}}
  public void Drain(){for(int i=0;scheduled.Count>0&&i<50;++i)Step();if(scheduled.Count>0)throw new Exception("Unbounded scheduler");}
 }
 public class Transform:Component {
  public Transform parent;public List<Transform> children=new List<Transform>();
  public Vector3 localPosition,position,localScale;
  public string name{get{return gameObject.name;}set{gameObject.name=value;}}
  public int childCount{get{return children.Count;}}
  public Transform GetChild(int i){return children[i];}
  public Transform Find(string path){Transform t=this;foreach(string part in path.Split('/')){Transform found=null;foreach(var child in t.children)if(child.name==part){found=child;break;}t=found;if(t==null)return null;}return t;}
  public Vector3 InverseTransformPoint(Vector3 point){return point;}
 }
 public class GameObject {
  public string name;public bool activeSelf=true;public Transform transform;
  public bool activeInHierarchy{get{return activeSelf&&(transform.parent==null||transform.parent.gameObject.activeInHierarchy);}}
  Dictionary<Type,object> components=new Dictionary<Type,object>();
  public GameObject(string name){this.name=name;transform=new Transform{gameObject=this};}
  public GameObject Child(string name){var g=new GameObject(name);g.transform.parent=transform;transform.children.Add(g.transform);return g;}
  public T Add<T>() where T:Component,new(){var c=new T{gameObject=this};components[typeof(T)]=c;return c;}
  public T GetComponent<T>() where T:class{object value;return components.TryGetValue(typeof(T),out value)?value as T:null;}
  public void SetActive(bool value){activeSelf=value;}
 }
 public class BoxCollider:Component {public Vector3 center;}
 public static class Debug {public static void Log(object value){}}
}
class TweenPosition:Component {public bool enabled;public static TweenPosition Begin(GameObject go,float duration,Vector3 target){var t=go.GetComponent<TweenPosition>()??go.Add<TweenPosition>();t.enabled=true;go.transform.localPosition=target;return t;}}
class SpringPanel {public static void Begin(GameObject go,Vector3 target,float value){}}
class NewMagicTowerStudyMagicControl:MonoBehaviour {public bool isEnoughStudyMagic=true;public int refreshes;public void RefreshControl(){++refreshes;}}
class NewMagicTowerControl:Component {public int refreshes,shownStudy,shownComplex;public void RefushProts(){++refreshes;shownStudy=NewMagicTowerModel.Instance.skillStudyPatchNum;shownComplex=NewMagicTowerModel.Instance.skillComplexPatchNum;}}
class UISprite:Component {public string spriteName;public Color color;}
class UILabel:Component {public string text;}
class UIEventListener {
 public Action<GameObject,GameObject> onDrop;public Action<GameObject> onClick;public Action<GameObject,bool> onPress;public Action<GameObject,Vector2> onDrag;
 static Dictionary<GameObject,UIEventListener> values=new Dictionary<GameObject,UIEventListener>();
 public static UIEventListener Get(GameObject go){UIEventListener l;if(!values.TryGetValue(go,out l)){l=new UIEventListener();values[go]=l;}return l;}
}
class SkillInfo {public string No="Spell",SkillId="Magic",SkillImage="icon",Name="Spell";public int Line=1,Level=1;}
class NewMagicTowerModel {public int skillStudyPatchNum,skillComplexPatchNum;public static NewMagicTowerModel Instance=new NewMagicTowerModel();public List<SkillInfo> MagicPool=new List<SkillInfo>();public Dictionary<int,SkillInfo> CollocateSkill=new Dictionary<int,SkillInfo>();}
static class Global {public static float AsyncLoadDelayTime=0.1f;}
static class NGUITools {
 public static GameObject AddChild(GameObject parent,GameObject template){
  var go=parent.Child("Spell");go.Child("new");go.Child("select");go.Child("lv1").Add<UISprite>();go.Child("lv2").Add<UISprite>();go.Child("icon").Add<UISprite>();go.Child("Label").Add<UILabel>();return go;
 }
}
class NewMagicTowerPoolControl:MonoBehaviour {
 enum MagicPoolType {All,ZhaoHuan=4,GuangMing=2,HeiAn=3,PoHuai=1,Null=-1}
 MagicPoolType currentType=MagicPoolType.All;
 GameObject MagicItem,MagicPoolParent,studyEffect;Transform UpSkillProp;
 Vector3 currentBoxCollider,researchMovePosition;
 BoxCollider modalCollider;NewMagicTowerStudyMagicControl studyMagicControl;
 bool researchEffectActive,researchAnimationStarted,researchColliderMoved;
 void ArmyDropEvent(GameObject a,GameObject b){} void ArmyClickEvent(GameObject a){} void ArmyPressEvent(GameObject a,bool b){} void ArmyDragEvent(GameObject a,Vector2 b){}
 __PRODUCTION_METHODS__
 static int checks;
 static void Check(bool value,string text){if(!value)throw new Exception(text);++checks;Console.WriteLine("PASS "+text);}
 static readonly Vector3 OriginalCenter=new Vector3(341f,-72f,2.25f),OriginalMove=new Vector3(7f,11f,-3f);
 static NewMagicTowerPoolControl Fixture(){
  NewMagicTowerModel.Instance=new NewMagicTowerModel();
  var root=new GameObject("root");var pool=root.Child("pool").Add<NewMagicTowerPoolControl>();
  pool.modalCollider=root.Add<BoxCollider>();pool.modalCollider.center=OriginalCenter;
  root.Add<NewMagicTowerControl>();pool.studyMagicControl=root.Child("StudyMagic").Add<NewMagicTowerStudyMagicControl>();
  pool.studyEffect=pool.studyMagicControl.gameObject.Child("effects");
  pool.studyEffect.Child("effect_yanjiumofa").SetActive(false);pool.studyEffect.Child("effect_yanjiumofa_02").SetActive(false);
  var move=pool.studyEffect.Child("effect_yanjiumofa_move");move.SetActive(false);var target=move.Child("move");target.transform.localPosition=OriginalMove;target.Add<TweenPosition>();
  pool.UpSkillProp=root.Child("prop").transform;
  pool.MagicPoolParent=pool.gameObject.Child("grid");pool.MagicItem=root.Child("template");
  var pos=pool.gameObject.Child("Pos");pos.Child("mMagicPool").Child("magicPanel");
  return pool;
 }
 void AssertReady(string name){
  bool okay=studyMagicControl.isEnoughStudyMagic&&!researchEffectActive&&!researchAnimationStarted&&!researchColliderMoved&&modalCollider.center.Equals(OriginalCenter);
  foreach(var child in studyEffect.transform.children)okay&=!child.gameObject.activeSelf;
  var move=studyEffect.transform.Find("effect_yanjiumofa_move/move");okay&=move.localPosition.Equals(OriginalMove)&&!move.GetComponent<TweenPosition>().enabled;
  Check(okay,name);
 }
 static void IdleState(){var p=Fixture();p.studyMagicControl.isEnoughStudyMagic=false;p.RefreshMagicPool(null);Check(!p.studyMagicControl.isEnoughStudyMagic,"ordinary empty refresh preserves unrelated gate");}
 static void CancelBeforeDelay(){var p=Fixture();p.ShowEffect();Check(p.researchEffectActive&&!p.studyMagicControl.isEnoughStudyMagic&&p.scheduled.Count==1,"conversion effect owns pending gate before delay");p.RefreshMagicPool(null);p.Drain();p.AssertReady("empty-pool refresh cancels initial delay and restores effects");}
 static void CancelMiddle(){var p=Fixture();p.ShowEffect();p.Step();Check(p.modalCollider.center.x==OriginalCenter.x&&p.modalCollider.center.y==OriginalCenter.y&&p.modalCollider.center.z==-6.8f,"temporary modal depth retains original XY");p.RefreshMagicPool(null);p.Drain();p.AssertReady("refresh during InitEffect restores exact nonzero collider Z and moving position");}
 static void DisableMiddle(){var p=Fixture();p.ShowEffect();p.Step();p.Step();p.enabled=false;p.OnDisable();p.Drain();p.AssertReady("disable during second effect delay cancels without iterator disposal");p.studyMagicControl.isEnoughStudyMagic=false;p.OnDestroy();Check(!p.studyMagicControl.isEnoughStudyMagic,"destroy after disable is idempotent and preserves later gate");}
 static void DisableFirst(){var p=Fixture();p.ShowEffect();p.enabled=false;p.OnDisable();p.Drain();p.AssertReady("disable before effect starts hides all owned artwork");}
 static void DisabledEntry(){var p=Fixture();p.enabled=false;p.ShowEffect();p.AssertReady("disabled ShowEffect releases response gate without scheduling");Check(p.scheduled.Count==0,"disabled ShowEffect schedules no work");var info=new SkillInfo();NewMagicTowerModel.Instance.MagicPool.Add(info);p.RefreshMagicPool(info);p.AssertReady("disabled refresh with result schedules no effect");Check(p.scheduled.Count==0,"disabled refresh schedules no list work");}
 static void MissingView(){var p=Fixture();p.MagicItem=null;p.studyMagicControl.isEnoughStudyMagic=false;p.RefreshMagicPool(new SkillInfo());p.AssertReady("missing list/template releases owned success gate");}
 static void FilteredSpell(){var p=Fixture();var info=new SkillInfo();p.currentType=MagicPoolType.ZhaoHuan;NewMagicTowerModel.Instance.MagicPool.Add(info);p.studyMagicControl.isEnoughStudyMagic=false;p.RefreshMagicPool(info);p.Drain();p.AssertReady("actual list iterator releases result hidden by selected filter");Check(p.MagicPoolParent.transform.childCount==0,"hidden result creates no false visible card");}
 static void NormalSpell(){var p=Fixture();var info=new SkillInfo();NewMagicTowerModel.Instance.MagicPool.Add(info);p.RefreshMagicPool(info);Check(p.researchAnimationStarted&&p.MagicPoolParent.transform.childCount==1,"actual list iterator starts visible spell effect");p.Step();p.Step();Check(p.studyEffect.transform.Find("effect_yanjiumofa_02").gameObject.activeSelf,"spell effect reaches second visual phase");p.Drain();p.AssertReady("new-spell effect completes and restores exact state");Check(p.studyMagicControl.refreshes==1,"new-spell completion refreshes study UI once");}
 static void NormalConversion(){var p=Fixture();p.ShowEffect();p.Drain();p.AssertReady("conversion effect completes and restores exact state");Check(p.transform.parent.GetComponent<NewMagicTowerControl>().refreshes==1,"conversion response refreshes local tower token counts once");}
 static void Superseded(){var p=Fixture();p.ShowEffect();p.Step();p.ShowEffect();p.Drain();p.AssertReady("new response cancels previous effect before caching baseline");Check(p.transform.parent.GetComponent<NewMagicTowerControl>().refreshes==2,"each superseding response refreshes counts once without delayed callback");}
 static void MissingTarget(){var p=Fixture();p.ShowEffect();p.UpSkillProp=null;p.Drain();p.AssertReady("target removed during delay releases gate and artwork");p=Fixture();p.PrepareResearchEffect();p.StartCoroutine(p.DelayEffect(null));p.Drain();p.AssertReady("spell target removed during delay restores state");}
 static void GuardedResumption(){var p=Fixture();p.ShowEffect();p.Step();p.enabled=false;p.Step();p.AssertReady("late coroutine resumption after disable cannot advance visuals");}
 static void EmptyIncoming(){var p=Fixture();p.studyMagicControl.isEnoughStudyMagic=false;p.RefreshMagicPool(new SkillInfo());p.Drain();p.AssertReady("empty result pool releases response-owned gate");}

 static void ResponseAfterTabSwitch(){
  var p=Fixture();var info=new SkillInfo();var model=NewMagicTowerModel.Instance;model.MagicPool.Add(info);model.skillStudyPatchNum=19;model.skillComplexPatchNum=4;
  p.studyMagicControl.gameObject.SetActive(false);p.RefreshMagicPool(info);p.Update();p.AssertReady("new-spell response after tab switch immediately suppresses research visual");p.Drain();
  Check(model.MagicPool.Count==1&&model.MagicPool[0]==info&&model.skillStudyPatchNum==19&&model.skillComplexPatchNum==4,"hidden new-spell visual preserves accepted model and resource counters");
  Check(p.MagicPoolParent.transform.childCount==1,"hidden research owner still permits shared pool list construction");
 }
 static void DuplicateAfterTabSwitch(){
  var p=Fixture();var model=NewMagicTowerModel.Instance;model.skillStudyPatchNum=18;model.skillComplexPatchNum=7;
  p.studyMagicControl.gameObject.SetActive(false);p.ShowEffect();p.AssertReady("duplicate response after tab switch schedules no hidden effect");
  var tower=p.transform.parent.GetComponent<NewMagicTowerControl>();Check(p.scheduled.Count==0&&tower.refreshes==1&&tower.shownStudy==18&&tower.shownComplex==7,"suppressed duplicate response refreshes visible authoritative token counts immediately");
  Check(model.skillStudyPatchNum==18&&model.skillComplexPatchNum==7,"suppressed duplicate keeps authoritative token counters");
  p.studyMagicControl.gameObject.SetActive(true);p.Update();p.Drain();p.AssertReady("returning to Research cannot resurrect suppressed duplicate visuals");
 }
 int preservedPoolWork;
 IEnumerator OrdinaryPoolWork(){yield return null;++preservedPoolWork;}
 static void OwnerHiddenDuringEffect(){
  var p=Fixture();p.ShowEffect();p.Step();Check(p.researchColliderMoved,"research owner hide fixture reaches foreground collider phase");
  p.StartCoroutine(p.OrdinaryPoolWork());p.studyMagicControl.gameObject.SetActive(false);p.Update();p.AssertReady("tab hide during InitEffect immediately restores collider and gate");
  p.Step();Check(p.preservedPoolWork==1,"tab-hide cleanup preserves ordinary pool coroutines");p.Drain();p.AssertReady("hidden late callback cannot reactivate effect after cleanup");
 }
 static void OwnerDisabledDuringEffect(){
  var p=Fixture();p.ShowEffect();p.Step();p.studyMagicControl.enabled=false;p.Update();p.AssertReady("disabled Research control restores effect while shared pool stays active");
  p.studyMagicControl.enabled=true;p.Drain();p.AssertReady("reenabled Research control cannot resume cancelled effect");
  p=Fixture();p.studyMagicControl.enabled=false;p.ShowEffect();p.AssertReady("duplicate response to disabled Research control releases owned gate");Check(p.scheduled.Count==0,"disabled Research control schedules no visual");
 }
 static void HideDuringNewSpellList(){
  var p=Fixture();var model=NewMagicTowerModel.Instance;var info=new SkillInfo();model.MagicPool.Add(info);model.MagicPool.Add(new SkillInfo{No="Other1"});model.MagicPool.Add(new SkillInfo{No="Other2"});
  p.RefreshMagicPool(info);p.studyMagicControl.gameObject.SetActive(false);p.Update();p.Drain();p.AssertReady("tab hide cancels new-spell visuals through remaining list frames");
  Check(p.MagicPoolParent.transform.childCount==3&&model.MagicPool.Count==3,"tab-hide cleanup preserves full list construction and accepted spells");
 }
 public static void Main(){ResponseAfterTabSwitch();DuplicateAfterTabSwitch();OwnerHiddenDuringEffect();OwnerDisabledDuringEffect();HideDuringNewSpellList();IdleState();CancelBeforeDelay();CancelMiddle();DisableMiddle();DisableFirst();DisabledEntry();MissingView();FilteredSpell();NormalSpell();NormalConversion();Superseded();MissingTarget();GuardedResumption();EmptyIncoming();Console.WriteLine("CHECKS "+checks);}
}
'''


if __name__ == '__main__':
    raise SystemExit(main())
