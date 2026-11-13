using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class ResourcesBuildLoader : XMLBaseProcessor
{

    private static Dictionary<int, ResourcesBuildXmlInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, ResourcesBuildXmlInfo>();

        XmlDocument xmlDoc = XMLManager.GetXMLContent("ResourcesBuild");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("ResourcesBuild");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                ResourcesBuildXmlInfo info = new ResourcesBuildXmlInfo();

                int no;
                if (int.TryParse(element.GetAttribute("No"), out no))
                {
                    info.No = no;
                }

                info.Name = element.GetAttribute("Name");

                int outPutNo;
                if (int.TryParse(element.GetAttribute("OutPut"), out outPutNo))
                {
                    info.OutPutNo = outPutNo;
                }

                int outNum;
                if (int.TryParse(element.GetAttribute("OutNum"), out outNum))
                {
                    info.OutNum = outNum;
                }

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

    public ResourcesBuildXmlInfo GetResourcesBuildInfo(int no)
    {
        return m_data.ContainsKey(no) ? m_data[no] : null;
    }
}
