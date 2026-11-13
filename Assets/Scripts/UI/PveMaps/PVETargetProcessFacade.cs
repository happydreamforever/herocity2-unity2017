using UnityEngine;
using System.Collections;
using System.Text;
using System.Collections.Generic;
/// <summary>
/// 
/// </summary>
public class PVETargetProcessFacade : MonoBehaviour, EventManager.EventProcessInterface
{
    private static PVETargetProcessFacade mInstance;

    private GameObject itemPrefab;//条目
    private GameObject itemParent;//grid
    private List<GameObject> conditionItems = new List<GameObject>();//对应StageClearManager中的clearStates
    //private int now = 0;
    //private int total = 0;

    public static PVETargetProcessFacade GetInstance()
    {
        if (mInstance == null)
        {
            mInstance = Object.FindObjectOfType(typeof(PVETargetProcessFacade)) as PVETargetProcessFacade;
        }
        return mInstance;
    }
    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.SCENE_LOADCOMP_CITY, this);
        mInstance =null;
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.SCENE_LOADCOMP_CITY:
                itemParent.SetActive(false);
                break;
            default:
                break;
        }
    }
    //public static void SetProgress(int now, int total)
    //{
    //    PVETargetProcessFacade mp = GetInstance();
    //    if (mp != null)
    //    {
    //        mp.Init();
    //        mp.now = now;
    //        mp.total = total;
    //        StringBuilder sb = new StringBuilder();
    //        //sb.AppendFormat("{0}{1}{2}/{3}{4}", now == total ? "[00FF00]" : "", descPrefix, now, total, now == total ? "[-]" : "");
    //        //mp.mLabel.text = sb.ToString();
    //    }
    //}

    //public static void ImproveProgress(int value = 1)
    //{
    //    PVETargetProcessFacade mp = GetInstance();
    //    if (mp != null)
    //    {
    //        if (mp.total <= mp.now)
    //            return;
    //        mp.Init();
    //        mp.now++;
    //        StringBuilder sb = new StringBuilder();
    //        //sb.AppendFormat("{0}{1}{2}/{3}{4}", mp.now == mp.total ? "[00FF00]" : "", descPrefix, mp.now, mp.total, mp.now == mp.total ? "[-]" : "");
    //        //mp.mLabel.text = sb.ToString();
    //    }
    //}

    private void Init()
    {
        if (itemPrefab == null)
        {
            itemPrefab = transform.Find("Item").gameObject;
        }
        if (itemParent == null)
        {
            itemParent = transform.Find("Grid").gameObject;
        }
        while (itemParent.transform.childCount > 0)
        {
            NGUITools.Destroy(itemParent.transform.GetChild(0).gameObject);
        }
        conditionItems.Clear();
    }

    public void InitShowConditions()
    {
        Init();
        if (!itemParent.activeSelf)
            itemParent.SetActive(true);
        List<StageClearState> scsList = StageClearManager.GetInstance().ClearStates;
        Debug.Log("ClearStates~~~~~scsList.Count =  " + scsList.Count);
        foreach (StageClearState scs in scsList)
        {
            GameObject item = NGUITools.AddChild(itemParent, itemPrefab);
            UILabel textLabel = item.transform.Find("Label").GetComponent<UILabel>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("{0}{1}{2}", scs.IsCleared ? "[00FF00]" : "", scs.Desc, scs.IsCleared ? "[-]" : "");
            textLabel.text = sb.ToString();
            Transform bgTransform = item.transform.Find("Sprite");
            Vector3 tmpScale = bgTransform.localScale;
            tmpScale.x = textLabel.relativeSize.x * textLabel.transform.localScale.x;
            bgTransform.localScale = tmpScale;
            item.SetActive(true);
            conditionItems.Add(item);
        }
        if(conditionItems.Count >1)
            itemParent.GetComponent<UIGrid>().Reposition();
    }

    public void UpdateTargetProgress(List<int> occupyBuildings, List<int> destroyMonsterIds, int exploreProgress)
    {
        bool progressChanged = false;
        int index = 0;
        foreach (StageClearState scs in StageClearManager.GetInstance().ClearStates)
        {
            switch (scs.CondType)
            {
                case StageClearConditionInfo.ConditionType.DestroyMonster:
                    if (scs.EventId != 0)
                    {
                        if (destroyMonsterIds.Contains(scs.EventId))
                        {
                            progressChanged = scs.ImproveTo(1);
                        }
                    }
                    else
                    {
                        progressChanged = scs.ImproveTo(destroyMonsterIds.Count);
                    }
                    break;
                case StageClearConditionInfo.ConditionType.OccupyBuilding:
                    if (scs.EventId != 0)
                    {
                        if (occupyBuildings.Contains(scs.EventId))
                        {
                            progressChanged = scs.ImproveTo(1);
                        }
                    }
                    else
                    {
                        if (scs.BuildType == 4)
                        {
                            int resourceBuildNum = 0;
                            MissionMapXMLInfo levelMapXml = XMLManager.MissionMap.GetMissionMapInfo(StageClearManager.GetInstance().StageId);
                            if (levelMapXml == null)
                                return;
                            LandMapData mapData = GameMapCache.getLandMapData(levelMapXml.MapData);
                            if (mapData == null)
                                return;
                            Dictionary<string, MapGoodsInfo> allEvents = mapData.Goods;
                            foreach (int eventId in occupyBuildings)
                            {
                                if (allEvents[eventId.ToString()].eventType == 4)
                                    resourceBuildNum++;
                            }
                            progressChanged = scs.ImproveTo(resourceBuildNum);
                        }
                        else if (scs.BuildType == 5)
                        {
                            int armyBuildNum = 0;
                            MissionMapXMLInfo levelMapXml = XMLManager.MissionMap.GetMissionMapInfo(StageClearManager.GetInstance().StageId);
                            if (levelMapXml == null)
                                return;
                            LandMapData mapData = GameMapCache.getLandMapData(levelMapXml.MapData);
                            if (mapData == null)
                                return;
                            Dictionary<string, MapGoodsInfo> allEvents = mapData.Goods;
                            foreach (int eventId in occupyBuildings)
                            {
                                if (allEvents[eventId.ToString()].eventType == 5)
                                    armyBuildNum++;
                            }
                            progressChanged = scs.ImproveTo(armyBuildNum);
                        }
                        else
                            progressChanged = scs.ImproveTo(occupyBuildings.Count);
                    }
                    break;
                case StageClearConditionInfo.ConditionType.Progress:
                    progressChanged = scs.ImproveTo(exploreProgress);
                    break;
                case StageClearConditionInfo.ConditionType.GetItem:
                    break;
                default:
                    break;
            }
            if (progressChanged)
            {
                UILabel textLabel = conditionItems[index].transform.Find("Label").GetComponent<UILabel>();
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("{0}{1}{2}", scs.IsCleared ? "[00FF00]" : "", scs.Desc, scs.IsCleared ? "[-]" : "");
                textLabel.text = sb.ToString();
            }
            index++;
        }
    }

	// Use this for initialization
	void Start () {
        Init();
        EventManager.RegisterEvent(ObjectEvent.SCENE_LOADCOMP_CITY, this);
	}
}

/// <summary>
/// 过关状态，动态
/// </summary>
public class StageClearState
{
    StageClearConditionInfo.Condition rawCondition;
    private int totalNeed;
    private int nowNum;
    public StageClearState(StageClearConditionInfo.Condition condition, int nowNum)
    {
        this.rawCondition = condition;
        this.totalNeed = this.rawCondition.NeedNum;
        this.nowNum = nowNum;
    }

    public StageClearConditionInfo.ConditionType CondType
    {
        get
        {
            return rawCondition.ConditionType;
        }
    }

    public int BuildType
    {
        get
        {
            return rawCondition.BuildType;
        }
    }

    public int EventId
    {
        get 
        {
            return rawCondition.EventId;
        }
    }
    public bool IsCleared
    {
        get
        {
            return nowNum >= totalNeed ? true : false;
        }
    }
    public void ImproveProgress(int value = 1)
    {
        this.nowNum += value;
    }
    /// <summary>
    /// 和前一次相比进度是否改变
    /// </summary>
    /// <param name="value"></param>
    /// <returns>和前一次相比进度是否改变</returns>
    public bool ImproveTo(int value)
    {
        bool didChanged = false;
        if (this.nowNum != value)
            didChanged = true;
        this.nowNum = value;
        return didChanged;
    }

    public string Desc
    {
        get
        {
            StringBuilder sb = new StringBuilder();
            if (this.rawCondition.ConditionType == StageClearConditionInfo.ConditionType.Progress)
            {
                sb.Append(this.rawCondition.Desc);
                sb.Append("  ");
                sb.Append(this.rawCondition.NeedNum);
                sb.Append("%");
            }
            else
            {
                sb.Append(this.rawCondition.Desc);
                sb.Append("  ");
                sb.Append(this.nowNum);
                sb.Append("/");
                sb.Append(this.totalNeed);
            }
            return sb.ToString();
        }
    }
}
/// <summary>
/// 由于过关条件可能有多个，故需要管理
/// </summary>
public class StageClearManager
{
    private static StageClearManager mInstance;
    public static StageClearManager GetInstance()
    {
        if(mInstance == null)
            mInstance = new StageClearManager();
        return mInstance;
    }

    private int stageId;
    public int StageId
    {
        get
        {
            return this.stageId;
        }
    }
    private List<StageClearState> clearStates = new List<StageClearState>();

    public List<StageClearState> ClearStates
    {
        get
        {
            return this.clearStates;
        }
    }
    /// <summary>
    /// 每次初始化关卡时进行进度初始化
    /// </summary>
    /// <param name="stageId">关卡id</param>
    /// <param name="eventIds">已占领或消灭的事件点id</param>
    public void Init(int stageId, List<int> occupyBuildings, List<int> destroyMonsterIds, int exploreProgress)
    {
        StageClearConditionInfo scci = XMLManager.StageClearCondition.GetStageClearConditionById(stageId);
        this.stageId = stageId;
        clearStates.Clear();
        foreach (StageClearConditionInfo.Condition rawCondition in scci.Conditions)
        {
            switch (rawCondition.ConditionType)
            {
                case StageClearConditionInfo.ConditionType.DestroyMonster:
                    if (rawCondition.EventId != 0)
                    {
                        if (destroyMonsterIds.Contains(rawCondition.EventId))
                        {
                            clearStates.Add(new StageClearState(rawCondition, 1));
                        }
                        else
                            clearStates.Add(new StageClearState(rawCondition, 0));
                    }
                    else
                    {
                        clearStates.Add(new StageClearState(rawCondition, destroyMonsterIds.Count));
                    }
                    break;
                case StageClearConditionInfo.ConditionType.OccupyBuilding:
                    if (rawCondition.EventId != 0)
                    {
                        if (occupyBuildings.Contains(rawCondition.EventId))
                        {
                            clearStates.Add(new StageClearState(rawCondition, 1));
                        }
                        else
                            clearStates.Add(new StageClearState(rawCondition, 0));
                    }
                    else
                    {
                        if (rawCondition.BuildType == 4)
                        {
                            int resourceBuildNum = 0;
                            MissionMapXMLInfo levelMapXml = XMLManager.MissionMap.GetMissionMapInfo(stageId);
                            if (levelMapXml == null)
                                return;
                            LandMapData mapData = GameMapCache.getLandMapData(levelMapXml.MapData);
                            if (mapData == null)
                                return;
                            Dictionary<string, MapGoodsInfo> allEvents = mapData.Goods;
                            foreach (int eventId in occupyBuildings)
                            {
                                if (allEvents[eventId.ToString()].eventType == 4)
                                    resourceBuildNum++;
                            }
                            clearStates.Add(new StageClearState(rawCondition, resourceBuildNum));
                        }
                        else if (rawCondition.BuildType == 5)
                        {
                            int armyBuildNum = 0;
                            MissionMapXMLInfo levelMapXml = XMLManager.MissionMap.GetMissionMapInfo(stageId);
                            if (levelMapXml == null)
                                return;
                            LandMapData mapData = GameMapCache.getLandMapData(levelMapXml.MapData);
                            if (mapData == null)
                                return;
                            Dictionary<string, MapGoodsInfo> allEvents = mapData.Goods;
                            foreach (int eventId in occupyBuildings)
                            {
                                if (allEvents[eventId.ToString()].eventType == 5)
                                    armyBuildNum++;
                            }
                            clearStates.Add(new StageClearState(rawCondition, armyBuildNum));
                        }
                        else
                            clearStates.Add(new StageClearState(rawCondition, occupyBuildings.Count));
                    }
                    break;
                case StageClearConditionInfo.ConditionType.Progress:
                    clearStates.Add(new StageClearState(rawCondition, exploreProgress));
                    break;
                case StageClearConditionInfo.ConditionType.GetItem:
                    clearStates.Add(new StageClearState(rawCondition, 0));
                    break;
                default:
                    break;
            }
        }
    }
}
