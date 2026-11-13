using UnityEngine;
using System.Collections;
using System.Xml;
using System.Collections.Generic;

public class CreateHeroLoader : XMLBaseProcessor
{
    private List<CreateHeroXMLInfo> m_data;
    public override void Open()
    {
        m_data = new List<CreateHeroXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("CreateHero");
        if (xmlDoc != null)
        {
            XmlNode equipXN = xmlDoc.SelectSingleNode("CreateHero");
            XmlNodeList list = equipXN.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement xe = (XmlElement)node;
                CreateHeroXMLInfo info = new CreateHeroXMLInfo();
                info.No = int.Parse(xe.GetAttribute("No"));
                info.Name = xe.GetAttribute("Name");
                info.Sex = int.Parse(xe.GetAttribute("Sex"));
                info.Race = int.Parse(xe.GetAttribute("Race"));
                info.BodyImage = xe.GetAttribute("BodyImage");
                info.Attack = xe.GetAttribute("Attack");
                info.Defense = xe.GetAttribute("Defense");
                info.Command = xe.GetAttribute("Commander");
                info.ArmyLimit = xe.GetAttribute("HeroArmyLimit");
                info.HeadImage = xe.GetAttribute("HeadImage");
                info.Talet = xe.GetAttribute("Talet");
                Debug.Log("info.talet" + info.Talet);
                m_data.Add(info);
            }
        }
    }

    public Color GetNumColor(int num, string type)
    {
        Color _color = Color.white;
        bool _b = false;
        foreach (CreateHeroXMLInfo info in m_data)
        {
            switch (type)
            { 
                case "attack":
                    if (int.Parse(info.Attack) > num)
                        _b = true;
                    break;
                case "defense":
                    if (int.Parse(info.Defense) > num)
                        _b = true;
                    break;
                case "command":
                    if (int.Parse(info.Command) > num)
                        _b = true;
                    break;
                case "armyLimit":
                    if (int.Parse(info.ArmyLimit) > num)
                        _b = true;
                    break;
                case "talet":
                    if (int.Parse(info.Talet) > num)
                        _b = true;
                    break;
                default:
                    break;
            }
        }
        if (_b)
            _color = Color.white;
        else
            _color = Color.green;
        return _color;
    }

    public CreateHeroXMLInfo GetHeroInfo(int race, int sex)
    {
        foreach (CreateHeroXMLInfo info in m_data)
        {
            if (info.Race == race && info.Sex == sex)
                return info;                               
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
