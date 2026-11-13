using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class EnhanceQualityLoader : XMLBaseProcessor {
    private static Dictionary<int, EnhanceQuality> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, EnhanceQuality>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Enhancequality");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Enhancequality");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                float consumeFactor;
                float.TryParse(element.GetAttribute("Qualityratio"), out consumeFactor);
                EnhanceQuality eq = new EnhanceQuality();
                eq.Quality = no;
                eq.ConsumeFactor = consumeFactor;
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                    m_data.Add(no, eq);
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

    public EnhanceQuality GetByQuality(int quality)
    {
        if (m_data.ContainsKey(quality))
        {
            return m_data[quality];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + quality);
            return null;
        }
    }
}

