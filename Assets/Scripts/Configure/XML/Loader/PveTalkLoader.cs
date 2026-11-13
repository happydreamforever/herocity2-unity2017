using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class PveTalkLoader : XMLBaseProcessor
{
    private Dictionary<PveMapTalkInfo, List<PveTalkInfo>> m_data;
    /// <summary>
    /// 根据ID获得对话内容
    /// </summary>
    /// <param name="no"></param>
    /// <returns></returns>
    public List<PveTalkInfo> GetNPCTalkListByNo(int no)
    {
        if (m_data == null)
            return null;
        foreach (PveMapTalkInfo info in m_data.Keys)
        {
            if (info.No==no)
                return m_data[info];
        }
        return null;
    } 
    /// <summary>
    /// 根据id获得触发条件等等信息
    /// </summary>
    /// <param name="no"></param>
    /// <returns></returns>
    public PveMapTalkInfo GetNPCTalkContentByNo(int no)
    {
        if (m_data == null)
            return null;
        foreach (PveMapTalkInfo info in m_data.Keys)
        {
            if (info.No ==no)
                return info;
        }
        return null;
    }
    /// <summary>
    /// 根据地图ID获得触发条件等等信息
    /// </summary>
    /// <param name="mapId"></param>
    /// <returns></returns>
    public PveMapTalkInfo GetNPCTalkContentByMapId(string mapId)
    {
        if (m_data == null)
            return null;
        foreach (PveMapTalkInfo info in m_data.Keys)
        {
            if (info.Map.Equals(mapId))
                return info;
        }
        return null;
    }
    /// <summary>
    /// 根据地图ID获得对话内容
    /// </summary>
    /// <param name="mapId"></param>
    /// <returns></returns>
    public List<PveTalkInfo> GetNPCTalkListByMapId(string mapId)
    {
        if (m_data == null)
            return null;
        foreach (PveMapTalkInfo info in m_data.Keys)
        { 
            if(info.Map.Equals(mapId))
                return m_data[info];
        }
        return null;
    }
    public override void Open()
    {
        m_data = new Dictionary<PveMapTalkInfo, List<PveTalkInfo>>();

        XmlDocument xmlDoc = XMLManager.GetXMLContent("PveTalk");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("PveTalk");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement xe = (XmlElement)node;
                int no = Convert.ToInt32(xe.GetAttribute("No"));
                //string no = xe.GetAttribute("No");
                string name = xe.GetAttribute("Name");
                string map = xe.GetAttribute("Map");
                string triggerType = xe.GetAttribute("TriggerType");
                string triggerID = xe.GetAttribute("TriggerID");
                string tip = xe.GetAttribute("Tip");
                string camera = xe.GetAttribute("Camera");
                string cameraTarget = xe.GetAttribute("CameraTarget");
                PveMapTalkInfo info = new PveMapTalkInfo();
                info.No = no;
                info.Name = name;
                info.Map = map;
                info.TriggerType = triggerType;
                info.TriggerID = triggerID;
                info.Tip = tip;
                info.Camera = camera;
                info.CameraTarget = cameraTarget;
                XmlNodeList root1 = node.ChildNodes;
                List<PveTalkInfo> talkList = new List<PveTalkInfo>();
                foreach (XmlNode node1 in root1)
                { 
                    XmlElement xe1 = (XmlElement)node1;
                    int npc =  Convert.ToInt32(xe1.GetAttribute("Npc"));
                    string talkText = xe1.GetAttribute("Text");
                    PveTalkInfo info1 = new PveTalkInfo();
                    info1.Npc = npc;
                    info1.TalkText = talkText;
                    talkList.Add(info1);
                }

                if (!m_data.ContainsKey(info))
                {
                    m_data.Add(info, talkList);
                }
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
}
