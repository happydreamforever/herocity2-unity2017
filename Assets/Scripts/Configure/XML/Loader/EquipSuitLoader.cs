using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class EquipSuitLoader : XMLBaseProcessor
{

    private static Dictionary<int, EquipSuitInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, EquipSuitInfo>();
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
                int setNum1 = Convert.ToInt32(element.GetAttribute("SetNum1"));
                int setProp1 = Convert.ToInt32(element.GetAttribute("SetProp1"));
                int setPropNum1 = Convert.ToInt32(element.GetAttribute("SetPropNum1"));
                int setNum2 = Convert.ToInt32(element.GetAttribute("SetNum2"));
                int setProp2 = Convert.ToInt32(element.GetAttribute("SetProp2"));
                int setPropNum2 = Convert.ToInt32(element.GetAttribute("SetPropNum2"));
                int setNum3 = Convert.ToInt32(element.GetAttribute("SetNum3"));
                int setProp3 = Convert.ToInt32(element.GetAttribute("SetProp3"));
                int setPropNum3 = Convert.ToInt32(element.GetAttribute("SetPropNum3"));

                EquipSuitInfo equipSuit = new EquipSuitInfo();
                equipSuit.ID = no;
                equipSuit.Name = name;
                if (setNum1 > 0)
                    equipSuit.AddSuitProp(setNum1, (Equipment.Property)setProp1, setPropNum1);
                if (setNum2 > 0)
                    equipSuit.AddSuitProp(setNum2, (Equipment.Property)setProp2, setPropNum2);
                if (setNum3 > 0)
                    equipSuit.AddSuitProp(setNum3, (Equipment.Property)setProp1, setPropNum3);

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
    }

    public EquipSuitInfo GetSuitById(int id)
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
