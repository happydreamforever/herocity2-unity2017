using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class HeroMagicLoader : XMLBaseProcessor
{
    private static Dictionary<int, HeroMagicInfo> m_data;
    public override void Open()
    {
        m_data = new Dictionary<int, HeroMagicInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("HeroMagic");
        XmlNode root = xmlDoc.SelectSingleNode("HeroMagic");
        XmlNodeList list = root.ChildNodes;
        if (xmlDoc != null && list.Count > 0)
        {
            foreach (XmlNode node in list)
            {
                HeroMagicInfo info = new HeroMagicInfo();
                XmlElement element = (XmlElement)node;
                info.No = Convert.ToInt32(element.GetAttribute("No"));
                info.Name = element.GetAttribute("Name");
                info.MagicClass = Convert.ToInt32(element.GetAttribute("MagicClass"));
                info.MagicType = Convert.ToInt32(element.GetAttribute("MagicType"));
                info.MagicSort = Convert.ToInt32(element.GetAttribute("MagicSort"));
                info.AttackType = Convert.ToInt32(element.GetAttribute("AttackType"));
                info.MagicRange = Convert.ToInt32(element.GetAttribute("MagicRange"));
                info.MagicAim = Convert.ToInt32(element.GetAttribute("MagicAim"));
                info.SameMagic = Convert.ToInt32(element.GetAttribute("SameMagic"));
                info.Effect = element.GetAttribute("Effect");
                info.EffectHold = Convert.ToInt32(element.GetAttribute("EffectHold"));
                info.MagicIcon = element.GetAttribute("MagicIcon");
                info.MagicShake = Convert.ToInt32(element.GetAttribute("MagicShake"));
                info.ClickType = Convert.ToInt32(element.GetAttribute("ClickType"));
                info.MagicMusic = element.GetAttribute("MagicMusic");
                info.MagicExplain = element.GetAttribute("MagicExplain");
                info.MagicEffectExplain = element.GetAttribute("MagicEffectExplain");
                if (m_data.ContainsKey(info.No))
                    m_data.Remove(info.No);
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

    /// <summary>
    /// 通过No获取英雄魔法信息
    /// </summary>
    /// <param name="no"></param>
    /// <returns></returns>
    public HeroMagicInfo GetMagicByNo(int no)
    {
        if (m_data.ContainsKey(no))
        {
            return m_data[no];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + no);
            return null;
        }
    }
}
