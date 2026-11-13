using UnityEngine;
using System.Collections;

public class OnlineRewardControl : ControlBase, EventManager.EventProcessInterface
{

    public override void PostInit()
    {
        
    }

    public override void Update()
    {
        
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {

    }

    public void OnOnlineRewardQuery(MessageBody messageBody)
    {
        QueryActionTimeResp resp = messageBody as QueryActionTimeResp;

        Debug.Log("==OnOnlineRewardQuery==" + resp.getWalkedTime() + "," + resp.getBaseTime());

        if (GUIManager.Instance.GetUIView(UIConfig.CityPanel) == null)
            return;

        CityUIControl control = GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>();
        if (control != null)
        {
            control.ShowOnlineReward(resp.getWalkedTime());
        }
    }

    public void OnGetOnlineReward(MessageBody messageBody)
    {

        int newAction = RoleInfo.action + XMLManager.baseInfo.GetBaseInfo().OnlineRewardActionNum;

        if (newAction > XMLManager.baseInfo.GetBaseInfo().MaxAction)
            newAction = XMLManager.baseInfo.GetBaseInfo().MaxAction;

        RoleInfo.action = newAction;

        EventManager.PostEvent(ObjectEvent.ROLE_RES_CHANGE, null);
        EventManager.PostEvent(ObjectEvent.GET_ONLINE_REWARE_SUCC, null);

        //再次发送查询请求
        Utility.SendNetPacket(MSGID_C2S.C2S_ONLINE_REWARD_QUERY_REQ, null);

        Debug.Log("==OnGetOnlineReward==");
    }
}
