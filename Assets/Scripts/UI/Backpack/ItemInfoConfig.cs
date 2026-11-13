using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class ItemInfoConfig {
    private static string DOWN_LOAD_XML_URL = "Config/Games/item";
    private static  Dictionary<int, BaseItem> m_data;
    private static ItemInfoConfig mInstance;
    public static ItemInfoConfig Instance
    {
        get
        {
            if (mInstance == null)
            {
                mInstance = new ItemInfoConfig();
                mInstance.Open();
            }
            return mInstance;
        }
    }
    public void Open()
    {
        TextAsset text = Resources.Load(DOWN_LOAD_XML_URL) as TextAsset;
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.LoadXml(text.text);
        m_data = new Dictionary<int, BaseItem>();
        //Debug.Log("ItemInfoConfig xml is " + (xmlDoc != null));
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Item");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                //Debug.Log(no);
                string name = element.GetAttribute("Name");
                int sort = Convert.ToInt32(element.GetAttribute("Sort"));
                string icon = element.GetAttribute("Icon");//图标
                //Debug.Log(icon);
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

                BaseItem baseItem = new BaseItem();
                baseItem.ID = no;
                baseItem.Name = name;
                baseItem.IconID = icon;
                baseItem.SetSort(sort);
                baseItem.Desc = desc;
                baseItem.SetQuality(quality);
                baseItem.UseLevel = useLevel;
                baseItem.RankLevel = rankLevel;
                baseItem.StackNum = stackNum;
                baseItem.SetPurchaseType(purchaseType);
                baseItem.PurchaseMoney = purchaseMoney;
                baseItem.SetCanSell(canSell);
                baseItem.SetSellType(sellType);
                baseItem.SellMoney = sellMoney;
                baseItem.NeedKey = needKey;
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                //Debug.Log(baseItem.ID + " icon = " + baseItem.IconID);
                m_data.Add(no, baseItem);    
            }
        }
    }

    public void Close()
    {
        if (m_data != null && m_data.Count > 0)
        {
            m_data.Clear();
        }
        m_data = null;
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
