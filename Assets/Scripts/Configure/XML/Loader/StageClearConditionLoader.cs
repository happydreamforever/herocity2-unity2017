using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class StageClearConditionLoader : XMLBaseProcessor
{
    private static Dictionary<int, StageClearConditionInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, StageClearConditionInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("MissionConditions");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("MissionConditions");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                int stageClearedReward = Convert.ToInt32(element.GetAttribute("ConditionReward"));
                //string name = element.GetAttribute("Name");

                StageClearConditionInfo stageClearCondition = new StageClearConditionInfo();

                int conType = 0;
                int eventID = 0;
                int needNum = 0;
                int buildType = 0;
                foreach (XmlElement subElement in element.ChildNodes)
                {
                    int.TryParse(subElement.GetAttribute("ConditionType"), out conType);
                    int.TryParse(subElement.GetAttribute("ConditionEventID"), out eventID);
                    int.TryParse(subElement.GetAttribute("NeedNum"), out needNum);
                    int.TryParse(subElement.GetAttribute("BuildType"), out buildType);
                    string desc = subElement.GetAttribute("ConditionText");
                    stageClearCondition.AddCondition(new StageClearConditionInfo.Condition((StageClearConditionInfo.ConditionType)conType, eventID, needNum,buildType, desc));
                }

                stageClearCondition.No = no;
                stageClearCondition.StageClearedReward = stageClearedReward;
                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, stageClearCondition);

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

    public StageClearConditionInfo GetStageClearConditionById(int id)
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
}

