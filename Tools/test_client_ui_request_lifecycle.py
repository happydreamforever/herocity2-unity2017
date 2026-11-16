"""Run production Star, generic-error routing, Magic Study and Summon callbacks with controlled doubles."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import sys

from test_star_card_callbacks import method


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--editor', type=Path, required=True)
    parser.add_argument('--output-dir', type=Path, required=True)
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[1]
    output = args.output_dir.resolve()
    output.mkdir(parents=True, exist_ok=True)

    # Keep Star's snapshot fields, request methods, guide callbacks and lifetime
    # cases in one maintained harness. Its generated fixture also lets these
    # integration cases call the real current Star implementation.
    star_tool = root / 'Tools/test_star_request_lifecycle.py'
    star_output = output / 'star'
    star_run = subprocess.run([sys.executable, str(star_tool), '--editor', str(args.editor),
                               '--output-dir', str(star_output)], capture_output=True, text=True)
    (output / 'star-suite.log').write_text(star_run.stdout + star_run.stderr)
    star_report_path = star_output / 'star-request-lifecycle-regression.json'
    star_report = json.loads(star_report_path.read_text()) if star_report_path.exists() else None
    if star_run.returncode or not star_report or not star_report['passed']:
        print(star_run.stdout + star_run.stderr)
        return star_run.returncode or 1
    guide = (root / 'Assets/Scripts/UI/Guide/GuideControl.cs').read_text()
    assert 'mGuideNo == "100010" && info.ObjectUrl == "UI/UICamera/StarOfArm/StarUp/StarUpButton"' in guide
    assert 'BeginStarGuideRequest(info, type2Target, child);\n                        return;' in guide

    paths = {
        'SCENE': 'Assets/Scripts/Business/Modules/SceneControl.cs',
        'MAGIC': 'Assets/Scripts/UI/MagicTower/NewMagicTower/NewMagicTowerStudyMagicControl.cs',
        'OWNER': 'Assets/Scripts/UI/ArmToFuse/InItToCallAndStarUpOfArm.cs',
        'SUMMON': 'Assets/Scripts/UI/ArmToFuse/CallOfArmPanel.cs',
    }
    signatures = {
        'SCENE': ['public void OnGlobalErrResp(MessageBody mesageBody)'],
        'MAGIC': ['private void OnButtonClick(GameObject go)', 'IEnumerator ChangBool()',
                  'private void RestoreStudyInteraction()', 'void OnDisable()'],
        'OWNER': ['public void CreateSoulList(string soulNum)'],
        'SUMMON': ['public void ShowEmptySoulList()', 'public void ShowSoulStoneNum(int soulRockNum)'],
    }
    fixture = (star_output / 'StarRequestLifecycle.cs').read_text()
    # Extend only the controlled GameObject double for Study/Summon UI components.
    old_component = '  public T GetComponent<T>() where T:class {return collider as T;}'
    assert fixture.count(old_component) == 1, 'Star fixture GameObject shape changed; review integration doubles.'
    fixture = fixture.replace(old_component, '''  public string name;
  Dictionary<Type,object> components=new Dictionary<Type,object>();
  public GameObject(string text=""){name=text;}
  public void Add<T>(T component){components[typeof(T)]=component;}
  public T GetComponent<T>() where T:class {object value;return components.TryGetValue(typeof(T),out value)?value as T:collider as T;}''')
    owner_marker = 'public class InItToCallAndStarUpOfArm {\n'
    assert fixture.count(owner_marker) == 1, 'Star fixture owner shape changed; review integration doubles.'
    owner_method = method((root / paths['OWNER']).read_text(), signatures['OWNER'][0])
    fixture = fixture.replace(owner_marker, owner_marker +
                              ' Dictionary<int,int> mSoulCount=new Dictionary<int,int>();\n' + owner_method + '\n')
    gui_marker = 'public void AddUIView(int id){++views;}'
    assert fixture.count(gui_marker) == 1, 'Star fixture GUI shape changed; review integration doubles.'
    fixture = fixture.replace(gui_marker, gui_marker +
                              'public GameObject GetUIView(int id){var go=new GameObject("register");go.Add(new RegisterControl());return go;}')
    fixture = fixture.replace('public const int StarOfArmAfter=1;', 'public const int StarOfArmAfter=1,RegisterPanel=2;')
    harness = fixture + '\n' + COMPLEMENT
    for key in ['SCENE', 'MAGIC', 'SUMMON']:
        source = (root / paths[key]).read_text()
        harness = harness.replace('__' + key + '__', '\n'.join(method(source, s) for s in signatures[key]))
    source_path = output / 'UiRequestLifecycle.cs'
    source_path.write_text(harness)
    entities = [root / 'Assets/Scripts/Entity/PackBean' / name for name in
                ['armyfusemgt/ArmyStarUpInfo.cs', 'armyfusemgt/SoulRockInfo.cs',
                 'armyfusemgt/StrengthenResp.cs', 'armyfusemgt/QueryArmyResp.cs', 'commonmgt/ResultResp.cs']]
    mono = args.editor / 'Data/MonoBleedingEdge/bin/mono'
    framework = args.editor / 'Data/MonoBleedingEdge/lib/mono/4.5'
    config = args.editor / 'Data/MonoBleedingEdge/etc/mono/config'
    executable = output / 'UiRequestLifecycle.exe'
    compile_run = subprocess.run([str(mono), '--config', str(config), str(framework / 'mcs.exe'),
                                  '-langversion:6', '-main:ClientUiCases', '-out:' + str(executable),
                                  str(source_path)] + [str(p) for p in entities], capture_output=True, text=True)
    (output / 'compile.log').write_text(compile_run.stdout + compile_run.stderr)
    if compile_run.returncode:
        print(compile_run.stdout + compile_run.stderr)
        return compile_run.returncode
    run = subprocess.run([str(mono), '--config', str(config), str(executable)], capture_output=True, text=True)
    (output / 'run.log').write_text(run.stdout + run.stderr)
    cases = [{'name': line.split(' ', 1)[1], 'passed': line.startswith('PASS ')}
             for line in run.stdout.splitlines() if line.startswith(('PASS ', 'FAIL '))]
    source_hashes = dict(star_report['source_sha256'])
    source_hashes.update({p: hashlib.sha256((root / p).read_bytes()).hexdigest() for p in paths.values()})
    source_hashes.update({str(p.relative_to(root)): hashlib.sha256(p.read_bytes()).hexdigest() for p in entities})
    report = {
        'scope': 'Production callback/coroutine and protocol bodies with controlled GUI/transport/timer doubles. Star lifecycle delegates to its maintained harness; generic SceneControl errors exercise that same production Star fixture. No Unity process, network or database calls.',
        'passed': star_report['passed'] and run.returncode == 0,
        'case_count': star_report['case_count'] + len(cases),
        'star_case_count': star_report['case_count'], 'complement_case_count': len(cases),
        'star_report': str(star_report_path), 'complement_cases': cases,
        'passed_cases': [case['name'] for case in star_report['cases'] + cases if case['passed']],
        'source_sha256': source_hashes,
        'tool_sha256': {str(p.relative_to(root)): hashlib.sha256(p.read_bytes()).hexdigest()
                        for p in [Path(__file__).resolve(), star_tool, root / 'Tools/test_star_card_callbacks.py']},
        'methods': signatures,
        'source_contract_checks': ['Star guide entry gate matches the exact guide and Upgrade target.',
                                   'The gated click returns immediately after starting the asynchronous Star flow.'],
        'limits': ['Does not establish native rendering/hit-testing, Unity coroutine/object lifetime, live server outcomes, device behavior or wire timing.',
                   'Generic error packets have no originating request ID. Tests require read-only recovery and preserve uncertainty after potentially queued mutation sends.',
                   'The companion Star source fixture is reused; its GameObject/owner doubles are extended for UI integration, and shape assertions fail if that fixture changes.'],
    }
    report_path = output / 'ui-request-lifecycle-regression.json'
    report_path.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps({'passed': report['passed'], 'case_count': report['case_count'],
                      'star_case_count': report['star_case_count'],
                      'complement_case_count': report['complement_case_count'], 'report': str(report_path)}))
    if run.stderr:
        print(run.stderr)
    return run.returncode


COMPLEMENT = r'''
namespace UnityEngine {
 public struct Vector3 {public float x,y,z;public Vector3(float a,float b,float c){x=a;y=b;z=c;}}
 public class BoxCollider:Collider {public Vector3 center;}
 public static class Time {public static float realtimeSinceStartup;}
 public class WaitForSeconds {public float seconds;public WaitForSeconds(float n){seconds=n;}}
}
public class UIImageButton {public bool isEnabled=true;}
public class UILabel {public string text;}
public static class EnglishUILayout {public static void FitSingleLine(UILabel label,float width,float size){}}
public class SoulStoneItem {public string icon="old",name="old";public void SetIcon(string value){icon=value;}public void SetSoulName(string value){name=value;}}
public class RegisterControl {public static string lastText;public void SetRegisterDate(string value){lastText=value;}}
public class ChatModel {public int broadcasts;public string lastText;public void BroadcastSystemInfo(string text){++broadcasts;lastText=text;}}
public class ResultInfo {public string getErrorInfo(int value){return "error "+value;}}
public class TextInfo {public string GetText(string id){return id=="SoulStoneNum"?"Soul Stones:":id;}}
public static class Global {public static ResultInfo Result=new ResultInfo();public static TextInfo Text=new TextInfo();public static bool mIsUseSkill,mYetUsedSkill;public static object mGroupTurnResp;}
public class RunToFight {public static RunToFight Instance;public int resumed;public object group;public void CurAtionArmy(object obj){++resumed;group=obj;}}
public class SceneControl {public ChatModel _chatModel=new ChatModel();__SCENE__}
public class MagicModel {public List<object> MagicPool=new List<object>();}
public static class NewMagicTowerModel {public static MagicModel Instance=new MagicModel();}
public static class UITextConfig {public static TextInfo Instance=new TextInfo();public static string GetUIText(this TextInfo text,string id){return id;}}
public static class StrUtil {public static string FormatStringByIndex(string text){return text;}}
public static class ReceiveMessageOfMagicTower {public static int studies;public static bool throws;public static void SendStudySkill(){++studies;if(throws)throw new InvalidOperationException("controlled study failure after enqueue");}}
public class MagicStudy {
 private const int MaxNum=32;public bool isEnoughStudyMagic=true,isEnoughStudyMagic2=true;public BoxCollider modalCollider=new BoxCollider();public Vector3 currentBoxCollider=new Vector3(3,4,.37f);public float nextStudyAllowedTime;
 List<IEnumerator> running=new List<IEnumerator>();
 public MagicStudy(){modalCollider.center=currentBoxCollider;}
 void StartCoroutine(IEnumerator value){running.Add(value);value.MoveNext();}
 void StopAllCoroutines(){foreach(var value in running)(value as IDisposable).Dispose();running.Clear();}
 public void Finish(){foreach(var value in running.ToArray()){value.MoveNext();running.Remove(value);}}
 public void Click(){OnButtonClick(new GameObject("study"));}public void Disable(){OnDisable();}
 __MAGIC__
}
public class CallOfArmPanel {
 public static CallOfArmPanel Instance=new CallOfArmPanel();public int mCurSoulId=99,clears,armsCleared;public bool altar;public List<int> shown=new List<int>();
 public GameObject mCallButton=new GameObject("summon"),mSoulStoneItem=new GameObject("stone");public UILabel mSoulStoneNum=new UILabel();
 public CallOfArmPanel(){mCallButton.Add(new UIImageButton());mSoulStoneItem.Add(new SoulStoneItem());}
 public void ShowSoulItem(int index,int id){shown.Add(id);}
 void ClearSoulList(){++clears;shown.Clear();}void ClearArmList(){++armsCleared;}void BoolIsShowAltar(bool show){altar=show;}
 __SUMMON__
}
public static class ClientUiCases {
 static int failures,passed;
 static void Check(bool value,string name){if(value){++passed;Console.WriteLine("PASS "+name);}else{++failures;Console.WriteLine("FAIL "+name);}}
 static ArmyStarUpInfo Army(){var army=new ArmyStarUpInfo();army.setArmyId(220001);army.setStar(0);army.setNextExp(100);return army;}
 static SoulRockInfo Soul(){var soul=new SoulRockInfo();soul.setNo(210001);soul.setNum(3);return soul;}
 static StarOfArmPanel ResetStar(){UnityTimer.Reset();StarOfArmPanel.ResetOutstanding();RoleInfo.roleId=100;ServiceInfo.ip="local-test";ServiceInfo.port=7007;ServiceInfo.serverId=1;SendMessageOfArmyFuse.Instance=new SendMessageOfArmyFuse();InItToCallAndStarUpOfArm.Instance=new InItToCallAndStarUpOfArm();InItToCallAndStarUpOfArm.Instance.mSoulList.Add(Soul());var panel=new StarOfArmPanel();StarOfArmPanel.Instance=panel;panel.Select(Army(),210001);return panel;}
 static GuideControl Guide(StarOfArmPanel panel,out GuideInfo step,out GameObject target,out GameObject clone){var guide=new GuideControl();step=new GuideInfo();guide.Configure(step);target=new GameObject("StarUpButton"){onClick=panel.Click};clone=new GameObject("clone");return guide;}
 static ResultResp Error(int result){var error=new ResultResp();error.setResult(result);return error;}
 static void UnchangedQuery(){var query=new QueryArmyResp();query.setResult(1);query.setList(new ArrayList{Army()});query.setSoulList(new ArrayList{Soul()});new ReceiveMessageOfArmyFuse().OnGetArmyStarUpInfo(query);}
 public static int Main(){try {
  GuideInfo step;GameObject target,clone;var panel=ResetStar();var guide=Guide(panel,out step,out target,out clone);guide.Click(step,target,clone);var scene=new SceneControl();
  scene.OnGlobalErrResp(Error(70031));Check(panel.HasPendingStarRequest&&panel.IsRecoveringStarRequest&&InItToCallAndStarUpOfArm.Instance.isStarUpReq&&SendMessageOfArmyFuse.Instance.queries==1&&scene._chatModel.lastText=="error 70031"&&guide.advanced==0,"generic_error_preserves_message_and_only_queries_pending_state");
  scene.OnGlobalErrResp(Error(70056));Check(SendMessageOfArmyFuse.Instance.queries==1&&SendMessageOfArmyFuse.Instance.mutations==1&&scene._chatModel.broadcasts==2,"repeated_uncorrelated_errors_do_not_resend_or_repeat_inflight_query");
  UnchangedQuery();Check(!panel.HasPendingStarRequest&&!InItToCallAndStarUpOfArm.Instance.isStarUpReq&&guide.advanced==0&&guide.rebuilt==1&&panel.SelectedCount==1,"generic_error_then_unchanged_query_restores_same_guide_and_selection");
  panel=ResetStar();scene=new SceneControl();scene.OnGlobalErrResp(Error(70031));Check(SendMessageOfArmyFuse.Instance.queries==0&&scene._chatModel.broadcasts==1,"unrelated_error_without_pending_mutation_only_broadcasts");
  panel.Click();scene.OnGlobalErrResp(Error(1));Check(SendMessageOfArmyFuse.Instance.queries==0&&panel.HasPendingStarRequest,"generic_success_does_not_trigger_recovery_or_complete_mutation");
  scene.OnGlobalErrResp(null);scene.OnGlobalErrResp(Army());Check(scene._chatModel.broadcasts==2&&SendMessageOfArmyFuse.Instance.queries==0,"null_or_wrong_error_body_has_no_effect");
  StarOfArmPanel.Instance=null;scene.OnGlobalErrResp(Error(70056));Check(scene._chatModel.broadcasts==3&&SendMessageOfArmyFuse.Instance.queries==0,"generic_error_without_open_star_panel_preserves_broadcast");
  panel=ResetStar();panel.Click();scene=new SceneControl();scene._chatModel=null;scene.OnGlobalErrResp(Error(70031));Check(panel.HasPendingStarRequest&&SendMessageOfArmyFuse.Instance.queries==1,"missing_chat_model_does_not_prevent_readonly_recovery");
  panel=ResetStar();scene=new SceneControl();Global.mIsUseSkill=Global.mYetUsedSkill=true;Global.mGroupTurnResp=new object();RunToFight.Instance=new RunToFight();scene.OnGlobalErrResp(Error(72764));Check(!Global.mIsUseSkill&&!Global.mYetUsedSkill&&RunToFight.Instance.resumed==1&&object.ReferenceEquals(RunToFight.Instance.group,Global.mGroupTurnResp),"generic_combat_error_retains_existing_skill_resume_behavior");
  panel=ResetStar();guide=Guide(panel,out step,out target,out clone);SendMessageOfArmyFuse.Instance.mutationThrows=true;bool threw=false;
  try{guide.Click(step,target,clone);}catch(Exception){threw=true;}
  Check(threw&&panel.HasPendingStarRequest&&InItToCallAndStarUpOfArm.Instance.isStarUpReq&&guide.advanced==0&&guide.rebuilt==0&&SendMessageOfArmyFuse.Instance.mutations==1&&SendMessageOfArmyFuse.Instance.queries==1,"possibly_queued_send_exception_preserves_uncertainty_and_queries_without_retry");
  new SceneControl().OnGlobalErrResp(Error(70031));Check(SendMessageOfArmyFuse.Instance.mutations==1&&SendMessageOfArmyFuse.Instance.queries==1,"generic_error_after_throw_does_not_repeat_mutation_or_inflight_query");
  panel=ResetStar();guide=Guide(panel,out step,out target,out clone);guide.Click(step,target,clone);var success=new StrengthenResp();success.setResult(1);new ReceiveMessageOfArmyFuse().OnGetArmyStarUpResult(success);guide.Click(step,target,clone);Check(guide.advanced==1&&SendMessageOfArmyFuse.Instance.mutations==1,"stale_clone_cannot_submit_after_guide_step_advanced");
  panel=ResetStar();guide=Guide(panel,out step,out target,out clone);typeof(GuideControl).GetField("mGuideNo",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(guide,"100009");guide.Click(step,target,clone);Check(guide.advanced==0&&SendMessageOfArmyFuse.Instance.mutations==0,"star_gate_does_not_claim_other_guide_actions");
  panel=ResetStar();guide=Guide(panel,out step,out target,out clone);clone.SetActive(false);guide.Click(step,target,clone);Check(guide.advanced==0&&SendMessageOfArmyFuse.Instance.mutations==0,"inactive_old_guide_clone_cannot_submit_mutation");

  Time.realtimeSinceStartup=0;ReceiveMessageOfMagicTower.studies=0;ReceiveMessageOfMagicTower.throws=false;NewMagicTowerModel.Instance=new MagicModel();var magic=new MagicStudy();magic.Click();magic.Click();Check(ReceiveMessageOfMagicTower.studies==1&&!magic.isEnoughStudyMagic2&&magic.modalCollider.center.z==.37f,"magic_pending_throttle_keeps_modal_behind_controls");
  magic.Finish();Check(magic.isEnoughStudyMagic2&&magic.modalCollider.center.x==3&&magic.modalCollider.center.y==4&&magic.modalCollider.center.z==.37f,"magic_completion_restores_exact_collider_and_click_state");
  Time.realtimeSinceStartup=2;magic.Click();magic.modalCollider.center=new Vector3(3,4,-1);magic.Disable();Check(magic.isEnoughStudyMagic2&&magic.modalCollider.center.z==.37f,"magic_disable_disposes_coroutine_and_restores_modal");
  Time.realtimeSinceStartup=2.1f;magic.Click();Check(ReceiveMessageOfMagicTower.studies==2,"magic_tab_toggle_cannot_bypass_time_throttle");
  Time.realtimeSinceStartup=4;ReceiveMessageOfMagicTower.throws=true;try{magic.Click();}catch(InvalidOperationException){}Check(magic.isEnoughStudyMagic2&&magic.modalCollider.center.z==.37f&&ReceiveMessageOfMagicTower.studies==3,"magic_send_failure_finally_restores_ui_without_resend");ReceiveMessageOfMagicTower.throws=false;
  Time.realtimeSinceStartup=6;magic=new MagicStudy();magic.isEnoughStudyMagic=false;magic.Click();Check(ReceiveMessageOfMagicTower.studies==3&&magic.isEnoughStudyMagic2,"insufficient_magic_requirements_do_not_send_study_request");
  magic.isEnoughStudyMagic=true;for(int i=0;i<32;++i)NewMagicTowerModel.Instance.MagicPool.Add(new object());magic.Click();Check(ReceiveMessageOfMagicTower.studies==3&&RegisterControl.lastText=="AmountTop"&&magic.isEnoughStudyMagic2,"full_magic_pool_keeps_existing_capacity_prompt_without_spend");
  CallOfArmPanel.Instance=new CallOfArmPanel();var owner=new InItToCallAndStarUpOfArm();owner.CreateSoulList("");Check(CallOfArmPanel.Instance.mSoulStoneNum.text.Contains("0/200")&&CallOfArmPanel.Instance.mCurSoulId==0&&!CallOfArmPanel.Instance.mCallButton.GetComponent<UIImageButton>().isEnabled&&CallOfArmPanel.Instance.altar,"empty_summon_response_shows_zero_and_clears_stale_selection");
  owner.CreateSoulList(null);Check(CallOfArmPanel.Instance.mSoulStoneNum.text.Contains("0/200"),"null_empty_summon_list_safe");
  owner.CreateSoulList("320001:2");Check(CallOfArmPanel.Instance.shown.Count==2&&CallOfArmPanel.Instance.mSoulStoneNum.text.Contains("2/200"),"nonempty_summon_list_retains_normal_population");
  Console.WriteLine("RESULT "+passed+" passed; "+failures+" failed");return failures==0?0:1;
 }catch(Exception error){Console.Error.WriteLine(error);return 2;}}
}
'''


if __name__ == '__main__':
    raise SystemExit(main())
