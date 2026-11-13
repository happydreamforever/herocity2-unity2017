using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class AreaMapsXMLLoader : XMLBaseProcessor {

    Dictionary<int, AreaMapsXMLInfo> m_data;

    public Dictionary<int, AreaMapsXMLInfo> Datas
    {
        get { return m_data; }
    }

    public override void Open()
    {
        m_data = new Dictionary<int, AreaMapsXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("AreaMaps");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("AreaMaps");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                AreaMapsXMLInfo info = new AreaMapsXMLInfo();

                int no;
                if (int.TryParse(element.GetAttribute("No"), out no))
                {
                    info.No = no;
                }

                info.Name = element.GetAttribute("Name");
                info.AreaText = element.GetAttribute("AreaText");

                int previous;
                if (int.TryParse(element.GetAttribute("Previous"), out previous))
                {
                    info.Previous = previous;
                }

                int next;
                if (int.TryParse(element.GetAttribute("Next"), out next))
                {
                    info.Next = next;
                }

                info.Image = element.GetAttribute("AreaImage");
                
                int placeAreaNo;
                if (int.TryParse(element.GetAttribute("PlaceAreaNo"), out placeAreaNo))
                {
                    info.PlaceAreaNo = placeAreaNo;
                }

                //Debug.Log(string.Format("AreaMaps.xml====no:{0},Name{1},AreaText:{2},previous:{3},next:{4},Image:{5}, placeAreaNo{6}", info.No, info.Name, info.AreaText, info.Previous, info.Next, info.Image, info.PlaceAreaNo));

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

    /// <summary>
    /// 根据二级地图ID获取所有三级地图列表
    /// </summary>
    /// <param name="placeAreaNo">二级地图ID</param>
    /// <returns></returns>
    public List<AreaMapsXMLInfo> GetAreasByPlaceAreaNo(int placeAreaNo)
    {
        List<AreaMapsXMLInfo> list = new List<AreaMapsXMLInfo>();
        foreach (KeyValuePair<int, AreaMapsXMLInfo> entry in m_data)
        {
            if (entry.Value.PlaceAreaNo == placeAreaNo)
                list.Add(entry.Value);
        }

        return list;
    }

    /// <summary>
    /// 获取三级地图信息
    /// </summary>
    /// <param name="no">三级地图ID</param>
    /// <returns></returns>
    public AreaMapsXMLInfo GetAreaMapInfo(int no)
    {
        return m_data.ContainsKey(no) ? m_data[no] : null;
    }

    /// <summary>
    /// 获取指定区域ID下的所有三级地图
    /// </summary>
    /// <param name="placeAreaNo">区域ID</param>
    /// <returns></returns>
    public List<AreaMapsXMLInfo> GetAllAreaByPlanceNo(int placeAreaNo)
    {
        List<AreaMapsXMLInfo> list = new List<AreaMapsXMLInfo>();
        foreach (AreaMapsXMLInfo info in m_data.Values)
        {
            if (placeAreaNo == info.PlaceAreaNo)
                list.Add(info);
        }
        return list;
    }
}
