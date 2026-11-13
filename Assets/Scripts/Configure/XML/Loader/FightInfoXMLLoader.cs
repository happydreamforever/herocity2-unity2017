using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class FightInfoXMLLoader : XMLBaseProcessor
{
    public static Dictionary<int, FightXMLInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, FightXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Fightinfo");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Fightinfo");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                FightXMLInfo info = new FightXMLInfo();

                int no;
                if (int.TryParse(element.GetAttribute("No"), out no))
                {
                    info.No = no;
                }

                info.Name = element.GetAttribute("Name");

                int monster1;
                if (int.TryParse(element.GetAttribute("Monster1"), out monster1))
                {
                    info.Monster1 = monster1;
                }

                int monsterNum1;
                if (int.TryParse(element.GetAttribute("MonsterNum1"), out monsterNum1))
                {
                    info.MonsterNum1 = monsterNum1;
                }

                int monster2;
                if (int.TryParse(element.GetAttribute("Monster2"), out monster2))
                {
                    info.Monster2 = monster2;
                }

                int monsterNum2;
                if (int.TryParse(element.GetAttribute("MonsterNum2"), out monsterNum2))
                {
                    info.MonsterNum2 = monsterNum2;
                }

                int monster3;
                if (int.TryParse(element.GetAttribute("Monster3"), out monster3))
                {
                    info.Monster3 = monster3;
                }

                int monsterNum3;
                if (int.TryParse(element.GetAttribute("MonsterNum3"), out monsterNum3))
                {
                    info.MonsterNum3 = monsterNum3;
                }

                int monster4;
                if (int.TryParse(element.GetAttribute("Monster4"), out monster4))
                {
                    info.Monster4 = monster4;
                }

                int monsterNum4;
                if (int.TryParse(element.GetAttribute("MonsterNum4"), out monsterNum4))
                {
                    info.MonsterNum4 = monsterNum4;
                }

                int monster5;
                if (int.TryParse(element.GetAttribute("Monster5"), out monster5))
                {
                    info.Monster5 = monster5;
                }

                int monsterNum5;
                if (int.TryParse(element.GetAttribute("MonsterNum5"), out monsterNum5))
                {
                    info.MonsterNum5 = monsterNum5;
                }

                int monsterStar1;
                if (int.TryParse(element.GetAttribute("MonsterStar1"), out monsterStar1))
                {
                    info.MonsterStart1 = monsterStar1;
                }

                int monsterStar2;
                if (int.TryParse(element.GetAttribute("MonsterStar2"), out monsterStar2))
                {
                    info.MonsterStart2 = monsterStar2;
                }

                int monsterStar3;
                if (int.TryParse(element.GetAttribute("MonsterStar3"), out monsterStar3))
                {
                    info.MonsterStart3 = monsterStar3;
                }

                int monsterStar4;
                if (int.TryParse(element.GetAttribute("MonsterStar4"), out monsterStar4))
                {
                    info.MonsterStart4 = monsterStar4;
                }

                int monsterStar5;
                if (int.TryParse(element.GetAttribute("MonsterStar5"), out monsterStar5))
                {
                    info.MonsterStart5 = monsterStar5;
                }
                int compaignMap;
                if (int.TryParse(element.GetAttribute("CompaignMap"), out compaignMap))
                {
                    info.CompaignMap = compaignMap;
                }
                info.Map = element.GetAttribute("Map");
                info.Lightmap = element.GetAttribute("Lightmap");
                info.HeroId = int.Parse(element.GetAttribute("HeroId"));
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                    m_data.Add(no, info);
            }
        }
    }

    public FightXMLInfo GetFightInfo(int no)
    {
        if (m_data != null && m_data.ContainsKey(no))
        {
            return m_data[no];
        }
        return null;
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
