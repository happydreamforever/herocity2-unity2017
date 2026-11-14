using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ReceiveMessageOfMagicTower : ControlBase, EventManager.EventProcessInterface
{
    public static Dictionary<int, int> mDict = new Dictionary<int,int>();
    public static bool toStudy = false;
    public ReceiveMessageOfMagicTower()
        : base()
    {

    }
    #region override method
    public override void PostInit()
    {
        base.PostInit();
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {

    }

    public override void Update()
    {

    }
    #endregion

    #region receive server message
    /// <summary>
    /// 技能分解返回
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnReceiveResolveSkill(MessageBody messageBody)
    {
        ResolveSkillResp resp = (ResolveSkillResp)messageBody;

        if (GUIManager.Instance.GetUIView(UIConfig.NewMagicTower) != null)
        {
            NewMagicTowerModel.Instance.skillComplexPatchNum = resp.getSkillComplexPatchNum();
            NewMagicTowerModel.Instance.MagicPool = AnalysisSkills(resp.getSkills());
            NewMagicTowerControl control = GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>();
            control.RefreshMagicPool(null);//刷新魔法池
            control.RefushProts();//刷新道具数量
        }
    }

    /// <summary>
    /// 技能学习返回
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnReceiveStudySkill(MessageBody messageBody)
    {
        StudySkillResp resp = (StudySkillResp)messageBody;
        if (GUIManager.Instance.GetUIView(UIConfig.NewMagicTower) != null)
        {
            Transform cont = GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).transform.Find("StudyMagic");
            if(cont)
            {
                cont.GetComponent<NewMagicTowerStudyMagicControl>().isEnoughStudyMagic = false; 
            }   
            Debug.Log(resp.getSkillId());
            int skillId = resp.getSkillId();
            SkillInfo info = XMLManager.Skill.GetSkillById(skillId.ToString());
            NewMagicTowerModel.Instance.skillStudyPatchNum = resp.getSkillStudyPatchNum();
            NewMagicTowerModel.Instance.skillComplexPatchNum = resp.getSkillComplexPatchNum();
            if (info != null)
            {
                NewMagicTowerModel.Instance.MagicPool.Add(info);
            }
            else
            {
                string str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("AlreadyExist"));
                GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(str);
                GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).transform.Find("MagicPool").GetComponent<NewMagicTowerPoolControl>().ShowEffect();
                return;
            }

            NewMagicTowerControl control2 = GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>();
            
            control2.RefreshMagicPool(info);//刷新魔法池
            control2.RefushProts();//刷新道具数量
        }
        else 
        {
           
        }
    }
    /// <summary>
    /// 获得全部技能信息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnReceiveAllSkillInfo(MessageBody messageBody)
    {
        Debug.Log("##########OnReceiveAllSkillInfo");
        ShowSkillResp resp = (ShowSkillResp)messageBody;
        
        //InitToMagicTower.Instance.ShowSkillPanelInfo(resp.getSkills(), resp.getUseSkill());
        //处理玩家所有技能开始
        string useSkills = resp.getUseSkills();//玩家现在所有技能
        Debug.Log("Current player skills"+useSkills);
        //处理玩家装备的技能开始
        string skills = resp.getSkills();
        NewMagicTowerModel.Instance.MagicPool = AnalysisSkills(skills);
        //处理玩家所有技能结束

        //StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText(""), 1, 2);
        Dictionary<int, SkillInfo> skillDic = new Dictionary<int, SkillInfo>();
        skillDic.Add(1, null);
        skillDic.Add(2, null);
        skillDic.Add(3, null);
        if (useSkills != null && !"".Equals(useSkills))
        {
            string[] skillAry = useSkills.Split(':');
            if (skillAry != null && skillAry.Length > 0)
            {
                for (int SkillIndex = 0; SkillIndex < skillAry.Length; SkillIndex++)
                {
                    string skillItem = skillAry[SkillIndex];
                    if (skillItem != null && !"".Equals(skillItem))
                    {
                        string[] skillItemAry = skillItem.Split('-');
                        if (skillItemAry != null && skillItemAry.Length == 2 && skillDic.ContainsKey(int.Parse(skillItemAry[0])))
                        { 
                            SkillInfo skillInfo = XMLManager.Skill.GetSkillById(skillItemAry[1]);
                            if (skillInfo != null)
                                skillDic[int.Parse(skillItemAry[0])] = skillInfo;
                        }
                    }
                }
            }
        }
        NewMagicTowerModel.Instance.CollocateSkill = skillDic;
        //处理玩家装备的技能结束
        NewMagicTowerModel.Instance.skillStudyPatchNum = resp.getSkillStudyPatchNum();
        NewMagicTowerModel.Instance.skillComplexPatchNum = resp.getSkillComplexPatchNum();
        GUIManager.Instance.AddUIView(UIConfig.NewMagicTower);
        NewMagicTowerControl control = GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>();
        control.InitMagicCollocate();
        control.RefreshMagicPool(null);//刷新魔法池
        control.RefushProts();//刷新道具数量
        if (toStudy)
        {
            control.SwichToStudyPanel();
            toStudy = false;
        }
    }
    /// <summary>
    /// 处理玩家所有技能字符串，返回处理后的List
    /// </summary>
    /// <param name="useSkills">// id1-num:id2-num 使用":"分隔</param>
    /// <returns></returns>
    private List<SkillInfo> AnalysisSkills(string useSkills)
    {
        List<SkillInfo> skillList = new List<SkillInfo>();
        //解析技能ID字符串。
        if (useSkills != null && !"".Equals(useSkills))
        {
            string[] useSkillArray = useSkills.Split(':');
            if (useSkillArray != null && useSkillArray.Length > 0)
            {
                foreach (string useSkill in useSkillArray)
                {
                    string[] skillInfo = useSkill.Split('-');
                    
                    if (!mDict.ContainsKey(int.Parse(skillInfo[0])))
                    {
                        mDict.Add(int.Parse(skillInfo[0]), int.Parse(skillInfo[1]));
                    }
                    //Debug.Log(skillInfo[0]+"-------------"+skillInfo[1]);
                    SkillInfo useSkillInfo = XMLManager.Skill.GetSkillById(skillInfo[0]);
                    if (useSkillInfo != null)
                    {
                        skillList.Add(useSkillInfo);
                    }
                }
            }
        }
        return skillList;
    }

    public void OnlyCount(MessageBody messageBody) 
    {
        QueryUpgradeCostResp resp = (QueryUpgradeCostResp)messageBody;
        NewMagicTowerModel.Instance.costNum = resp.getCostNum();
    }

    /// <summary>
    /// 技能升级返回
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnReceiveSkillLevelUp(MessageBody messageBody)
    {
        SkillUpgradeResp resp = (SkillUpgradeResp)messageBody;
        if (GUIManager.Instance.GetUIView(UIConfig.NewMagicTower) != null)
        {
            //InitToMagicTower.Instance.ShowSkillPanelInfo(resp.getSkills(), resp.getUsedSkill());
            NewMagicTowerUpgradeMagicControl cont = GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>().UpgradeControl;
            cont.SetSkillldValue(resp.getSkillId());
            //Debug.Log("jhcjhc:============" + newSkillId);
            NewMagicTowerModel.Instance.skillComplexPatchNum = resp.getSkillComplexPatchNum();
            NewMagicTowerModel.Instance.MagicPool = AnalysisSkills(resp.getSkills());
            //Debug.Log(NewMagicTowerModel.Instance.skillStudyPatchNum);
            NewMagicTowerControl control = GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>();
            int skillComplexPatchNum = NewMagicTowerModel.Instance.skillComplexPatchNum;
            int skillUpCount = resp.getUpgradeTimes();
            control.UpgradeControl.GetSkillComplexPatchNum(skillComplexPatchNum);
            control.UpgradeControl.GetUpgradeTimes(skillUpCount);
            //control.RefreshMagicPool();//刷新魔法池
           // control.RefushProts();//刷新道具数量
            control.LevelUpSkillComplete(resp.getSkillId());
            
            if(mDict.ContainsKey(resp.getSkillId()))
            {
                mDict[resp.getSkillId()] = resp.getUpgradeTimes();           
            }
        }
    }

     /// <summary>
     /// 技能装备返回，暂未返回
     /// </summary>
     /// <param name="messageBody"></param>
    public void OnReceiveEquipSkill(MessageBody messageBody)
    {
        UseSkillResp resp = (UseSkillResp)messageBody;
        //InitToMagicTower.Instance.ShowSkillPanelInfo(resp.getSkillId());
    }

    //****************************************************************发送消息*********************************************************************//
    /// <summary>
    /// 发送分解技能消息id1:id2 使用":"分隔
    /// </summary>
    /// <param name="skillIds"></param>
    //public static void SendResolveSkill(string skillIds)
    //{
    //    Debug.Log("fen jie mofa :" + skillIds);
    //    ResolveSkillReq req = new ResolveSkillReq();
    //    req.setSkillIds(skillIds);
    //    Utility.SendNetPacket(MSGID_C2S.C2S_SKILL_RESOLVE_REQ, req);
    //}
    /// <summary>
    /// 发送升级技能消息
    /// </summary>
    /// <param name="skillId"></param>
    public static void SendSkillLevelUp(int skillId, int upgradeType)
    {
        SkillUpgradeReq req = new SkillUpgradeReq();
        req.setSkillId(skillId);
        req.setUpgradeType(upgradeType);
        Utility.SendNetPacket(MSGID_C2S.C2S_SKILL_LEVELUP_REQ, req);
    }
    /// <summary>
    /// 发送学习技能信息
    /// </summary>
    public static void SendStudySkill()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_SKILL_STUDY_REQ, null);
    }
    /// <summary>
    /// 发送装备技能消息
    /// </summary>
    /// <param name="index"></param>
    /// <param name="skillId">卸掉技能为0</param>
    public static void SendEquipSkill(int index, int skillId)
    {
        UseSkillReq req = new UseSkillReq();
        req.setIndex(index);
        req.setSkillId(skillId);

        Utility.SendNetPacket(MSGID_C2S.C2S_SKILL_EQUIP_REQ, req);
    }
    /// <summary>
    /// 发送获得全部技能信息
    /// </summary>
    public static void SendGetAllSkillInfo(bool toStudy = false)
    {
        if (toStudy)
            ReceiveMessageOfMagicTower.toStudy = toStudy;
        Debug.Log("========================================");
        Utility.SendNetPacket(MSGID_C2S.C2S_ALL_SKILL_REQ, null);
    }

    void OnSure(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
    }
    #endregion
}
