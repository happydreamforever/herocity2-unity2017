using UnityEngine;
using System.Collections;

public class MonsterInvasionInfo  {
    private int no;

    public int No
    {
        get { return no; }
        set { no = value; }
    }
    private string name;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    private string labelName;

    public string LabelName
    {
        get { return labelName; }
        set { labelName = value; }
    }


    private int monsterId;

    public int MonsterId
    {
        get { return monsterId; }
        set { monsterId = value; }
    }
    private int fightArmy;

    public int FightArmy
    {
        get { return fightArmy; }
        set { fightArmy = value; }
    }
}
