using UnityEngine;
using System.Collections;

public class ChipInfo
{
    private int no;            //编号。

    public int No
    {
        get { return no; }
        set { no = value; }
    }
    private string name;       //碎片名称

    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    private string chipId;     //碎片ID

    public string ChipId
    {
        get { return chipId; }
        set { chipId = value; }
    }
    private int chipNum;       //碎片数量

    public int ChipNum
    {
        get { return chipNum; }
        set { chipNum = value; }
    }
    private string rockID;     //魂石ID

    public string RockID
    {
        get { return rockID; }
        set { rockID = value; }
    }
    private int rockNum;       //魂石数量

    public int RockNum
    {
        get { return rockNum; }
        set { rockNum = value; }
    }
    private int goldCost;      //消耗金币

    public int GoldCost
    {
        get { return goldCost; }
        set { goldCost = value; }
    }
    private int woodCost;      //消耗木材

    public int WoodCost
    {
        get { return woodCost; }
        set { woodCost = value; }
    }
    private int rockCost;      //消耗矿石

    public int RockCost
    {
        get { return rockCost; }
        set { rockCost = value; }
    }
    private int crystalCost;    //消耗水晶

    public int CrystalCost
    {
        get { return crystalCost; }
        set { crystalCost = value; }
    }
}
