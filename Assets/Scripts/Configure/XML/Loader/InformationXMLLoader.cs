using UnityEngine;
using System.Collections;
using System.Xml;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class InformationXMLLoader : XMLBaseProcessor
{

    public static Dictionary<int, InformationXMLInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, InformationXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Information");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Information");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                InformationXMLInfo info = new InformationXMLInfo();

                string tempNo = element.GetAttribute("No");
                if (tempNo == null || tempNo.Equals(""))
                    continue;

                int no;
                if (int.TryParse(tempNo, out no))
                {
                    info.No = no;
                }

                info.Name = element.GetAttribute("Name");
                info.Format = element.GetAttribute("Format");
                info.Translate = element.GetAttribute("Translate");

                m_data.Add(info.No, info);
            }
        }
    }

    public string GetInfomationName(int infoNo)
    {
            return m_data.ContainsKey(infoNo) ? m_data[infoNo] .Name: null;
    }
		
	public string GetInfomationFormat(int infoNo)
	{
            return m_data.ContainsKey(infoNo) ? m_data[infoNo].Format: null;
	}

    public string GetInfomationTranslate(int infoNo)
    {
        return m_data.ContainsKey(infoNo) ? m_data[infoNo].Translate : null;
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
