using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class ExpLoader : XMLBaseProcessor {
    private static Dictionary<int, int> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, int>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Exp");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Exp");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                int expValue = Convert.ToInt32(element.GetAttribute("Exp"));
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, expValue);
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

    public int GetExpByLevel(int level)
    {
        if (m_data.ContainsKey(level))
        {
            return m_data[level];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + level);
            return 0;
        }
    }

    public int GetTotalExpAtLevel(int level)
    {
        if (level < 1)
            return 0;
        int total = 0;
        for (int i = level; i > 0; i--)
            total += GetExpByLevel(i);
        return total;
    }
}
