using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class AppStorePIdLoader : XMLBaseProcessor {
    private static Dictionary<int, string> m_data;
    private static List<string> pids;

    public override void Open()
    {
        m_data = new Dictionary<int, string>();
        pids = new List<string>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("AppStore");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("AppStore");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string pid = element.GetAttribute("ProductId");
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, pid);
                if(!pids.Contains(pid))
                    pids.Add(pid);
            }
        }
    }

    public override void Close()
    {
        if (m_data != null && m_data.Count > 0)
        {
            m_data.Clear();
        }
        if (pids != null && pids.Count > 0)
            pids.Clear();
        m_data = null;
        pids = null;
    }

    public List<string> Pids
    {
        get
        {
            return pids;
        }
    }
}

