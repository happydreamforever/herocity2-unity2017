using UnityEngine;
using System.Collections;
using System.Threading;
using System.Collections.Generic;

public class ReceiveMessageOfArmyFuse : ControlBase, EventManager.EventProcessInterface
{
    public ReceiveMessageOfArmyFuse()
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
    /// 获取兵种融合面板信息
    /// </summary>
    public void OnGetArmyFuseInfo(MessageBody messageBody)
    {
        ArmyFuseInfoResp resp = (ArmyFuseInfoResp)messageBody;
    }

    /// <summary>
    /// 获取融合后兵种的信息
    /// </summary>
    public void OnGetArmyCompound(MessageBody messageBody)
    {
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        dbc.SetDialogBoxContent(Global.Text.GetText("Arm_FuseSucceed"));
        dbc.ShowButton(true);
        dbc.ShowNumControl(false);
        dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnClosePanel);

        ArmyCompoundResp resp = (ArmyCompoundResp)messageBody;
    }

    private void OnClosePanel(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
    }

    /// <summary>
    /// 获取召唤用的魂石
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGetSoulOfCall(MessageBody messageBody)
    {
        GetAllSoulRockResp resp = (GetAllSoulRockResp)messageBody;
        InItToCallAndStarUpOfArm.Instance.CreateSoulList(resp.getSoulRocks());
    }

    /// <summary>
    /// 获取可能召唤的兵种
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGetCanCallArm(MessageBody messageBody)
    {
        NewArmyFuseInfoResp resp = (NewArmyFuseInfoResp)messageBody;
        CallOfArmPanel.Instance.ClearSoulList();
        CallOfArmPanel.Instance.BoolIsShowAltar(false);
        CallOfArmPanel.Instance.ShowCallConsume();
        InItToCallAndStarUpOfArm.Instance.CreateArmList(resp.getCompoundedArmyId(),resp.getCanCompoundArmyId());
    }

    /// <summary>
    /// 已经召唤的兵种
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGetYetCallArm(MessageBody messageBody)
    {
        NewArmyCompoundResp resp = (NewArmyCompoundResp)messageBody;
        InItToCallAndStarUpOfArm.Instance.GetCallArmy(resp.getArmyId());
    }

    /// <summary>
    /// 获取兵种信息（升星）
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGetArmyStarUpInfo(MessageBody messageBody)
    {
        QueryArmyResp resp = messageBody as QueryArmyResp;
        InItToCallAndStarUpOfArm owner = InItToCallAndStarUpOfArm.Instance;
        if (resp == null || owner == null || resp.getResult() != 1) return;
        StarOfArmPanel panel = StarOfArmPanel.Instance;
        owner.mArmList.Clear();
        owner.mSoulList.Clear();
        if (panel != null) panel.mStarUpInfoOfArmy = null;
        foreach (ArmyStarUpInfo info in resp.getList())
        {
            owner.mArmList.Add(info);
            if (panel != null && panel.mNeedStarUpArmId == info.getArmyId())
                panel.mStarUpInfoOfArmy = info;
        }
        foreach (SoulRockInfo soul in resp.getSoulList()) owner.mSoulList.Add(soul);
        if (panel == null)
        {
            owner.isStarUpReq = false;
            return;
        }
        if (panel.IsRecoveringStarRequest)
            panel.ReceiveRecoveredStarState();
        else if (owner.isStarUpReq && panel.mStarUpInfoOfArmy != null)
            panel.ReceiveStarUpAfter();
        else
        {
            // A closed/reopened view starts from this authoritative query.
            owner.isStarUpReq = false;
            owner.CreateStarUpArmList();
        }
    }

    /// <summary>
    /// 兵种升星（响应）
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGetArmyStarUpResult(MessageBody messageBody)
    {
        StrengthenResp resp = messageBody as StrengthenResp;
        StarOfArmPanel panel = StarOfArmPanel.Instance;
        if (resp == null || panel == null || !panel.ReceiveStarUpgradeResult(resp.getResult())) return;
        UnityTimer.Start(panel, 1f, delegate()
        {
            if (panel != null && panel.mStarUpInfoOfArmy != null &&
                panel.mBefore < panel.mStarUpInfoOfArmy.getStar())
                GUIManager.Instance.AddUIView(UIConfig.StarOfArmAfter);
        });
    }

    /// <summary>
    /// 获取解锁兵种
    /// </summary>
    /// <param name="messageBody"></param>
    public void GetLockArmy(MessageBody messageBody)
    {
        SoulRockNotifyResp resp = (SoulRockNotifyResp)messageBody;
        if (resp.getArmyIds() != "" && resp.getSoulRockIds() != "")
        {
            if (GUIManager.Instance.GetUIView(UIConfig.ArmUnLockPanel) == null)
            {
                GUIManager.Instance.AddUIView(UIConfig.ArmUnLockPanel);
                GUIManager.Instance.GetUIView(UIConfig.ArmUnLockPanel).transform.GetComponent<ArmUnLockControl>().SetSoulName(resp.getSoulRockIds());
                GUIManager.Instance.GetUIView(UIConfig.ArmUnLockPanel).transform.GetComponent<ArmUnLockControl>().ArmUnLockInit(resp.getArmyIds());
            }
        }
    }

    #endregion
}
