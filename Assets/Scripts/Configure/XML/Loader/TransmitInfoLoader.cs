using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class TransmitInfoLoader : XMLBaseProcessor
{
    private static Dictionary<int, TransmitInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, TransmitInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Transmit");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Transmit");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                int transmitX = Convert.ToInt32(element.GetAttribute("TransmitX"));
                int transmitY = Convert.ToInt32(element.GetAttribute("TransmitY"));
                int transLv = Convert.ToInt32(element.GetAttribute("TransLv"));
                int needItemNo = Convert.ToInt32(element.GetAttribute("NeedItemNo"));
                int missionMapNo = Convert.ToInt32(element.GetAttribute("MissionMapNo"));
                TransmitInfo info = new TransmitInfo();
                info.No = no;
                info.Name = name;
                info.TransmitX = transmitX;
                info.TransmitY = transmitY;
                info.TransLv = transLv;
                info.NeedItemNo = needItemNo;
                info.MissionMapNo = missionMapNo;
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, info);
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

    public TransmitInfo GetInfoByNo(int no)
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
