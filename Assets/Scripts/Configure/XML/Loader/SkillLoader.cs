using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class SkillLoader : XMLBaseProcessor
{
    private static Dictionary<string, SkillInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<string, SkillInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Skill");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Skill");
            XmlNodeList list = root.ChildNodes;
            if (list != null && list.Count > 0)
            {
                foreach (XmlNode node in list)
                {
                    XmlElement element = (XmlElement)node;
                    string no = element.GetAttribute("No");
                    string name = element.GetAttribute("Name");
                    string level = element.GetAttribute("Skilllv");
                    string lastskill = element.GetAttribute("Lastskill");
                    string nextskill = element.GetAttribute("Nextskill");
                    string skillId = element.GetAttribute("SkillId");
                    string line = element.GetAttribute("Line");
                    string studyProp = element.GetAttribute("StudyProp");
                    string propNum1 = element.GetAttribute("PropNum1");
                    string studyGold = element.GetAttribute("StudyGold");
                    string studyWood = element.GetAttribute("StudyWood");
                    string studyRock = element.GetAttribute("StudyRock");
                    string studyCrystal = element.GetAttribute("StudyCrystal");
                    string studytitle = element.GetAttribute("Studytitle");
                    //string odds = element.GetAttribute("odds");
                    string lvProp = element.GetAttribute("LvProp");
                    string propNum2 = element.GetAttribute("PropNum2");
                    string goldCost = element.GetAttribute("GoldCost");
                    string woodCost = element.GetAttribute("WoodCost");
                    string rockCost = element.GetAttribute("RockCost");
                    string crystalCost = element.GetAttribute("CrystalCost");
                    string resolveProp = element.GetAttribute("ResolveProp");
                    string propNum3 = element.GetAttribute("PropNum3");
                    string goldGet = element.GetAttribute("GoldGet");
                    string woodGet = element.GetAttribute("WoodGet");
                    string rockGet = element.GetAttribute("RockGet");
                    string crystalGet = element.GetAttribute("CrystalGet");
                    //string skillLevelTarget = element.GetAttribute("SkillLevelTarget");//已减掉
                    //string skillLevelTargetNum = element.GetAttribute("SkillLevelTargetNum");//已减掉
                    string skillDescribe = element.GetAttribute("SkillDescribe");
                    int skillOrder = Convert.ToInt32(element.GetAttribute("SkillOrder"));
                    string skillImage = element.GetAttribute("SkillImage");
                    int costNum = Convert.ToInt32(element.GetAttribute("CostNum"));
                    int costMp = Convert.ToInt32(element.GetAttribute("MpCost"));
                    SkillInfo info = new SkillInfo();
                    info.No = no;
                    info.Name = name;
                    info.Level = Convert.ToInt32(level);
                    info.LaseSkill = lastskill;
                    info.NextSkill = nextskill;
                    info.SkillId = skillId;
                    info.Line = Convert.ToInt32(line);
                    info.StudyProp = studyProp;
                    info.PropNum1 = Convert.ToInt32(propNum1);
                    info.StudyGold = Convert.ToInt32(studyGold);
                    info.StudyWood = Convert.ToInt32(studyWood);
                    info.StudyRock = Convert.ToInt32(studyRock);
                    info.StudyCrystal = Convert.ToInt32(studyCrystal);
                    info.StudyTitle = Convert.ToInt32(studytitle);
                    //info.Odds = Convert.ToInt64(odds);
                    info.LvProp = lvProp;
                    info.PropNum2 = Convert.ToInt32(propNum2);
                    info.GoldCost = Convert.ToInt32(goldCost);
                    info.WoodCost = Convert.ToInt32(woodCost);
                    info.RockCost = Convert.ToInt32(rockCost);
                    info.CrystalCost = Convert.ToInt32(crystalCost);
                    info.ResolveProp = resolveProp;
                    info.PropNum3 = Convert.ToInt32(propNum3);
                    info.GoldGet = Convert.ToInt32(goldGet);
                    info.WoodGet = Convert.ToInt32(woodGet);
                    info.Rockget = Convert.ToInt32(rockGet);
                    info.CrystalGet = Convert.ToInt32(crystalGet);
                    //info.SkillLevelTarget = Convert.ToInt32(skillLevelTarget);
                    //info.SkillLevelTargetNum = Convert.ToInt32(skillLevelTargetNum);
                    info.SkillDescribe = skillDescribe;
                    info.SkillOrder = skillOrder;
                    info.SkillImage = skillImage;
                    info.CostNum = costNum;
                    info.CostMp = costMp;
                    if (m_data.ContainsKey(no)) m_data.Remove(no);
                    m_data.Add(no, info);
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

    public SkillInfo GetSkillById(string id)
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
