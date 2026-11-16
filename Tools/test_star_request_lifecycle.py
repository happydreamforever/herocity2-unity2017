"""Run production star request/response/guide methods against controlled state doubles."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess

from test_star_card_callbacks import method


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--editor', type=Path, required=True)
    parser.add_argument('--output-dir', type=Path, required=True)
    parser.add_argument('--source-root', type=Path,
                        help='Optional private candidate source root containing the three reviewed Assets files.')
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[1]
    source_root = args.source_root.resolve() if args.source_root else root
    panel = source_root / 'Assets/Scripts/UI/ArmToFuse/StarOfArmPanel.cs'
    guide = source_root / 'Assets/Scripts/UI/Guide/GuideControl.cs'
    receiver = source_root / 'Assets/Scripts/UI/ArmToFuse/ReceiveMessageOfArmyFuse.cs'
    owner_path = root / 'Assets/Scripts/UI/ArmToFuse/InItToCallAndStarUpOfArm.cs'
    panel_text, guide_text = panel.read_text(), guide.read_text()
    candidate = 'private sealed class StarRequestSnapshot' in panel_text
    fields_start = panel_text.index('    // Retain an unresolved mutation' if candidate else
                                   '    private static int nextStarRequestVersion;')
    fields_end = panel_text.index('    // Use this for initialization', fields_start)
    panel_methods = [
        'void OnClickOfStarUpButton()',
        'public void RequestStarStateRecovery()',
        'public void ReceiveRecoveredStarState()',
        'private bool SelectedSoulsStillOwned()',
        'public bool ReceiveStarUpgradeResult(int result)',
        'void OnDestroy()',
        'public void ReceiveStarUpAfter()',
    ]
    if candidate:
        panel_methods += ['private bool IsCurrentStarRequest(int version)',
                          'private void CompleteStarRequest(bool succeeded)',
                          'private void RestorePendingStarRequest()',
                          'public bool ConsumeConfirmedStarGuideCompletion()',
                          'private static string CurrentStarRequestKey()',
                          'private void RebuildUnselectedStarPresentation()']
    guide_methods = [
        'private void BeginStarGuideRequest(GuideInfo info, GameObject target, GameObject clone)',
        'private bool IsCurrentStarGuideResponse(StarOfArmPanel panel, int version)',
        'private void OnStarGuideSucceeded(StarOfArmPanel panel, int version)',
        'private void OnStarGuideRecovered(StarOfArmPanel panel, int version)',
        'private void ClearStarGuideWait()',
        'void OnDisable()',
    ]
    receive_methods = [
        'public void OnGetArmyStarUpInfo(MessageBody messageBody)',
        'public void OnGetArmyStarUpResult(MessageBody messageBody)',
    ]
    harness = HARNESS.replace('__PANEL_FIELDS__', panel_text[fields_start:fields_end])
    harness = harness.replace('__PANEL_METHODS__', '\n'.join(method(panel_text, s) for s in panel_methods))
    harness = harness.replace('__GUIDE_METHODS__', '\n'.join(method(guide_text, s) for s in guide_methods))
    harness = harness.replace('__RECEIVE_METHODS__', '\n'.join(method(receiver.read_text(), s) for s in receive_methods))
    harness = harness.replace('__REBUILD_ARM_LIST__', method(owner_path.read_text(), 'public void CreateStarUpArmList()'))
    harness = harness.replace('__CANDIDATE_RESET__',
                              'unresolvedStarRequests.Clear();confirmedStarGuideRequests.Clear();' if candidate else '')
    harness = harness.replace('__CANDIDATE_RESTORE__',
                              'RestorePendingStarRequest();' if candidate else '')
    harness = harness.replace('__CANDIDATE_TESTS__', CANDIDATE_TESTS if candidate else '')
    output = args.output_dir.resolve()
    output.mkdir(parents=True, exist_ok=True)
    harness_path = output / 'StarRequestLifecycle.cs'
    harness_path.write_text(harness)
    protocol_dir = root / 'Assets/Scripts/Entity/PackBean/armyfusemgt'
    entities = [protocol_dir / (name + '.cs') for name in
                ['ArmyStarUpInfo', 'SoulRockInfo', 'QueryArmyResp', 'StrengthenResp']]
    mono = args.editor / 'Data/MonoBleedingEdge/bin/mono'
    framework = args.editor / 'Data/MonoBleedingEdge/lib/mono/4.5'
    config = args.editor / 'Data/MonoBleedingEdge/etc/mono/config'
    executable = output / 'StarRequestLifecycle.exe'
    compile_run = subprocess.run([str(mono), '--config', str(config), str(framework / 'mcs.exe'),
                                  '-langversion:6', '-out:' + str(executable), str(harness_path)] +
                                 [str(p) for p in entities], capture_output=True, text=True)
    (output / 'compile.log').write_text(compile_run.stdout + compile_run.stderr)
    if compile_run.returncode:
        print(compile_run.stdout + compile_run.stderr)
        return compile_run.returncode
    run = subprocess.run([str(mono), '--config', str(config), str(executable)], capture_output=True, text=True)
    (output / 'run.log').write_text(run.stdout + run.stderr)
    cases = [{'name': line.split(' ', 1)[1], 'passed': line.startswith('PASS ')}
             for line in run.stdout.splitlines() if line.startswith(('PASS ', 'FAIL '))]
    report = {
        'scope': 'Exact production request, result, authoritative refresh, recovery and guide event methods with production protocol entities. Controlled timer, GUI, audio and network doubles; no Unity process, network, database or gameplay operations.',
        'source_root': str(source_root),
        'source_sha256': {str(p.relative_to(source_root if p in [panel, guide, receiver] else root)):
                          hashlib.sha256(p.read_bytes()).hexdigest()
                          for p in [panel, guide, receiver, owner_path] + entities},
        'methods': panel_methods + guide_methods + receive_methods + ['public void CreateStarUpArmList()'],
        'passed': run.returncode == 0,
        'case_count': len(cases), 'cases': cases,
        'limitations': ['GUI, timer delivery, Unity object lifetime and network ordering are doubles. Native and live acceptance remain necessary.',
                        'Safety assertions deliberately fail if recovery offers another mutation after authoritative evidence of a completed upgrade, or cannot retry a failed/lost read query.'],
    }
    path = output / 'star-request-lifecycle-regression.json'
    path.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps({'passed': report['passed'], 'case_count': len(cases),
                      'failures': [c['name'] for c in cases if not c['passed']], 'report': str(path)}))
    if run.stderr:
        print(run.stderr)
    return run.returncode


HARNESS = r'''
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace UnityEngine {
 public class MonoBehaviour { public bool isActiveAndEnabled=true; }
 public class GameObject {
  public bool activeInHierarchy=true;
  public Collider collider=new Collider();
  public Action onClick;
  public T GetComponent<T>() where T:class {return collider as T;}
  public void SetActive(bool state){activeInHierarchy=state;}
  public void SendMessage(string name,SendMessageOptions options){if(onClick!=null)onClick();}
 }
 public class Collider {public bool enabled=true;}
 public class Transform {
  public Transform selected;public GameObject gameObject=new GameObject();
  public Transform Find(string name){return name=="yetDropArm"?selected:null;}
  public T GetComponent<T>() where T:class,new(){return new T();}
 }
 public enum SendMessageOptions {DontRequireReceiver}
}
public abstract class MessageBody {public abstract void setSequnce(ProtocolSequence ps);}
public class ProtocolSequence {public void add(string name){}public void addObjectArray(string a,string b,string c){}}
public enum AudioType {Yinyue_tongyong}
public class AudioManagerControl {public static AudioManagerControl Instance=new AudioManagerControl();public void PlayAudio(AudioType kind){}}
public class InItToCallAndStarUpOfArm {
 public static InItToCallAndStarUpOfArm Instance;
 public bool isStarUpReq;
 public List<ArmyStarUpInfo> mArmList=new List<ArmyStarUpInfo>();
 public List<SoulRockInfo> mSoulList=new List<SoulRockInfo>();
 Dictionary<int,ArmyStarUpInfo> mArmDic=new Dictionary<int,ArmyStarUpInfo>();
 public int rebuiltLists{get{return StarOfArmPanel.Instance.armListClears;}}
 __REBUILD_ARM_LIST__
}
public class SendMessageOfArmyFuse {
 public static SendMessageOfArmyFuse Instance=new SendMessageOfArmyFuse();
 public int mutations,queries,army;public string souls;public bool mutationThrows,queryThrows;
 public void SendArmyStarUpReq(int id,string list){++mutations;army=id;souls=list;if(mutationThrows)throw new Exception("controlled send failure after enqueue");}
 public void SendArmyStarUpInfo(){++queries;if(queryThrows)throw new Exception("controlled read send failure");}
}
public static class UnityTimer {
 class Entry {public float time;public Action action;}
 static List<Entry> entries=new List<Entry>();static float now;
 public static void Reset(){entries.Clear();now=0f;}
 public static void Start(object owner,float seconds,Action callback){entries.Add(new Entry{time=now+seconds,action=callback});}
 public static void Advance(float seconds){now+=seconds;for(int n=0;n<100;n++){int i=entries.FindIndex(e=>e.time<=now);if(i<0)return;var action=entries[i].action;entries.RemoveAt(i);action();}throw new Exception("timer loop");}
}
public static class UIConfig {public const int StarOfArmAfter=1;}
public class GUIManager {public static GUIManager Instance=new GUIManager();public int views;public void AddUIView(int id){++views;}}
public static class NGUITools {public static int destroyed;public static void Destroy(GameObject go){++destroyed;go.SetActive(false);}}
public class ArmChooseItem {public void SetStarLevel(int star){}}
public class GuideInfo {}
public static class RoleInfo {public static int roleId=100;}
public static class ServiceInfo {public static string ip="local-test";public static ushort port=7007;public static int serverId=1;}
public class StarOfArmPanel : MonoBehaviour {
 static StarOfArmPanel mInstance;public static StarOfArmPanel Instance {get{return mInstance;}set{mInstance=value;}}
 public ArmyStarUpInfo mStarUpInfoOfArmy;
 public int mNeedStarUpArmId,mBefore,mCurStar;
 List<int> mYetEquipSoulNum=new List<int>();
 int mYetSoulCount,mCanStarUpExp,mGold,mWood,mOre,mCrystal;
 Transform mArmAlreadyChoose=new Transform();
 public int clearedSoulFrames,shownProgress,rebuiltSoulLists,clearedSoulLists,armListClears,armCardsCreated;public bool choosePrompt;public int shownSoulCount;
 __PANEL_FIELDS__
 __PANEL_METHODS__
 void ClearYetSoul(){++clearedSoulFrames;}
 public void ClearArmList(){++armListClears;armCardsCreated=0;}
 public void CreateArmList(int index,ArmyStarUpInfo info){++armCardsCreated;}
 void ClearSoulList(){++clearedSoulLists;}
 void ShowSoulStoneNum(List<SoulRockInfo> souls){shownSoulCount=0;foreach(var soul in souls)shownSoulCount+=soul.getNum();}
 void BoolShowArmChooseTip(GameObject go,bool value){choosePrompt=value;}
 void ShowEquipSoulCount(){if(mYetSoulCount==0)mYetEquipSoulNum.Clear();}
 void ShowStarUpConsume(){}
 void ShowCurExpInfo(ArmyStarUpInfo info){++shownProgress;}
 void CreateSoulList(List<SoulRockInfo> souls){++rebuiltSoulLists;}
 public void Click(){OnClickOfStarUpButton();}
 public void Destroy(){OnDestroy();}
 public static void ResetOutstanding(){__CANDIDATE_RESET__}
 public void Restore(){__CANDIDATE_RESTORE__}
 public void Select(ArmyStarUpInfo army,params int[] souls){mArmAlreadyChoose.selected=new Transform();mStarUpInfoOfArmy=army;mNeedStarUpArmId=army.getArmyId();mBefore=army.getStar();mYetEquipSoulNum.Clear();mYetEquipSoulNum.AddRange(souls);mYetSoulCount=souls.Length;}
 public bool HasSelectedClone{get{return mArmAlreadyChoose.Find("yetDropArm")!=null;}}
 public int SelectedCount{get{return mYetEquipSoulNum.Count;}}
}
public class GuideControl : MonoBehaviour {
 string mGuideNo="100010";
 int guideIndex;
 List<GuideInfo> mInfoList;
 StarOfArmPanel waitingStarPanel;
 int waitingStarVersion,waitingStarGuideIndex;
 GuideInfo waitingStarInfo;
 GameObject waitingStarClone;
 public int advanced,rebuilt;
 public GameObject lastClone;
 __GUIDE_METHODS__
 void NextGuide(){++advanced;ClearStarGuideWait();++guideIndex;}
 bool SetType2Data(GuideInfo info){++rebuilt;lastClone=new GameObject();return true;}
 public void Configure(GuideInfo info){mInfoList=new List<GuideInfo>{info};}
 public void Click(GuideInfo info,GameObject target,GameObject clone){BeginStarGuideRequest(info,target,clone);}
 public void Disable(){isActiveAndEnabled=false;OnDisable();}
}
public class ReceiveMessageOfArmyFuse {
 __RECEIVE_METHODS__
}
public static class Program {
 static int failed,passed;
 static StarOfArmPanel panel;static GuideControl guide;static GuideInfo step;static GameObject target,clone;
 static ReceiveMessageOfArmyFuse receiver=new ReceiveMessageOfArmyFuse();
 static void Check(bool value,string name){if(value){++passed;Console.WriteLine("PASS "+name);}else{++failed;Console.WriteLine("FAIL "+name);}}
 static ArmyStarUpInfo Army(int star=0,int exp=0){var a=new ArmyStarUpInfo();a.setArmyId(220001);a.setStar(star);a.setExp(exp);a.setNextExp(100);return a;}
 static SoulRockInfo Soul(int count){var s=new SoulRockInfo();s.setNo(210001);s.setNum(count);return s;}
 static QueryArmyResp Query(int star=0,int exp=0,int souls=3,int result=1){var q=new QueryArmyResp();q.setResult(result);q.setList(new ArrayList{Army(star,exp)});q.setSoulList(new ArrayList{Soul(souls)});return q;}
 static StrengthenResp Result(int code){var r=new StrengthenResp();r.setResult(code);return r;}
 static void Reset(){UnityTimer.Reset();StarOfArmPanel.ResetOutstanding();RoleInfo.roleId=100;ServiceInfo.ip="local-test";ServiceInfo.port=7007;ServiceInfo.serverId=1;SendMessageOfArmyFuse.Instance=new SendMessageOfArmyFuse();GUIManager.Instance=new GUIManager();NGUITools.destroyed=0;InItToCallAndStarUpOfArm.Instance=new InItToCallAndStarUpOfArm();InItToCallAndStarUpOfArm.Instance.mSoulList.Add(Soul(3));panel=new StarOfArmPanel();StarOfArmPanel.Instance=panel;panel.Select(Army(),210001);guide=new GuideControl();step=new GuideInfo();guide.Configure(step);target=new GameObject{onClick=panel.Click};clone=new GameObject();}
 static void ClickGuide(){guide.Click(step,target,clone);}
 public static int Main(){try {
  Reset();ClickGuide();Check(panel.HasPendingStarRequest&&InItToCallAndStarUpOfArm.Instance.isStarUpReq&&SendMessageOfArmyFuse.Instance.mutations==1,"valid_guide_click_sends_one_mutation");
  Check(!clone.collider.enabled&&guide.advanced==0,"guide_waits_for_result_with_clone_disabled");
  ClickGuide();panel.Click();Check(SendMessageOfArmyFuse.Instance.mutations==1,"pending_request_blocks_duplicate_guide_and_button_clicks");
  Check(SendMessageOfArmyFuse.Instance.army==220001&&SendMessageOfArmyFuse.Instance.souls=="210001;","request_contains_selected_owned_army_and_souls");

  Reset();panel.Select(Army());ClickGuide();Check(!panel.HasPendingStarRequest&&clone.collider.enabled&&SendMessageOfArmyFuse.Instance.mutations==0,"empty_stones_rejects_and_restores_guide_click");
  Reset();InItToCallAndStarUpOfArm.Instance=null;ClickGuide();Check(SendMessageOfArmyFuse.Instance.mutations==0&&clone.collider.enabled,"missing_owner_rejects_without_spend");
  Reset();panel.mNeedStarUpArmId=9;ClickGuide();Check(SendMessageOfArmyFuse.Instance.mutations==0&&clone.collider.enabled,"mismatched_selection_rejects_without_spend");

  Reset();ClickGuide();receiver.OnGetArmyStarUpResult(Result(70031));Check(guide.advanced==0&&panel.IsRecoveringStarRequest&&SendMessageOfArmyFuse.Instance.queries==1,"error_requests_authoritative_query_without_advancing_guide");
  panel.RequestStarStateRecovery();Check(SendMessageOfArmyFuse.Instance.queries==1,"inflight_recovery_query_not_duplicated");
  receiver.OnGetArmyStarUpInfo(Query());Check(!panel.HasPendingStarRequest&&!InItToCallAndStarUpOfArm.Instance.isStarUpReq&&guide.advanced==0&&guide.rebuilt==1,"unchanged_recovery_unlocks_retry_without_guide_completion");
  Check(!clone.activeInHierarchy&&panel.SelectedCount==1,"recovery_retires_old_guide_and_retains_still_owned_souls");

  Reset();ClickGuide();UnityTimer.Advance(10f);Check(panel.IsRecoveringStarRequest&&SendMessageOfArmyFuse.Instance.queries==1&&SendMessageOfArmyFuse.Instance.mutations==1,"generic_error_or_lost_result_timeout_only_queries_state");
  receiver.OnGetArmyStarUpInfo(Query(souls:0));Check(panel.SelectedCount==0&&panel.clearedSoulFrames==1,"recovery_discards_no_longer_owned_soul_selection");

  Reset();ClickGuide();receiver.OnGetArmyStarUpInfo(Query(star:1,souls:2));Check(panel.mStarUpInfoOfArmy.getStar()==1&&guide.advanced==0,"normal_server_refresh_updates_army_before_success");
  receiver.OnGetArmyStarUpResult(Result(1));Check(guide.advanced==1&&!panel.HasPendingStarRequest,"normal_success_advances_matching_guide_once");
  receiver.OnGetArmyStarUpResult(Result(1));Check(guide.advanced==1,"duplicate_success_does_not_advance_twice");
  UnityTimer.Advance(10f);Check(SendMessageOfArmyFuse.Instance.queries==0&&!InItToCallAndStarUpOfArm.Instance.isStarUpReq,"completed_request_timer_does_not_query_or_latch");

  Reset();ClickGuide();guide.Disable();receiver.OnGetArmyStarUpResult(Result(1));Check(guide.advanced==0,"disabled_guide_ignores_late_success");
  Reset();ClickGuide();panel.Destroy();UnityTimer.Advance(10f);Check(SendMessageOfArmyFuse.Instance.queries==0,"destroyed_panel_request_timer_does_not_query");
  Reset();StarOfArmPanel.Instance=null;receiver.OnGetArmyStarUpInfo(Query());Check(!InItToCallAndStarUpOfArm.Instance.isStarUpReq,"query_without_open_panel_releases_shared_latch");

  // A read-only query may be retried; the original mutation must never be resent.
  Reset();ClickGuide();UnityTimer.Advance(10f);receiver.OnGetArmyStarUpInfo(Query(result:70031));UnityTimer.Advance(30f);panel.RequestStarStateRecovery();
  Check(SendMessageOfArmyFuse.Instance.mutations==1&&SendMessageOfArmyFuse.Instance.queries>1,"failed_or_lost_recovery_read_can_be_retried_without_another_mutation");

  // If the success packet is lost but query proves the star changed, offering
  // the same guided upgrade again can debit another still-owned stone.
  Reset();ClickGuide();UnityTimer.Advance(10f);receiver.OnGetArmyStarUpInfo(Query(star:1,souls:2));
  int before=SendMessageOfArmyFuse.Instance.mutations;
  if(guide.rebuilt>0)guide.Click(step,target,guide.lastClone);
  Check(SendMessageOfArmyFuse.Instance.mutations==before,"recovered_completed_upgrade_does_not_offer_second_guided_spend");

  __CANDIDATE_TESTS__

  Console.WriteLine("RESULT "+passed+" passed; "+failed+" failed");return failed==0?0:1;
 }catch(Exception error){Console.Error.WriteLine(error);return 2;}}
}
'''


CANDIDATE_TESTS = r'''
  Reset();ClickGuide();UnityTimer.Advance(10f);UnityTimer.Advance(10f);UnityTimer.Advance(10f);UnityTimer.Advance(10f);UnityTimer.Advance(100f);
  Check(SendMessageOfArmyFuse.Instance.queries==3&&SendMessageOfArmyFuse.Instance.mutations==1&&panel.HasPendingStarRequest,"missing_queries_stop_after_three_reads_with_mutation_locked");
  receiver.OnGetArmyStarUpResult(Result(1));Check(guide.advanced==1&&!panel.HasPendingStarRequest,"late_success_resolves_exhausted_recovery");

  Reset();ClickGuide();UnityTimer.Advance(10f);receiver.OnGetArmyStarUpInfo(Query());
  receiver.OnGetArmyStarUpResult(Result(1));Check(guide.advanced==0&&!panel.HasPendingStarRequest,"late_result_after_confirmed_unchanged_recovery_does_not_advance");
  guide.Click(step,target,guide.lastClone);Check(SendMessageOfArmyFuse.Instance.mutations==2,"genuinely_unchanged_state_allows_new_user_attempt");

  Reset();ClickGuide();UnityTimer.Advance(10f);receiver.OnGetArmyStarUpInfo(Query(exp:20,souls:2));
  Check(guide.advanced==1&&!panel.HasPendingStarRequest,"consumed_stone_and_exp_increase_confirm_completed_attempt");
  receiver.OnGetArmyStarUpResult(Result(1));Check(guide.advanced==1,"late_success_after_completed_recovery_does_not_advance_twice");

  Reset();ClickGuide();UnityTimer.Advance(10f);receiver.OnGetArmyStarUpInfo(Query(star:1,souls:3));
  Check(panel.HasPendingStarRequest&&panel.IsStarRequestOutcomeUncertain&&guide.rebuilt==0,"changed_progress_without_consumption_is_uncertain_and_cannot_retry");
  panel.Click();Check(SendMessageOfArmyFuse.Instance.mutations==1,"uncertain_outcome_blocks_another_mutation");
  UnityTimer.Advance(10f);receiver.OnGetArmyStarUpInfo(Query(star:1,souls:2));
  Check(guide.advanced==1&&!panel.HasPendingStarRequest,"later_consistent_query_resolves_partial_state");

  Reset();ClickGuide();UnityTimer.Advance(10f);receiver.OnGetArmyStarUpInfo(Query(souls:2));
  Check(panel.HasPendingStarRequest&&guide.advanced==0&&guide.rebuilt==0,"consumed_stone_without_progress_is_uncertain");

  Reset();ClickGuide();var oldPanel=panel;int oldQueries=SendMessageOfArmyFuse.Instance.queries;oldPanel.Destroy();
  panel=new StarOfArmPanel();StarOfArmPanel.Instance=panel;panel.Restore();panel.Click();
  Check(panel.HasPendingStarRequest&&!panel.HasSelectedClone&&SendMessageOfArmyFuse.Instance.mutations==1,"close_reopen_restores_unresolved_metadata_without_synthesizing_selection");
  panel.RequestStarStateRecovery();receiver.OnGetArmyStarUpInfo(Query(star:1,souls:2));
  Check(!panel.HasPendingStarRequest&&!InItToCallAndStarUpOfArm.Instance.isStarUpReq,"close_reopen_authoritative_completion_releases_latch");
  Check(InItToCallAndStarUpOfArm.Instance.rebuiltLists==1&&panel.armCardsCreated==1&&panel.choosePrompt&&panel.shownSoulCount==2&&panel.mStarUpInfoOfArmy==null&&panel.SelectedCount==0,"completed_recovery_without_clone_rebuilds_selectable_army_presentation");
  guide=new GuideControl();step=new GuideInfo();guide.Configure(step);target=new GameObject{onClick=panel.Click};clone=new GameObject();ClickGuide();
  Check(guide.advanced==1&&SendMessageOfArmyFuse.Instance.mutations==1,"recreated_guide_consumes_confirmed_completion_without_second_spend");
  UnityTimer.Advance(10f);Check(SendMessageOfArmyFuse.Instance.queries==oldQueries+1,"old_panel_timer_cannot_query_for_reopened_view");

  Reset();ClickGuide();oldPanel=panel;oldPanel.Destroy();RoleInfo.roleId=101;
  panel=new StarOfArmPanel();StarOfArmPanel.Instance=panel;panel.Restore();
  Check(!panel.HasPendingStarRequest,"other_role_does_not_adopt_unresolved_request");

  Reset();ClickGuide();panel.Destroy();panel=new StarOfArmPanel();StarOfArmPanel.Instance=panel;panel.Restore();panel.RequestStarStateRecovery();receiver.OnGetArmyStarUpInfo(Query());
  Check(!panel.HasPendingStarRequest&&!panel.HasSelectedClone&&InItToCallAndStarUpOfArm.Instance.rebuiltLists==1&&panel.armCardsCreated==1&&panel.choosePrompt&&panel.shownSoulCount==3&&panel.mNeedStarUpArmId==0,"unchanged_recovery_without_clone_rebuilds_normal_initial_presentation");

  Reset();ClickGuide();panel.Destroy();ServiceInfo.serverId=2;panel=new StarOfArmPanel();StarOfArmPanel.Instance=panel;panel.Restore();
  Check(!panel.HasPendingStarRequest,"same_role_and_ip_different_realm_cannot_adopt_pending_evidence");
  ServiceInfo.serverId=1;ServiceInfo.port=7008;panel.Restore();
  Check(!panel.HasPendingStarRequest,"same_role_and_ip_different_port_cannot_adopt_pending_evidence");
  ServiceInfo.port=7007;panel.Restore();Check(panel.HasPendingStarRequest,"returning_to_original_endpoint_restores_pending_evidence");

  Reset();ClickGuide();receiver.OnGetArmyStarUpResult(Result(1));
  // Normal guide consumes its confirmation. Produce another success without a guide.
  panel.Select(Army(star:1),210001);panel.Click();receiver.OnGetArmyStarUpResult(Result(1));
  ServiceInfo.serverId=2;Check(!panel.ConsumeConfirmedStarGuideCompletion(),"other_realm_cannot_consume_confirmed_guide_evidence");
  ServiceInfo.serverId=1;ServiceInfo.port=7008;Check(!panel.ConsumeConfirmedStarGuideCompletion(),"other_port_cannot_consume_confirmed_guide_evidence");
  ServiceInfo.port=7007;Check(panel.ConsumeConfirmedStarGuideCompletion(),"original_endpoint_can_consume_its_confirmed_evidence");

  Reset();ClickGuide();panel.Destroy();RoleInfo.roleId=101;InItToCallAndStarUpOfArm.Instance=new InItToCallAndStarUpOfArm();InItToCallAndStarUpOfArm.Instance.mSoulList.Add(Soul(3));
  panel=new StarOfArmPanel();StarOfArmPanel.Instance=panel;panel.Select(Army(),210001);panel.Click();panel.Destroy();
  RoleInfo.roleId=100;InItToCallAndStarUpOfArm.Instance=new InItToCallAndStarUpOfArm();panel=new StarOfArmPanel();StarOfArmPanel.Instance=panel;panel.Restore();
  Check(panel.HasPendingStarRequest&&SendMessageOfArmyFuse.Instance.mutations==2,"another_role_request_does_not_overwrite_original_unresolved_snapshot");

  Reset();SendMessageOfArmyFuse.Instance.mutationThrows=true;bool sendThrew=false;
  try{ClickGuide();}catch(Exception){sendThrew=true;}
  Check(sendThrew&&panel.HasPendingStarRequest&&guide.advanced==0&&guide.rebuilt==0&&SendMessageOfArmyFuse.Instance.queries==1,"throwing_mutation_transport_keeps_outcome_pending_and_queries_only");
  receiver.OnGetArmyStarUpInfo(Query(star:1,souls:2));Check(guide.advanced==1&&SendMessageOfArmyFuse.Instance.mutations==1,"authoritative_completion_after_throw_does_not_resend_mutation");

  Reset();ClickGuide();SendMessageOfArmyFuse.Instance.queryThrows=true;bool queryThrew=false;
  try{UnityTimer.Advance(10f);}catch(Exception){queryThrew=true;}
  SendMessageOfArmyFuse.Instance.queryThrows=false;UnityTimer.Advance(10f);
  Check(queryThrew&&SendMessageOfArmyFuse.Instance.queries==2&&SendMessageOfArmyFuse.Instance.mutations==1,"throwing_read_transport_still_has_bounded_retry_timer");

  Reset();ClickGuide();receiver.OnGetArmyStarUpInfo(Query(star:1,souls:2));receiver.OnGetArmyStarUpResult(Result(1));
  panel.Select(Army(star:1),210001);panel.Click();UnityTimer.Advance(1f);
  Check(panel.HasPendingStarRequest&&InItToCallAndStarUpOfArm.Instance.isStarUpReq,"old_completion_timer_cannot_release_new_request_latch");

  Reset();panel.Select(Army(),210001,210001,210001,210001);ClickGuide();
  Check(SendMessageOfArmyFuse.Instance.mutations==0&&clone.collider.enabled,"stale_selection_exceeding_owned_count_cannot_send_mutation");
'''


if __name__ == '__main__':
    raise SystemExit(main())
