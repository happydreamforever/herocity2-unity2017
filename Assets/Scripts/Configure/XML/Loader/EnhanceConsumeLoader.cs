using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class EnhanceConsumeLoader : XMLBaseProcessor {
    private static Dictionary<int, EnhanceConsume> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, EnhanceConsume>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Enhanceconsume");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Enhanceconsume");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                int goldConsume = Convert.ToInt32(element.GetAttribute("Glodconsume"));
                int woodConsume = Convert.ToInt32(element.GetAttribute("Woodconsume"));
                EnhanceConsume ec = new EnhanceConsume();
                ec.Level = no;
                ec.GoldConsume = goldConsume;
                ec.WoodConsume = woodConsume;
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                    m_data.Add(no, ec);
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

    public EnhanceConsume GetByLevel(int level)
    {
        if (m_data.ContainsKey(level))
        {
            return m_data[level];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + level);
            return null;
        }
    }
}
