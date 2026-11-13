using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public abstract class SubPanelSetter {

    protected GameObject itemPrefab;
    protected GameObject parent;

    public virtual void SetContents(GameObject parent, GameObject itemPrefab, List<ItemStatus> statuses, Dictionary<ClickEvent, Action<int>> actions)
    {
        this.parent = parent;
        this.itemPrefab = itemPrefab;
    }

    //public virtual void SetClickEvent(
}

//public struct ClickEvent
//{
//    int id;
//    Action<int> action;
//    public ClickEvent(int eventId, Action<int> action)
//    {
//        this.id = eventId;
//        this.action = action;
//    }
//}

public enum ClickEvent
{
    GetGift = 0,
    Delete = 1
}

public struct ItemStatus
{
    public int id;
    public int status;
    public ItemStatus(int itemId, int status)
    {
        this.id = itemId;
        this.status = status;
    }
    public static int SortById(ItemStatus a, ItemStatus b)
    {
        if (a.id > b.id)
            return 1;
        else if (a.id < b.id)
            return -1;
        else
            return 0;
    }
}

