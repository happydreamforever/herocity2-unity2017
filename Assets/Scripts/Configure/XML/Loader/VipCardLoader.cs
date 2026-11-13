using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class VipCardLoader : XMLBaseProcessor
{
    private static Dictionary<int, VipCardInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<int, VipCardInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("VipCard");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("VipCard");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                int no = Convert.ToInt32(element.GetAttribute("No"));
                string name = element.GetAttribute("Name");
                string icon = element.GetAttribute("IconResource");
                int time = Convert.ToInt32(element.GetAttribute("TimeLiness"));
                int allResourceUp = Convert.ToInt32(element.GetAttribute("AllResourceUp"));
                int addCombat = Convert.ToInt32(element.GetAttribute("AddCombat"));
                int addTrialTower = Convert.ToInt32(element.GetAttribute("AddTrialTower"));
                int addCourageTower = Convert.ToInt32(element.GetAttribute("AddCourageTower"));
                int addAttack = Convert.ToInt32(element.GetAttribute("AddAttack"));
                VipCardInfo vipCard = new VipCardInfo();
                vipCard.No = no;
                vipCard.Name = name;
                vipCard.Icon = icon;
                vipCard.Time = time;
                vipCard.AllResourceUp = allResourceUp;
                vipCard.AddCombat = addCombat;
                vipCard.AddTrialTower = addTrialTower;
                vipCard.AddCourageTower = addCourageTower;
                vipCard.AddAttack = addAttack;

                if (m_data.ContainsKey(no)) m_data.Remove(no);
                m_data.Add(no, vipCard);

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

    public VipCardInfo GetVipCardById(int id)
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
