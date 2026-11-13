using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class TechBuildingLoader : XMLBaseProcessor {
    private static Dictionary<int, TechBuildingInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, TechBuildingInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("WarCollege");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("WarCollege");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                int technologyType = Convert.ToInt32(element.GetAttribute("TechnologyType"));
                string desc = element.GetAttribute("Describe");
                int level = Convert.ToInt32(element.GetAttribute("Level"));
                int nextLevelNo = Convert.ToInt32(element.GetAttribute("NextLevelNo"));
                int propertyType1 = Convert.ToInt32(element.GetAttribute("PropertyType1"));
                int value1 = Convert.ToInt32(element.GetAttribute("Value1"));
                int propertyType2 = Convert.ToInt32(element.GetAttribute("PropertyType2"));
                int value2 = Convert.ToInt32(element.GetAttribute("Value2"));
                int goldCost = Convert.ToInt32(element.GetAttribute("Gold"));
                int woodCost = Convert.ToInt32(element.GetAttribute("Wood"));
                int rockCost = Convert.ToInt32(element.GetAttribute("Rock"));
                int crystalCost = Convert.ToInt32(element.GetAttribute("Crystal"));
                int honor = Convert.ToInt32(element.GetAttribute("Honour"));
                string imgIcon = element.GetAttribute("ImgIcon");
                TechBuildingInfo info = new TechBuildingInfo();
                info.No = no;
                info.Name = name;
                info.TechnologyType = technologyType;
                info.Desc = desc;
                info.Level = level;
                info.NextLevelNo = nextLevelNo;
                info.PropertyType1 = propertyType1;
                info.Value1 = value1;
                info.PropertyType2 = propertyType2;
                info.Value2 = value2;
                info.AddCostSource(TechBuildingInfo.Cost.Gold, goldCost);
                info.AddCostSource(TechBuildingInfo.Cost.Wood, woodCost);
                info.AddCostSource(TechBuildingInfo.Cost.Rock, rockCost);
                info.AddCostSource(TechBuildingInfo.Cost.Crystal, crystalCost);
                info.NeedHonor = honor;
                info.ImgIcon = imgIcon;
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, info);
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

    public TechBuildingInfo GetInfoByNo(int no)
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
