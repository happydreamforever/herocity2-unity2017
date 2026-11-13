using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class RecruitBuildXmlLoader : XMLBaseProcessor
{

    private static Dictionary<int, RecruitBuildXmlInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, RecruitBuildXmlInfo>();

        XmlDocument xmlDoc = XMLManager.GetXMLContent("RecruitBuild");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("RecruitBuild");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                RecruitBuildXmlInfo info = new RecruitBuildXmlInfo();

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

    public RecruitBuildXmlInfo GetRecruitBuildInfo(int no)
    {
        return m_data.ContainsKey(no) ? m_data[no] : null;
    }
}
