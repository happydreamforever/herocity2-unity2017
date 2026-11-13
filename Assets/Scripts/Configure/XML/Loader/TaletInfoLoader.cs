using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class TaletInfoLoader : XMLBaseProcessor {
    private static Dictionary<int, TaletInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, TaletInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Talet");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Talet");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");

                int talet = Convert.ToInt32(element.GetAttribute("Talet"));
                int value = Convert.ToInt32(element.GetAttribute("Value"));
                int race = Convert.ToInt32(element.GetAttribute("Race"));
                string desc = element.GetAttribute("Description");
                TaletInfo info = new TaletInfo();

                info.No = no;
                info.Name = name;
                info.Talet = talet;
                info.Value = value;
                info.Race = race;
                info.Desc = desc;

                if (m_data.ContainsKey(race)) m_data.Remove(race);
                m_data.Add(race, info);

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

    public TaletInfo GetInfoByRace(int id)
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
