using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class ArmyInfoLoader : XMLBaseProcessor
{
    private static Dictionary<int, ArmyInfo> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, ArmyInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("army");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Army");
            XmlNodeList list = root.ChildNodes;
            if (list != null && list.Count > 0)
            {
                foreach (XmlNode node in list)
                {
                    XmlElement element = (XmlElement)node;
                    ArmyInfo info = new ArmyInfo();
                    info.setNo(Convert.ToInt32(element.GetAttribute("No")));
                    info.setName(element.GetAttribute("Name"));
                    info.ArmyClass = element.GetAttribute("Class");
                    info.ClassNum = element.GetAttribute("ClassNum");
                    info.Hp = Convert.ToInt32(element.GetAttribute("Hp"));
                    info.setAttack(Convert.ToInt32(element.GetAttribute("Attack")));
                    float heroAttackRatio;
                    float.TryParse(element.GetAttribute("HeroAttackRatio"), out heroAttackRatio);
                    info.HeroAttackRatio = Convert.ToInt32(heroAttackRatio);
                    info.setDefense(Convert.ToInt32(element.GetAttribute("Defense")));
                    float heroDefenseRatio;
                    float.TryParse(element.GetAttribute("HeroDefenseRatio"), out heroDefenseRatio);
                    info.HeroDefenseRatio = Convert.ToInt32(heroDefenseRatio);
                    info.setMoveRange(Convert.ToInt32(element.GetAttribute("MoveRange")));
                    info.AttackType = element.GetAttribute("AttackType");
                    info.Speed = Convert.ToInt32(element.GetAttribute("Speed"));
                    info.Luck = element.GetAttribute("Luck");
                    info.LeaderNum = Convert.ToInt32(element.GetAttribute("LeaderNum"));
                    info.Race = Convert.ToInt32(element.GetAttribute("Race"));
                    info.Compose1 = element.GetAttribute("Compose1");
                    info.ComposeItem1 = element.GetAttribute("ComposeItem1");
                    info.ComposeNum1 = element.GetAttribute("ComposeNum1");
                    info.Compose2 = element.GetAttribute("Compose2");
                    info.ComposeItem2 = element.GetAttribute("ComposeItem2");
                    info.ComposeNum2 = element.GetAttribute("ComposeNum2");
                    info.ComposeName = element.GetAttribute("ComposeName");
                    info.ComposeGold = element.GetAttribute("ComposeGold");
                    info.ComposeWood = element.GetAttribute("ComposeWood");
                    info.ComposeRock = element.GetAttribute("ComposeRock");
                    info.ComposeCrystal = element.GetAttribute("ComposeCrystal");
                    info.GoldCost = element.GetAttribute("GoldCost");
                    info.WoodCost = element.GetAttribute("WoodCost");
                    info.RockCost = element.GetAttribute("RockCost");
                    info.CrystalCost = element.GetAttribute("CrystalCost");
                    info.ArmySkill = Convert.ToInt32(element.GetAttribute("ArmySkill"));
                    info.ArmySkill2 = Convert.ToInt32(element.GetAttribute("ArmySkill2"));
                    info.setFullImage(element.GetAttribute("FullImage"));
                    info.setModel(element.GetAttribute("Model"));
                    info.setAttackEffect(element.GetAttribute("AttackEffect"));
                    info.SkillAttackEffect = element.GetAttribute("SkillAttackEffect");
                    info.AttackedEffect = element.GetAttribute("AttackedEffect");
                    float modelRadius;
                    float.TryParse(element.GetAttribute("ModelRadius"), out modelRadius);
                    info.setModelRadius(modelRadius);
                    info.AttackMusic = element.GetAttribute("AttackMusic");
                    info.DeadMusic = element.GetAttribute("DeadMusic");
                    info.Rank = element.GetAttribute("Rank");
                    info.FirstArmyLimit=Convert.ToInt32(element.GetAttribute("FirstArmyLimit"));
                    info.MoveMusic = element.GetAttribute("MoveMusic");
                    if (m_data.ContainsKey(info.getNo()))
                        m_data.Remove(info.getNo());
                    m_data.Add(info.getNo(), info);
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

    public ArmyInfo GetArmyById(string no)
    {
        return GetArmyById(int.Parse(no));
    }

    public ArmyInfo GetArmyById(int no)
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
