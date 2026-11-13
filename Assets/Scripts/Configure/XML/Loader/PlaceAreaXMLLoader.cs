using System;
using System.Collections.Generic;
using System.Xml;

public class PlaceAreaXMLLoader : XMLBaseProcessor {

    private int worldNo;
    private string worldName;
    private string worldDesc;
    private string worldImage;

    private Dictionary<int, PlaceAreaXMLInfo> m_data;
    public Dictionary<int, PlaceAreaXMLInfo> Datas
    {
        get { return m_data; }
    }

    public override void Open()
    {
        m_data = new Dictionary<int, PlaceAreaXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("PlaceArea");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("PlaceArea");
            foreach (XmlAttribute xab in root.Attributes)
            {
                switch (xab.Name)
                {
                    case "No": worldNo = int.Parse(xab.Value); break;
                    case "Name": worldName = xab.Value; break;
                    case "WorldAreaText": worldDesc = xab.Value; break;
                    case "WorldMap": worldImage = xab.Value; break;
                    default: break;
                }
            }
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                PlaceAreaXMLInfo info = new PlaceAreaXMLInfo();

                int no;
                if (int.TryParse(element.GetAttribute("No"), out no))
                {
                    info.No = no;
                }

                info.Name = element.GetAttribute("Name");
                info.AreaText = element.GetAttribute("AreaText");
                info.Image = element.GetAttribute("AreaImage");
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

    public int WorldNo
    {
        get { return worldNo; }
    }
    public string WorldName
    {
        get { return worldName; }
    }
    public string WorldDesc
    {
        get { return worldDesc; }
    }
    public string WorldImage
    {
        get { return worldImage; }
    }

    /// <summary>
    /// 根据No获取区域信息
    /// </summary>
    /// <param name="areaNo">区域No</param>
    /// <returns></returns>
    public PlaceAreaXMLInfo GetWroldAreaInfo(int areaNo)
    {
        return m_data.ContainsKey(areaNo) ? m_data[areaNo] : null;
    }
}
