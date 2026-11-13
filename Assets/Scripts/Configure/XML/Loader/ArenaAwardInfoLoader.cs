using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class ArenaAwardInfoLoader : XMLBaseProcessor
{
    private static Dictionary<int, ArenaAwardInfo> m_Data;
    public override void Open()
    {
        m_Data = new Dictionary<int, ArenaAwardInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("ArenaAward");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("ArenaAward");
            XmlNodeList list = root.ChildNodes;
            if (list != null && list.Count > 0)
            {
                foreach (XmlNode node in list)
                {
                    ArenaAwardInfo arenaAward = new ArenaAwardInfo();
                    XmlElement element = (XmlElement)node;
                    arenaAward.No = Convert.ToInt32(element.GetAttribute("No"));
                    arenaAward.Name = element.GetAttribute("Name");
                    arenaAward.Award1 = Convert.ToInt32(element.GetAttribute("Award1"));
                    arenaAward.AwardNum1 = Convert.ToInt32(element.GetAttribute("AwardNum1"));
                    arenaAward.Award2 = Convert.ToInt32(element.GetAttribute("Award2"));
                    arenaAward.AwardNum2 = Convert.ToInt32(element.GetAttribute("AwardNum2"));
                    arenaAward.Award3 = Convert.ToInt32(element.GetAttribute("Award3"));
                    arenaAward.AwardNum3 = Convert.ToInt32(element.GetAttribute("AwardNum3"));
                    arenaAward.Award4 = Convert.ToInt32(element.GetAttribute("Award4"));
                    arenaAward.AwardNum4 = Convert.ToInt32(element.GetAttribute("AwardNum4"));
                    arenaAward.JewelAward = Convert.ToInt32(element.GetAttribute("JewelAward"));
                    if (m_Data.ContainsKey(arenaAward.No))
                        m_Data.Remove(arenaAward.No);
                    m_Data.Add(arenaAward.No, arenaAward);
                }
            }
        }
    }

    public override void Close()
    {
        if (m_Data != null && m_Data.Count > 0)
        {
            m_Data.Clear();
        }
        m_Data = null;
    }

    public ArenaAwardInfo GetArenaAwardInfoByNo(int no)
    {
        if (m_Data.ContainsKey(no))
        {
            return m_Data[no];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + no);
            return null;
        }
    }
}
