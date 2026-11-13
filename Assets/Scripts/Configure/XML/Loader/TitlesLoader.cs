using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class TitlesLoader : XMLBaseProcessor
{
    Dictionary<int, TitlesInfo> m_data;
	// Use this for initialization
    public override void Open()
    {
        m_data = new Dictionary<int, TitlesInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Titles");
        if (xmlDoc != null)
        {
            XmlNode titleXN = xmlDoc.SelectSingleNode("Titles");
            XmlNodeList list = titleXN.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                TitlesInfo info = new TitlesInfo();
                info.No = int.Parse(element.GetAttribute("No"));
                info.Name = element.GetAttribute("Name");
                info.SkillDescribe = element.GetAttribute("SkillDescribe");
                info.TitleNum1 = int.Parse(element.GetAttribute("TitleNum1"));
                info.TitleNum2 = int.Parse(element.GetAttribute("TitleNum2"));
                info.TitleNum3 = int.Parse(element.GetAttribute("TitleNum3"));
                info.TitleNum4 = int.Parse(element.GetAttribute("TitleNum4"));
                //info.TitleNum5 = int.Parse(element.GetAttribute("TitleNum5"));
                info.TitlesExp = int.Parse(element.GetAttribute("TitlesExp"));
                info.TitlesLv = int.Parse(element.GetAttribute("TitlesLv"));
                info.TitleType1 = int.Parse(element.GetAttribute("TitleType1"));
                info.TitleType2 = int.Parse(element.GetAttribute("TitleType2"));
                info.TitleType3 = int.Parse(element.GetAttribute("TitleType3"));
                info.TitleType4 = int.Parse(element.GetAttribute("TitleType4"));
                //info.TitleType5 = int.Parse(element.GetAttribute("TitleType5"));
                info.TypeDescribe1 = element.GetAttribute("TypeDescribe1");
                info.TypeDescribe2 = element.GetAttribute("TypeDescribe2");
                info.TypeDescribe3 = element.GetAttribute("TypeDescribe3");
                info.TypeDescribe4 = element.GetAttribute("TypeDescribe4");
                info.TitleLimit = int.Parse(element.GetAttribute("TitleLimit"));
                m_data.Add(info.No, info);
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

    public int GetTitleLength()
    {
        return m_data != null ? m_data.Count : 0;
    }

    public TitlesInfo GetTitleInfo(int id)
    {
        return m_data.ContainsKey(id) ? m_data[id] : null;
    }
}
