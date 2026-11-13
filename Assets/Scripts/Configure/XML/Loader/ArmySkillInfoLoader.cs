using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class ArmySkillInfoLoader : XMLBaseProcessor
{
    private static Dictionary<int, ArmySkillInfo> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, ArmySkillInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("ArmySkill");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("ArmySkill");
            XmlNodeList list = root.ChildNodes;
            if (list != null && list.Count > 0)
            {
                foreach (XmlNode node in list)
                {
                    XmlElement element = (XmlElement)node;
                    ArmySkillInfo armySkillInfo = new ArmySkillInfo();
                    armySkillInfo.No = Convert.ToInt32(element.GetAttribute("No"));
                    armySkillInfo.Name = element.GetAttribute("Name");
                    armySkillInfo.StrikeType = Convert.ToInt32(element.GetAttribute("StrikeType"));
                    armySkillInfo.StrikeProbability = Convert.ToInt32(element.GetAttribute("StrikeProbability"));
                    armySkillInfo.RemoveSkill = Convert.ToInt32(element.GetAttribute("RemoveSkill"));
                    armySkillInfo.SkillType = Convert.ToInt32(element.GetAttribute("SkillType"));
                    armySkillInfo.AttackType = Convert.ToInt32(element.GetAttribute("AttackType"));
                    //armySkillInfo.AttackDate = Convert.ToInt32(element.GetAttribute("AttackDate"));
                    armySkillInfo.SkillRange = Convert.ToInt32(element.GetAttribute("SkillRange"));
                    armySkillInfo.KeepTime = Convert.ToInt32(element.GetAttribute("KeepTime"));
                    armySkillInfo.SkillPlus = Convert.ToInt32(element.GetAttribute("SkillPlus"));
                    armySkillInfo.SameSkill = Convert.ToInt32(element.GetAttribute("SameSkill"));
                    armySkillInfo.BuffType = Convert.ToInt32(element.GetAttribute("BuffType"));
                    armySkillInfo.Effect = element.GetAttribute("Effect");
                    armySkillInfo.EffectTarger = Convert.ToInt32(element.GetAttribute("EffectTarger"));
                    armySkillInfo.BuffIcon = element.GetAttribute("BuffIcon");
                    armySkillInfo.TextEffect = element.GetAttribute("TextEffect");
                    armySkillInfo.PullCamera = Convert.ToInt32(element.GetAttribute("PullCamera"));
                    armySkillInfo.SkillShake = Convert.ToInt32(element.GetAttribute("SkillShake"));
                    armySkillInfo.SkillMusic = element.GetAttribute("SkillMusic");
                    armySkillInfo.SkillExplain = element.GetAttribute("SkillExplain");
                    if (m_data.ContainsKey(armySkillInfo.No))
                        m_data.Remove(armySkillInfo.No);
                    m_data.Add(armySkillInfo.No, armySkillInfo);
                }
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

    public ArmySkillInfo GetArmySkillByNo(int no)
    {
        if (m_data.ContainsKey(no))
        {
            return m_data[no];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + no);
            return null;
        }
    }
}
