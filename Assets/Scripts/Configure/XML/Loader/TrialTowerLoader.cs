using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class TrialTowerLoader : XMLBaseProcessor
{
    private static Dictionary<int, TrialTowerXMLInfo> m_TrialTower;
    public override void Open()
    {
        m_TrialTower=new Dictionary<int,TrialTowerXMLInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("TrialTower");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("TrialTower");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlAttribute xab in root.Attributes)
            {
                switch (xab.Name)
                {
                    case "RefreshTime":
                        RefreshTime = (xab.Value).ToString();
                        break;
                    case "SweepTime":
                        SweepTime = int.Parse(xab.Value);
                        break;
                    case "CourageIcon1":
                        CourageIcon1 = (xab.Value).ToString();
                        break;
                    case "CourageText1":
                        CourageText1 = (xab.Value).ToString();
                        break;     
                    case "CourageIcon2":
                        CourageIcon2 = (xab.Value).ToString();
                        break;
                    case "CourageText2":
                        CourageText2 = (xab.Value).ToString();
                        break;     
                    case "CourageIcon3":
                        CourageIcon3 = (xab.Value).ToString();
                        break;
                    case "CourageText3":
                        CourageText3 = (xab.Value).ToString();
                        break;
                    case "FaithIcon1":
                        FaithIcon1 = (xab.Value).ToString();
                        break;
                    case "FaithText1":
                        FaithText1 = (xab.Value).ToString();
                        break;
                    case "FaithIcon2":
                        FaithIcon2 = (xab.Value).ToString();
                        break;
                    case "FaithText2":
                        FaithText2 = (xab.Value).ToString();
                        break;
                    case "FaithIcon3":
                        FaithIcon3 = (xab.Value).ToString();
                        break;
                    case "FaithText3":
                        FaithText3 = (xab.Value).ToString();
                        break;     
                    default: 
                        break;
                }
            }

            foreach (XmlNode nodeTrial in list)
            {
                XmlElement elementTrial = (XmlElement)nodeTrial;
                TrialTowerXMLInfo trialTowerXMLInfo = new TrialTowerXMLInfo();
                trialTowerXMLInfo.No = Convert.ToInt32(elementTrial.GetAttribute("No"));
                trialTowerXMLInfo.Name = elementTrial.GetAttribute("Name");
                trialTowerXMLInfo.Type = Convert.ToInt32(elementTrial.GetAttribute("Type"));
                trialTowerXMLInfo.NextFloor = Convert.ToInt32(elementTrial.GetAttribute("NextFloor"));
                trialTowerXMLInfo.FightNo = Convert.ToInt32(elementTrial.GetAttribute("FightNo"));
                trialTowerXMLInfo.TargetImg = elementTrial.GetAttribute("TargetImg");
                trialTowerXMLInfo.TargetName = elementTrial.GetAttribute("TargetName");
                trialTowerXMLInfo.BossImg = elementTrial.GetAttribute("BossImg");
                trialTowerXMLInfo.BossName = elementTrial.GetAttribute("BossName");
                trialTowerXMLInfo.BossDes = elementTrial.GetAttribute("BossDes");
                trialTowerXMLInfo.DropDes = elementTrial.GetAttribute("DropDes");
                if (m_TrialTower.ContainsKey(trialTowerXMLInfo.No))
                    m_TrialTower.Remove(trialTowerXMLInfo.No);
                m_TrialTower.Add(trialTowerXMLInfo.No, trialTowerXMLInfo);
            }
        }
    }

    public override void Close()
    {
        if (m_TrialTower != null && m_TrialTower.Count > 0)
        {
            m_TrialTower.Clear();
        }
        m_TrialTower = null;
    }

    public TrialTowerXMLInfo GetTrialTowerByNo(int no)
    {
        if (m_TrialTower.ContainsKey(no))
        {
            return m_TrialTower[no];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + no);
            return null;
        }
    }

    string refreshTime;
    public string RefreshTime
    {
        set
        {
            refreshTime = value;
        }
        get
        {
            return refreshTime;
        }
    }

    int sweepTime;
    public int SweepTime
    {
        set
        {
            sweepTime = value;
        }
        get
        {
            return sweepTime;
        }
    }

    string courageIcon1;
    public string CourageIcon1
    {
        set
        {
            courageIcon1 = value;
        }
        get
        {
            return courageIcon1;
        }
    }

    string courageText1;
    public string CourageText1
    {
        set
        {
            courageText1 = value;
        }
        get
        {
            return courageText1;
        }
    }

    string courageIcon2;
    public string CourageIcon2
    {
        set
        {
            courageIcon2 = value;
        }
        get
        {
            return courageIcon2;
        }
    }

    string courageText2;
    public string CourageText2
    {
        set
        {
            courageText2 = value;
        }
        get
        {
            return courageText2;
        }
    }

    string courageIcon3;
    public string CourageIcon3
    {
        set
        {
            courageIcon3 = value;
        }
        get
        {
            return courageIcon3;
        }
    }

    string courageText3;
    public string CourageText3
    {
        set
        {
            courageText3 = value;
        }
        get
        {
            return courageText3;
        }
    }

    string faithIcon1;
    public string FaithIcon1
    {
        set
        {
            faithIcon1 = value;
        }
        get
        {
            return faithIcon1;
        }
    }

    string faithText1;
    public string FaithText1
    {
        set
        {
            faithText1 = value;
        }
        get
        {
            return faithText1;
        }
    }

    string faithIcon2;
    public string FaithIcon2
    {
        set
        {
            faithIcon2 = value;
        }
        get
        {
            return faithIcon2;
        }
    }

    string faithText2;
    public string FaithText2
    {
        set
        {
            faithText2 = value;
        }
        get
        {
            return faithText2;
        }
    }

    string faithIcon3;
    public string FaithIcon3
    {
        set
        {
            faithIcon3 = value;
        }
        get
        {
            return faithIcon3;
        }
    }

    string faithText3;
    public string FaithText3
    {
        set
        {
            faithText3 = value;
        }
        get
        {
            return faithText3;
        }
    }
}
