using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class ArmyComposeInfoLoader : XMLBaseProcessor
{
    private static Dictionary<int, ArmyComposeInfo> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, ArmyComposeInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("ArmyCompose");
        XmlNode root = xmlDoc.SelectSingleNode("ArmyCompose");
        XmlNodeList list = root.ChildNodes;
        if (xmlDoc != null && list.Count > 0)
        {
            foreach (XmlNode node in list)
            {
                ArmyComposeInfo info = new ArmyComposeInfo();
                XmlElement element = (XmlElement)node;
                info.No = Convert.ToInt32(element.GetAttribute("No"));
                info.Name = element.GetAttribute("Name");
                info.ClassNum = Convert.ToInt32(element.GetAttribute("Class"));
                info.ArmyId = Convert.ToInt32(element.GetAttribute("ArmyId"));
                info.Exp = Convert.ToInt32(element.GetAttribute("Exp"));
                info.GoldCost = Convert.ToInt32(element.GetAttribute("GoldCost"));
                info.WoodCost = Convert.ToInt32(element.GetAttribute("WoodCost"));
                info.RockCost = Convert.ToInt32(element.GetAttribute("RockCost"));
                info.CrystalCost = Convert.ToInt32(element.GetAttribute("CrystalCost"));
                info.ComposeGold = Convert.ToInt32(element.GetAttribute("ComposeGold"));
                info.ComposeWood = Convert.ToInt32(element.GetAttribute("ComposeWood"));
                info.ComposeRock = Convert.ToInt32(element.GetAttribute("ComposeRock"));
                info.ComposeCrystal = Convert.ToInt32(element.GetAttribute("ComposeCrystal"));
                info.Icon = element.GetAttribute("Icon");
                if (m_data.ContainsKey(info.No))
                    m_data.Remove(info.No);
                m_data.Add(info.No, info);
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

    public ArmyComposeInfo GetArmyComposeById(int no)
    {
        if (m_data.ContainsKey(no))
        {
            return m_data[no];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + no);
            return null;
        }
    }
}
