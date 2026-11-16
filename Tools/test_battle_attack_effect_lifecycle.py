"""Exercise production attack-effect callbacks with deterministic delayed lifetimes.

No Unity process, network, role, database, or combat operation is started. The
actual CreateAttackEffects/AttackAndAttackedManage bodies and UnityTimer execute
against controlled Unity/UI/model doubles, including destroyed-object semantics.
"""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess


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
    root = Path(__file__).resolve().parents[1]
    source = root / 'Assets/Scripts/Battle/AttackToFight.cs'
    timer = root / 'Assets/Scripts/Tools/UnityTimer.cs'
    signatures = [
        'public IEnumerator CreateAttackEffects(int attackGroupId, string attackedInfo, string skillId)',
        'public void AttackAndAttackedManage(int attackGroupId, string destAttackedInfo, string skillId)',
    ]
    actual = '\n'.join(method(source.read_text(), signature) for signature in signatures)
    output = args.output_dir.resolve()
    output.mkdir(parents=True, exist_ok=True)
    cs = output / 'BattleAttackEffectLifecycle.cs'
    cs.write_text(HARNESS.replace('__METHODS__', actual))
    mono = args.editor / 'Data/MonoBleedingEdge/bin/mono'
    config = args.editor / 'Data/MonoBleedingEdge/etc/mono/config'
    compiler = args.editor / 'Data/MonoBleedingEdge/lib/mono/4.5/mcs.exe'
    exe = cs.with_suffix('.exe')
    compile_run = subprocess.run([str(mono), '--config', str(config), str(compiler),
                                  '-langversion:6', '-out:' + str(exe), str(cs), str(timer)],
                                 capture_output=True, text=True)
    (output / 'compile.log').write_text(compile_run.stdout + compile_run.stderr)
    if compile_run.returncode:
        print(compile_run.stdout + compile_run.stderr)
        return compile_run.returncode
    run = subprocess.run([str(mono), '--config', str(config), str(exe)], capture_output=True, text=True)
    (output / 'run.log').write_text(run.stdout + run.stderr)
    cases = [line[5:] for line in run.stdout.splitlines() if line.startswith('PASS ')]
    report = {
        'passed': run.returncode == 0,
        'case_count': len(cases),
        'passed_cases': cases,
        'scope': 'Exact production attack-effect iterator and attack/damage orchestration bodies plus complete UnityTimer. Controlled scheduler deliberately delivers stale callbacks instead of relying on engine cancellation.',
        'methods': signatures,
        'source_sha256': {str(p.relative_to(root)): hashlib.sha256(p.read_bytes()).hexdigest()
                          for p in [source, timer]},
        'test_tool_sha256': hashlib.sha256(Path(__file__).read_bytes()).hexdigest(),
        'limitations': [
            'Damage helper calls, audio, particles, camera effects and UI are observed through doubles; real native rendering/server damage and battle outcomes require live verification.',
            'Does not change or validate malformed protocol records or unrelated existing battle callbacks.',
        ],
    }
    report_path = output / 'battle-attack-effect-lifecycle.json'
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
  public static int destroyCalls;
  public static void Destroy(Object value,float delay) { destroyCalls++; }
 }
 public struct Vector3 { public float x,y,z;public Vector3(float a,float b,float c){x=a;y=b;z=c;} }
 public struct Quaternion { public int value; }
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
  public string name;public bool activeSelf=true;public Transform transform;
  public bool activeInHierarchy { get { return !destroyed && activeSelf; } }
  private Dictionary<Type,Component> components=new Dictionary<Type,Component>();
  public GameObject(string name) { this.name=name;transform=new Transform{gameObject=this}; }
  public T AddComponent<T>() where T:Component,new() { T value=new T{gameObject=this};components[typeof(T)]=value;return value; }
  public T GetComponent<T>() where T:class { Component value;return components.TryGetValue(typeof(T),out value)?value as T:null; }
  public void SetActive(bool value) { activeSelf=value; }
 }
 public class Transform:Component {
  public Vector3 position,localPosition;public Quaternion rotation;
  public Dictionary<string,Transform> attachments=new Dictionary<string,Transform>();
  public Transform Find(string path) { Transform value;return attachments.TryGetValue(path,out value)?value:null; }
 }
 public class Animation:Component {
  public Dictionary<string,AnimationState> clips=new Dictionary<string,AnimationState>();
  public AnimationState this[string name] { get { AnimationState value;return clips.TryGetValue(name,out value)?value:null; } }
 }
 public class AnimationState { public float length; }
 public class WaitForSeconds { public float duration;public WaitForSeconds(float duration){this.duration=duration;} }
 public static class Debug { public static void Log(object value) {} }
}
public static class Scheduler {
 public class Pending { public IEnumerator iterator;public double due; }
 public static List<Pending> pending=new List<Pending>();public static double now;
 public static void Reset() { pending.Clear();now=0; }
 public static void Start(IEnumerator iterator) { Resume(iterator); }
 private static void Resume(IEnumerator iterator) {
  if(!iterator.MoveNext())return;
  WaitForSeconds wait=iterator.Current as WaitForSeconds;
  pending.Add(new Pending{iterator=iterator,due=now+(wait==null?0:wait.duration)});
 }
 public static void Fire(Pending entry) { pending.Remove(entry);now=Math.Max(now,entry.due);Resume(entry.iterator); }
 public static void Next() { Pending first=pending[0];foreach(var e in pending)if(e.due<first.due)first=e;Fire(first); }
 public static void Drain() { int count=0;while(pending.Count>0){if(++count>100)throw new Exception("Unbounded callbacks");Next();} }
}
public class StartFightRes { public int getArmyType(){return 220001;}public int getAttackType(){return 1;} }
public class ReadyToFight {
 public static ReadyToFight Instance;public bool bCloseAll;public int closes;
 public StartFightRes GetStartFightResInfoByGroupId(int id){return new StartFightRes();}
 public void CloseAll(){closes++;bCloseAll=false;}
}
public class InitToFight:MonoBehaviour {
 public static InitToFight Instance;public Dictionary<int,GameObject> armies=new Dictionary<int,GameObject>();
 public GameObject GetArmyByGroupId(int id){GameObject value;return armies.TryGetValue(id,out value)?value:null;}
}
public class ArmySkillInfo { public string Name,SkillMusic="",Effect="";public int PullCamera,SkillType=1,EffectTarger,SkillShake; }
public class ArmyInfo { public string AttackMusic="normal",AttackType="1",effect="";public string getAttackEffect(){return effect;} }
public static class XMLManager {
 public static SkillTable ArmySkillInfo=new SkillTable();public static ArmyTable ArmyInfo=new ArmyTable();
 public class SkillTable { public int reads;public Dictionary<int,ArmySkillInfo> skills=new Dictionary<int,ArmySkillInfo>();public ArmySkillInfo GetArmySkillByNo(int id){reads++;ArmySkillInfo value;return skills.TryGetValue(id,out value)?value:null;} }
 public class ArmyTable { public ArmyInfo info=new ArmyInfo();public ArmyInfo GetArmyById(int id){return info;} }
}
public class AudioManagerControl {
 public static AudioManagerControl Instance;public List<string> audio=new List<string>();
 public void PlayAudio(string name,int ignored){audio.Add(name);}
}
public class GUIManager {
 public static GUIManager Instance;public GameObject view;public int reads;
 public GameObject GetUIView(string id){reads++;return view;}
}
public class UIConfig { public const string ShowSkillName="15003"; }
public class ShowSkillName:Component {
 public List<string> names=new List<string>();public GameObject lastTarget;
 public void SetSkillName(GameObject target,string name){if(target!=null){lastTarget=target;names.Add(name);}}
}
public class InitGame {
 public static InitGame Instance;public Dictionary<string,GameObject> prefabs=new Dictionary<string,GameObject>();
 public GameObject GetCurrentSceneAssetPrefab(string name){GameObject value;return prefabs.TryGetValue(name,out value)?value:null;}
}
public static class NGUITools {
 public static int added;public static List<GameObject> parents=new List<GameObject>();
 public static GameObject AddChild(GameObject parent,GameObject prefab){if(parent==null||prefab==null)throw new Exception("Invalid effect parent/prefab");added++;parents.Add(parent);return new GameObject("effect-instance");}
}
public class DestoryThisTimed:Component {}
public static class TweenPosition { public static int calls;public static void Begin(GameObject go,float duration,Vector3 position){calls++;} }
public class AttackToFight:MonoBehaviour {
 public float mDelayTime,mAttackedlength;public int endCalls,damageCalls,animationCalls,shakeCalls,cameraCalls;public string damageRecord;
 public GameObject cameraTarget,cameraEffect;
 private void SendAniEndMes(int id,string info,string skill){endCalls++;}
 private void PlayAttackedAndDead(int id,string info,int type){animationCalls++;}
 public void LoseBlood(string info){damageCalls++;damageRecord=info;}
 public void CameraMove(GameObject target,GameObject effect){if(target==null||effect==null)throw new Exception("Dead camera target");cameraCalls++;cameraTarget=target;cameraEffect=effect;}
 public void CameraShock(){shakeCalls++;}
 __METHODS__
}
public static class Program {
 const string Bone="Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 Neck1/Bip01 Head/Bone10/huoyan";
 const string Green="Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Spine1/Bip01 Neck/Bip01 Neck1/Bip01 Head/effect_LvLong";
 static AttackToFight panel;static GameObject actor,attachment;static ShowSkillName overlay;
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static GameObject Army(string name){var go=new GameObject(name);var animation=go.AddComponent<Animation>();animation.clips["attack"]=new AnimationState{length=1};animation.clips["attacked"]=new AnimationState{length=.5f};return go;}
 static void Reset(string effect="effect_gulong",bool attach=true) {
  Scheduler.Reset();NGUITools.added=0;NGUITools.parents.Clear();TweenPosition.calls=0;UnityEngine.Object.destroyCalls=0;
  panel=new GameObject("battle-effects").AddComponent<AttackToFight>();actor=Army("army1");
  InitToFight.Instance=new GameObject("battle").AddComponent<InitToFight>();InitToFight.Instance.armies[1]=actor;InitToFight.Instance.armies[2]=Army("army2");
  ReadyToFight.Instance=new ReadyToFight();AudioManagerControl.Instance=new AudioManagerControl();InitGame.Instance=new InitGame();
  GUIManager.Instance=new GUIManager{view=new GameObject("skill-caption")};overlay=GUIManager.Instance.view.AddComponent<ShowSkillName>();
  XMLManager.ArmySkillInfo=new XMLManager.SkillTable();XMLManager.ArmyInfo=new XMLManager.ArmyTable();
  XMLManager.ArmySkillInfo.skills[101]=new ArmySkillInfo{Name="skill-one",SkillMusic="skill-audio",Effect=effect,PullCamera=1,SkillShake=1};
  attachment=new GameObject("attached-effect");attachment.SetActive(false);
  if(attach)actor.transform.attachments[effect=="effect_lvlong"?Green:Bone]=attachment.transform;
 }
 static void Begin(string skills="1:101:2") { panel.AttackAndAttackedManage(1,"2:0:30:7:1",skills); }
 static bool DamageUnchanged(){return panel.endCalls==1&&panel.animationCalls==1&&panel.damageCalls==1&&panel.damageRecord=="2:0:30:7:1";}
 static bool ValidEffects(){return attachment.activeSelf&&AudioManagerControl.Instance.audio.Count==1&&panel.shakeCalls==1&&panel.cameraCalls==1&&panel.mDelayTime==.5f;}
 static bool NoVisualWork(){return !attachment.activeSelf&&AudioManagerControl.Instance.audio.Count==0&&panel.shakeCalls==0&&panel.cameraCalls==0&&XMLManager.ArmySkillInfo.reads==0;}
 public static int Main(){try {
  Reset();Begin();Scheduler.Drain();Check(ValidEffects()&&overlay.names.Count==1&&overlay.lastTarget==actor&&GUIManager.Instance.reads==1&&DamageUnchanged(),"valid_bone_caption_audio_attachment_camera_shake_and_damage");
  Reset("effect_lvlong");Begin();Scheduler.Drain();Check(ValidEffects()&&overlay.names.Count==1&&DamageUnchanged(),"valid_green_dragon_retains_attached_effect");
  Reset();GUIManager.Instance.view=null;Begin();Scheduler.Drain();Check(ValidEffects()&&overlay.names.Count==0&&DamageUnchanged(),"absent_optional_caption_preserves_effects_and_damage");
  Reset();GUIManager.Instance=null;Begin();Scheduler.Drain();Check(ValidEffects()&&DamageUnchanged(),"absent_gui_manager_preserves_effects_and_damage");
  Reset();GUIManager.Instance.view=new GameObject("without-component");Begin();Scheduler.Drain();Check(ValidEffects()&&DamageUnchanged(),"caption_view_without_component_preserves_effects");
  Reset();GUIManager.Instance.view.destroyed=true;Begin();Scheduler.Drain();Check(ValidEffects()&&overlay.names.Count==0&&DamageUnchanged(),"destroyed_caption_view_is_unity_null");
  Reset();overlay.destroyed=true;Begin();Scheduler.Drain();Check(ValidEffects()&&overlay.names.Count==0&&DamageUnchanged(),"destroyed_caption_component_is_unity_null");
  foreach(string effect in new string[]{"effect_gulong","effect_lvlong"}){
   Reset(effect,false);Begin();Scheduler.Drain();Check(!attachment.activeSelf&&panel.cameraCalls==0&&panel.shakeCalls==1&&overlay.names.Count==1&&AudioManagerControl.Instance.audio.Count==1&&DamageUnchanged(),"missing_"+effect+"_attachment_skips_only_particle_and_camera");
  }
  foreach(string effect in new string[]{"effect_gulong","effect_lvlong"}) {
   Reset(effect);GameObject caster=InitToFight.Instance.armies[2];
   var casterEffect=new GameObject("caster-particles");casterEffect.SetActive(false);
   caster.transform.attachments[effect=="effect_gulong"?Bone:Green]=casterEffect.transform;
   caster.GetComponent<Animation>().clips["attack"].length=3;
   Begin("2:101:1");Scheduler.Next();
   Check(casterEffect.activeSelf&&!attachment.activeSelf&&panel.cameraTarget==caster&&panel.cameraEffect==casterEffect&&overlay.lastTarget==caster&&panel.mDelayTime==.5f&&panel.shakeCalls==1&&DamageUnchanged(),"distinct_"+effect+"_caster_owns_particle_camera_caption_preserves_base_timing");
   bool baseAudioDelay=false;foreach(var entry in Scheduler.pending)if(Math.Abs(entry.due-.2)<.0001)baseAudioDelay=true;
   Scheduler.Drain();Check(baseAudioDelay&&AudioManagerControl.Instance.audio.Count==1,"distinct_"+effect+"_caster_preserves_base_audio_timing");
  }
  Reset();actor.transform.attachments.Clear();
  var soleCaster=InitToFight.Instance.armies[2];var soleEffect=new GameObject("only-caster-particles");soleEffect.SetActive(false);soleCaster.transform.attachments[Bone]=soleEffect.transform;
  Begin("2:101:1");Scheduler.Drain();Check(soleEffect.activeSelf&&!attachment.activeSelf&&panel.cameraTarget==soleCaster&&panel.cameraEffect==soleEffect&&AudioManagerControl.Instance.audio.Count==1&&DamageUnchanged(),"distinct_caster_only_attachment_renders_without_base_actor_attachment");
  foreach(string state in new string[]{"caster-missing","caster-destroyed","caster-removed","caster-replaced"}) {
   Reset();GameObject caster=InitToFight.Instance.armies[2];
   var casterEffect=new GameObject("caster-particles");casterEffect.SetActive(false);caster.transform.attachments[Bone]=casterEffect.transform;
   if(state=="caster-missing")InitToFight.Instance.armies.Remove(2);
   Begin("2:101:1");
   if(state=="caster-destroyed")caster.destroyed=true;
   if(state=="caster-removed")InitToFight.Instance.armies.Remove(2);
   if(state=="caster-replaced")InitToFight.Instance.armies[2]=Army("replacement-caster");
   Scheduler.Drain();Check(NoVisualWork()&&!casterEffect.activeSelf&&overlay.names.Count==0&&DamageUnchanged(),"stale_distinct_"+state+"_never_activates_base_actor_particle");
  }
  foreach(string state in new string[]{"caster-destroyed","caster-removed","caster-replaced"}) {
   Reset();GameObject caster=InitToFight.Instance.armies[2];
   var casterEffect=new GameObject("caster-particles");casterEffect.SetActive(false);caster.transform.attachments[Bone]=casterEffect.transform;
   Begin("2:101:1");Scheduler.Next();
   if(state=="caster-destroyed")caster.destroyed=true;
   if(state=="caster-removed")InitToFight.Instance.armies.Remove(2);
   if(state=="caster-replaced")InitToFight.Instance.armies[2]=Army("replacement-caster");
   Scheduler.Drain();Check(AudioManagerControl.Instance.audio.Count==0&&casterEffect.activeSelf&&!attachment.activeSelf&&DamageUnchanged(),"stale_distinct_nested_audio_"+state);
  }
  foreach(string state in new string[]{"owner-disabled","owner-inactive","owner-destroyed","actor-destroyed","actor-removed","actor-replaced","fight-destroyed","fight-replaced"}){
   Reset();Begin();
   if(state=="owner-disabled")panel.enabled=false;
   if(state=="owner-inactive")panel.gameObject.SetActive(false);
   if(state=="owner-destroyed")panel.gameObject.destroyed=true;
   if(state=="actor-destroyed")actor.destroyed=true;
   if(state=="actor-removed")InitToFight.Instance.armies.Remove(1);
   if(state=="actor-replaced")InitToFight.Instance.armies[1]=Army("replacement");
   if(state=="fight-destroyed")InitToFight.Instance.gameObject.destroyed=true;
   if(state=="fight-replaced")InitToFight.Instance=new GameObject("replacement-battle").AddComponent<InitToFight>();
   Scheduler.Drain();Check(NoVisualWork()&&DamageUnchanged(),"stale_outer_callback_"+state);
  }
  foreach(string state in new string[]{"owner-disabled","owner-destroyed","actor-destroyed","actor-replaced","fight-replaced","audio-manager-absent"}){
   Reset();Begin();Scheduler.Next();
   if(state=="owner-disabled")panel.enabled=false;
   if(state=="owner-destroyed")panel.destroyed=true;
   if(state=="actor-destroyed")actor.destroyed=true;
   if(state=="actor-replaced")InitToFight.Instance.armies[1]=Army("replacement");
   if(state=="fight-replaced")InitToFight.Instance=new GameObject("replacement-battle").AddComponent<InitToFight>();
   AudioManagerControl audio=AudioManagerControl.Instance;if(state=="audio-manager-absent")AudioManagerControl.Instance=null;
   Scheduler.Drain();Check(audio.audio.Count==0&&attachment.activeSelf&&panel.shakeCalls==1&&DamageUnchanged(),"stale_nested_audio_"+state);
  }
  Reset("missing-prefab");XMLManager.ArmySkillInfo.skills[102]=new ArmySkillInfo{Name="skill-two",Effect="effect_gulong",SkillMusic="second-audio",SkillShake=1};Begin("1:101:2,1:102:2");Scheduler.Drain();
  Check(attachment.activeSelf&&overlay.names.Count==2&&overlay.names[0]=="skill-one"&&overlay.names[1]=="skill-two"&&XMLManager.ArmySkillInfo.reads==2&&panel.shakeCalls==1&&DamageUnchanged(),"missing_first_prefab_does_not_shift_second_skill_index");
  Reset();XMLManager.ArmySkillInfo.skills[102]=new ArmySkillInfo{Name="skill-two"};Begin("1:101:2,1:102:2");var later=Scheduler.pending[1];Scheduler.Fire(later);Scheduler.Drain();
  Check(overlay.names.Count==2&&overlay.names[0]=="skill-two"&&overlay.names[1]=="skill-one"&&DamageUnchanged(),"each_callback_owns_skill_index_even_when_delivered_out_of_order");
  Reset("ordinary-effect");InitGame.Instance.prefabs["ordinary-effect"]=new GameObject("prefab");Begin();Scheduler.Drain();Check(NGUITools.added==1&&NGUITools.parents[0]==actor&&overlay.names.Count==1&&panel.shakeCalls==1&&DamageUnchanged(),"valid_non_dragon_skill_effect_retains_spawn_and_damage");
  Reset();XMLManager.ArmyInfo.info.effect="projectile";XMLManager.ArmyInfo.info.AttackType="2";InitGame.Instance.prefabs["projectile"]=new GameObject("projectile");Begin("");Scheduler.Drain();
  Check(NGUITools.added==1&&TweenPosition.calls==1&&UnityEngine.Object.destroyCalls==1&&AudioManagerControl.Instance.audio.Count==1&&GUIManager.Instance.reads==0&&DamageUnchanged(),"normal_attack_projectile_audio_and_damage_unchanged");
  Reset();InitToFight.Instance.armies.Remove(1);Scheduler.Start(panel.CreateAttackEffects(1,"2:0:30:7:1","1:101:2"));Scheduler.Drain();Check(NoVisualWork(),"effect_only_missing_initial_actor_no_delayed_work");
  Reset();actor.GetComponent<Animation>().clips.Remove("attack");Scheduler.Start(panel.CreateAttackEffects(1,"2:0:30:7:1","1:101:2"));Scheduler.Drain();Check(NoVisualWork(),"effect_only_missing_initial_attack_clip_no_delayed_work");
  Reset();actor.GetComponent<Animation>().destroyed=true;Scheduler.Start(panel.CreateAttackEffects(1,"2:0:30:7:1","1:101:2"));Scheduler.Drain();Check(NoVisualWork(),"effect_only_destroyed_initial_animation_no_delayed_work");
  return 0;
 }catch(Exception e){Console.Error.WriteLine(e.ToString());return 1;}}
}
'''


if __name__ == '__main__':
    raise SystemExit(main())
