using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class WallPointXMLLoader : XMLBaseProcessor
{
    private static Dictionary<int, WallPointXMLInfo> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, WallPointXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("WallPoint");
        XmlNode root = xmlDoc.SelectSingleNode("WallPoint");
        XmlNodeList list = root.ChildNodes;
        foreach (XmlNode node in list)
        {
            WallPointXMLInfo info = new WallPointXMLInfo();
            XmlElement element = (XmlElement)node;
            info.No = Convert.ToInt32(element.GetAttribute("No"));
            info.Name = element.GetAttribute("Name");
            float pointX = 0;
            float.TryParse(element.GetAttribute("PointX"), out pointX);
            info.PointX = pointX;
            float pointY = 0;
            float.TryParse(element.GetAttribute("PointY"), out pointY);
            info.PointY = pointY;
            float pointZ = 0;
            float.TryParse(element.GetAttribute("PointZ"), out pointZ);
            info.PointZ = pointZ;
            if (m_data.ContainsKey(info.No))
                m_data.Remove(info.No);
            m_data.Add(info.No, info);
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
    /// 通过No获取城墙的信息
    /// </summary>
    /// <param name="no"></param>
    /// <returns></returns>
    public WallPointXMLInfo GetWallInfoByNo(int no)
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
