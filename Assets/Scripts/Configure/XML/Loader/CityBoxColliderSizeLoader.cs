using UnityEngine;
using System.Collections;
using System.Xml;
using System.Collections.Generic;

public class CityBoxColliderSizeLoader : XMLBaseProcessor
{
    List<CityBoxColliderSizeInfo> m_data;
    public override void Open()
    {
        m_data = new List<CityBoxColliderSizeInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("CityBoxColliderSize");
        if (xmlDoc != null)
        {
            XmlNode equipXN = xmlDoc.SelectSingleNode("CityBoxColliderSize");
            XmlNodeList list = equipXN.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement xe = (XmlElement)node;
                float width = float.Parse(xe.GetAttribute("width"));
                float height = float.Parse(xe.GetAttribute("height"));
                float value = float.Parse(xe.GetAttribute("value"));
                CityBoxColliderSizeInfo cityinfo = new CityBoxColliderSizeInfo();
                cityinfo.Width = width;
                cityinfo.Height = height;
                cityinfo.BoxSize = value;
                m_data.Add(cityinfo);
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

    public List<CityBoxColliderSizeInfo> GetCitySizeInfo()
    {
        return m_data;
    }
}
