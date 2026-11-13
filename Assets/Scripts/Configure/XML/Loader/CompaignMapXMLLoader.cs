using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class CompaignMapXMLLoader : XMLBaseProcessor
{

    public static Dictionary<int, CompaignMapXMLInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, CompaignMapXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("CompaignMap");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("CompaignMap");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                CompaignMapXMLInfo xmlInfo = new CompaignMapXMLInfo();
                xmlInfo.No = Convert.ToInt32(element.GetAttribute("No"));
                xmlInfo.Name = element.GetAttribute("Name");
                xmlInfo.WallLevel = Convert.ToInt32(element.GetAttribute("WallLevel"));
                xmlInfo.TowerLevel = Convert.ToInt32(element.GetAttribute("TowerLevel"));
                xmlInfo.WallType = Convert.ToInt32(element.GetAttribute("WallType"));
                if (m_data.ContainsKey(xmlInfo.No))
                    m_data.Remove(xmlInfo.No);
                m_data.Add(xmlInfo.No, xmlInfo);
            }
        }
    }

    public CompaignMapXMLInfo GetCompaignMapInfo(int no)
    {
        if (m_data != null && m_data.ContainsKey(no))
        {
            return m_data[no];
        }
        return null;
    }

    public override void Close()
    {
        if (m_data != null && m_data.Count > 0)
        {
            m_data.Clear();
        }
        m_data = null;
    }

}
