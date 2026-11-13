using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class DailyGiftLoader : XMLBaseProcessor
{
    private static Dictionary<int, DailyGiftInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, DailyGiftInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Spree");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("Spree");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");

                int prevTaskId = Convert.ToInt32(element.GetAttribute("ForQuest"));
                int nextTaskId = Convert.ToInt32(element.GetAttribute("GetQuest"));

                DailyGiftInfo dailyGift = new DailyGiftInfo();

                int tempItem = 0;
                int tempNum = 0;
                foreach (XmlElement subElement in element.ChildNodes)
                {
                    int.TryParse(subElement.GetAttribute("ItemNo"), out tempItem);
                    int.TryParse(subElement.GetAttribute("ItemNum"), out tempNum);
                    if (tempNum != 0 && tempItem != 0)
                    {
                        dailyGift.AddGift(tempItem, tempNum);
                        tempItem = 0;
                        tempNum = 0;
                    }

                }

                dailyGift.Id = no;
                dailyGift.PrevId = prevTaskId;
                dailyGift.NextId = nextTaskId;

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, dailyGift);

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

    public DailyGiftInfo GetDailyGiftById(int id)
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
