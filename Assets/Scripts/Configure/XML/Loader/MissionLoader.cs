using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class MissionLoader : XMLBaseProcessor
{

    private static Dictionary<int, MissionInfo> m_data;
    private static List<MissionInfo> m_begin;
    private bool hasSorted = false;

    public override void Open()
    {
        m_data = new Dictionary<int, MissionInfo>();
        m_begin = new List<MissionInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Task");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Task");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                int line = Convert.ToInt32(element.GetAttribute("Line"));//1主线，2支线
                int minDegree = Convert.ToInt32(element.GetAttribute("MinDegree"));//任务接受爵位要求

                int prevTaskId = Convert.ToInt32(element.GetAttribute("ForQuest"));
                int nextTaskId = Convert.ToInt32(element.GetAttribute("GetQuest"));

                int giveup = Convert.ToInt32(element.GetAttribute("Giveup"));
                int type = Convert.ToInt32(element.GetAttribute("Type"));

                int targetId = Convert.ToInt32(element.GetAttribute("TargetId"));
                int targetNum = Convert.ToInt32(element.GetAttribute("TargetNum"));
                int targetScene = Convert.ToInt32(element.GetAttribute("TargetScene"));

                string request = element.GetAttribute("TargetDes");
                string desc = element.GetAttribute("TaskDes");

                MissionInfo mission = new MissionInfo();

                int tempItem = 0;
                int tempNum = 0;
                foreach (XmlElement subElement in element.ChildNodes)
                {
                    int.TryParse(subElement.GetAttribute("ItemNo"), out tempItem);
                    int.TryParse(subElement.GetAttribute("ItemNum"), out tempNum);
                    if (tempNum != 0 && tempItem != 0)
                    {
                        mission.AddRewardItem(tempItem, tempNum);
                        tempItem = 0;
                        tempNum = 0;
                    }

                }

                //string[] props = new string[6];
                //string[] propsValue = new string[6];
                //int tmpItem = 0;
                //int tmpNum = 0;

                //for (int i = 0; i < 6; i++)
                //{
                //    props[i] = element.GetAttribute("Prop" + (i + 1)).Trim();
                //    propsValue[i] = element.GetAttribute("Value" + (i + 1)).Trim();
                //    if (!String.IsNullOrEmpty(props[i]))
                //    {
                //        int.TryParse(props[i], out tmpItem);
                //        int.TryParse(propsValue[i], out tmpNum);
                //        if (tmpItem != 0 && tmpNum != 0)
                //            mission.AddRewardProp(tmpItem, tmpNum);
                //    }
                //}

                //string[] items = new string[2];
                //string[] itemsNum = new string[2];
                //for (int i = 0; i < 2; i++)
                //{
                //    items[i] = element.GetAttribute("ItemId" + (i + 1)).Trim();
                //    itemsNum[i] = element.GetAttribute("ItemNum" + (i + 1)).Trim();
                //    if (!String.IsNullOrEmpty(items[i]))
                //    {
                //        int.TryParse(items[i], out tmpItem);
                //        int.TryParse(itemsNum[i], out tmpNum);
                //        if (tmpItem != 0 && tmpNum != 0)
                //            mission.AddRewardItem(tmpItem, tmpNum);
                //    }
                //}

                mission.Id = no;
                mission.Name = name;
                mission.Line = line;
                mission.MinDegree = minDegree;
                mission.PrevId = prevTaskId;
                mission.NextId = nextTaskId;
                mission.SetCanGiveUp(giveup);
                mission.Type = type;
                mission.TargetId = targetId;
                mission.TargetNum = targetNum;
                mission.TargetSceneId = targetScene;
                mission.Request = request;
                mission.Desc = desc;

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, mission);
                if (mission.PrevId == 0)
                    m_begin.Add(mission);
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

    public string GetMapContentById(int id)
    {
        string str = UITextConfig.Instance.GetUIText("HeroNull");
        //if (m_data.ContainsKey(id))
        //{
        //    str = m_data[id].Desc;
        //}
        foreach (MissionInfo info in m_data.Values)
        {
            if (info.TargetSceneId == id)
            {
                str = info.Desc;
                break;
            }
        }
        return str;
    }

    public MissionInfo GetTaskById(int id)
    {
        if (m_data.ContainsKey(id))
        {
            return m_data[id];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + id);
            return null;
        }
    }

    public List<MissionInfo> GetAcceptableTask(int prevLevel,int curLevel)
    {
        List<MissionInfo> list = new List<MissionInfo>();
        if (!hasSorted)
            m_begin.Sort(MissionInfo.SortByMinDegree);
        foreach (MissionInfo mi in m_begin)
        {
            //if (mi.MinDegree <= level)
            //    list.Add(mi);
            //else
            //    break;
            if (mi.MinDegree <= prevLevel)
                continue;
            else if (mi.MinDegree <= curLevel)
                list.Add(mi);
            else
                break;
        }
        return list;
    }
}
