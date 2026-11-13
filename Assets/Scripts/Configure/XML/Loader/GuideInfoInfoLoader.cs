using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;
public class GuideInfoInfoLoader : XMLBaseProcessor
{
    public Dictionary<GuideItemInfo, List<GuideInfo>> m_data;
    public override void Open()
    {
        m_data = new Dictionary<GuideItemInfo, List<GuideInfo>>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Guide");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Guide");
            XmlNodeList list = root.ChildNodes;
            if (list != null && list.Count > 0)
            {
                foreach (XmlNode node in list)
                {
                    XmlNodeList listItem = node.ChildNodes;
                    GuideItemInfo item = new GuideItemInfo();
                    string itemNo = ((XmlElement)node).GetAttribute("No");
                    string guideScene = ((XmlElement)node).GetAttribute("GuideScene");
                    string skip = ((XmlElement)node).GetAttribute("Skip");
                    int closePanel = int.Parse(((XmlElement)node).GetAttribute("CloseActivePanel"));
                    item.No = itemNo;
                    item.GuideScene = guideScene;
                    item.GuideSkip = skip;
                    item.CloseActivePanel = closePanel;
                    List<GuideInfo> l = new List<GuideInfo>();
                    if (listItem != null && listItem.Count > 0)
                    {
                        foreach (XmlNode listNode in listItem)
                        {
                            XmlElement element = listNode as XmlElement;
                            string no = element.GetAttribute("No");
                            string type = element.GetAttribute("Type");
                            string objectUrl = element.GetAttribute("ObjectUrl");
                            string speakText = element.GetAttribute("SpeakText");
                            string pictures = element.GetAttribute("Pictures");
                            string eventType = element.GetAttribute("EventType");
                            bool isChild = bool.Parse(element.GetAttribute("IsChild"));
                            string mouseIconPic = element.GetAttribute("MouseIconPic");
                            string mouseIconPos = element.GetAttribute("MouseIconPos");
                            string addUIView = element.GetAttribute("AddUIView");
                            string drag1 = element.GetAttribute("Drag1");
                            bool drag1IsChild = false;
                            if (!element.GetAttribute("DragIsChild").Equals(""))
                                drag1IsChild = bool.Parse(element.GetAttribute("DragIsChild"));
                            string drag2 = element.GetAttribute("Drag2");
                            bool drag2IsChild = false;
                            if (!element.GetAttribute("Drag2IsChild").Equals(""))
                                drag2IsChild = bool.Parse(element.GetAttribute("Drag2IsChild"));
                            string removeUIView = element.GetAttribute("RemoveUIView");
                            string dragEvent = element.GetAttribute("DragEvent");
                            string isCirle = element.GetAttribute("IsCircle");
                            string isFingure = element.GetAttribute("IsFingre");
                            string position = element.GetAttribute("Position");

                            GuideInfo info = new GuideInfo();
                            info.No = no;
                            info.Type = type;
                            info.ObjectUrl = objectUrl;
                            info.SpeakText = speakText;
                            info.Pictures = pictures;
                            info.EventType = eventType;
                            info.IsChild = isChild;
                            info.MouseIconPic = mouseIconPic;
                            info.MouseIconPos = mouseIconPos;
                            info.AddUIView = addUIView;
                            info.Drag1 = drag1;
                            info.DragIsChild = drag1IsChild;
                            info.Drag2 = drag2;
                            info.Drag2IsChild = drag2IsChild;
                            info.RemoveUIView = removeUIView;
                            info.DragEvent = dragEvent;
                            info.IsCircle = isCirle;
                            info.IsFingure = isFingure;
                            info.Position = position;
                            l.Add(info);
                        }
                    }
                    m_data.Add(item, l);
                }
            }
        }
    }

    public GuideItemInfo GetGuideItemInfo(string no)
    {
        if (m_data == null)
            return null;
        foreach (GuideItemInfo info in m_data.Keys)
        {
            if (info.No == no)
            {
                return info;
            }
        }
        return null;
    }
    /// <summary>
    /// 获取所有引导ID.
    /// </summary>
    /// <param name="no"></param>
    /// <param name="sceneName"></param>
    /// <returns></returns>
    public List<GuideInfo> GetGuideInfo(string no, out string sceneName)    
    {      
        sceneName = "";
        if (m_data == null)
            return null;
        foreach (GuideItemInfo info in m_data.Keys)
        {
            if (info.No == no)
            {
                sceneName = info.GuideScene;
                return m_data[info];
            }
        }
        return null;
    }

    public int GetCurrentSkipStep(string no)
    {
        if (m_data == null)
            return 0;
        foreach (GuideItemInfo info in m_data.Keys)
        {
            if (info.No == no)
            {
                return System.Convert.ToInt32(info.GuideSkip);
            }
        }
        return 0;
    }

    public int GetLastGuideNo()
    {
        int tmp = 0;
        foreach (GuideItemInfo info in m_data.Keys)
        {
            if (int.Parse(info.No) > tmp)
                tmp = int.Parse(info.No);
        }
        return tmp;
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
