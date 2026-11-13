using UnityEngine;
using System.Collections;

public class EmbattleArmyInfo
{
    private int armyLeaderNum;
    public int ArmyLeaderNum
    {
        get
        {
            return armyLeaderNum;
        }
        set
        {
            armyLeaderNum = value;
        }
    }
    private string armyId;
    public string ArmyId
    {
        get
        {
            return armyId;
        }
        set
        {
            armyId = value;
        }
    }

    private string armyName;
    public string ArmyName
    {
        get
        {
            return armyName;
        }
        set
        {
            armyName = value;
        }
    }

    private string armySpriteName;
    public string ArmySpriteName
    {
        get
        {
            return armySpriteName;
        }
        set
        {
            armySpriteName = value;
        }
    }

    private int maxArmyNum;
    public int MaxArmyNum
    {
        get
        {
            return maxArmyNum;
        }
        set
        {
            maxArmyNum = value;
        }
    }

    private int attackArmyNum;
    public int AttackArmyNum
    {
        get
        {
            return attackArmyNum;
        }
        set
        {
            attackArmyNum = value;
            //recruitArmyNum = maxArmyNum - attackArmyNum;
        }
    }

    private int recruitArmyNum;
    public int RecruitArmyNum
    {
        get
        {
            return recruitArmyNum;
        }
        set
        {
            recruitArmyNum = value;
        }
    }

    private int index;
    public int Index
    {
        get
        {
            return index;
        }
        set
        {
            index = value;
        }
    }
}
