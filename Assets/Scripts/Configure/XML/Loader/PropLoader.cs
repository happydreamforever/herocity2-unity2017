using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class PropLoader : XMLBaseProcessor
{
    private static Dictionary<string, PropInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<string, PropInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("prop");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Object");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                string id = element.GetAttribute("ID");
                string name = element.GetAttribute("Name");
                string photo = element.GetAttribute("Photo");//图标
                //int wealthPack = Convert.ToInt32(element.GetAttribute("WealthPack"));
                //int funcPack = Convert.ToInt32(element.GetAttribute("FuncPack"));
                //string script = element.GetAttribute("script");
                //int itemType = Convert.ToInt32(element.GetAttribute("ItemType"));
                //int colorLevel = Convert.ToInt32(element.GetAttribute("ColorLevel"));
                //int level = Convert.ToInt32(element.GetAttribute("Level"));
                //int bindType = Convert.ToInt32(element.GetAttribute("BindType"));
                //int cantDelete = Convert.ToInt32(element.GetAttribute("CantDelete"));
                //int cantDepot = Convert.ToInt32(element.GetAttribute("CantDepot"));
                //int cantExchange = Convert.ToInt32(element.GetAttribute("CantExchange"));
                //int cantSell = Convert.ToInt32(element.GetAttribute("CantSell"));
                //int task = Convert.ToInt32(element.GetAttribute("Task"));
                //int deleteOff = Convert.ToInt32(element.GetAttribute("DeleteOff"));
                //int deleteOut = Convert.ToInt32(element.GetAttribute("DeleteOut"));
                //int amount = Convert.ToInt32(element.GetAttribute("Amount"));
                //int maxAmount = Convert.ToInt32(element.GetAttribute("MaxAmount"));
                //int useNumber = Convert.ToInt32(element.GetAttribute("UseNumber"));
                //int disappear = Convert.ToInt32(element.GetAttribute("Disappear"));
                //float sellPrice1 = Convert.ToSingle(element.GetAttribute("SellPrice1"));
                //float buyPrice1 = Convert.ToSingle(element.GetAttribute("BuyPrice1"));
                //int textureType = Convert.ToInt32(element.GetAttribute("TextureType"));

                PropInfo info = new PropInfo();
                info.setId(id);
                info.setName(name);
                info.setPhoto(photo);
                //info.setWealthPack(wealthPack);
                //info.setFuncPack(funcPack);
                //info.setScript(script);
                //info.setItemType(itemType);
                //info.setColorLevel(colorLevel);
                //info.setLevel(level);
                //info.setBindType(bindType);
                //info.setCantDelete(cantDelete);
                //info.setCantDepot(cantDepot);
                //info.setCantExchange(cantExchange);
                //info.setCantSell(cantSell);
                //info.setTask(task);
                //info.setDeleteOff(deleteOff);
                //info.setDeleteOut(deleteOut);
                //info.setAmount(amount);
                //info.setMaxAmount(maxAmount);
                //info.setUseNumber(useNumber);
                //info.setDisappear(disappear);
                //info.setSellPrice1(sellPrice1);
                //info.setBuyPrice1(buyPrice1);
                //info.setTextureType(textureType);

                if (m_data.ContainsKey(id)) m_data.Remove(id);
                m_data.Add(id, info);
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

    public PropInfo GetPropById(string id)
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
