using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class LoadingXMLLoader : XMLBaseProcessor
{
    private Dictionary<int, string> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, string>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Loading");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Loading");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int id = int.Parse(element.GetAttribute("No"));
                string content = element.GetAttribute("Tips");

                if (!m_data.ContainsKey(id))
                {
                    m_data.Add(id, content);
                }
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

    public int GetLoadingTipsLength()
    {
        return m_data != null ? m_data.Count : 0;
    }

    public string GetLoadingTips(int id)
    {
        string content = "";
        if(m_data.ContainsKey(id))
            content = m_data[id];
        return content;
    }
}
