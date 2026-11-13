using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;
using Resource;

public class ServerInfoLoader : MonoBehaviour
{
    static private ServerInfoLoader mInstance;
    static public ServerInfoLoader Instance
    {
        set
        {
            mInstance = value;
        }
        get
        {
            return mInstance;
        }
    }

    static string mText = null;

    void Awake()
    {
        mInstance = this;
        CoroutineManager.StartCoroutine(LoadStartupParams());   
    }

    private static Dictionary<int, ServerInfo> m_data;
    public static void Open()
    {
        m_data = new Dictionary<int, ServerInfo>();
        XmlDocument xmldoc = new XmlDocument();
        xmldoc.LoadXml(mText);
        XmlNode root = xmldoc.SelectSingleNode("Server");
        XmlNodeList list = root.ChildNodes;
        Global.ServrtCount = list.Count;
        if (list != null && list.Count > 0)
        {
            foreach (XmlNode node in list)
            {
                XmlElement element = (XmlElement)node;
                ServerInfo serverInfo = new ServerInfo();
                serverInfo.No = Convert.ToInt32(element.GetAttribute("No"));
                serverInfo.Name = element.GetAttribute("Name");
                serverInfo.State = Convert.ToInt32(element.GetAttribute("state"));
                serverInfo.Port = element.GetAttribute("port");
                serverInfo.Serverip = element.GetAttribute("serverip");
                serverInfo.Serverid = element.GetAttribute("serverid");
                serverInfo.Condition = Convert.ToInt32(element.GetAttribute("condition"));
                serverInfo.Maintaintips = element.GetAttribute("maintaintips");
                serverInfo.Groupname = element.GetAttribute("groupname");
                m_data.Add(serverInfo.No, serverInfo);
            }
        }
        ServerOption.Instance.AcquiesceInServer();
    }

    public void Close()
    {
        if (m_data != null && m_data.Count > 0)
        {
            m_data.Clear();
        }
        m_data = null;
    }

    public ServerInfo GetServerByNo(int no)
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

    IEnumerator LoadStartupParams()
    {
        ServiceInfo.SetDefault();
        string pathName = ResourceManager.GetLocalFullPath("Server.xml");
        WWW serverWWW = new WWW(pathName);
        yield return serverWWW;
        if (serverWWW.error == null)
        {
            mText = serverWWW.text;
            Open();
        }
    }
}
