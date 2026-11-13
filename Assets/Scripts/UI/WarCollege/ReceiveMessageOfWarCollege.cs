using UnityEngine;
using System.Collections;

public class ReceiveMessageOfWarCollege : ControlBase, EventManager.EventProcessInterface {
    public ReceiveMessageOfWarCollege()
        : base()
    {
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {

    }

    public void OnQueryResp(MessageBody messageBody)
    {
        QueryEnhanceResp response = messageBody as QueryEnhanceResp;
        if (WarCollegePanelControl.GetInstance() != null)
        {
            WarCollegePanelControl.GetInstance().Init(response.getQueryResult());
        }
    }

    public void OnEnhanceResp(MessageBody messageBody)
    {
        EnhanceTownResp response = messageBody as EnhanceTownResp;
        if (WarCollegePanelControl.GetInstance() != null)
        {
            WarCollegePanelControl.GetInstance().EnhanceTo(response.getNo());
        }
    }
}
