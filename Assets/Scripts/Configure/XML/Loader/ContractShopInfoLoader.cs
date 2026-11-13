using UnityEngine;
using System.Collections;
using System.Xml;
using System.Collections.Generic;
using System;

public class ContractShopInfoLoader : XMLBaseProcessor
{
    private static Dictionary<int, ContractShopInfo> m_data;
    private static Dictionary<int, List<ContractShopInfo>> m_typeSort;
    public override void Open()
    {
        m_data = new Dictionary<int, ContractShopInfo>();
        m_typeSort = new Dictionary<int, List<ContractShopInfo>>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("ContractShop");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("ContractShop");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                int type = Convert.ToInt32(element.GetAttribute("Type"));
                int id = Convert.ToInt32(element.GetAttribute("Id"));
                string name = element.GetAttribute("Name");
                string desc = element.GetAttribute("Des");
                int num = Convert.ToInt32(element.GetAttribute("Num"));
                int price = Convert.ToInt32(element.GetAttribute("Price"));
                int goldType = Convert.ToInt32(element.GetAttribute("GoldType"));
                int buyType = Convert.ToInt32(element.GetAttribute("BuyType"));
                int dayLimitedRaw = Convert.ToInt32(element.GetAttribute("DayLimited"));

                ContractShopInfo shopInfo = new ContractShopInfo();

                shopInfo.No = no;
                shopInfo.Type = type;
                shopInfo.ItemId = id;
                shopInfo.Name = name;
                shopInfo.Price = price;
                shopInfo.Num = num;
                shopInfo.GoldType = goldType;
                shopInfo.Desc = desc;
                shopInfo.BuyType = buyType;
                shopInfo.DayLimitedRaw = dayLimitedRaw;

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, shopInfo);

                if (!m_typeSort.ContainsKey(type))
                    m_typeSort.Add(type, new List<ContractShopInfo>());
                m_typeSort[type].Add(shopInfo);
            }
        }
    }

    public override void Close()
    {
        if (m_data != null && m_data.Count > 0)
        {
            m_data.Clear();
            m_typeSort.Clear();
        }
        m_data = null;
        m_typeSort = null;
    }

    public ContractShopInfo GetShopItemById(int id)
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

    public List<ContractShopInfo> GetTypeGoods(int type)
    {
        if (m_typeSort.ContainsKey(type))
        {
            return m_typeSort[type];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + type);
            return null;
        }
    }
}
