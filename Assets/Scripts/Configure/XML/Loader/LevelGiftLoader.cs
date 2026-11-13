using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class LevelGiftLoader : XMLBaseProcessor
{
    private static Dictionary<int, LevelGiftInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, LevelGiftInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("TitleGift");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("TitleGift");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");

                int prevTaskId = Convert.ToInt32(element.GetAttribute("ForQuest"));
                int nextTaskId = Convert.ToInt32(element.GetAttribute("GetQuest"));

                LevelGiftInfo levelGift = new LevelGiftInfo();

                int tempItem = 0;
                int tempNum = 0;
                foreach (XmlElement subElement in element.ChildNodes)
                {
                    int.TryParse(subElement.GetAttribute("ItemNo"), out tempItem);
                    int.TryParse(subElement.GetAttribute("ItemNum"), out tempNum);
                    if (tempNum != 0 && tempItem != 0)
                    {
                        levelGift.AddGift(tempItem, tempNum);
                        tempItem = 0;
                        tempNum = 0;
                    }

                }

                levelGift.Id = no;
                levelGift.PrevId = prevTaskId;
                levelGift.NextId = nextTaskId;

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, levelGift);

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

    public LevelGiftInfo GetLevelGiftById(int id)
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

    public List<LevelGiftInfo> GetLevelGifts()
    {
        return new List<LevelGiftInfo>(m_data.Values);
    }
}
