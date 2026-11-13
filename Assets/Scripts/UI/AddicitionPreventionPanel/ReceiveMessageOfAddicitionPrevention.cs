using UnityEngine;
using System.Collections;    

public class ReceiveMessageOfAddicitionPrevention : ControlBase, EventManager.EventProcessInterface{

    public ReceiveMessageOfAddicitionPrevention()
        : base()
    { }

    private long cumulativeOnlineTime;//累积在线时间
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {

    }

    /// <summary>
    /// 是否是防沉迷
    /// </summary>
    /// <param name="messageBody"></param>
    public void IsAddicitionPreventionResp(MessageBody messageBody)
    {

        AddicitionPrevention addPr = messageBody as AddicitionPrevention;
        
        if (addPr != null)
        {
             cumulativeOnlineTime = addPr.getCumulativeOnlineTime();
            AddicitionPreventionControl AddPre = GUIManager.Instance.AddAndGetUIViewComponent<AddicitionPreventionControl>(UIConfig.AddicitionPrevention);
            AddPre.RefreshTime(cumulativeOnlineTime);



        }
    }

	
}
