using System;
using System.Collections;
using System.Xml;
using System.Collections.Generic;

public class MonsterTalkLoader : XMLBaseProcessor {

    private int showTime;
    private int intervaTime;

    private Dictionary<int, MonsterTalkXMLInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, MonsterTalkXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("MonsterTalk");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("MonsterTalk");
            foreach (XmlAttribute xab in root.Attributes)
            {
                switch (xab.Name)
                {
                    case "ShowTime": showTime = int.Parse(xab.Value); break;
                    case "IntervaTime": intervaTime = int.Parse(xab.Value); break;
                    default: break;
                }
            }
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                MonsterTalkXMLInfo info = new MonsterTalkXMLInfo();

                int no;
                if (int.TryParse(element.GetAttribute("No"), out no))
                {
                    info.No = no;
                }

                info.Name = element.GetAttribute("Name");

                m_data.Add(info.No, info);
            }
        }
    }

    /// <summary>
    /// 随即获取一条记录
    /// </summary>
    /// <returns>内容</returns>
    public string GetRandomTalk()
    {
        int randomIndex = new Random().Next(0, m_data.Count);
        if (m_data.ContainsKey(randomIndex))
            return m_data[randomIndex].Name;

        return string.Empty;
    }

    /// <summary>
    /// 显示时间
    /// </summary>
    public int ShowTime
    {
        get { return showTime; }
    }

    /// <summary>
    /// 间隔时间
    /// </summary>
    public int IntervaTime
    {
        get { return intervaTime; }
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
