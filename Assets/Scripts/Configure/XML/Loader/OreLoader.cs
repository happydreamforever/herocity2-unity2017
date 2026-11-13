using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class OreLoader : XMLBaseProcessor
{
    private static OreInfo m_data;

    public override void Open()
    {
        m_data = new OreInfo();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Ore");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Ore");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                string mineName = element.GetAttribute("Name");
                int oreArea = Convert.ToInt32(element.GetAttribute("OreArea"));
                int oreType = Convert.ToInt32(element.GetAttribute("OreType"));
                string oreName = element.GetAttribute("OreName");
                int gold = Convert.ToInt32(element.GetAttribute("Gold"));
                int wood = Convert.ToInt32(element.GetAttribute("Wood"));
                int rock = Convert.ToInt32(element.GetAttribute("Rock"));
                int crystal = Convert.ToInt32(element.GetAttribute("Crystal"));

                OreInfo.Mine mine = new OreInfo.Mine(oreArea, mineName);
                OreInfo.Ore ore = new OreInfo.Ore(oreType, oreName, gold, wood, rock, crystal);
                m_data.AddOre(mine, ore);
            }
        }
    }

    public override void Close()
    {
        m_data = null;
    }

    public Dictionary<int, OreInfo.Ore> GetOresByAreaId(int oreArea)
    {

        return m_data.GetOresByAreaId(oreArea);
    }

    public Dictionary<int, OreInfo.Ore> GetOresByArea(OreInfo.Mine oreArea)
    {

        return m_data.GetOresByArea(oreArea);
    }

    public List<OreInfo.Mine> GetAreas()
    {
        return m_data.GetAreas();
    }
}
