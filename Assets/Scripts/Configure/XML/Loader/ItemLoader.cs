using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class ItemLoader : XMLBaseProcessor
{
    private static Dictionary<int, BaseItem> m_data;

    public override void Open()
    {
        XMLManager.EquipFragment.Open();
        XMLManager.EquipSuit.Open();//new equipsuit 2014.1
        m_data = new Dictionary<int, BaseItem>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("item");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Item");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                int sort = Convert.ToInt32(element.GetAttribute("Sort"));
                string icon = element.GetAttribute("Icon");//图标
                string desc = element.GetAttribute("Desc");
                int quality = Convert.ToInt32(element.GetAttribute("Quality"));
                int useLevel = Convert.ToInt32(element.GetAttribute("UseLevel"));
                int rankLevel = Convert.ToInt32(element.GetAttribute("RankLevel"));
                int stackNum = Convert.ToInt32(element.GetAttribute("StackNum"));
                int purchaseType = Convert.ToInt32(element.GetAttribute("PurchaseType"));
                int purchaseMoney = Convert.ToInt32(element.GetAttribute("PurchaseMoney"));
                byte canSell = Convert.ToByte(element.GetAttribute("CanSell"));
                int sellType = Convert.ToInt32(element.GetAttribute("SellType"));
                int sellMoney = Convert.ToInt32(element.GetAttribute("SellMoney"));
                int needKey = Convert.ToInt32(element.GetAttribute("NeedKey"));

                string className = (sort == 1) ? "Equipment" : "BaseItem";
                BaseItem item = Activator.CreateInstance(Type.GetType(className, true)) as BaseItem;
                //BaseItem baseItem = new BaseItem();
                item.ID = no;
                item.Name = name;
                item.IconID = icon;
                item.SetSort(sort);
                item.Desc = desc;
                item.SetQuality(quality);
                item.UseLevel = useLevel;
                item.RankLevel = rankLevel;
                item.StackNum = stackNum;
                item.SetPurchaseType(purchaseType);
                item.PurchaseMoney = purchaseMoney;
                item.SetCanSell(canSell);
                item.SetSellType(sellType);
                item.SellMoney = sellMoney;
                item.NeedKey = needKey;

                if (sort == 1)
                {
                    Equipment equipment = item as Equipment;
                    EquipFragment ef = XMLManager.EquipFragment.GetItemById(no);
                    if (ef == null)
                    {
                        Debug.LogError("ID not found in EquipFragment: " + no);
                        continue;
                    }
                    equipment.Name = ef.Name;
                    equipment.IconID = ef.Icon;
                    equipment.SetPosition(ef.Position);
                    equipment.SetQuality(ef.Quality);
                    equipment.SetNo = ef.SetNo;
                    equipment.UseLevel = ef.UseLevel;

                    if (!(String.IsNullOrEmpty(ef.Property1) || String.IsNullOrEmpty(ef.PropNum1)))
                    {
                        equipment.AddProperty((Equipment.Property)Convert.ToInt32(ef.Property1), Convert.ToInt32(ef.PropNum1));
                    }
                    if (!(String.IsNullOrEmpty(ef.Property2) || String.IsNullOrEmpty(ef.PropNum2)))
                    {
                        equipment.AddProperty((Equipment.Property)Convert.ToInt32(ef.Property2), Convert.ToInt32(ef.PropNum2));
                    }
                    if (!(String.IsNullOrEmpty(ef.Property3) || String.IsNullOrEmpty(ef.PropNum3)))
                    {
                        equipment.AddProperty((Equipment.Property)Convert.ToInt32(ef.Property3), Convert.ToInt32(ef.PropNum3));
                    }

                    //new equipsuit 2014.1
                    if (equipment.SetNo > 0)
                    {
                        EquipSuitInfoSkillVer essv = XMLManager.EquipSuit.GetSuitById(equipment.SetNo);
                        if (essv != null)
                        {
                            essv.AddSuitEquipmentId(equipment.ID);
                            //Debug.Log("equipment.SetNo = " + equipment.SetNo + ", equipment.ID = " + equipment.ID);
                        }
                    }
                    //end add
                }

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, item);
            }
        }
    }

    public override void Close()
    {
        if (m_data != null && m_data.Count > 0)
        {
            m_data.Clear();
        }
        m_data = null;
    }

    public BaseItem GetItemBySpriteName(string spriteName)
    {
        foreach (BaseItem item in m_data.Values)
        {
            if (item.IconID == spriteName)
            {
                return item;
            }
        }
        return null;
    }

    public BaseItem GetItemById(int id)
    {
        if (m_data.ContainsKey(id))
        {
            return m_data[id];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + id);
            return null;
        }
    }
}
