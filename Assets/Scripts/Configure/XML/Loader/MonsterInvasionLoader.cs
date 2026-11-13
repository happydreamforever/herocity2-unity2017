using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class MonsterInvasionLoader : XMLBaseProcessor
{
    private static Dictionary<int, MonsterInvasionInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, MonsterInvasionInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("MonsterInvasion");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("MonsterInvasion");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                int monsterId = Convert.ToInt32(element.GetAttribute("MonsterID"));
                int fightArmy = Convert.ToInt32(element.GetAttribute("FightArmy"));
                string labelName = element.GetAttribute("MonsterName");
                MonsterInvasionInfo info = new MonsterInvasionInfo();
                info.No = no;
                info.Name = name;
                info.MonsterId = monsterId;
                info.FightArmy = fightArmy;
                info.LabelName = labelName;
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, info);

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

    public MonsterInvasionInfo GetInfoById(int id)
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
