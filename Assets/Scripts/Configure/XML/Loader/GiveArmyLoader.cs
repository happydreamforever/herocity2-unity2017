using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class GiveArmyLoader : XMLBaseProcessor
{
    private static Dictionary<int, GiveArmyInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, GiveArmyInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("GiveArmy");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("GiveArmy");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                int armyId = Convert.ToInt32(element.GetAttribute("ArmyId"));
                int giveArmyNum = Convert.ToInt32(element.GetAttribute("GiveArmyNum"));
                string giveArmyIcon = element.GetAttribute("GiveArmyIcon");

                GiveArmyInfo giveArmy = new GiveArmyInfo();
                giveArmy.No = no;
                giveArmy.Name = name;
                giveArmy.ArmyId = armyId;
                giveArmy.GiveArmyNum = giveArmyNum;
                giveArmy.GiveArmyIcon = giveArmyIcon;

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, giveArmy);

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

    public GiveArmyInfo GetGiveArmyById(int id)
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
