using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

/// <summary>
///读取碎片信息的xml信息
/// </summary>
public class ChipLoader : XMLBaseProcessor
{
    private static Dictionary<string, ChipInfo> mDic;

    public override void Open() 
    {
        mDic = new Dictionary<string, ChipInfo>();

        try
        {
            XmlDocument xmlDoc = XMLManager.GetXMLContent("Chip");
            
            if(xmlDoc != null)
            {
                XmlNode root = xmlDoc.SelectSingleNode("Chip");
                XmlNodeList mList = root.ChildNodes;
                XmlElement xmlElement = null;
                foreach (XmlNode mNode in root.ChildNodes) 
                {
                    xmlElement = (XmlElement)mNode;

                    Debug.Log(xmlElement.InnerText + "sghlsdghlsdglsghshgl" + xmlDoc.ToString());
                    string no = xmlElement.GetAttribute("No");
                    string name = xmlElement.GetAttribute("Name");
                    string chipId = xmlElement.GetAttribute("ChipId");
                    string chipNum = xmlElement.GetAttribute("ChipNum");
                    string rockID = xmlElement.GetAttribute("RockID");
                    string rockNum = xmlElement.GetAttribute("RockNum");
                    string goldCost = xmlElement.GetAttribute("GoldCost");
                    string woodCost = xmlElement.GetAttribute("WoodCost");
                    string rockCost = xmlElement.GetAttribute("RockCost");
                    string crystalCost = xmlElement.GetAttribute("CrystalCost");
                    
                    ChipInfo info = new ChipInfo();
                    info.No = int.Parse(no);
                    info.Name = name;
                    info.ChipId = chipId;
                    info.ChipNum = int.Parse(chipNum);
                    info.RockID = rockID;
                    info.RockNum = int.Parse(rockNum);
                    info.GoldCost = int.Parse(goldCost);
                    info.WoodCost = int.Parse(woodCost);
                    info.RockCost = int.Parse(rockCost);
                    info.CrystalCost = int.Parse(crystalCost);
                    if (mDic.ContainsKey("chipId"))
                    {
                        mDic.Remove("chipId");
                    }
                    mDic.Add(chipId, info);
                    Debug.Log("==================ld:" + info);
                }
            }
            
        }
        catch(Exception e) 
        {
            Debug.Log(e.Message + "!@!@#@$$#%W#@%@");
        }
    }
    public override void Close()
    {
        if(mDic != null)
        {
            mDic.Clear();
            mDic = null;
        }
        //throw new System.NotImplementedException();
    }

    public ChipInfo GetChiplnfoById(string id) 
    {
        try
        {
            return mDic[id];
        }
        catch
        {
            return null;
        }
    }
}
