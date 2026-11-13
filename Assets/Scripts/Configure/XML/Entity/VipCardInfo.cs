using UnityEngine;
using System.Collections;

public class VipCardInfo 
{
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
    private string icon;

    public string Icon
    {
        get { return icon; }
        set { icon = value; }
    }
    private int time;

    public int Time
    {
        get { return time; }
        set { time = value; }
    }
    private int allResourceUp;

    public int AllResourceUp
    {
        get { return allResourceUp; }
        set { allResourceUp = value; }
    }
    private int addCombat;

    public int AddCombat
    {
        get { return addCombat; }
        set { addCombat = value; }
    }
    private int addTrialTower;

    public int AddTrialTower
    {
        get { return addTrialTower; }
        set { addTrialTower = value; }
    }
    private int addCourageTower;

    public int AddCourageTower
    {
        get { return addCourageTower; }
        set { addCourageTower = value; }
    }
    private int addAttack;

    public int AddAttack
    {
        get { return addAttack; }
        set { addAttack = value; }
    }
}
