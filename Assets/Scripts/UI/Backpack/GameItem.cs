using UnityEngine;
using System.Collections;

public class GameItem : ItemData
{
    private BaseItem mBaseItem;
    private bool isEquipment;
    private int mItemNum;
    private int enhancedLevel;
    public GameItem(int baseItemId, int itemNum)
    {
        //if (baseItemId >= 310000 && baseItemId < 320000)
        //    this.mBaseItem = XMLManager.Equip.GetItemById(baseItemId);
        //else
        this.mBaseItem = XMLManager.Item.GetItemById(baseItemId);
        //this.mBaseItem = ItemInfoConfig.Instance.GetItemById(baseItemId);
        this.isEquipment = (this.mBaseItem.Sort == global::BaseItem.Category.Equipment);
        if (itemNum > 0 && itemNum <= 99)
            this.mItemNum = itemNum;
        else
            this.mItemNum = 0;

    }

    public GameItem(int baseItemId, int enhancedLevel, int itemNum)
    {
        this.mBaseItem = XMLManager.Item.GetItemById(baseItemId);
        //this.mBaseItem = ItemInfoConfig.Instance.GetItemById(baseItemId);
        this.isEquipment = (this.mBaseItem.Sort == global::BaseItem.Category.Equipment);
        if (itemNum > 0 && itemNum <= 99)
            this.mItemNum = itemNum;
        else
            this.mItemNum = 0;
        if(enhancedLevel >= 0)
            this.enhancedLevel = enhancedLevel;
    }

    public GameItem(Equipment equipment, int enhancedLevel)
    {
        this.mBaseItem = equipment;
        this.mItemNum = 1;
        this.enhancedLevel = enhancedLevel;
    }

    public GameItem(Equipment equipment)
    {
        this.mBaseItem = equipment;
        this.mItemNum = 1;
    }

    public int EnhancedLevel
    {
        get
        {
            return this.enhancedLevel;
        }
    }
    public void EnhanceSuccess()
    {
        if(this.enhancedLevel < XMLManager.Enhance.MaxLevel())
            this.enhancedLevel += 1;
    }
    

    public int ItemNum
    {
        set
        {
            if (value >= 0 && value <= 99)
                this.mItemNum = value;
        }
        get
        {
            return this.mItemNum;
        }
    }

    public BaseItem BaseItem
    {
        get
        {
            return this.mBaseItem;
        }
    } 

    public static int SortByCategory(GameItem a, GameItem b)
    {
        if (a == null || b == null)
        {
            return 0;
        }
        int ia = (int)a.BaseItem.Sort * 1000;
        int ib = (int)b.BaseItem.Sort * 1000;
        if (ia == ib)
        {
            ia += (int)a.BaseItem.GetQuality() * 100;
            ib += (int)b.BaseItem.GetQuality() * 100;

            if (ia == ib)
            {
                ia += a.ItemNum;
                ib += b.ItemNum;
            }
        }
        if (ia == ib)
        {
            if (a.BaseItem.ID < b.BaseItem.ID)
                return -1;
            if (a.BaseItem.ID > b.BaseItem.ID)
                return 1;
            return 0;
        }
        if (ia < ib) return -1;
        if (ia > ib) return 1;
        return 0;
    }

    public static int SimpleSort(GameItem a, GameItem b)
    {
        if (a == null || b == null)
        {
            if (a == null && b != null)
                return 1;
            else if (a != null && b == null)
                return -1;
            return 0;
        }
        else
        {
            BaseItem itemInfo1 = a.BaseItem;
            BaseItem itemInfo2 = b.BaseItem;

            if (itemInfo1.Sort < itemInfo2.Sort)
            {
                return -1;
            }
            else if (itemInfo1.Sort == itemInfo2.Sort)
            {
                if (a.ItemNum < b.ItemNum)
                {
                    return 1;
                }
                else
                {
                    return -1;
                }

            }
            else
            {
                return 1;
            }
        }
    }
}

///// <summary>
///// 该类是对GameItem的再包装，仅多了一个index字段，用于指定对象在背包中的唯一性
///// </summary>
//public class ItemWithIndex : ItemData
//{
//    private GameItem mGameItem;
//    private int index;
//    public ItemWithIndex(GameItem gameItem, int index)
//    {
//        this.mGameItem = gameItem;
//        this.index = index;
//    }

//    public GameItem GameItem
//    {
//        get
//        {
//            return this.mGameItem;
//        }
//    }

//    public int Index
//    {
//        get
//        {
//            return this.index;
//        }
//    }
//}

public class GameItemEx : GameItem
{
    private int index;

    public int Index
    {
        get { return index; }
    }
    public GameItemEx(int baseItemId, int enhancedLevel, int itemNum, int index)
        : base(baseItemId, enhancedLevel, itemNum)
    {
        this.index = index;
    }

    public GameItemEx(int baseItemId, int enhancedLevel, int itemNum)
        : base(baseItemId, enhancedLevel, itemNum)
    {
    }

    public GameItemEx(Equipment equipment, int enhancedLevel, int index)
        : base(equipment, enhancedLevel)
    {
        this.index = index;
    }

    public GameItemEx(Equipment equipment, int enhancedLevel)
        : base(equipment, enhancedLevel)
    {
        this.index = (int)equipment.Position;
    }
}
