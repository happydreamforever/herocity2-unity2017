using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class EventPointXMLLoader : XMLBaseProcessor
{
    public static Dictionary<int, EventPointXMLInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, EventPointXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("EventPoint");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("EventPoint");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                EventPointXMLInfo info = new EventPointXMLInfo();

                int no;
                if (int.TryParse(element.GetAttribute("No"), out no))
                {
                    info.No = no;
                }

                info.Name = element.GetAttribute("Name");

                int x;
                if (int.TryParse(element.GetAttribute("CoordinateX"), out x))
                {
                    info.CoordinateX = x;
                }

                int y;
                if (int.TryParse(element.GetAttribute("CoordinateY"), out y))
                {
                    info.CoordinateY = y;
                }

                info.Tips = element.GetAttribute("Tips");
                info.Image = element.GetAttribute("Image");

                int eventId;
                if (int.TryParse(element.GetAttribute("EventId"), out eventId))
                {
                    info.EventId = eventId;
                }

                int missionId;
                if (int.TryParse(element.GetAttribute("MissionID"), out missionId))
                {
                    info.MissionId = missionId;
                }

                int eventType;
                if (int.TryParse(element.GetAttribute("EventType"), out eventType))
                {
                    info.EventType = eventType;
                }

                int eventDate;
                if (int.TryParse(element.GetAttribute("EventDate"), out eventDate))
                {
                    info.EventDate = eventDate;
                }
                int nextEventDataNo;
                if (int.TryParse(element.GetAttribute("NextEvent"), out nextEventDataNo))
                {
                    info.NextEventDataNo = nextEventDataNo;
                }
                int nextEventType;
                if (int.TryParse(element.GetAttribute("NextEventType"), out nextEventType))
                {
                    info.NextEventType = nextEventType;
                }

                m_data.Add(no, info);
            }
        }
    }

    public Dictionary<int, EventPointXMLInfo> GetAllPointEvent()
    {
        if (m_data != null)
        {
            return m_data;
        }

        return null;
    }

    public EventPointXMLInfo GetEventPointInfo(int no)
    {
        if (m_data != null && m_data.ContainsKey(no))
        {
            return m_data[no];
        }
        return null;
    }

    public FightXMLInfo GetFightXMLByEventId(int no)
    {
        EventPointXMLInfo eventInfo = GetEventPointInfo(no);
        if (eventInfo != null)
        {
            FightXMLInfo fightXMLInfo = XMLManager.FightInfo.GetFightInfo(eventInfo.EventDate);
            if (fightXMLInfo != null)
            {
                return fightXMLInfo;
            }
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

    ~EventPointXMLLoader()
    {
        Close();
    }
}
