using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class EquipFragmentLoader : XMLBaseProcessor
{
    private static Dictionary<int, EquipFragment> m_data;
    private static bool hasOpened = false;
    
    public override void Open()
    {
        if (hasOpened)
            return;
        hasOpened = true;
        m_data = new Dictionary<int, EquipFragment>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("equip");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Equip");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");

                string icon = element.GetAttribute("Icon");//图标
                int quality = Convert.ToInt32(element.GetAttribute("Quality"));
                string position = element.GetAttribute("Position");
                string property1 = element.GetAttribute("Property1");
                string propNum1 = element.GetAttribute("PropNum1");
                string property2 = element.GetAttribute("Property2");
                string propNum2 = element.GetAttribute("PropNum2");
                string property3 = element.GetAttribute("Property3");
                string propNum3 = element.GetAttribute("PropNum3");
                int setNo = Convert.ToInt32(element.GetAttribute("SetNo"));
                int useLevel = Convert.ToInt32(element.GetAttribute("UseLevel"));

                EquipFragment equipFragment = new EquipFragment();
                equipFragment.Id = no;
                equipFragment.Name = name;
                equipFragment.Icon = icon;
                equipFragment.Quality = quality;
                equipFragment.Position = position;
                equipFragment.Property1 = property1;
                equipFragment.PropNum1 = propNum1;
                equipFragment.Property2 = property2;
                equipFragment.PropNum2 = propNum2;
                equipFragment.Property3 = property3;
                equipFragment.PropNum3 = propNum3;
                equipFragment.SetNo = setNo;
                equipFragment.UseLevel = useLevel;

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, equipFragment);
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

    public EquipFragment GetItemById(int id)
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
