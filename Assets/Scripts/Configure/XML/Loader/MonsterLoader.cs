using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class MonsterLoader : XMLBaseProcessor
{
    public static Dictionary<string, MonsterInfo> m_data;
    public override void Open()
    {
        m_data = new Dictionary<string, MonsterInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Monster");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Monster");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                MonsterInfo info = new MonsterInfo();
                info.No = element.GetAttribute("No");
                info.Name = element.GetAttribute("Name");
                info.FullImage = element.GetAttribute("FullImage");
                info.Model = element.GetAttribute("Model");
                info.AttackEffect = element.GetAttribute("AttackEffect");
                info.ArmySkillOne = int.Parse(element.GetAttribute("ArmySkill"));
                info.ArmySkillTwo = int.Parse(element.GetAttribute("ArmySkill2"));
                info.SkillAttackEffect = element.GetAttribute("SkillAttackEffect");
                info.AttackedEffect = element.GetAttribute("AttackedEffect");
                float modelRadius;
                float.TryParse(element.GetAttribute("ModelRadius"), out modelRadius);
                info.setModelRadius(modelRadius);
                info.setAttackMusic(element.GetAttribute("AttackMusic"));
                info.setDeadMusic(element.GetAttribute("DeadMusic"));
                m_data.Add(element.GetAttribute("No"), info);
            }
        }
    }

    public MonsterInfo getMonsterInfo(string id)
    {
        return m_data.ContainsKey(id) ? m_data[id] : null;
    }
    public override void Close()
    {
        if (m_data != null && m_data.Count > 0)
        {
            m_data.Clear();
        }
        m_data = null;
    }
}
