using UnityEngine;
using System.Collections;
using System.Threading;
using System.Collections.Generic;

public class ReceiveMessageOfSportField : ControlBase, EventManager.EventProcessInterface
{

    public ReceiveMessageOfSportField()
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
    /// 获取竞技场信息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGetSportFieldInfo(MessageBody messageBody)
    {
        InitToSportField.Instance.mRoleRankInfoList.Clear();
        QueryRankResp resp = (QueryRankResp)messageBody;
        if (resp.getResult() == 1)
        {
            Global.BATTLESTATE = Global.BattleState.SportBattle;
            InitToSportField.Instance.mOverTimes = resp.getLastGymTime();
            InitToSportField.Instance.mCostCd = resp.getCdCost();
            foreach (RoleRankInfo roleRankInfo in resp.getList())
            {
                InitToSportField.Instance.mRoleRankInfoList.Add(roleRankInfo);
            }
            SportFieldPanel.Instance.ClearRankChooseChild();
            InitToSportField.Instance.CreateSportField();
            InitToSportField.Instance.SetChallengeNum(resp.getGymTimes().ToString());
            //InitToSportField.Instance.SetOverTime(resp.getAwardTime());
        }
    }

    /// <summary>
    /// 获取挑战信息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnDare(MessageBody messageBody)
    {
        DareResp resp = (DareResp)messageBody;
        if (resp.getResult() == 1)
        {

        }
    }

    /// <summary>
    /// 获取挑战是否胜利信息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnDareWin(MessageBody messageBody)
    {
        DareWinResp resp = (DareWinResp)messageBody;
        if (resp.getResult() == 1)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.SportFieldPanel))
            {
                GUIManager.Instance.RemoveUIView(UIConfig.SportFieldPanel);
            }
            GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
            DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            dbc.SetDialogBoxContent(Global.Text.GetText("DareWin"));
            dbc.ShowButton(true);
            dbc.ShowNumControl(false);
            dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnClosePanel);
        }
    }

    void OnClosePanel(GameObject go)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) != null)
        {
            GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
        }
    }

    /// <summary>
    /// 购买挑战次数（响应）
    /// </summary>
    public void OnBuyChallengeNumResp(MessageBody messageBody)
    {
        BuyTimeResp resp = (BuyTimeResp)messageBody;
        if (resp.getResult() == 1)
        {
            InitToSportField.Instance.SetChallengeNum(resp.getRestTime().ToString());
        }
    }

    /// <summary>
    /// 查询剩余购买次数（响应）
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnQueryBuyTimeResp(MessageBody messageBody)
    {      
        QueryBuyTimeResp resp = (QueryBuyTimeResp)messageBody;
        if (resp.getResult() == 1)
        {
            GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
            DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            dbc.SetDialogBoxContent(Global.Text.GetText("BuyChallengeNumTip") + "[00ff00]" + XMLManager.baseInfo.GetBaseInfo().SportChallengeNum + "[-]" + Global.Text.GetText("BuyChallengeNumTip2") + "[00ff00]" + resp.getRestTime() + "[-]");
            dbc.ShowButton(true);
            dbc.ShowNumControl(false);
            dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnSendBuyCount);
        }
    }

    /// <summary>
    /// 发送购买次数的请求
    /// </summary>
    /// <param name="go"></param>
    void OnSendBuyCount(GameObject go)
    {
        InitToSportField.Instance.SendBuyTimes();
    }

    /// <summary>
    /// 清除CD时间
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnClearCdResp(MessageBody messageBody)
    {
        ClearCDResp resp = (ClearCDResp)messageBody;
        if (resp.getResult() == 1)
        {
            InitToSportField.Instance.mCostCd = resp.getCdCost();
            InitToSportField.Instance.SendGetSportFieldInfo();
        }
    }

    #endregion
}
