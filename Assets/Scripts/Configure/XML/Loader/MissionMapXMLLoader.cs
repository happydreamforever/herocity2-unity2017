using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class MissionMapXMLLoader : XMLBaseProcessor {

    private string normalLvIcon; //普通关卡图标
    private string advancedLvIcon; //精英关卡图标

    Dictionary<int, MissionMapXMLInfo> m_data;
    Dictionary<int, int> hardModelMapIds;

    public Dictionary<int, MissionMapXMLInfo> Datas
    {
        get { return m_data; }
    }

    public override void Open()
    {
        m_data = new Dictionary<int, MissionMapXMLInfo>();
        hardModelMapIds = new Dictionary<int, int>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("MissionMap");
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode("MissionMap");

            foreach (XmlAttribute xab in root.Attributes)
            {
                switch (xab.Name)
                {
                    case "OpenState1": normalLvIcon = xab.Value; break;
                    case "OpenState2": advancedLvIcon = xab.Value; break;

                    default: break;
                }
            }
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;

                MissionMapXMLInfo info = new MissionMapXMLInfo();
                XmlNodeList wipeList = node.ChildNodes;
                List<DropItemEntity> dropItemList = new List<DropItemEntity>();
                if(wipeList != null && wipeList.Count > 0)
                {
                    foreach (XmlNode wipeNode in wipeList)
                    {
                        XmlElement wipeElement = wipeNode as XmlElement;
                        if(wipeElement.HasAttribute("ItemNo"))
                        {
                            DropItemEntity dropItem = new DropItemEntity(int.Parse(wipeElement.GetAttribute("ItemNo")), int.Parse(wipeElement.GetAttribute("ItemNum")));
                            dropItemList.Add(dropItem);
                        }
                    }
                }
                info.FixedList = dropItemList;
                int no;
                if (int.TryParse(element.GetAttribute("No"), out no))
                {
                    info.No = no;
                }

                info.Name = element.GetAttribute("Name");

                int areaMapsNo;
                if (int.TryParse(element.GetAttribute("AreaMapsNo"), out areaMapsNo))
                {
                    info.AreaMapsNo = areaMapsNo;
                }

                int previous;
                if (int.TryParse(element.GetAttribute("Previous"), out previous))
                {
                    info.Previous = previous;
                }

                int next;
                if (int.TryParse(element.GetAttribute("Next"), out next))
                {
                    info.Next = next;
                }

                int hardModelNo;
                if(int.TryParse(element.GetAttribute("HardModelNo"), out hardModelNo))
                {
                    info.HardModelNo = hardModelNo;
                    if (!hardModelMapIds.ContainsKey(hardModelNo))
                        hardModelMapIds.Add(hardModelNo, info.No);
                }
                
                int x;
                if (int.TryParse(element.GetAttribute("PositionX"), out x))
                {
                    info.X = x;
                }

                int y;
                if (int.TryParse(element.GetAttribute("PositionY"), out y))
                {
                    info.Y = y;
                }

                int missionLv;
                //if (int.TryParse(element.GetAttribute("MissionLv"), out missionLv))
                //{
                    info.MissionLv = element.GetAttribute("MissionLv");
                //}

                info.MapData = element.GetAttribute("MapXML");

                info.MapText = element.GetAttribute("MapText");

                int intValue;
                if (int.TryParse(element.GetAttribute("Gold1"), out intValue))
                {
                    info.GoldCostNormal = intValue;
                }
                if (int.TryParse(element.GetAttribute("Gold2"), out intValue))
                {
                    info.GoldCostHard = intValue;
                }
                if (int.TryParse(element.GetAttribute("Wood1"), out intValue))
                {
                    info.WoodCostNormal = intValue;
                }
                if (int.TryParse(element.GetAttribute("Wood2"), out intValue))
                {
                    info.WoodCostHard = intValue;
                }
                if (int.TryParse(element.GetAttribute("Rock1"), out intValue))
                {
                    info.RockCostNormal = intValue;
                }
                if (int.TryParse(element.GetAttribute("Rock2"), out intValue))
                {
                    info.RockCostHard = intValue;
                }
                if (int.TryParse(element.GetAttribute("Crystal1"), out intValue))
                {
                    info.CrystalCostNormal = intValue;
                }
                if (int.TryParse(element.GetAttribute("Crystal2"), out intValue))
                {
                    info.CrystalCostHard = intValue;
                }

                List<DropItemEntity> fixedDropList = new List<DropItemEntity>();
                List<DropItemEntity> hardDropList = new List<DropItemEntity>();
                foreach (XmlNode dropNode in element.ChildNodes)
                {
                    XmlElement dropElement = dropNode as XmlElement;
                    DropItemEntity entity = new DropItemEntity();

                    int dropItemNo = int.Parse(dropElement.GetAttribute("RewardItemNo"));
                    //if (int.TryParse(element.GetAttribute("PositionY"), out dropItemNo))
                    {
                        entity.DropItemNo = dropItemNo;
                    }

                    int dropItemNum = int.Parse(dropElement.GetAttribute("RewardNum"));
                    //if (int.TryParse(element.GetAttribute("PositionY"), out dropItemNum))
                    {
                        entity.DropItemNum = dropItemNum;
                    }
                    int model = -1;
                    if (int.TryParse(dropElement.GetAttribute("MissionType"), out model))
                    {
                        switch (model)
                        {
                            case 0:
                                fixedDropList.Add(entity);
                                break;
                            case 1:
                                hardDropList.Add(entity);
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        fixedDropList.Add(entity);
                    }
                }
                info.FixedList = fixedDropList;
                
                m_data.Add(no, info);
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
    /// 关卡类型
    /// </summary>
    /// <param name="levelType">1-普通关卡 2-精英关卡</param>
    /// <returns></returns>
    public string GetLevelIcon(int levelType)
    {
        return levelType == 1 ? normalLvIcon : advancedLvIcon;
    }

    /// <summary>
    /// 根据三级地图ID获取所有关卡
    /// </summary>
    /// <param name="placeAreaNo">三级地图ID</param>
    /// <returns></returns>
    public List<MissionMapXMLInfo> GetMissionByAreaMapNo(int areaMapNo)
    {
        List<MissionMapXMLInfo> list = new List<MissionMapXMLInfo>();
        foreach (KeyValuePair<int, MissionMapXMLInfo> entry in m_data)
        {
            if (entry.Value.AreaMapsNo == areaMapNo)
                list.Add(entry.Value);
        }
        return list;
    }

    /// <summary>
    /// 获取关卡信息
    /// </summary>
    /// <param name="no">关卡ID</param>
    /// <returns></returns>
    public MissionMapXMLInfo GetMissionMapInfo(int no)
    {
        return m_data.ContainsKey(no) ? m_data[no] : (hardModelMapIds.ContainsKey(no) ? m_data[hardModelMapIds[no]] : null);
    }

    public bool IsHardModel(int no)
    {
        return hardModelMapIds.ContainsKey(no);
    }

    /// <summary>
    /// 根据关卡No获取三级地图xml
    /// </summary>
    /// <param name="missionNo"></param>
    /// <returns></returns>
    public AreaMapsXMLInfo GetAreaMapsXmlInfoByMissionNo(int missionNo)
    {
        MissionMapXMLInfo missionXmlInfo = GetMissionMapInfo(missionNo);
        if (missionXmlInfo != null)
        {
            return XMLManager.AreaMap.GetAreaMapInfo(missionXmlInfo.AreaMapsNo);
        }
        return null;
    }

    /// <summary>
    /// 获取固定掉落列表
    /// </summary>
    /// <param name="missionNo">关卡ID</param>
    /// <returns></returns>
    public List<DropItemEntity> GetFixedDropList(int missionNo)
    {
        return GetMissionMapInfo(missionNo).FixedList;
    }

    /// <summary>
    /// 获取掉落列表(困难模式)
    /// </summary>
    /// <param name="missionNo">关卡ID</param>
    /// <returns></returns>
    public List<DropItemEntity> GetDropListHard(int missionNo)
    {
        return GetMissionMapInfo(missionNo).FixedListHard;
    }

    /// <summary>
    /// 获得单个掉落物品的个数
    /// </summary>
    /// <param name="missionNo"></param>
    /// <param name="itemNo"></param>
    /// <returns></returns>
    public int GetFixedDropItemNum(int missionNo, int itemNo)
    {
        int num = 0;
        if (GetMissionMapInfo(missionNo).FixedList != null && GetMissionMapInfo(missionNo).FixedList.Count > 0)
        {
            foreach (DropItemEntity item in GetMissionMapInfo(missionNo).FixedList)
            {
                if (itemNo == item.DropItemNo)
                {
                    num = item.DropItemNum;
                    break;
                }
            }
        }
        return num;
    }
}
