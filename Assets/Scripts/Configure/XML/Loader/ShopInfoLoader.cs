using UnityEngine;
using System.Collections;
using System.Xml;
using System.Collections.Generic;
using System;

public class ShopInfoLoader : XMLBaseProcessor {

    private static Dictionary<int, ShopInfo> m_data;
    private static Dictionary<int, ShopInfo> m_goods;
    private static Dictionary<int, ShopInfo> m_recharges;
    private static Dictionary<string, ShopInfo> m_iapItemInfos;

    public override void Open()
    {
        m_data = new Dictionary<int, ShopInfo>();
        m_goods = new Dictionary<int, ShopInfo>();
        m_recharges = new Dictionary<int, ShopInfo>();
        m_iapItemInfos = new Dictionary<string, ShopInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Shop");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Shop");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                int type = Convert.ToInt32(element.GetAttribute("Type"));
                string productId = element.GetAttribute("ProductId");
                int id = Convert.ToInt32(element.GetAttribute("Id"));
                string name = element.GetAttribute("Name");
                string desc = element.GetAttribute("Des");
                int num = Convert.ToInt32(element.GetAttribute("Num"));
                int price = Convert.ToInt32(element.GetAttribute("Price"));
                int goldType = Convert.ToInt32(element.GetAttribute("GoldType"));
                int buyType = Convert.ToInt32(element.GetAttribute("BuyType"));
                int dayLimitedRaw = Convert.ToInt32(element.GetAttribute("DayLimited"));

                ShopInfo shopInfo = new ShopInfo();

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

                if (string.IsNullOrEmpty(productId))
                {
                    if (m_iapItemInfos.ContainsKey(productId))
                        m_iapItemInfos[productId] = shopInfo;
                    else
                        m_iapItemInfos.Add(productId, shopInfo);
                }

                if (type == 1)
                {
                    if(m_goods.ContainsKey(no)) m_goods.Remove(no);
                    m_goods.Add(no, shopInfo);
                }
                else if (type == 2)
                {
                    if (m_recharges.ContainsKey(no)) m_recharges.Remove(no);
                    m_recharges.Add(no, shopInfo);
                }


            }
        }
    }

    public override void Close()
    {
        if (m_data != null && m_data.Count > 0)
        {
            m_data.Clear();
            m_goods.Clear();
            m_recharges.Clear();
            m_iapItemInfos.Clear();
        }
        m_data = null;
        m_goods = null;
        m_recharges = null;
        m_iapItemInfos = null;
    }

    public ShopInfo GetShopItemById(int id)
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

    public List<ShopInfo> GetAllGoods()
    {
        return new List<ShopInfo>(m_goods.Values);
    }
    public List<ShopInfo> GetAllRecharges()
    {
        return new List<ShopInfo>(m_recharges.Values);
    }

    public List<string> GetProductIds()
    {
        return new List<string>(m_iapItemInfos.Keys);
    }

    public ShopInfo GetShopItemByProductId(string productId)
    {
        if (m_iapItemInfos.ContainsKey(productId))
        {
            return m_iapItemInfos[productId];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + productId);
            return null;
        }
    }
}
