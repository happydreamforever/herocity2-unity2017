using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class SysInfoLoader : XMLBaseProcessor
{
    Dictionary<string, SysInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<string, SysInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("system-info");
        if (xmlDoc != null)
        {
            XmlNode equipXN = xmlDoc.SelectSingleNode("items");
            XmlNodeList list = equipXN.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                string code = element.GetAttribute("code");
                string value = element.GetAttribute("value");

                SysInfo info = new SysInfo();
                info.setCode(code);
                info.setContent(value);

                if (m_data.ContainsKey(code)) m_data.Remove(code);
                m_data.Add(code, info);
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

    public SysInfo GetSysInfo(string code)
    {
        if (m_data.ContainsKey(code))
        {
            return m_data[code];
        }
        return null;
    }
}
