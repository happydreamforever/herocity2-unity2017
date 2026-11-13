using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class UIEquipment
{

    List<GameItem> mEquipments = new List<GameItem>((int)Equipment.Slot._LastDoNotUse);

    private Equipment.Slot unequipIndex = Equipment.Slot.None;

    private static UIEquipment mInstance;

    public static UIEquipment GetInstance()
    {
        if (mInstance == null)
            mInstance = new UIEquipment();
        return mInstance;
    }

    private UIEquipment()
    {
        //Debug.Log("UIEquipment--gouzao");
        mEquipments = new List<GameItem>((int)Equipment.Slot._LastDoNotUse);
        while (mEquipments.Count < (int)Equipment.Slot._LastDoNotUse)
        {
            mEquipments.Add(null);
        }
    }

    public Equipment.Slot UnequipIndex
    {
        set
        {
            this.unequipIndex = value;
        }
        get
        {
            return this.unequipIndex;
        }
    }

    /// <summary>
    /// 通过一组装备id号刷新装备栏所有装备，其中无装备的格子被置空
    /// </summary>
    /// <param name="equipmentsId">一组装备id号</param>
    public void BatchEquip(List<int> equipmentsId)
    {
        //mEquipments.Clear();
        int count = (int)Equipment.Slot._LastDoNotUse;
        for (int i = 0; i < count; i++)
            mEquipments[i] = null;

        if (equipmentsId == null)
            return;

        foreach (int id in equipmentsId)
        {
            Equipment equip = XMLManager.Item.GetItemById(id) as Equipment;//XMLManager.Equip.GetItemById(id);
            GameItem gi = new GameItem(equip);
            mEquipments[(int)equip.Position - 1] = gi;
        }

        //foreach (GameItem gi in mEquipments)
        //{
        //    if (gi == null)
        //        Debug.Log("null");
        //    else
        //        Debug.Log(gi.BaseItem.Name);
        //}
    }

    public void BatchEquip(Dictionary<int, int> equipmentsInfo)
    {
        int count = (int)Equipment.Slot._LastDoNotUse;
        for (int i = 0; i < count; i++)
            mEquipments[i] = null;

        if (equipmentsInfo == null)
            return;

        foreach (KeyValuePair<int, int> pair in equipmentsInfo)
        {
            Equipment equip = XMLManager.Item.GetItemById(pair.Key) as Equipment;//XMLManager.Equip.GetItemById(id);
            GameItem gi = new GameItem(equip, pair.Value);
            mEquipments[(int)equip.Position - 1] = gi;
        }
    }

    public List<GameItem> Equiped
    {
        get
        {
            return mEquipments;
        }
    }

    public GameItem Replace(Equipment.Slot slot, GameItem gameItem)
    {
        Equipment equipment = (gameItem != null) ? (Equipment)gameItem.BaseItem : null;

        if (slot != Equipment.Slot.None)
        {
            if (equipment != null && equipment.Position != slot) return gameItem;

            if (mEquipments == null)
            {
                int count = (int)Equipment.Slot._LastDoNotUse;
                mEquipments = new List<GameItem>(count);
            }

            GameItem prev = mEquipments[(int)slot - 1];
            mEquipments[(int)slot - 1] = gameItem;

            return prev;
        }
        else if (gameItem != null)
        {
            Debug.Log("can not equip a item is not a equipment");
        }

        return gameItem;
    }

    public GameItem Equip(GameItem gameItem)
    {
        if (gameItem != null)
        {
            Equipment equipment = gameItem.BaseItem as Equipment;
            if (equipment != null) return Replace(equipment.Position, gameItem);
        }

        return gameItem;
    }
    /// <summary>
    /// 保留使用，卸载下gameItem相同部位
    /// </summary>
    public GameItem Unequip(GameItem gameItem)
    {
        if (gameItem != null)
        {
            Equipment equipment = gameItem.BaseItem as Equipment;
            if (equipment != null) return Replace(equipment.Position, null);
        }
        return gameItem;
    }

    public GameItem Unequip(Equipment.Slot slot)
    {
        return Replace(slot, null);
    }

    public bool HasEquipped(GameItem gameItem)
    {
        if (mEquipments != null)
        {
            for (int i = 0, imax = mEquipments.Count; i < imax; ++i)
            {
                if (mEquipments[i] == gameItem) return true;
            }
        }
        return false;
    }


    public bool HasEquipped(Equipment.Slot slot)
    {
        if (mEquipments != null)
        {
            for (int i = 0, imax = mEquipments.Count; i < imax; ++i)
            {
                Equipment equipment = mEquipments[i].BaseItem as Equipment;
                if (equipment != null && equipment.Position == slot) return true;
            }
        }
        return false;
    }

    public GameItem GetItem(Equipment.Slot slot)
    {
        if (slot != Equipment.Slot.None)
        {
            int index = (int)slot - 1;

            if (mEquipments != null && index < mEquipments.Count)
            {
                return mEquipments[index];
            }
        }
        return null;
    }
    /// <summary>
    /// 检查英雄身上指定装备的套装数量
    /// </summary>
    /// <param name="equipment">指定的装备</param>
    /// <returns>英雄身上和传入的指定装备成套装的数量</returns>
    public int CheckSuit(Equipment equipment)
    {
        if (equipment == null) return 0;
        int setNo = equipment.SetNo;
        int suitCount = 0;
        foreach (GameItem gi in mEquipments)
        {
            if (gi != null)
            {
                Equipment tmpEquipment = gi.BaseItem as Equipment;
                if (tmpEquipment == null)
                    continue;
                if (tmpEquipment.SetNo == setNo)
                    suitCount++;
            }
        }
        return suitCount;
    }

    /// <summary>
    /// 检查英雄身上指定装备的套装数量
    /// </summary>
    /// <param name="equipment">指定装备的GameItem</param>
    /// <returns>英雄身上和传入的指定装备成套装的数量</returns>
    public int CheckSuit(GameItem gi)
    {
        Equipment equipment = gi.BaseItem as Equipment;
        return CheckSuit(equipment);
    }


    /// <summary>
    /// 检查英雄身上指定装备的套装(技能版本) add 2014.1
    /// </summary>
    /// <param name="equipment">指定的装备</param>
    /// <returns>英雄身上和传入的指定装备成套装的装备的id列表</returns>
    public List<int> CheckEquipSuit(Equipment equipment)
    {
        if (equipment == null) return null;
        int setNo = equipment.SetNo;
        List<int> suitEquipIds = new List<int>();
        foreach (GameItem gi in mEquipments)
        {
            if (gi != null)
            {
                Equipment tmpEquipment = gi.BaseItem as Equipment;
                if (tmpEquipment == null)
                    continue;
                if (tmpEquipment.SetNo == setNo)
                    suitEquipIds.Add(tmpEquipment.ID);
            }
        }
        return suitEquipIds;
    }
}
