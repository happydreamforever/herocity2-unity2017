using UnityEngine;
using System.Collections;
using System.Threading;
using System.Collections.Generic;
using Resource;

public class ReceiveMessageOfTheSiege : ControlBase, EventManager.EventProcessInterface
{
    public ReceiveMessageOfTheSiege()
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

    /// <summary>
    /// 挑战消息（响应）
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnReceiveSiegeResult(MessageBody messageBody)
    {
        CastleBattleDareResp resp = (CastleBattleDareResp)messageBody;
        if (resp.getResult() != 0)
        {
            Global.BATTLESTATE = Global.BattleState.TheSiegeBattle;
            GUIManager.Instance.RemoveUIView(UIConfig.TheSiegeOfBattle);
        }
        if (resp.getResult() == -1)
        {
            DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            dbc.ShowButton(true, 1);
            dbc.SetDialogBoxContent(UITextConfig.Instance.GetUIText("OtherNoArmy"));
            dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, EnsureFunc);
            dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Close, EnsureFunc);
            dbc.SetDialogBoxType(DialogBoxControl.Type.Prompt);
            //List<FightOverRewardItemInfo> rewardItemList = new List<FightOverRewardItemInfo>();
            //if (resp.getResource() != "")
            //{
            //    string[] dropItems = resp.getResource().Split(';');
            //    if (dropItems != null && dropItems.Length > 0)
            //    {
            //        for (int idx = 0; idx < dropItems.Length; idx++)
            //        {
            //            if (dropItems[idx].Length <= 2)
            //                continue;
            //            FightOverRewardItemInfo item = new FightOverRewardItemInfo();
            //            item.RewardId = int.Parse(dropItems[idx].Split(':')[0]);
            //            item.RewardNum = int.Parse(dropItems[idx].Split(':')[1]);
            //            rewardItemList.Add(item);
            //        }
            //    }
            //}
            //if (rewardItemList != null && rewardItemList.Count > 0)//延时显示获得物品
            //{
            //    DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.RewardItem;
            //    DelayTimeTipsData.rewardItemList = rewardItemList;
            //}
            //else
            //{
            //    DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.RewardItem;
            //    DelayTimeTipsData.rewardItemList = rewardItemList;
            //}
            //GUIManager.Instance.GetUIView(UIConfig.DelayTimeTipsPanel).GetComponent<DelayTimeTipsControl>().SetPanel();
        }
    }
    void EnsureFunc(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
    }
     /// <summary>
    /// 下次购买（响应）
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnReceiveCastleBuyResult(MessageBody messageBody)
    {
        CastleBuyResp cbr = (CastleBuyResp)messageBody;
        GUIManager.Instance.GetUIView(UIConfig.TheSiegeOfBattle).GetComponent<UITheSiegeOfBattle>().ShowCastleBuy(cbr); 
    }

    /// <summary>
    /// 攻城战查询（响应）
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnQueryCastleMessage(MessageBody messageBody)
    {
        OpenCastleBattleResp resp = (OpenCastleBattleResp)messageBody;
        Global.SiegeRace = resp.getDareRoleCastle();
        if(!GUIManager.Instance.GetUIView(UIConfig.TheSiegeOfBattle) )
            GUIManager.Instance.AddUIView(UIConfig.TheSiegeOfBattle);

        if (GUIManager.Instance.GetUIView(UIConfig.TheSiegeOfBattle))
        {
            GUIManager.Instance.GetUIView(UIConfig.TheSiegeOfBattle).GetComponent<UITheSiegeOfBattle>().ShowSiegeBattleInfo(resp);
   
        }
    }
}
