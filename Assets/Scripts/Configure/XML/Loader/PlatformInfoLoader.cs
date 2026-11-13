using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class PlatformInfoLoader : XMLBaseProcessor
{
    private static Dictionary<string, PlatformInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<string, PlatformInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Platform");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Platform");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                string no = element.GetAttribute("No");
                int cpId = int.Parse(element.GetAttribute("CpId"));
                int appId = int.Parse(element.GetAttribute("AppId"));
                string appKey = element.GetAttribute("AppKey");
                PlatformInfo platform = new PlatformInfo();
                platform.No = no;
                platform.CpId = cpId;
                platform.AppId = appId;
                platform.AppKey = appKey;
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, platform);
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

    public PlatformInfo GetPlatformInfo(string no)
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
