using UnityEngine;
using System.Collections;

public class ContractShopInfo 
{
    private int no;

    public int No
    {
        get { return no; }
        set { no = value; }
    }

    private int type;//1. 魂石出售2. 

    /// <summary>
    /// 1. 道具出售柜面2. 充值柜面
    /// </summary>
    public int Type
    {
        get { return type; }
        set { type = value; }
    }

    private int itemId;

    public int ItemId
    {
        get { return itemId; }
        set { itemId = value; }
    }

    private string name;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    private string desc;

    public string Desc
    {
        get { return desc; }
        set { desc = value; }
    }

    private int num;

    public int Num
    {
        get { return num; }
        set { num = value; }
    }

    private int price;

    public int Price
    {
        get
        {
            return price;
        }
        set { price = value; }
    }

    private int goldType;

    /// <summary>
    /// itemId
    /// </summary>
    public int GoldType
    {
        get { return goldType; }
        set { goldType = value; }
    }

    private int buyType;//0.不限购1. 限购
    /// <summary>
    /// 0.不限购1. 限购
    /// </summary>
    public int BuyType
    {
        get { return buyType; }
        set { buyType = value; }
    }

    private int dayLimitedRaw;

    public int DayLimitedRaw
    {
        get { return dayLimitedRaw; }
        set { dayLimitedRaw = value; }
    }
}
