using UnityEngine;
using System.Collections;

public class ServerTimeControl : ControlBase, EventManager.EventProcessInterface
{
    private ServerTimeModel m_model;

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.GAME_NETWORK_CONNECT_SUCC:
                //m_model.SynchroServerTime();
                break;

            default:
                break;
        }
    }

    public override void PostInit()
    {
        m_model = ModelManager.GetModel<ServerTimeModel>();

        EventManager.RegisterEvent(ObjectEvent.GAME_NETWORK_CONNECT_SUCC, this);
    }

    public override void Update()
    {
        if (m_model != null)
        {
            m_model.Update();
        }
    }


    public void OnHandleGetServerTime(MessageBody messageBody)
    {
        m_model.HandleGetServerTimeResp(messageBody as ServerTimeResp);
        Debug.Log(m_model.GetServerTimeChina().ToString());
        Debug.Log(m_model.NetWorkDeltaMills);
    }
}
