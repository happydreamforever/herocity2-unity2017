using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LevelGiftInfo
{
    private int id;
    private int prevId;
    private int nextId;
    private Dictionary<int, int> gifts;

    public int Id
    {
        set
        {
            this.id = value;
        }
        get
        {
            return this.id;
        }
    }

    public int PrevId
    {
        set
        {
            this.prevId = value;
        }
        get
        {
            return this.prevId;
        }
    }

    public int NextId
    {
        set
        {
            this.nextId = value;
        }
        get
        {
            return this.nextId;
        }
    }

    public Dictionary<int, int> Gifts
    {
        get
        {
            return this.gifts;
        }
    }

    public void AddGift(int giftItemId, int giftItemNum)
    {
        if (gifts == null)
        {
            gifts = new Dictionary<int, int>();
        }
        if (gifts.ContainsKey(giftItemId))
        {
            if (gifts[giftItemId] > 0)
                gifts[giftItemId] += giftItemNum;
            else
                gifts[giftItemId] = giftItemNum;
        }
        else
        {
            gifts.Add(giftItemId, giftItemNum);
        }
    }
}

