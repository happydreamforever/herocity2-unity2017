using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class DropLoader : XMLBaseProcessor
{
    private static Dictionary<string, DropInfo> m_data;


    public override void Open()
    {
        m_data = new Dictionary<string, DropInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Drop");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Drop");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                DropInfo info = new DropInfo();
                info.No = element.GetAttribute("No");
                info.Name = element.GetAttribute("Name");
                info.Item1 = element.GetAttribute("Item1");
                info.Num1 = element.GetAttribute("Num1");

                if (!m_data.ContainsKey(info.No))
                {
                    m_data.Add(info.No, info);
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

    public DropInfo GetDropInfoById(string no)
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
