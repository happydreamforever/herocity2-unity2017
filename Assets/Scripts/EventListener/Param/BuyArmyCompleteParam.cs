using UnityEngine;
using System.Collections;

public class BuyArmyCompleteParam : EventManager.EventParamInterface
{
    private int armyId;
    public int ArmyId
    {
        get { return armyId; }
        set { armyId = value; }
    }

    private int armyNum;
    public int ArmyNum
    {
        get { return armyNum; }
        set { armyNum = value; }
    }
}
