using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class OreMapLoader : XMLBaseProcessor
{
    private static Dictionary<int, OreMapInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, OreMapInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("OreMap");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("OreMap");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                string mineName = element.GetAttribute("Name");
                int mapType = Convert.ToInt32(element.GetAttribute("MapType"));
                int oreNum = Convert.ToInt32(element.GetAttribute("OreNum"));
                int oreType = Convert.ToInt32(element.GetAttribute("OreType"));
                string oreImage = element.GetAttribute("OreImage");

                OreMapInfo.OrePoint op = new OreMapInfo.OrePoint(oreNum, oreType, oreImage);
                if (!m_data.ContainsKey(mapType))
                    m_data.Add(mapType, new OreMapInfo());
                m_data[mapType].AddOre(op);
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

    public OreMapInfo GetOreMapInfoByType(int mapType)
    {
        if (m_data.ContainsKey(mapType))
        {
            return m_data[mapType];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + mapType);
            return null;
        }
    }
}
