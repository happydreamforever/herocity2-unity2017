using UnityEngine;
using System.Collections;

public class ReceiveMessageOfMonsterInvade : ControlBase, EventManager.EventProcessInterface
{
    public ReceiveMessageOfMonsterInvade()
        : base()
    {

    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {

    }

    public void OnInfosResp(MessageBody messageBody)
    {
        MonsterInvadeResp response = messageBody as MonsterInvadeResp;
        if (response != null)
        {
            if (Application.loadedLevelName.Equals("3_GameCity"))
            {
                EventManager.PostEvent(ObjectEvent.MONSTER_INVADE, null);
                //GUIManager.Instance.AddUIView(UIConfig.MonsterInvadePanel);
            }
            Singleton<MonsterInvadeInfoCareTaker>.Instance.InitInfos(response.getList());
        }
    }

    public void OnInfoRemoveMsg(MessageBody messageBody)
    {
        MonsterInvadeRemove response = messageBody as MonsterInvadeRemove;
        if (response != null)
        {
            Singleton<MonsterInvadeInfoCareTaker>.Instance.RemoveElement(response.getBossId());
        }
    }
}
