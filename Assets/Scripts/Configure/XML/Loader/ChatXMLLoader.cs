using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class ChatXMLLoader : XMLBaseProcessor {

    private int maxNum;
    private int maxChar;
    private int normalInterval;
    private int worldInterval;
    private int assistantInterval;
    private string mySelf;
    private string welcome;
    private string disableTalkAlway;
    private string disableTalkTimer;
    private string disableTalkInterval;
    private string selfFormat;
    private string GMFormat;
    private string cannotSendURL;

	public static Dictionary<string, ChatXMLInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<string, ChatXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Chat");

        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Chat");
            foreach (XmlAttribute xab in root.Attributes)
            {
                switch (xab.Name)
                {
                    case "MaxNum": maxNum = int.Parse(xab.Value);  break;
                    case "MaxChar": maxChar = int.Parse(xab.Value); break;
                    case "NormalInterval": normalInterval = int.Parse(xab.Value); break;
                    case "WorldInterval": worldInterval = int.Parse(xab.Value); break;
                    case "AssistantInterval": assistantInterval = int.Parse(xab.Value); break;
                    case "MySelf": mySelf = xab.Value; break;
                    case "Welcome": welcome = xab.Value; break;
                    case "DisableTalkAlway": disableTalkAlway = xab.Value; break;
                    case "DisableTalkTimer": disableTalkTimer = xab.Value; break;
                    case "DisableTalkInterval": disableTalkInterval = xab.Value; break;
                    case "SelfFormat": selfFormat = xab.Value; break;
                    case "GMFormat": GMFormat = xab.Value; break;
                    case "CannotSendURL": cannotSendURL = xab.Value; break;

                    default: break;
                }
            }

            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                ChatXMLInfo info = new ChatXMLInfo();

                info.Name = element.GetAttribute("name");
                info.Format = element.GetAttribute("format");

                m_data.Add(info.Name, info);
            }
        }
    }

    public int Maxnum
    {
        get { return maxNum; }
    }
    public int Maxchar
    {
        get { return maxChar; }
    }
    public int Normalinterval
    {
        get { return normalInterval; }
    }
    public int Worldinterval
    {
        get { return worldInterval; }
    }
    public int Assistantinterval
    {
        get { return assistantInterval; }
    }
    public string Myself
    {
        get { return mySelf; }
    }
    public string Welcome
    {
        get { return welcome; }
        set { welcome = value; }
    }
    public string Disabletalkalway
    {
        get { return disableTalkAlway; }
    }
    public string Disabletalktimer
    {
        get { return disableTalkTimer; }
    }
    public string Disabletalkinterval
    {
        get { return disableTalkInterval; }
    }
    public string Selfformat
    {
        get { return selfFormat; }
    }
    public string GMformat
    {
        get { return GMFormat; }
    }
    public string CannotSendURL
    {
        get { return cannotSendURL; }
    }

    public string GetChatFormat(string chatName)
    {
        return m_data.ContainsKey(chatName) ? m_data[chatName].Format : null;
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
