using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class MonsterHeroXMLLoader : XMLBaseProcessor
{
    private Dictionary<int, MonsterHeroInfo> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, MonsterHeroInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("MonsterHero");

        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("MonsterHero");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement xe = node as XmlElement;
                MonsterHeroInfo info = new MonsterHeroInfo();
                info.FightId = int.Parse(xe.GetAttribute("No"));
                info.Color = int.Parse(xe.GetAttribute("Color"));
                info.Name = EncodeNameColor(xe.GetAttribute("Name"), info.Color);
                info.Level = int.Parse(xe.GetAttribute("HeroLv"));
                info.Attack = int.Parse(xe.GetAttribute("Attack"));
                info.Defense = int.Parse(xe.GetAttribute("Defense"));
                info.HeadImage = xe.GetAttribute("HeadImage");
                info.HalfImage = xe.GetAttribute("HalfImage");
                m_data.Add(info.FightId, info);
            }
        }
    }

    public MonsterHeroInfo GetMonsterHeroInfo(int fightId)
    {
        return m_data.ContainsKey(fightId) ? m_data[fightId] : null;
    }

    private string EncodeNameColor(string str, int intColor)
    {
        string color;
        switch (intColor)
        {
            case 1:
                color = "[BCB6B6]";
                break;
            case 2:
                color = "[78BB30]";
                break;
            case 3:
                color = "[30A9BB]";
                break;
            case 4:
                color = "[7153BE]";
                break;
            case 5:
                color = "[BB8230]";
                break;
            default:
                color = "[BCB6B6]";
                break;
        }
        str = color + str + "[-]";
        return str;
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
