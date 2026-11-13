using UnityEngine;
using System.Collections;
using System.Threading;
using System.Collections.Generic;

public class ReceiveMessageOfTrialTower : ControlBase, EventManager.EventProcessInterface
{

    public ReceiveMessageOfTrialTower()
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
    /// 进入试练塔检查(响应)
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnIntoTrialTower(MessageBody messageBody)
    {
        NewIntoTrialTowerResp resp = (NewIntoTrialTowerResp)messageBody;
        TowerOfTryInfoPanel.Instance.mCurMaxNo = resp.getCustomId();
        TowerOfTryInfoPanel.Instance.hasBuyTimes = resp.getBuyTimes();
        TowerOfTryInfoPanel.Instance.ShowTrialInfo(resp.getCustomId());
        TowerOfTryInfoPanel.Instance.SetChallengeCount(resp.getTimes());
    }


    /// <summary>
    /// 开始挑战响应
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnStartCellage(MessageBody messageBody)
    {
        Global.BATTLESTATE = Global.BattleState.TrialBattle;
    }

    /// <summary>
    /// 重置消息响应
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnBuyChallengeNum(MessageBody messageBody)
    {
        BuyChallengeTimeResp resp = (BuyChallengeTimeResp)messageBody;
        TowerOfTryInfoPanel.Instance.SetChallengeCount(resp.getChallengeTime());
        TowerOfTryInfoPanel.Instance.hasBuyTimes = resp.getHasBuyTime();
    }
    #endregion
}
