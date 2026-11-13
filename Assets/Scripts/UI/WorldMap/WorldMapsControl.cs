using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class WorldMapsControl : MonoBehaviour {

    public Color EnableMapColor = new Color(0.27f, 0.27f, 0.27f, 1f);
    public const int ItemWidth = 860;

    private GameObject areaParent;//二级地图父类
    private GameObject miniAreaParent;//三级地图父类
    private GameObject prefab;

    private GameObject missionPrefab;
    private bool isAreaParent = false;

    private int currentPage;
    private int maxPage;

    private int miniCurrentPage;
    private int miniMaxPage;

    private Vector3 tempVect;

    private int MaxMissionNo;
    private int MaxAreaNo;
    private int MaxAreaParentNo;
	// Use this for initialization
	void Awake () 
    {
        areaParent = transform.Find("areaMaps").gameObject;
        miniAreaParent = transform.Find("miniArea").gameObject;
        prefab = transform.Find("item").gameObject;
        missionPrefab = transform.Find("missionItem").gameObject;
        UIEventListener.Get(transform.Find("closeBtn").gameObject).onClick += OnButtonClickEvent;
        UIEventListener.Get(transform.Find("rightBtn").gameObject).onClick += OnButtonClickEvent;
        UIEventListener.Get(transform.Find("leftBtn").gameObject).onClick += OnButtonClickEvent;
        UIEventListener.Get(transform.Find("returnBtn").gameObject).onClick += OnButtonClickEvent;
        UIEventListener.Get(transform.Find("miniMap").gameObject).onClick += OnButtonClickEvent;
        UIEventListener.Get(transform.Find("miniMapDa").gameObject).onClick += OnButtonClickEvent;
	}
    /// <summary>
    /// 设置最大的missionMap
    /// </summary>
    /// <param name="maxAreaParentNo">二级地图</param>
    /// <param name="maxAreaNo">三级地图</param>
    /// <param name="maxMissionNo">关卡地图</param>
    public void SetMapData(int maxAreaParentNo, int maxAreaNo, int maxMissionNo)
    {
        MaxMissionNo = maxMissionNo;
        MaxAreaNo = maxAreaNo;
        MaxAreaParentNo = maxAreaParentNo;
        initMaps(0);
    }

    private void OnButtonClickEvent(GameObject go)
    {
        Debug.Log("OnButtonClickEvent:" + go.name);
        switch (go.name)
        {
            case "closeBtn":
                //GUIManager.Instance.RemoveUIView(UIConfig.WorldMapPanel);
                //切换场景
                if (GUISceneConfig.CURRENT_SCENE != UIConfig.GameCityScenes)
                {
                    ChangerSceneParam sceneParam = new ChangerSceneParam();
                    sceneParam.ChangerScene = UIConfig.GameCityScenes;
                    sceneParam.AssetList = GlobalUI.GetCityAsset(RoleInfo.castleStyle);
                    sceneParam.LoadSceneName = "3_GameCity";
                    EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
                }
                else
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.WorldMapPanel);
                }
                break;
            case "rightBtn":
                int temp;
                if (isAreaParent)
                {
                    if (currentPage + 1 > maxPage)
                        temp = maxPage;
                    else
                        temp = currentPage + 1;

                    MoveIndexMap(temp, true);
                }
                else
                {
                    if (miniCurrentPage + 1 > miniMaxPage)
                        temp = miniMaxPage;
                    else
                        temp = miniCurrentPage + 1;
                    MoveIndexMiniMap(temp, true);
                }
                break;
            case "leftBtn":
                int tempLeft;
                if (isAreaParent)
                {
                    if (currentPage - 1 < 0)
                        tempLeft = 0;
                    else
                        tempLeft = currentPage - 1;
                    MoveIndexMap(tempLeft, true);
                }
                else
                {
                    if (miniCurrentPage - 1 < 0)
                        tempLeft = 0;
                    else
                        tempLeft = miniCurrentPage - 1;
                    MoveIndexMiniMap(tempLeft, true);
                }
                break;
            case "returnBtn":
                for (int i = 0; i < miniAreaParent.transform.childCount; i++)
                {
                    Destroy(miniAreaParent.transform.GetChild(i).gameObject);
                }
                //UITools.DestroyGameObjectChild(miniAreaParent);
                for (int i = 0; i < transform.Find("mission").childCount; i++)
                {
                    Destroy(transform.Find("mission").GetChild(i).gameObject);
                }
                //UITools.DestroyGameObjectChild(transform.FindChild("mission").gameObject);
                changeMap(true);
                break;
            case "miniMap":
                transform.Find("miniMapDa").gameObject.SetActive(true);
                break;
            case "miniMapDa":
                transform.Find("miniMapDa").gameObject.SetActive(false);
                break;
            default:
                break;
        }
    }

    private void buttonEnable(bool isEnable)
    {
        transform.Find("leftBtn").gameObject.SetActive(isEnable);
        transform.Find("rightBtn").gameObject.SetActive(isEnable);
    }

    private void changeMap(bool isShowArea)
    {
        if (isShowArea)
        {
            areaParent.SetActive(true);
            miniAreaParent.SetActive(false);
            transform.Find("returnBtn").gameObject.SetActive(false);
            transform.Find("closeBtn").gameObject.SetActive(true);
            SetMapName();
        }
        else
        {
            transform.Find("returnBtn").gameObject.SetActive(true);
            transform.Find("closeBtn").gameObject.SetActive(false);
            areaParent.SetActive(false);
            miniAreaParent.SetActive(true);
            SetMiniMapName();
        }
        isAreaParent = isShowArea;
    }

    private void initMaps(int currentMap)
    {
        Dictionary<int, PlaceAreaXMLInfo> dic = XMLManager.PlaceArea.Datas;
        currentPage = currentMap;
        maxPage = dic.Count;
        int idx = 0;
        foreach (PlaceAreaXMLInfo item in dic.Values)
        {
            GameObject child = NGUITools.AddChild(areaParent, prefab);
            child.SetActive(true);
            GameObject drag = child.transform.Find("item").gameObject;
            drag.GetComponent<UIDragObject>().target = areaParent.transform;
            drag.GetComponent<UISprite>().spriteName = item.Image;
            drag.GetComponent<UISprite>().MakePixelPerfect();
            child.name = item.No.ToString();
            if (item.No > MaxAreaParentNo)
            {
                //遮罩第一级地图
                child.transform.Find("lock").gameObject.SetActive(true);
                drag.GetComponent<UISprite>().color = EnableMapColor;
            }
            else
            {
                child.transform.Find("lock").gameObject.SetActive(false);
            }
            child.transform.localPosition = new Vector3(idx * ItemWidth, 0f, -0.1f);
            UIEventListener.Get(drag).onPress += ItemPress;
            UIEventListener.Get(drag).onClick += ItemClick;
            idx++;
        }
        MoveIndexMap(currentMap, false);//移动地图到第几张
        changeMap(true);
    }

    private void moveTarget(Vector3 dest)
    {
        SpringPosition position = SpringPosition.Begin(areaParent, dest, 5f);
    }
    private void ItemClick(GameObject go)
    {
        if (int.Parse(go.transform.parent.gameObject.name) > MaxAreaParentNo)
            return;
        List<AreaMapsXMLInfo> list = XMLManager.AreaMap.GetAreasByPlaceAreaNo(int.Parse(go.transform.parent.gameObject.name));
        if (list != null && list.Count > 0)
        {
            changeMap(false);
            

            miniMaxPage = list.Count;
            miniCurrentPage = 0;
            int idx = 0;
            //生成三级地图
            miniAreaParent.transform.localPosition = new Vector3();
            foreach (AreaMapsXMLInfo item in list)
            {
                GameObject child = NGUITools.AddChild(miniAreaParent, prefab);
                child.SetActive(true);
                GameObject drag = child.transform.Find("item").gameObject;
                drag.GetComponent<UIDragObject>().target = miniAreaParent.transform;
                drag.GetComponent<UISprite>().spriteName = item.Image;
                drag.GetComponent<UISprite>().MakePixelPerfect();
                child.name = item.No.ToString();
                if (item.No > MaxAreaNo)
                {
                    //三级地图的蒙版颜色
                    child.transform.Find("lock").gameObject.SetActive(true);
                    drag.GetComponent<UISprite>().color = EnableMapColor;
                }
                else
                {
                    child.transform.Find("lock").gameObject.SetActive(false);
                }
                child.transform.localPosition = new Vector3(idx * ItemWidth, 0f, -0.1f);
                UIEventListener.Get(drag).onPress += MiniAreaItemPress;
                //UIEventListener.Get(child).onClick += ItemClick;
                idx++;
            }
            miniCurrentPage = 0;
            MoveIndexMiniMap(0, false);//移动三级地图到第一张
        }
    }
    private void OnMissionClick(GameObject go)
    {
        GUIManager.Instance.AddUIView(UIConfig.PveLevelPanel);
        GUIManager.Instance.GetUIView(UIConfig.PveLevelPanel).GetComponent<PveLevelPanelControl>().SetPlanelData(int.Parse(go.name));
    }
    private GameObject tempPressGameObject = null;
    private void MiniAreaItemPress(GameObject go, bool isPress)
    {
        if (isPress)
        {
            buttonEnable(false);
            tempPressGameObject = go;
            tempVect = miniAreaParent.transform.localPosition;
            for (int idx = 0; idx < miniAreaParent.transform.childCount; idx++)
            {
                miniAreaParent.transform.GetChild(idx).gameObject.SetActive(true);
            }
        }
        else
        {
            buttonEnable(true);
            for (int idx = 0; idx < miniAreaParent.transform.childCount; idx++)
            {
                miniAreaParent.transform.GetChild(idx).gameObject.SetActive(false);
            }
            float tempMouseX;
            tempMouseX = miniAreaParent.transform.localPosition.x;
            if (tempMouseX > 0)
            {
                //SpringPosition position = SpringPosition.Begin(miniAreaParent, new Vector3(), 5f);
                MoveIndexMiniMapTarget(new Vector3());
                miniCurrentPage = 0;
                miniAreaParent.transform.GetChild(0).gameObject.SetActive(true);
                return;
            }
            int round = (int)Mathf.Abs(Mathf.Round(tempMouseX / ItemWidth));
            if (round > miniMaxPage - 1)
            {
                round = miniMaxPage - 1;
            }
            if (round * ItemWidth * -1 <= 0)
            {
                SpringPosition position = SpringPosition.Begin(miniAreaParent, new Vector3(round * ItemWidth * -1, 0f, -0.1f), 5f);
                MoveIndexMiniMapTarget(new Vector3(round * ItemWidth * -1, 0f, -0.1f));
                miniAreaParent.transform.GetChild(round).gameObject.SetActive(true);
                miniCurrentPage = round;
            }
            else
            {
                //SpringPosition position = SpringPosition.Begin(miniAreaParent, new Vector3(tempVect.x, 0f, -0.1f), 5f);
                MoveIndexMiniMapTarget(new Vector3(tempVect.x, 0f, -0.1f));
                go.SetActive(true);
            }
            SetMiniMapName();
        }
    }
    public void MoveIndexMiniMap(int idx, bool isMove)
    {
        if (idx > miniMaxPage - 1)
            return;
        for (int i = 0; i < miniAreaParent.transform.childCount; i++)
        {
            miniAreaParent.transform.GetChild(i).gameObject.SetActive(false);    
        }
        if (isMove)
        {
            MoveIndexMiniMapTarget(new Vector3(idx * ItemWidth * -1, 0f, -0.1f));
            //SpringPosition position = SpringPosition.Begin(miniAreaParent, new Vector3(idx * ItemWidth * -1, 0f, -0.1f), 5f);
        }
        else
        {
            miniAreaParent.transform.localPosition = new Vector3(idx * ItemWidth * -1, 0f, -0.1f);
            MoveIndexMiniMapTarget(new Vector3(idx * ItemWidth * -1, 0f, -0.1f));
        }
        miniCurrentPage = idx;
        miniAreaParent.transform.GetChild(miniCurrentPage).gameObject.SetActive(true);
        SetMiniMapName();
    }
    private void MoveIndexMiniMapTarget(Vector3 dest)
    {
        SpringPosition position = SpringPosition.Begin(miniAreaParent, dest, 5f);
    }
    private void ItemPress(GameObject go, bool isPress)
    {
        if (isPress)
        {
            buttonEnable(false);
            tempVect = areaParent.transform.localPosition;
        }
        else if (!isPress)
        {
            buttonEnable(true);
            float tempMouseX;
            tempMouseX = areaParent.transform.localPosition.x;
            if (tempMouseX > 0)
            {
                currentPage = 0;
                moveTarget(new Vector3());
                return;
            }
            int round = (int)Mathf.Abs(Mathf.Round(tempMouseX / ItemWidth));
            if (round > maxPage - 1)
            {
                round = maxPage - 1;
            }
            if (round * ItemWidth * -1 <= 0)
            {
                moveTarget(new Vector3(round * ItemWidth * -1, 0f, -0.1f));
                currentPage = round;
            }
            else
            {
                moveTarget(new Vector3(tempVect.x, 0f, -0.1f));
            }
            SetMapName();
        }
    }
    public void MoveIndexMap(int idx, bool isMove)
    {
        if (idx > maxPage - 1)
            return;
        if (isMove)
            moveTarget(new Vector3(idx * ItemWidth * -1, 0f, -0.1f));
        else
            areaParent.transform.localPosition = new Vector3(idx * ItemWidth * -1, 0f, -0.1f);
        currentPage = idx;
        SetMapName();
    }

    private void SetMapName()
    {
        if (areaParent.transform.childCount - 1 >= currentPage)
        {
            int no = int.Parse(areaParent.transform.GetChild(currentPage).gameObject.name);
            PlaceAreaXMLInfo info = XMLManager.PlaceArea.GetWroldAreaInfo(no);
            transform.Find("leftBtn").gameObject.SetActive(true);
            transform.Find("rightBtn").gameObject.SetActive(true);
            if (currentPage == 0)
            {
                transform.Find("leftBtn").gameObject.SetActive(false);
            }
            else if (currentPage == areaParent.transform.childCount - 1)
            {
                transform.Find("rightBtn").gameObject.SetActive(false);
            }

            if (info != null)
                transform.Find("title/Label").GetComponent<UILabel>().text = info.Name;
        }
    }
    private void SetMiniMapName()
    {
        if (miniAreaParent.transform.childCount - 1 >= miniCurrentPage)
        {
            //miniAreaParent.transform.GetChild(miniCurrentPage).gameObject.SetActive(true);
            int no = int.Parse(miniAreaParent.transform.GetChild(miniCurrentPage).gameObject.name);
            AreaMapsXMLInfo info = XMLManager.AreaMap.GetAreaMapInfo(no);
            if(info != null)
                transform.Find("title/Label").GetComponent<UILabel>().text = info.Name;
            for (int i = 0; i < transform.Find("mission").childCount; i++)
            {
                Destroy(transform.Find("mission").GetChild(i).gameObject);
            }
            transform.Find("leftBtn").gameObject.SetActive(true);
            transform.Find("rightBtn").gameObject.SetActive(true);
            if (miniCurrentPage == 0)
            {
                transform.Find("leftBtn").gameObject.SetActive(false);
            }
            else if (miniCurrentPage == miniAreaParent.transform.childCount - 1)
            {
                transform.Find("rightBtn").gameObject.SetActive(false);
            }
            //UITools.DestroyGameObjectChild(transform.FindChild("mission").gameObject);
            GameObject parent = miniAreaParent.transform.GetChild(miniCurrentPage).gameObject;
            for (int idx = 0; idx < parent.transform.childCount; idx++)
            {
                GameObject child = parent.transform.GetChild(idx).gameObject;
                if (child.name != "item" && child.name != "lock")
                    NGUITools.Destroy(child);
            }
            //UITools.DestroyGameObjectChild(parent, "item");
            //图标的图集要跟地图图集放一块
            if (XMLManager.MissionMap.GetMissionByAreaMapNo(info.No) != null)
            {
                MissionMapXMLLoader missionXmlLoader = XMLManager.MissionMap;
                //List<MissionMapXMLInfo> listMission = XMLManager.MissionMap.GetMissionByAreaMapNo(info.No);
                FightLevelModel fightLevelMode = ModelManager.GetModel<FightLevelModel>();
                foreach (MissionMapXMLInfo infoMission in missionXmlLoader.GetMissionByAreaMapNo(info.No))
                {
                    
                    MissionPointInfo missionInfo = fightLevelMode.GetMissionBean(infoMission.No);

                    UISprite levelFlagSprite = missionPrefab.GetComponent<UISprite>();
                    GameObject flagPrefab;

                    //if (missionInfo == null || fightLevelMode.CurrPassToLevelNo < infoMission.No) //未开启关卡,不做处理
                    //{
                    //    continue;
                    //}
                    //else if (infoMission.MissionLv == 1) // 普通关卡
                    //{
                    //    levelFlagSprite.spriteName = missionXmlLoader.GetLevelIcon(infoMission.MissionLv);
                    //}
                    //else //精英关卡
                    //{
                    //    levelFlagSprite.spriteName = missionXmlLoader.GetLevelIcon(infoMission.MissionLv);
                    //}
                    //else if (fightLevelMode.CurrPassToLevelNo == infoMission.No) //当前关卡
                    //{
                    //    flagPrefab = missionPrefab;
                    //}
                    //else //已通关关卡
                    //{
                    //    flagPrefab = missionPrefab;
                    //}

                    GameObject mission = NGUITools.AddChild(parent, missionPrefab);
                    mission.name = infoMission.No.ToString();
                    mission.SetActive(true);
                    mission.GetComponent<UISprite>().MakePixelPerfect();

                    UIEventListener.Get(mission).onClick += OnMissionClick;
                    mission.transform.localPosition = new Vector3((float)infoMission.X, (float)infoMission.Y, -0.5f);

                    //if (MaxMissionNo >= info.No)
                    //{
                    //    //GameObject mission = NGUITools.AddChild(transform.FindChild("mission").gameObject, missionPrefab);
                    //    GameObject mission = NGUITools.AddChild(parent, missionPrefab);
                    //    mission.name = infoMission.No.ToString();
                    //    mission.SetActive(true);
                    //    mission.GetComponent<UISprite>().MakePixelPerfect();
                    //    if (infoMission.No > MaxMissionNo)
                    //    {
                    //        //按钮的颜色
                    //        mission.GetComponent<UISprite>().color = EnableMapColor;
                    //    }
                    //    UIEventListener.Get(mission).onClick += OnMissionClick;
                    //    mission.transform.localPosition = new Vector3((float)infoMission.X, (float)infoMission.Y, -0.5f);
                    //}
                }
            }
        }
    }

    /// <summary>
    /// 在初始化地图后直接跳转到指定关卡的三级地图处，TODO后期需对关卡再添加高亮显示,运兄靠你了
    /// </summary>
    /// <param name="missionNo">关卡ID，非任务ID</param>
    public void SkipToLevelMap(int missionNo)
    {
        MissionMapXMLInfo missionXmlInfo = XMLManager.MissionMap.GetMissionMapInfo(missionNo);
        int areaMapNo = missionXmlInfo.AreaMapsNo;
        AreaMapsXMLInfo areaXmlInfo = XMLManager.AreaMap.GetAreaMapInfo(missionXmlInfo.AreaMapsNo);
        int placeMapNo = areaXmlInfo.PlaceAreaNo;
        if (!isAreaParent)
        {
            OnButtonClickEvent(transform.Find("returnBtn").gameObject);
        }
        GameObject go = null;
        for (int i = 0; i < areaParent.transform.childCount; i++)
        {
            go = areaParent.transform.GetChild(i).gameObject;
            if (go.name == placeMapNo.ToString())
            {
                if (i > MaxAreaParentNo)
                {
                    Debug.Log("sorry,your level is too low!");
                    return;
                }
                MoveIndexMap(i, false);
                ItemClick(go.transform.Find("item").gameObject);
                for (int j = 0; j < miniAreaParent.transform.childCount; j++)
                {
                    go = miniAreaParent.transform.GetChild(j).gameObject;
                    if (go.name == areaMapNo.ToString())
                    {
                        if (j > MaxAreaNo)
                        {
                            Debug.Log("sorry,your level is too low!");
                            return;
                        }
                        MoveIndexMiniMap(j, false);
                        break;
                    }
                }
                break;
            }
        }
    }
}
