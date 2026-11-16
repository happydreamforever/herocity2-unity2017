"""Exercise actual star-card callback bodies without Unity, networking or game-state changes."""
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
    target = root / 'Assets/Scripts/UI/ArmToFuse/StarOfArmPanel.cs'
    owner_path = root / 'Assets/Scripts/UI/ArmToFuse/InItToCallAndStarUpOfArm.cs'
    entity_path = root / 'Assets/Scripts/Entity/PackBean/armyfusemgt/ArmyStarUpInfo.cs'
    source = target.read_text()
    signatures = ['private bool TryGetArmyCard(GameObject card, out ArmyStarUpInfo info)',
                  'void OnDropYetChooseArm(GameObject go, GameObject to)',
                  'void OnPress(GameObject go, bool isPress)',
                  'void OnShowArmyInfo(GameObject go)',
                  'private void ShowCurExpInfo(ArmyStarUpInfo armyStarUpInfo)']
    callbacks = '\n'.join(method(source, signature) for signature in signatures)
    lookup = method(owner_path.read_text(), 'public ArmyStarUpInfo GetArmIdByArmDic(int index)')
    harness = STUBS.replace('__LOOKUP__', lookup).replace('__CALLBACKS__', callbacks)
    output = args.output_dir.resolve()
    output.mkdir(parents=True, exist_ok=True)
    (output / 'StarCardCallbacks.cs').write_text(harness)
    (output / 'ArmyStarUpInfo.cs').write_text(entity_path.read_text())
    mono = args.editor / 'Data/MonoBleedingEdge/bin/mono'
    framework = args.editor / 'Data/MonoBleedingEdge/lib/mono/4.5'
    config = args.editor / 'Data/MonoBleedingEdge/etc/mono/config'
    executable = output / 'StarCardCallbacks.exe'
    command = [str(mono), '--config', str(config), str(framework / 'mcs.exe'),
               '-langversion:6', '-out:' + str(executable),
               str(output / 'StarCardCallbacks.cs'), str(output / 'ArmyStarUpInfo.cs')]
    compile_run = subprocess.run(command, capture_output=True, text=True)
    (output / 'compile.log').write_text(compile_run.stdout + compile_run.stderr)
    if compile_run.returncode:
        print(compile_run.stdout + compile_run.stderr)
        return compile_run.returncode
    run = subprocess.run([str(mono), '--config', str(config), str(executable)],
                         capture_output=True, text=True)
    (output / 'run.log').write_text(run.stdout + run.stderr)
    cases = [line[5:] for line in run.stdout.splitlines() if line.startswith('PASS ')]
    report = {'scope': 'Actual production callback/lookup bodies and protocol entity, compiled with controlled GUI/model doubles. No Unity/native rendering, network or database calls.',
              'source_sha256': {str(p.relative_to(root)): hashlib.sha256(p.read_bytes()).hexdigest()
                                for p in [target, owner_path, entity_path]},
              'methods': signatures, 'passed': run.returncode == 0,
              'case_count': len(cases), 'passed_cases': cases,
              'limitations': ['This verifies callback validation/selection transitions; real drag hit-testing, guide routing, render state and server-authoritative star upgrades still require private live testing.']}
    (output / 'star-card-callback-regression.json').write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps({'passed': report['passed'], 'case_count': len(cases),
                      'report': str(output / 'star-card-callback-regression.json')}))
    if run.returncode:
        print(run.stderr)
    return run.returncode


STUBS = r'''
using System;
using System.Collections.Generic;
using UnityEngine;
namespace UnityEngine {
 public struct Vector3 { public float x,y,z; public Vector3(float a,float b,float c){x=a;y=b;z=c;} }
 public class Transform { GameObject owner; public Transform(GameObject go){owner=go;} public string name{get{return owner.name;}set{owner.name=value;}} public Vector3 localPosition; }
 public class GameObject {
  public string name; public Transform transform; public bool active; Dictionary<Type,object> components=new Dictionary<Type,object>();
  public GameObject(string text,bool card=true){name=text;transform=new Transform(this);if(card)components[typeof(ArmChooseItem)]=new ArmChooseItem();}
  public T GetComponent<T>() where T:class {object result;return components.TryGetValue(typeof(T),out result)?result as T:null;}
  public void Add<T>(T value){components[typeof(T)]=value;}
  public GameObject gameObject{get{return this;}}
  public void SetActive(bool value){active=value;}
 }
}
public abstract class MessageBody { public abstract void setSequnce(ProtocolSequence ps); }
public class ProtocolSequence { public void add(string name){} }
public class ArmChooseItem {}
public static class Mathf {public static float Clamp01(float x){return Math.Max(0f,Math.Min(1f,x));}}
public class UILabel {public string text;}
public class UISlider {public float sliderValue;}
public class UITweener {}
public class TweenSlider:UITweener {
 public Action<UITweener> onFinished;public static TweenSlider last;public static float lastDuration;
 public static TweenSlider Begin(GameObject go,float duration,float value){
  if(float.IsNaN(duration)||float.IsInfinity(duration)||duration<0||float.IsNaN(value)||float.IsInfinity(value))throw new Exception("Nonfinite progress tween");
  go.GetComponent<UISlider>().sliderValue=value;lastDuration=duration;last=new TweenSlider();return last;
 }
}
public class ArmyInfo { public int id; }
public class InItToCallAndStarUpOfArm {
 public static InItToCallAndStarUpOfArm Instance;
 public Dictionary<int,ArmyStarUpInfo> mArmDic=new Dictionary<int,ArmyStarUpInfo>();
 public List<object> mSoulList=new List<object>();
 __LOOKUP__
}
public static class NGUITools { public static int clones;public static GameObject AddChild(GameObject parent,GameObject child){++clones;return new GameObject(child.name);} }
public enum AudioType {Yinyue_zhuangbeibudui,Yinyue_tongyong,Yinyue_xuanzebudui}
public class AudioManagerControl { public static AudioManagerControl Instance=new AudioManagerControl();public void PlayAudio(AudioType type){} }
public static class UnityTimer { public static List<Action> actions=new List<Action>();public static void Start(object owner,float seconds,Action action){actions.Add(action);} public static void Run(){var pending=actions.ToArray();actions.Clear();foreach(var action in pending)action();} }
public static class UIConfig {public const int ArmInfoPanel=1;public const int CurosrIconPanel=2;}
public class CurosrIconControl {public static string lastCard;public void SetGameObject(GameObject card){lastCard=card.name;}}
public class GUIManager {
 public static GUIManager Instance=new GUIManager();public GameObject cursor;public int detailsOpened;
 public GameObject GetUIView(int id){return id==2?cursor:null;}
 public void AddUIView(int id){if(id==2){cursor=new GameObject("cursor",false);cursor.Add(new CurosrIconControl());}else ++detailsOpened;}
}
public class ArmyLoader {public bool missing;public ArmyInfo GetArmyById(int id){return missing?null:new ArmyInfo{id=id};}}
public static class XMLManager {public static ArmyLoader ArmyInfo=new ArmyLoader();}
public class ArmInfoPanel {public static ArmInfoPanel Instance=new ArmInfoPanel();public int lastId,lastStar;public void SetArmyInfo(ArmyInfo info,int star,int limit){lastId=info.id;lastStar=star;}}
public class Panel {
 public ArmyStarUpInfo mStarUpInfoOfArmy;public int mNeedStarUpArmId,mCurStar,mCanStarUpExp,mBefore,mArmyLimit;public bool bEnterPress;public int clears,soulLists;public ArmyStarUpInfo shown;public GameObject mStarUpExp,mStarUpExp1;public UILabel mStarUpExp1Label=new UILabel();
 public Panel(){mStarUpExp=new GameObject("preview",false);mStarUpExp.Add(new UISlider());mStarUpExp1=new GameObject("current",false);mStarUpExp1.Add(new UISlider());}
 void BoolShowArmChooseTip(GameObject go,bool show){}
 void ClearArmList(){++clears;}
 void CreateSoulList(List<object> souls){++soulLists;}
 __CALLBACKS__
 public void Drop(GameObject target,GameObject card){OnDropYetChooseArm(target,card);}
 public void Press(GameObject card,bool pressed){OnPress(card,pressed);}
 public void Details(GameObject card){OnShowArmyInfo(card);}
 public void Progress(ArmyStarUpInfo info,int selected,int before,float current,float preview){mCanStarUpExp=selected;mBefore=before;mStarUpExp1.GetComponent<UISlider>().sliderValue=current;mStarUpExp.GetComponent<UISlider>().sliderValue=preview;ShowCurExpInfo(info);}
 public float Current{get{return mStarUpExp1.GetComponent<UISlider>().sliderValue;}}
 public float Preview{get{return mStarUpExp.GetComponent<UISlider>().sliderValue;}}
}
public static class Program {
 static void Check(bool value,string test){if(!value)throw new Exception("FAIL "+test);Console.WriteLine("PASS "+test);}
 static ArmyStarUpInfo Info(int id,int star){var x=new ArmyStarUpInfo();x.setArmyId(id);x.setStar(star);x.setArmyLimit(200);return x;}
 static Panel Reset(){InItToCallAndStarUpOfArm.Instance=new InItToCallAndStarUpOfArm();NGUITools.clones=0;UnityTimer.actions.Clear();GUIManager.Instance=new GUIManager();XMLManager.ArmyInfo=new ArmyLoader();CurosrIconControl.lastCard=null;ArmInfoPanel.Instance=new ArmInfoPanel();return new Panel();}
 static bool Untouched(Panel p){return p.mStarUpInfoOfArmy==null&&p.mNeedStarUpArmId==0&&NGUITools.clones==0&&p.clears==0&&p.soulLists==0;}
 public static int Main(){try {
  var target=new GameObject("ArmAlreadyChoose",false);var good=new GameObject("ArmInfo0");Panel p;
  p=Reset();InItToCallAndStarUpOfArm.Instance=null;p.Drop(target,good);Check(Untouched(p),"drop_without_model_owner");
  p=Reset();p.Drop(target,null);Check(Untouched(p),"drop_null_card");
  foreach(string name in new string[]{null,"","ArmInfo","ArmInfox","ArmInfo-1","ArmInfo2147483648","Other0"}){p=Reset();p.Drop(target,new GameObject(name));Check(Untouched(p),"drop_bad_name_"+(name??"null"));}
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,0);p.Drop(target,new GameObject("ArmInfo0",false));Check(Untouched(p),"drop_non_card_component");
  p=Reset();p.Drop(target,good);Check(Untouched(p),"drop_missing_owned_index");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=null;p.Drop(target,good);Check(Untouched(p),"drop_null_owned_model");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(0,0);p.Drop(target,good);Check(Untouched(p),"drop_invalid_army_id");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,-1);p.Drop(target,good);Check(Untouched(p),"drop_invalid_negative_star");
  foreach(int star in new int[]{7,8}){p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,star);p.Drop(target,good);Check(Untouched(p),"drop_reject_max_star_"+star);}
  p=Reset();var actual=Info(220001,0);InItToCallAndStarUpOfArm.Instance.mArmDic[0]=actual;p.Drop(target,good);Check(p.mStarUpInfoOfArmy==actual&&p.mNeedStarUpArmId==220001&&p.mCurStar==0&&p.mBefore==0&&p.mArmyLimit==200&&NGUITools.clones==1&&p.clears==1&&p.soulLists==1,"drop_without_prior_press_resolves_actual_card");
  p=Reset();p.mStarUpInfoOfArmy=Info(220009,7);p.mNeedStarUpArmId=220009;actual=Info(220002,2);InItToCallAndStarUpOfArm.Instance.mArmDic[1]=actual;p.Drop(target,new GameObject("ArmInfo1"));Check(p.mStarUpInfoOfArmy==actual&&p.mNeedStarUpArmId==220002&&p.mCurStar==2&&p.mBefore==2&&NGUITools.clones==1,"drop_replaces_stale_maxstar_selection");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,0);p.Drop(null,good);Check(Untouched(p),"drop_null_destination");
  p=Reset();p.Press(new GameObject("ArmInfox"),true);Check(!p.bEnterPress&&UnityTimer.actions.Count==0&&Untouched(p),"press_invalid_card_no_timer");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,7);p.Press(good,true);Check(!p.bEnterPress&&UnityTimer.actions.Count==0&&Untouched(p),"press_maxstar_no_drag");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,1);p.Press(good,true);p.Press(good,false);UnityTimer.Run();Check(!p.bEnterPress&&CurosrIconControl.lastCard==null,"release_cancels_delayed_drag");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,1);p.Press(good,true);UnityTimer.Run();Check(!p.bEnterPress&&p.mNeedStarUpArmId==220001&&p.mCurStar==1&&GUIManager.Instance.cursor.active&&CurosrIconControl.lastCard=="ArmInfo0"&&NGUITools.clones==0,"valid_press_keeps_normal_cursor_flow");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,1);p.Press(good,true);InItToCallAndStarUpOfArm.Instance.mArmDic.Clear();UnityTimer.Run();Check(CurosrIconControl.lastCard==null,"delayed_press_rechecks_removed_model");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,1);p.Press(good,true);InItToCallAndStarUpOfArm.Instance.mArmDic[0].setStar(7);UnityTimer.Run();Check(CurosrIconControl.lastCard==null,"delayed_press_rechecks_maxstars");
  p=Reset();p.Details(new GameObject("ArmInfox"));Check(GUIManager.Instance.detailsOpened==0,"details_invalid_card_no_panel");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,7);p.Details(good);Check(GUIManager.Instance.detailsOpened==1&&ArmInfoPanel.Instance.lastId==220001&&ArmInfoPanel.Instance.lastStar==7&&p.mStarUpInfoOfArmy==null,"details_valid_maxstar_remains_viewable");
  p=Reset();InItToCallAndStarUpOfArm.Instance.mArmDic[0]=Info(220001,1);XMLManager.ArmyInfo.missing=true;p.Details(good);Check(GUIManager.Instance.detailsOpened==0,"details_missing_metadata_no_panel");
  p=Reset();p.bEnterPress=true;p.Press(good,false);Check(!p.bEnterPress,"release_clears_flag_without_cursor");
  p=Reset();p.Progress(null,100,0,1,1);Check(p.mStarUpExp1Label.text=="0%"&&p.Current==0&&p.Preview==0,"progress_null_record_resets");
  foreach(int threshold in new int[]{0,-1}){p=Reset();actual=Info(220001,0);actual.setNextExp(threshold);p.Progress(actual,100,0,1,1);Check(p.mStarUpExp1Label.text=="0%"&&p.Current==0&&p.Preview==0,"progress_unknown_threshold_"+threshold);}
  p=Reset();actual=Info(220001,1);actual.setExp(50);actual.setNextExp(100);p.Progress(actual,30,1,0,0);Check(p.mStarUpExp1Label.text=="50%"&&Math.Abs(p.Current-.5f)<.001&&Math.Abs(p.Preview-.8f)<.001,"progress_valid_current_and_preview");
  p=Reset();actual=Info(220001,1);actual.setExp(-10);actual.setNextExp(100);p.Progress(actual,-20,1,0,0);Check(p.mStarUpExp1Label.text=="0%"&&p.Current==0&&p.Preview==0,"progress_negative_exp_clamped");
  p=Reset();actual=Info(220001,1);actual.setExp(int.MaxValue);actual.setNextExp(1);p.Progress(actual,int.MaxValue,1,0,0);Check(p.mStarUpExp1Label.text=="100%"&&p.Preview==1,"progress_overflow_safe_add_and_clamp");
  p=Reset();actual=Info(220001,1);actual.setNextExp(100);p.Progress(actual,0,0,1,1);Check(p.mStarUpExp1Label.text=="0%"&&p.Current==0&&TweenSlider.lastDuration==1,"progress_zero_wrap_duration_guard");
  p=Reset();actual=Info(220001,1);actual.setExp(50);actual.setNextExp(100);p.Progress(actual,0,0,float.NaN,1);Check(TweenSlider.last.onFinished!=null,"progress_nonfinite_previous_tween_sanitized");TweenSlider.last.onFinished(TweenSlider.last);Check(Math.Abs(p.Current-.5f)<.001,"progress_wrapped_animation_finishes_at_current");
  p=Reset();actual=Info(220001,7);actual.setNextExp(100);p.Progress(actual,100,6,1,1);Check(p.mStarUpExp1Label.text=="0%"&&p.Current==0&&p.Preview==0,"progress_maxstar_preserves_reset_behavior");
  // Exact server percentages must not depend on native float/JIT rounding.
  foreach(int[] values in new int[][]{
   new int[]{800,20000,4},new int[]{200,20000,1},new int[]{1199,20000,5},
   new int[]{199,20000,0},new int[]{19999,20000,99},new int[]{20000,20000,100},
   new int[]{20001,20000,100},new int[]{int.MaxValue,int.MaxValue,100},
   new int[]{int.MaxValue-1,int.MaxValue,99},new int[]{1500000000,2000000000,75},
   new int[]{int.MaxValue,2000000000,100},new int[]{int.MinValue,int.MaxValue,0},
   new int[]{0,int.MaxValue,0}}){
   p=Reset();actual=Info(220001,0);actual.setExp(values[0]);actual.setNextExp(values[1]);p.Progress(actual,0,0,0,0);
   Check(p.mStarUpExp1Label.text==values[2]+"%","progress_exact_server_percentage_"+values[0]+"_of_"+values[1]);
  }
  p=Reset();actual=Info(220001,0);actual.setExp(800);actual.setNextExp(20000);p.Progress(actual,19200,0,0,0);
  Check(p.mStarUpExp1Label.text=="4%"&&Math.Abs(p.Current-.04f)<.00001&&p.Preview==1f,"progress_integer_label_preserves_authoritative_current_and_full_selected_preview");
  return 0;
 }catch(Exception e){Console.Error.WriteLine(e.Message);return 1;}}
}
'''


if __name__ == '__main__':
    raise SystemExit(main())
