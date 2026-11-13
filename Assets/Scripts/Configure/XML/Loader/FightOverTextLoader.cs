using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class FightOverTextLoader : XMLBaseProcessor
{
    public static Dictionary<int, string> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, string>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("FightOverText");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("FightOverText");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;

                int key = int.Parse(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                if (!m_data.ContainsKey(key))
                {
                    m_data.Add(key, name);
                }
            }
        }
    }


    public string GetFightInfo(int key)
    {
        if (m_data != null && m_data.ContainsKey(key))
        {
            return m_data[key];
        }
        return "";
    }

    public int GetFightTextLength()
    {
        return m_data != null ? m_data.Count : -1;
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
