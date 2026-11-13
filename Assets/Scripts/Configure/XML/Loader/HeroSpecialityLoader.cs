using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class HeroSpecialityLoader : XMLBaseProcessor {

    public static Dictionary<int, HeroSpeciality> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, HeroSpeciality>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Property");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Property");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                string value = element.GetAttribute("Value");

                HeroSpeciality heroSpeciality = new HeroSpeciality();
                heroSpeciality.Id = no;
                heroSpeciality.Desc = name;
                heroSpeciality.Value = value;

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, heroSpeciality);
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

    public HeroSpeciality GetHeroSpecialityByNo(int No)
    {
        if (m_data.ContainsKey(No))
        {
            return m_data[No];
        }
        return null;
    }
}

