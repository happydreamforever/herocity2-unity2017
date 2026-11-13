using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;
public class HeroInfoLoader : XMLBaseProcessor
{
    public static Dictionary<int, HeroInfo> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, HeroInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Hero");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Hero");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                int color = Convert.ToInt32(element.GetAttribute("Color"));
                string image = element.GetAttribute("BodyImage");
                string halfImage = element.GetAttribute("HalfImage");
                string headImage = element.GetAttribute("HeadImage");
                string heroSequenceImge = element.GetAttribute("HeroMove");
                string desc = element.GetAttribute("Text");
                string race = element.GetAttribute("Race");
                //int level = Convert.ToInt32(element.GetAttribute("Level"));
                //int exp = Convert.ToInt32(element.GetAttribute("Exp"));
                int attack = Convert.ToInt32(element.GetAttribute("Attack"));
                int defense = Convert.ToInt32(element.GetAttribute("Defense"));
                int command = Convert.ToInt32(element.GetAttribute("Commander"));

                int armyLimitOrigin = Convert.ToInt32(element.GetAttribute("HeroArmyLimit"));
                int armyLimitIncre = Convert.ToInt32(element.GetAttribute("HeroArmyLimitValue"));

                int price = Convert.ToInt32(element.GetAttribute("Price"));
                int sellPrice = Convert.ToInt32(element.GetAttribute("ReturnPrice"));
                string heroModel = element.GetAttribute("HeroModel");
                string property1Str = element.GetAttribute("Property1");
                string property2Str = element.GetAttribute("Property2");
                string property3Str = element.GetAttribute("Property3");

                //string property1 = element.GetAttribute("Property1");
                //string propNum1 = element.GetAttribute("PropNum1");
                //string property2 = element.GetAttribute("Property2");
                //string propNum2 = element.GetAttribute("PropNum2");
                //string property3 = element.GetAttribute("Property3");
                //string propNum3 = element.GetAttribute("PropNum3");

                HeroInfo hero = new HeroInfo();
                hero.ID = no;
                hero.Name = name;
                hero.Color = color;
                hero.Desc = desc;
                hero.Image = image;
                hero.HalfImage = halfImage;
                hero.HeadImage = headImage;
                hero.Desc = desc;
                hero.Race = race;
                //hero.Level = level;
                //hero.Exp = exp;
                hero.Attack = attack;
                hero.Defense = defense;
                hero.Command = command;

                hero.ArmyLimitOrigin = armyLimitOrigin;
                hero.ArmyLimitIncre = armyLimitIncre;

                hero.Price = price;
                hero.SellPrice = sellPrice;
                hero.HeroSequenceImge = heroSequenceImge;
                hero.HeroModel = heroModel;

                if (!String.IsNullOrEmpty(property1Str) && !property1Str.Equals("0"))
                {
                    HeroSpeciality property1 = XMLManager.HeroSpeciality.GetHeroSpecialityByNo(Convert.ToInt32(property1Str));
                    hero.AddProperty(property1.Desc, property1.Value + "%");
                }
                if (!String.IsNullOrEmpty(property2Str) && !property2Str.Equals("0"))
                {
                    HeroSpeciality property2 = XMLManager.HeroSpeciality.GetHeroSpecialityByNo(Convert.ToInt32(property2Str));
                    hero.AddProperty(property2.Desc, property2.Value + "%");
                }
                if (!String.IsNullOrEmpty(property3Str) && !property3Str.Equals("0"))
                {
                    HeroSpeciality property3 = XMLManager.HeroSpeciality.GetHeroSpecialityByNo(Convert.ToInt32(property3Str));
                    hero.AddProperty(property3.Desc, property3.Value + "%");
                }


                //if (!String.IsNullOrEmpty(property1))
                //{
                //    hero.AddProperty(property1, propNum1);
                //}
                //if (!String.IsNullOrEmpty(property2))
                //{
                //    hero.AddProperty(property2, propNum2);
                //}
                //if (!String.IsNullOrEmpty(property3))
                //{
                //    hero.AddProperty(property3, propNum3);
                //}

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, hero);
            }
        }

        //添加怪物英雄xml配置表
        XmlDocument xmlDoc2 = XMLManager.GetXMLContent("MonsterHero");
        if (xmlDoc2 != null)
        {
            XmlNode root = xmlDoc2.SelectSingleNode("MonsterHero");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                int color = Convert.ToInt32(element.GetAttribute("Color"));
                string image = element.GetAttribute("BodyImage");
                string halfImage = element.GetAttribute("HalfImage");
                string headImage = element.GetAttribute("HeadImage");
                string desc = element.GetAttribute("Text");
                int level = Convert.ToInt32(element.GetAttribute("HeroLv"));
                int attack = Convert.ToInt32(element.GetAttribute("Attack"));
                int defense = Convert.ToInt32(element.GetAttribute("Defense"));
                string heroModel = element.GetAttribute("HeroModel");
                string property1Str = element.GetAttribute("Property1");
                string property2Str = element.GetAttribute("Property2");
                string property3Str = element.GetAttribute("Property3");

                HeroInfo hero = new MonsterHeroInfo();
                hero.ID = no;
                hero.Name = name;
                hero.Color = color;
                hero.Desc = desc;
                hero.Image = image;
                hero.HalfImage = halfImage;
                hero.HeadImage = headImage;
                hero.Desc = desc;
                hero.Attack = attack;
                hero.Defense = defense;
                hero.HeroModel = heroModel;

                if (!String.IsNullOrEmpty(property1Str) && !property1Str.Equals("0"))
                {
                    HeroSpeciality property1 = XMLManager.HeroSpeciality.GetHeroSpecialityByNo(Convert.ToInt32(property1Str));
                    hero.AddProperty(property1.Desc, property1.Value + "%");
                }
                if (!String.IsNullOrEmpty(property2Str) && !property2Str.Equals("0"))
                {
                    HeroSpeciality property2 = XMLManager.HeroSpeciality.GetHeroSpecialityByNo(Convert.ToInt32(property2Str));
                    hero.AddProperty(property2.Desc, property2.Value + "%");
                }
                if (!String.IsNullOrEmpty(property3Str) && !property3Str.Equals("0"))
                {
                    HeroSpeciality property3 = XMLManager.HeroSpeciality.GetHeroSpecialityByNo(Convert.ToInt32(property3Str));
                    hero.AddProperty(property3.Desc, property3.Value + "%");
                }

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, hero);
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

    public HeroInfo GetHeroInfoByNo(int No)
    {
        if (m_data.ContainsKey(No))
        {
            return m_data[No];
        }
        return null;
    }
}
