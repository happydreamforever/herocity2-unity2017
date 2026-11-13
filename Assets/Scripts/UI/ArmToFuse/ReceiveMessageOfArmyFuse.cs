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
        QueryArmyResp resp = (QueryArmyResp)messageBody;
        if (resp.getResult() == 1)
        {
            InItToCallAndStarUpOfArm.Instance.mArmList.Clear();
            InItToCallAndStarUpOfArm.Instance.mSoulList.Clear();
            foreach (ArmyStarUpInfo starUpInfo in resp.getList())
            {
                InItToCallAndStarUpOfArm.Instance.mArmList.Add(starUpInfo);
                if (StarOfArmPanel.Instance.mNeedStarUpArmId == starUpInfo.getArmyId())
                {
                    StarOfArmPanel.Instance.mStarUpInfoOfArmy = starUpInfo;
                }
            }
            foreach (SoulRockInfo soulRockInfo in resp.getSoulList())
            {
                InItToCallAndStarUpOfArm.Instance.mSoulList.Add(soulRockInfo);
            }
            if (!InItToCallAndStarUpOfArm.Instance.isStarUpReq)
            {
                InItToCallAndStarUpOfArm.Instance.CreateStarUpArmList();
            }
            else
            {
                StarOfArmPanel.Instance.ReceiveStarUpAfter();
            }
        }
    }

    /// <summary>
    /// 兵种升星（响应）
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGetArmyStarUpResult(MessageBody messageBody)
    {
        StrengthenResp resp = (StrengthenResp)messageBody;
        if (resp.getResult() == 1)
        {
            //ArmToFusePanelControl.Instance.AfterStarUp();
            UnityTimer.Start(StarOfArmPanel.Instance,1f,delegate()
            {
                if (StarOfArmPanel.Instance.mBefore < StarOfArmPanel.Instance.mStarUpInfoOfArmy.getStar())
                GUIManager.Instance.AddUIView(UIConfig.StarOfArmAfter);
            });
            
        }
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
