using UnityEngine;
using System.Collections;
using System.Threading;
using System.Collections.Generic;
public class ReceiveMessageOfEmbattle : ControlBase, EventManager.EventProcessInterface
{
    public ReceiveMessageOfEmbattle()
        : base()
    {
        EventManager.RegisterEvent(ObjectEvent.ARRANG_ARMY_REQ_EVENT, this);
    }
    #region override method
    public override void PostInit()
    {
        base.PostInit();
    }
    private int ArrangArmyHeroId;
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        { 
            case ObjectEvent.ARRANG_ARMY_REQ_EVENT:
                ArrangArmyReqParam reqArrang = (ArrangArmyReqParam)param;
                ListArmyReq req = new ListArmyReq();
                req.setHeroId(reqArrang.HeroId);
                ArrangArmyHeroId = reqArrang.HeroId;
                Utility.SendNetPacket(MSGID_C2S.C2S_EMBATTLE_ARMYLAY_REQ, req);
                break;
        }
    }

    public override void Update()
    {

    }



    #endregion
    #region override method
    /// <summary>
    /// 查看兵种配置信息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnQueryArmyPlan(MessageBody messageBody)
    {
        Debug.Log("OnQueryArmyPlan");
        QueryPlanResp resp = (QueryPlanResp)messageBody;
        if (resp.getResult() == 1)
        {
            List<PlanInfo> info = new List<PlanInfo>();
            foreach (PlanInfo req in resp.getList())
            {
                info.Add(req);
            }
            if (GUIManager.Instance.GetUIView(UIConfig.ArrangArmyPlanPanel) != null)
                GUIManager.Instance.RemoveUIView(UIConfig.ArrangArmyPlanPanel);
            GUIManager.Instance.AddUIView(UIConfig.ArrangArmyPlanPanel);
            GUIManager.Instance.GetUIView(UIConfig.ArrangArmyPlanPanel).GetComponent<ArrangArmyPlanControl>().SetData(1, "", info);
        }
    }
    /// <summary>
    /// 保存兵种配置信息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnSaveArmyPlan(MessageBody messageBody)
    {
        ArmyPlanResp resp = (ArmyPlanResp)messageBody;
        if (resp.getResult() == 1)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) != null)
                GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("ArrangArmySavePlanCompleteTips"));
        }
    }
    /// <summary>
    /// 请求部队数量 a102
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnEmbattleInit(MessageBody messageBody)
    {
        ListArmyResp resp = (ListArmyResp)messageBody;
        string heroArmys = resp.getHeroArmys() == null ? "" : resp.getHeroArmys();//index:id:num;
        List<ArrangArmyArmyInfo> tmpList = new List<ArrangArmyArmyInfo>();
        foreach (ListArmyInfo listArmy in resp.getArmyList())
        {
            ArrangArmyArmyInfo army = new ArrangArmyArmyInfo();
            army.ArmyId = listArmy.getArmyNo().ToString();
            army.ArmyNum = listArmy.getArmyNum();
            army.FirstArmyLimit = listArmy.getArmyLimit();
            army.LeaderNum = XMLManager.ArmyInfo.GetArmyById(listArmy.getArmyNo()).LeaderNum;
            army.OwnFlag = listArmy.getOwnFlag();
            army.ArmyIconName = XMLManager.ArmyInfo.GetArmyById(listArmy.getArmyNo()).getFullImage();
            army.Start = listArmy.getStar();
            tmpList.Add(army);
        }
        if (tmpList.Count > 0)
        {
            tmpList.Sort(delegate(ArrangArmyArmyInfo info1, ArrangArmyArmyInfo info2) {
                int info1ClassNum = int.Parse(XMLManager.ArmyInfo.GetArmyById(info1.ArmyId).ClassNum);
                int info2ClassNum = int.Parse(XMLManager.ArmyInfo.GetArmyById(info2.ArmyId).ClassNum);
                return info2ClassNum - info1ClassNum; 
            });
        }
        //兵种
        Dictionary<int, ArrangArmyArmyInfo> armysDic = new Dictionary<int, ArrangArmyArmyInfo>();
        foreach (ArrangArmyArmyInfo army in tmpList)
        {
            armysDic.Add(int.Parse(army.ArmyId), army);
        }
        //foreach (ListArmyInfo listArmy in resp.getArmyList())
        //{
        //    ArrangArmyArmyInfo army = new ArrangArmyArmyInfo();
        //    army.ArmyId = listArmy.getArmyNo().ToString();
        //    army.ArmyNum = listArmy.getArmyNum();
        //    army.FirstArmyLimit = listArmy.getArmyLimit();
        //    army.LeaderNum = XMLManager.ArmyInfo.GetArmyById(listArmy.getArmyNo()).LeaderNum;
        //    army.OwnFlag = listArmy.getOwnFlag();
        //    army.ArmyIconName = XMLManager.ArmyInfo.GetArmyById(listArmy.getArmyNo()).getFullImage();
        //    armysDic.Add(listArmy.getArmyNo(), army);
        //}
        //阵上兵种
        Dictionary<int, ArrangArmyArmyInfo> heroArmysDic = new Dictionary<int, ArrangArmyArmyInfo>();
        string[] heroArmyItems = heroArmys.Split(';');
        for (int idx = 0; idx < heroArmyItems.Length; idx++)
        {
            if (heroArmyItems[idx].Length > 0)
            {
                string[] tmp = heroArmyItems[idx].Split(':');
                if (tmp.Length == 3)
                {
                    ArrangArmyArmyInfo heroArmyInfo = new ArrangArmyArmyInfo();
                    heroArmyInfo.ArmyIndex = int.Parse(tmp[0]);
                    heroArmyInfo.ArmyId = tmp[1];
                    heroArmyInfo.ArmyNum = int.Parse(tmp[2]);
                    heroArmyInfo.ArmyIconName = XMLManager.ArmyInfo.GetArmyById(int.Parse(heroArmyInfo.ArmyId)).getFullImage();
                    heroArmyInfo.LeaderNum = XMLManager.ArmyInfo.GetArmyById(int.Parse(heroArmyInfo.ArmyId)).LeaderNum;
                    heroArmyInfo.OwnFlag = armysDic[int.Parse(heroArmyInfo.ArmyId)].OwnFlag;
                    heroArmysDic.Add(heroArmyInfo.ArmyIndex, heroArmyInfo);
                }
            }
        }
        int flag = resp.getAutoFlag();
        HeroCurInfo heroInfo = HeroListManager.GetHeroInfo(ArrangArmyHeroId);
        ArrangArmyHeroId = 0;
        if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel) != null && !NGUITools.GetActive(GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel)) && heroInfo != null)
        {
            GUIManager.Instance.ShowView(UIConfig.ArmySetUpPanel);
            //GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArrangArmyControl>().SetArmyList(heroArmysDic, armysDic, flag);
        }
        else if(GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel) == null && heroInfo != null)
        {
            GUIManager.Instance.AddUIView(UIConfig.ArmySetUpPanel);
        }
        if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel) != null)
        {
            ArrangArmyControl control = GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArrangArmyControl>();
            control.SetArmyList(heroArmysDic, armysDic, flag);
            if (heroInfo != null)
            {
                control.SetHeroInfo(heroInfo.ID, heroInfo.ColoredName, heroInfo.Level, heroInfo.HeadImage, heroInfo.ArmyLimit, heroInfo.Command);
                //control.SetAutoButtonEnable(true);                
            }
        }
        //EmbattleArmyLayResponse resp = (EmbattleArmyLayResponse)messageBody;
        //string majorArmys = resp.getMajorArmys() == null ? "" : resp.getMajorArmys().Replace(" ", "");//主力部队
        //string defenseArmys = resp.getDefenseArmys() == null ? "" : resp.getDefenseArmys().Replace(" ", "");//守城部队
        //string innerArmys = resp.getInnerArmys() == null ? "" : resp.getInnerArmys().Replace(" ", "");//内政部队
        ////缓存角色部队信息
        //HeroListManager.majorArmy = majorArmys;
        //HeroListManager.defenseArmy = defenseArmys;
        //HeroListManager.innerArmy = innerArmys;

        //string armys = resp.getArmys() == null ? "" : resp.getArmys().Replace(" ", "");
        //string heros = resp.getHeros() == null ? "" : resp.getHeros().Replace(" ", "");
        //int maxChargeArmy = resp.getMaxChargeArmy();
        //bool autoFlag = resp.getAutoFlag() == 1 ? true : false;
        //if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel) != null)
        //{
        //    ArmySetUpControl control = GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArmySetUpControl>();
        //    control.SetArmySetUpData(majorArmys, defenseArmys, innerArmys, armys, heros, maxChargeArmy, autoFlag);
        //}
        //EventManager.SendEvent(ObjectEvent.ARMY_SET_UP_COMP, null);
    }
    /// <summary>
    /// 布阵完成
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnEmbattleComplete(MessageBody messageBody)
    {
        RoleAssignResp resp = (RoleAssignResp)messageBody;
        if (resp.getResult() == 1)
        {
            Dictionary<int, AssignArmyInfo> dic = new Dictionary<int, AssignArmyInfo>();
            foreach (AssignArmyInfo info in resp.getList())
            {
                dic.Add(info.getHeroId(), info);
            }
            HeroListManager.ArmyInfo = dic;
        }
        EventManager.PostEvent(ObjectEvent.ARMY_SET_UP_COMP, null);
    }
    /// <summary>
    /// 买兵完成
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnBuySoldierComplete(MessageBody messageBody)
    {
        BuySoldierResp resp = (BuySoldierResp)messageBody;
        BuyArmyCompleteParam param = new BuyArmyCompleteParam();
        param.ArmyId = resp.getId();
        param.ArmyNum = resp.getNum();
        EventManager.PostEvent(ObjectEvent.BUG_ARMY_COMPLETE, param);
        //if (ArmySetUpUnitControl.RecruitIndex != -1)
        //{
        //    BuySoldierResp resp = (BuySoldierResp)messageBody;
        //    if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel) != null)
        //    {
        //        string currentStringType = GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArmySetUpControl>().UnitControl.CurrentStringType;
        //        if (!currentStringType.Equals(""))
        //        {
        //            ArmySetUpUnitInfo info = GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArmySetUpControl>().UnitInfo[currentStringType];
        //            List<ArmySetUpUnitArmyInfo> armyList = info.ArmyList;
        //            if (armyList == null)
        //            {
        //                armyList = new List<ArmySetUpUnitArmyInfo>();
        //            }
        //            foreach (ArmySetUpUnitArmyInfo armyItem in armyList)
        //            {
        //                if (armyItem.ArmyId == resp.getId().ToString())
        //                {
        //                    armyItem.ArmyNum += resp.getNum();
        //                }
        //            }
        //        }
        //        GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArmySetUpControl>().UpDatePanel();
        //    }
        //}
        //ArmySetUpUnitControl.RecruitIndex = -1;
    }
    #endregion
}
