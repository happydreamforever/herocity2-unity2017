using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class RandomNameLoader : XMLBaseProcessor
{
    private static Dictionary<string, string> m_dataFamilyName;

    private static Dictionary<string, string> m_dataFemaleFirstName;

    private static Dictionary<string, string> m_dataMaleFirstName;

    public override void Open()
    {
        m_dataFamilyName = new Dictionary<string, string>();
        m_dataFemaleFirstName = new Dictionary<string, string>();
        m_dataMaleFirstName = new Dictionary<string, string>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("RandomName");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("RandomName");


            XmlNode rootFamilyName = root.ChildNodes[0];
            XmlNodeList list = rootFamilyName.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                m_dataFamilyName.Add(element.GetAttribute("id"), element.GetAttribute("Text"));
            }

            XmlNode rootFemale = root.ChildNodes[1];
            XmlNodeList listFemale = rootFemale.ChildNodes;
            foreach (XmlNode nodeFemale in listFemale)
            {
                XmlElement element = nodeFemale as XmlElement;
                m_dataFemaleFirstName.Add(element.GetAttribute("id"), element.GetAttribute("Text"));
            }

            XmlNode rootMale = root.ChildNodes[2];
            XmlNodeList listMale = rootMale.ChildNodes;
            foreach (XmlNode nodeMale in listMale)
            {
                XmlElement element = nodeMale as XmlElement;
                m_dataMaleFirstName.Add(element.GetAttribute("id"), element.GetAttribute("Text"));
            }
        }
    }

    public override void Close()
    {
        if (m_dataFamilyName != null)
            m_dataFamilyName.Clear();
        if (m_dataFemaleFirstName != null)
            m_dataFemaleFirstName.Clear();
        if (m_dataMaleFirstName != null)
            m_dataMaleFirstName.Clear();
        m_dataFamilyName = null;
        m_dataFemaleFirstName = null;
        m_dataMaleFirstName = null;
    }

    public Dictionary<string, string> GetFamilyName()
    {
        return m_dataFamilyName;
    }
    public Dictionary<string, string> GetFemalFirstName()
    {
        return m_dataFemaleFirstName;
    }
    public Dictionary<string, string> GetMalFirstName()
    {
        return m_dataMaleFirstName;
    }
}
