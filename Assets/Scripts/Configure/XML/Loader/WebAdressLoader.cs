using UnityEngine;
using System.Collections;
using System.Xml;
using System.Collections.Generic;
using System;
public class WebAdressLoader : XMLBaseProcessor
{
    private Dictionary<string, string> m_data;
    public override void Open()
    {
        m_data = new Dictionary<string, string>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("WebAddress");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("WebAddress");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                string key = element.GetAttribute("No");
                string url = element.GetAttribute("WebAddress");

                if (!m_data.ContainsKey(key))
                {
                    m_data.Add(key, url);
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

    public string GetURLByID(string id)
    {
        string url = "";
        if(m_data.ContainsKey(id))
            url = m_data[id];
        return url;
    }
}
