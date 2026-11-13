using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class EquipSuitSkillVerLoader : XMLBaseProcessor
{

    private static Dictionary<int, EquipSuitInfoSkillVer> m_data;
    private static bool hasOpened = false;

    public override void Open()
    {
        if (hasOpened)
            return;
        hasOpened = true;
        m_data = new Dictionary<int, EquipSuitInfoSkillVer>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("equipsuit");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("EquipSuit");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                //int setNum1 = Convert.ToInt32(element.GetAttribute("SetNum1"));
                //int setProp1 = Convert.ToInt32(element.GetAttribute("SetProp1"));
                string suitDesc = element.GetAttribute("SuitDescribe");

                EquipSuitInfoSkillVer equipSuit = new EquipSuitInfoSkillVer();
                equipSuit.No = no;
                equipSuit.Name = name;
                equipSuit.Desc = suitDesc;
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, equipSuit);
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
        hasOpened = false;
    }

    public EquipSuitInfoSkillVer GetSuitById(int id)
    {
        if (m_data.ContainsKey(id))
        {
            return m_data[id];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + id);
            return null;
        }
    }
}
