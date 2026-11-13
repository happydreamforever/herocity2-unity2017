using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class EnhanceLoader : XMLBaseProcessor {
    private static Dictionary<int, EnhanceInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, EnhanceInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Enhance");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Enhance");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                //int expValue = Convert.ToInt32(element.GetAttribute("Exp"));
                float enhanceFactor;
                float.TryParse(element.GetAttribute("Enhanceratio"), out enhanceFactor);
                float consumeFactor;
                float.TryParse(element.GetAttribute("Consumeratio"), out consumeFactor);
                float successRatio;
                float.TryParse(element.GetAttribute("Enhanceprobability"), out successRatio);
                int stoneId = Convert.ToInt32(element.GetAttribute("Consumeitem"));
                int stoneNum = Convert.ToInt32(element.GetAttribute("Consumenum"));
                int luckId = Convert.ToInt32(element.GetAttribute("Consumeitems"));
                int luckNum = Convert.ToInt32(element.GetAttribute("Consumenums"));
                float luckAddEnhanceFactor;
                float.TryParse(element.GetAttribute("Probabilityenhance"), out luckAddEnhanceFactor);
                int failureId = Convert.ToInt32(element.GetAttribute("Returnitem"));
                int failureNum = Convert.ToInt32(element.GetAttribute("Returnnum"));
                EnhanceInfo ei = new EnhanceInfo();
                ei.Level = no;
                ei.EnhanceFactor = enhanceFactor;
                ei.ConsumeFactor = consumeFactor;
                ei.SuccessRatio = successRatio;
                ei.StoneId = stoneId;
                ei.StoneNum = stoneNum;
                ei.LuckId = luckId;
                ei.LuckNum = luckNum;
                ei.LuckAddEnhanceFactor = luckAddEnhanceFactor;
                ei.FailureId = failureId;
                ei.FailureNum = failureNum;
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                    m_data.Add(no, ei);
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

    public EnhanceInfo GetByLevel(int level)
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

    public int MaxLevel()
    {
        return m_data.Count;
    }
}
