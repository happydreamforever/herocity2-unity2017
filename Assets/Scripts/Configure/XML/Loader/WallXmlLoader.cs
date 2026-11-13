using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class WallXmlLoader : XMLBaseProcessor
{
    private static Dictionary<int, WallXmlInfo> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, WallXmlInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Wall");
        XmlNode root = xmlDoc.SelectSingleNode("Wall");
        XmlNodeList list = root.ChildNodes;
        foreach (XmlNode node in list)
        {
            WallXmlInfo info = new WallXmlInfo();
            XmlElement element = (XmlElement)node;
            info.No = Convert.ToInt32(element.GetAttribute("No"));
            info.Name = element.GetAttribute("Name");
            info.FullState = element.GetAttribute("FullState");
            info.CollapseState = element.GetAttribute("CollapseState");
            if (m_data.ContainsKey(info.No))
                m_data.Remove(info.No);
            m_data.Add(info.No,info);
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

    /// <summary>
    /// 通过No获取被攻打的城墙
    /// </summary>
    /// <param name="no"></param>
    /// <returns></returns>
    public WallXmlInfo GetWallByNo(int no)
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
