using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NewWorldMapControl : MonoBehaviour {

    private GameObject enterMapBtn;//进入按钮
    private GameObject wipeMapBtn;//扫荡按钮

    private GameObject mapPrefab;//
    private GameObject mapParent;
    private UICenterOnChild mapParentChild;
    private GameObject panelGameObject;
    private UIDraggablePanel panel;

    private GameObject leftBtn;//左边按钮
    private GameObject reightBtn;//右边按钮
    private GameObject closeBtn;//关闭按钮
    private UILabel currentMapLabel;//上面的当前的地图名称

    //right
    private UILabel currentMinMapContentLabel;//当前小地图的信息介绍
    private UILabel currentMinMapNameLabel;//当前小地图的名称
    private UILabel currentMinMapProgressLabel;//当前小地图的进度
    private UILabel revenueCrystalLabel;//资源加成
    private UILabel revenueGold;
    private UILabel revenueRock;
    private UILabel revenueWood;

    private int currentMaxMapId = -1;//当前大地图的ID
    private AreaMapsXMLInfo currentMaxInfo = null;//当前大地图的XML信息
    private List<MissionMapXMLInfo> currentMinInfo;//当前小地图信息
    private Dictionary<int, GameObject> currentMinDic;//当前小地图物体数组
    private int currentMinMapId = -1;
    //add model select
    private int model = 0;//0-普通，1-困难
    private BoxCollider hardModelTrigger;
    private GameObject modelOption;
    private UICheckbox easyModel;
    private UICheckbox hardModel;

    private GameObject lockGameObject;
    private GameObject effectGameObject;

    private UILabel goldLabel;
    private UILabel boxLabel;
    private UISprite minMapIcon;
	// Use this for initialization
	void Awake () {
        InitComponent();
        ClealUILabel();
        transform.Find("bgs/Texture").GetComponent<UITexture>().shader = Shader.Find("Unlit/Transparent Colored");
        goldLabel = transform.Find("right/labels/goldLabel").GetComponent<UILabel>();
        boxLabel = transform.Find("right/labels/boxLabel").GetComponent<UILabel>();
        minMapIcon = transform.Find("right/mapIcon/icon").GetComponent<UISprite>();
        //ShowMaxMap(170001, 180008);
	}
    /// <summary>
    /// 开启新关卡
    /// </summary>
    public void OpenNewChapter()
    {
        GameObject newChapter = transform.Find("top/OpenMap").gameObject;
        newChapter.SetActive(true);
        UnityTimer.Start(this, 2f, delegate {
            newChapter.SetActive(false);
        });
    }
    public void SetEnableWipeButton(bool b)
    {
        wipeMapBtn.GetComponent<UIImageButton>().isEnabled = b;
    }
    public void SetEnableEnterButton(bool b)
    {
        enterMapBtn.GetComponent<UIImageButton>().isEnabled = b;
    }

    private void UpdateRewardDesc(int model)
    {
        if (this.model == model)
            return;
        List<DropItemEntity> dropList;
        if (model == 0)
        {
            dropList = XMLManager.MissionMap.GetFixedDropList(currentMinMapId);
        }
        else
        {
            dropList = XMLManager.MissionMap.GetDropListHard(currentMinMapId);
        }
        int mapId = model == 0 ? currentMinMapId : XMLManager.MissionMap.GetMissionMapInfo(currentMinMapId).HardModelNo;
        int boxid = XMLManager.StageClearCondition.GetStageClearConditionById(mapId).StageClearedReward;
        if (boxLabel)
        {
            if (dropList.Count == 1)
            {
                BaseItem itemInfo = XMLManager.Item.GetItemById(dropList[0].DropItemNo);
                if (itemInfo != null)
                {
                    boxLabel.gameObject.SetActive(true);
                    boxLabel.text = itemInfo.ColorName + "  X  " + dropList[0].DropItemNum.ToString();
                }
                else
                {
                    boxLabel.gameObject.SetActive(false);
                }
            }
        }
        if (goldLabel)
        {
            DropInfo dropInfo = XMLManager.DropItemLoad.GetDropInfoById(boxid.ToString());
            BaseItem dropItemInfo = XMLManager.Item.GetItemById(int.Parse(dropInfo.Item1));
            if (dropInfo != null && dropItemInfo != null)
            {
                goldLabel.gameObject.SetActive(true);
                goldLabel.text = dropItemInfo.ColorName + "  X  " + dropInfo.Num1;
            }
            else
            {
                goldLabel.gameObject.SetActive(false);
            }
        }
    }

    private void UpdataMapContent(int mapId)
    {
        foreach (GameObject go in currentMinDic.Values)
        {
            go.transform.Find("bg").GetComponent<UISprite>().spriteName = "hero_guanqia_02";
        }
        currentMinMapId = mapId;
        currentMinDic[mapId].transform.Find("bg").GetComponent<UISprite>().spriteName = "hero_guanqia_03";
        //mapParentChild.centeredObject.transform.FindChild("bg").GetComponent<UISprite>().spriteName = "hero_guanqia_03";
        MissionMapXMLInfo info = XMLManager.MissionMap.GetMissionMapInfo(mapId);

        //currentMinMapContentLabel.text = XMLManager.Mission.GetMapContentById(mapId);
        currentMinMapContentLabel.text = info.MapText;
        currentMinMapNameLabel.text = info.Name;
        EnglishUILayout.FitSingleLine(currentMinMapNameLabel, 270f, 18f);
        SetEnableWipeButton(false);
        SetEnableEnterButton(true);
        lockGameObject.SetActive(false);
        List<DropItemEntity> dropList = XMLManager.MissionMap.GetFixedDropList(currentMinMapId);
        int boxid = XMLManager.StageClearCondition.GetStageClearConditionById(currentMinMapId).StageClearedReward;
        if(boxLabel)
        {
            if (dropList.Count == 1)
            {
                BaseItem itemInfo = XMLManager.Item.GetItemById(dropList[0].DropItemNo);
                if (itemInfo != null)
                {
                    boxLabel.gameObject.SetActive(true);
                    boxLabel.text = itemInfo.ColorName + "  X  " + dropList[0].DropItemNum.ToString();
                }
                else
                {
                    boxLabel.gameObject.SetActive(false);
                }
            }
        }
        if(goldLabel)
        {
            DropInfo dropInfo = XMLManager.DropItemLoad.GetDropInfoById(boxid.ToString());
            BaseItem dropItemInfo = null;
            if (dropInfo != null)
                dropItemInfo = XMLManager.Item.GetItemById(int.Parse(dropInfo.Item1));
            if (dropInfo != null && dropItemInfo != null)
            {
                goldLabel.gameObject.SetActive(true);
                goldLabel.text = dropItemInfo.ColorName + "  X  " + dropInfo.Num1;
            }
            else
            {
                goldLabel.gameObject.SetActive(false);
            }
        }
        if (minMapIcon)
        {
            if (info != null)
            {
                minMapIcon.spriteName = info.MissionLv;
                minMapIcon.transform.localPosition = new Vector3(0, 0, -0.2f);
            }
        }
        //Debug.Log("currentMinMapId = " + currentMinMapId + ", _minMapId = " + _minMapId + ", currentMaxMapId = " + currentMaxMapId + ", _maxMapId" + _maxMapId);
        //是否显示难度选择
        modelOption.SetActive(info.HardModelNo != 0);
        SetEnableWipeButton(passList.Contains(currentMinMapId.ToString()));
        if (model == 1 && !passList.Contains(currentMinMapId.ToString()))
            easyModel.isChecked = true;
        hardModelTrigger.enabled = passList.Contains(currentMinMapId.ToString());
        if (currentMinMapId > _minMapId || currentMaxMapId > _maxMapId)
        {
            //Debug.Log("currentMinMapId > _minMapId || currentMaxMapId > _maxMapId");
            //为开启该关卡
            lockGameObject.SetActive(true);
            currentMinMapProgressLabel.text = "0%";
            SetEnableEnterButton(false);
        }
        else if (currentMinMapId < _minMapId || currentMaxMapId < _maxMapId)
        {
            //Debug.Log("currentMinMapId < _minMapId || currentMaxMapId < _maxMapId");
            ModelManager.GetModel<FightLevelModel>().GetMissionBean(currentMinMapId).Progress = 100;
            //SetEnableWipeButton(true);
            //hardModelTrigger.enabled = true;
            currentMinMapProgressLabel.text = UITextConfig.Instance.GetUIText("NewWorldSucceed");
        }
        else
        {
            //Debug.Log("last else");
            if (_progress < 100)
                currentMinMapProgressLabel.text = _progress.ToString() + "%";
            else
                currentMinMapProgressLabel.text = UITextConfig.Instance.GetUIText("NewWorldSucceed");
            //如果没有下一关卡，即该关卡为最后一关
            //if (info.Next == 0 && _end)
            //    SetEnableWipeButton(true);
        }
        //List<DropItemEntity> dropList = XMLManager.MissionMap.GetFixedDropList(currentMinMapId);
        //GameObject item = transform.FindChild("right/Item").gameObject;
        //GameObject parent = transform.FindChild("right/revenue").gameObject;
        //while (parent.transform.childCount > 0)
        //{
        //    NGUITools.Destroy(parent.transform.GetChild(0).gameObject);
        //}
        //if (dropList != null)
        //{
        //    Vector3 v = new Vector3();
        //    foreach (DropItemEntity entiy in dropList)
        //    {
        //        GameObject child = NGUITools.AddChild(parent, item);
        //        child.SetActive(true);
        //        child.transform.FindChild("Sprite").GetComponent<UISprite>().spriteName = XMLManager.Item.GetItemById(entiy.DropItemNo).IconID;
        //        child.transform.FindChild("Label").GetComponent<UILabel>().text = "    X" + entiy.DropItemNum.ToString();
        //        child.transform.localPosition = v;
        //        if (v.x > 1)
        //        {
        //            v.y -= 40;
        //            v.x = 0;
        //        }
        //        else
        //        {
        //            v.x += 132;
        //        }
        //    }
        //}
        //if (dropList != null && dropList.Count > 0)
        //{
        //    revenueCrystalLabel.text = "X " + XMLManager.MissionMap.GetFixedDropItemNum(currentMinMapId, 104);
        //    revenueGold.text = "X " + XMLManager.MissionMap.GetFixedDropItemNum(currentMinMapId, 101);
        //    revenueRock.text = "X " + XMLManager.MissionMap.GetFixedDropItemNum(currentMinMapId, 103);
        //    revenueWood.text = "X " + XMLManager.MissionMap.GetFixedDropItemNum(currentMinMapId, 102);
        //}
        //else
        //{
        //    revenueCrystalLabel.text = "X 1000";//获得资源暂且设为默认值
        //    revenueGold.text = "X 1000";
        //    revenueRock.text = "X 1000";
        //    revenueWood.text = "X 1000";
        //}
    }
    /// <summary>
    /// 拖拽完成时，启动点击事件
    /// </summary>
    private void OnFinished()
    {
        //int mapId = int.Parse(mapParentChild.centeredObject.name);
        //UpdataMapContent(mapId);
        //mapParentChild.centeredObject.transform.FindChild("bg").GetComponent<UISprite>().spriteName = "hero_guanqia_03";
    }
    private int _maxMapId;
    private int _minMapId;
    private int _progress;
    private bool _end;
    public void SetData(int mapId, int minMapId, int progress, bool end = false)
    {
        _maxMapId = mapId;
        _minMapId = minMapId;
        _progress = progress;
        _end = end;
    }
    private List<string> passList;
    public void PassedMission(string missionIds)
    {
        passList = new List<string>();
        string[] missions = missionIds.Split(',');
        if (missions.Length > 0)
        {
            for (int idx = 0; idx < missions.Length; idx++)
            {
                Debug.Log("PassedStageId -- " + missions[idx]);
                passList.Add(missions[idx]);
            }
        }
    }

    private List<string> passedHardList;
    public void PassedHardMission(string missionIds)
    {
        passedHardList = new List<string>();
        string[] missions = missionIds.Split(',');
        if (missions.Length > 0)
        {
            for (int idx = 0; idx < missions.Length; idx++)
            {
                passedHardList.Add(missions[idx]);
            }
        }
    }
    /// <summary>
    /// 显示到第几大关
    /// </summary>
    /// <param name="mapId"></param>
    public void ShowMaxMap(int mapId, int minMapId)
    {
        //if(RoleInfo.currentMinMap < minMapId)
        //    RoleInfo.currentMinMap = minMapId;
        while (mapParent.transform.childCount > 0)//移除当前的子地图
        {
            NGUITools.Destroy(mapParent.transform.GetChild(0).gameObject);
        }
        //int lastMapId = XMLManager.AreaMap.GetLastMapID();//控制地图不超过最大地图ID 
        //if (mapId > lastMapId)
        //{
        //    mapId = lastMapId;
        //    minMapId = XMLManager.MissionMap.GetMissionByAreaMapNo(mapId)[0].No;
        //}
        //int lasMinMapId = XMLManager.MissionMap.GetLastMinMapId();
        //int lasMapid = XMLManager.MissionMap.GetAreaMapsXmlInfoByMissionNo(lasMinMapId).PlaceAreaNo;
        //Debug.Log("mapid:" + mapId + "  minmapId:" + minMapId);
        //if (minMapId > lasMinMapId && mapId > lasMapid)
        //{
        //    mapId = lasMapid;
        //    minMapId = lasMinMapId;
        //}
        //StartCoroutine(WaitOneSecond(delegate
        //{
            currentMaxMapId = mapId;
            SetActiveSelectMapBtn(true);
            currentMaxInfo = XMLManager.AreaMap.GetAreaMapInfo(mapId); 
            if (currentMaxInfo == null)
                return;
            if (currentMaxInfo.Previous == 0)
                leftBtn.SetActive(false);
            if (currentMaxInfo.Next == 0)
                reightBtn.SetActive(false);

            currentMapLabel.text = currentMaxInfo.Name;
            EnglishUILayout.FitSingleLine(currentMapLabel, 620f, 32f);


            List<MissionMapXMLInfo> minInfo;
            minInfo = XMLManager.MissionMap.GetMissionByAreaMapNo(mapId);
            if (minInfo == null)
                return;
            if (currentMinInfo != null)
            {
                currentMinInfo.Clear();
            }
            else
            {
                currentMinInfo = new List<MissionMapXMLInfo>();
            }
            if (currentMinDic != null)
            {
                currentMinDic.Clear();
            }
            else
            {
                currentMinDic = new Dictionary<int, GameObject>();
            }
            int temp = 0;
            foreach (MissionMapXMLInfo info in minInfo)
            {
                currentMinInfo.Add(info);
            }
            CreateMinMapItem(currentMinInfo);//创建小地图
            //MoveMinMap(minMapId);

            MoveMinMap2(minMapId);
            //mapParentChild.Recenter();    
        //}));
    }

    private void MoveMinMap2(int id)
    {
        if (currentMinDic == null || currentMinDic.Count < 0)
            return;
        int temp = 0;
        foreach (int idx in currentMinDic.Keys)
        {
            if (idx == id)
            {
                Vector3 v = Vector3.zero;
                if (temp < 3)
                    v = new Vector3(0f, -19f, -0.1f);
                else if (temp >= currentMinDic.Count - 5)
                    v = new Vector3(0f, (currentMinDic.Count - 5) * 77f, -.1f);
                else
                    v = new Vector3(0f, currentMinDic[idx].transform.localPosition.y * -1f, -.1f);
                SpringPanel.Begin(panelGameObject, v, 13f);
                OnMapChildClick(currentMinDic[idx]);//触发点击事件


                
                break;
            }
            temp++;
        }
    }
    /// <summary>
    /// 移动到某一个地图(该功能废除)
    /// </summary>
    /// <param name="id"></param>
    private void MoveMinMap(int id)
    {
        if (currentMinDic == null || currentMinDic.Count < 0)
            return;
        foreach (int idx in currentMinDic.Keys)
        {
            if (idx == id)
            {
                //if(currentMinMapId > 1)
                //    panel.MoveRelative(new Vector3(0f, (currentMinMapId - id) * 77f, 0f));
                //else
                //    panel.MoveRelative(new Vector3(0f, 2f * -77f, 0f));
                panel.MoveRelative(new Vector3(0f, currentMinDic[idx].transform.localPosition.y * -1f - 77f * 2f, 0f));
                //panel.MoveAbsolute(new Vector3(0f, currentMinDic[idx].transform.localPosition.y * -1f - 77f * 2f, 0f));
                //SpringPanel.Begin(panelGameObject, new Vector3(0f, currentMinDic[idx].transform.localPosition.y * -1f - 77f * 2f, 0f), -1f);
                //Debug.Log(currentMinDic[idx].transform.localPosition.y * -1f - 77f * 2f);
            }
                //SpringPanel.Begin(panelGameObject, new Vector3(0f, currentMinDic[idx].transform.localPosition.y * -1f - 77f * 2f, 0f), 50f);
        }
    }
    /// <summary>
    /// 创建小地图的子集 
    /// </summary>
    /// <param name="info"></param>
    private void CreateMinMapItem(List<MissionMapXMLInfo> info)
    { 
        if(info == null || info.Count < 0)
            return;
        for (int idx = 0; idx < info.Count; idx++)
        {
            GameObject child = NGUITools.AddChild(mapParent, mapPrefab);
            child.SetActive(true);
            child.transform.localPosition = new Vector3(0f, 77f * idx * -1f, 0f);
            if (info[idx] == null)
            {
                child.transform.Find("name").gameObject.SetActive(false);
            }
            else
            {
                child.name = info[idx].No.ToString();
                UILabel stageName = child.transform.Find("name").GetComponent<UILabel>();
                stageName.text = info[idx].Name;
                stageName.pivot = UIWidget.Pivot.Left;
                Vector3 titlePosition = stageName.transform.localPosition;
                titlePosition.x = -145f;
                titlePosition.y = 0f;
                stageName.transform.localPosition = titlePosition;
                // Reserve the right side for the existing completion stamp.
                EnglishUILayout.FitBox(stageName, 200f, 50f, 18f);
                currentMinDic.Add(info[idx].No, child);
                //if (info[idx].No < RoleInfo.currentMinMap)
                //    child.transform.Find("finnish").gameObject.SetActive(true);
                foreach (string str in passList)
                {
                    if (info[idx].No.ToString().Equals(str))
                    {
                        child.transform.Find("finnish").gameObject.SetActive(true);
                        int passId;
                        if (int.TryParse(str, out passId))
                        {
                            if (Singleton<MonsterInvadeInfoCareTaker>.Instance.HasBoss(passId))
                            {
                                Debug.Log("@@@@@@@@@@@@@@@@@@@ " + passId);
                                UISprite mark = child.transform.Find("finnish").GetComponent<UISprite>();
                                //child.transform.Find("finnish").GetComponent<UISprite>().spriteName = "hero_guanqia_01";
                                if (GlobalUI.SceneAtlas.ContainsKey("CityAtlas"))
                                {
                                    if (!mark.atlas.name.Equals("CityAtlas"))
                                    {
                                        mark.atlas = GlobalUI.SceneAtlas["CityAtlas"];
                                        Vector3 tmpV3 = child.transform.Find("bg").localPosition;//mark.transform.localPosition;
                                        tmpV3.z = 0.1f;//-0.1f
                                        child.transform.Find("bg").localPosition = tmpV3;
                                        //mark.transform.localPosition = tmpV3;
                                        mark.spriteName = "hero_mainui_70";
                                        mark.MakePixelPerfect();
                                        mark.GetComponent<UISpriteAnimation2>().enabled = true;
                                    }
                                }
                            }
                        }
                    }
                }

                if (info[idx].No == RoleInfo.currentMinMap)
                {
                    GameObject effect = NGUITools.AddChild(child, effectGameObject);
                    effect.SetActive(true);
                    effect.transform.localScale = new Vector3(1.4f, 1f, 1f);
                }
                UIEventListener.Get(child).onClick += OnMapChildClick;
            }
        }
    }

    private void ForGuide(bool isFinished) 
    {
        if (currentMaxInfo.No == 170000)
        {
            SetEnableWipeButton(false);
            SetEnableEnterButton(isFinished);
        }
    }

    private IEnumerator WaitOneSecond(Action a)
    {
        yield return new WaitForEndOfFrame();
        a();
    }

    private void OnMapChildClick(GameObject go)
    {
        //MoveMinMap(int.Parse(go.name));
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_guankaxuanze);
        UpdataMapContent(int.Parse(go.name));

        ForGuide(!go.transform.Find("finnish").gameObject.activeSelf);
    }
    /// <summary>
    /// 设置选关按钮的是否可见
    /// </summary>
    /// <param name="b"></param>
    private void SetActiveSelectMapBtn(bool b)
    {
        leftBtn.SetActive(b);
        reightBtn.SetActive(b);
    }
    private void InitComponent()
    {
        enterMapBtn = transform.Find("btns/enter").gameObject;
        wipeMapBtn = transform.Find("btns/mop").gameObject;
        closeBtn = transform.Find("TopRight/close").gameObject;

        mapPrefab = transform.Find("left/Item").gameObject;
        mapParent = transform.Find("left/mapPanel/child").gameObject;
        mapParentChild = mapParent.GetComponent<UICenterOnChild>();
        panelGameObject = transform.Find("left/mapPanel").gameObject;
        panel = panelGameObject.GetComponent<UIDraggablePanel>();

        leftBtn = transform.Find("top/leftMap").gameObject;
        reightBtn = transform.Find("top/rightMap").gameObject;
        currentMapLabel = transform.Find("top/mapName").GetComponent<UILabel>();

        currentMinMapContentLabel = transform.Find("right/content").GetComponent<UILabel>();
        currentMinMapNameLabel = transform.Find("right/mapMessage/mapName").GetComponent<UILabel>();
        currentMinMapProgressLabel = transform.Find("right/mapMessage/mapProgress").GetComponent<UILabel>();
        revenueCrystalLabel = transform.Find("right/revenue/crystal").GetComponentInChildren<UILabel>();
        revenueGold = transform.Find("right/revenue/gold").GetComponentInChildren<UILabel>();
        revenueRock = transform.Find("right/revenue/rock").GetComponentInChildren<UILabel>();
        revenueWood = transform.Find("right/revenue/wood").GetComponentInChildren<UILabel>();
        effectGameObject = transform.Find("left/effect").gameObject;

        lockGameObject = transform.Find("right/enable").gameObject;

        // The old area-title bitmap font has no English glyphs. Reuse the
        // embedded text font already assigned to the stage rows.
        currentMapLabel.font = mapPrefab.transform.Find("name").GetComponent<UILabel>().font;

        UIEventListener.Get(enterMapBtn).onClick += OnButtonClick;
        UIEventListener.Get(wipeMapBtn).onClick += OnButtonClick;
        UIEventListener.Get(leftBtn).onClick += OnButtonClick;
        UIEventListener.Get(reightBtn).onClick += OnButtonClick;
        UIEventListener.Get(closeBtn).onClick += OnButtonClick;
        modelOption = transform.Find("right/Option").gameObject;
        modelOption.SetActive(false);
        easyModel = transform.Find("right/Option/Easy").GetComponent<UICheckbox>();
        transform.Find("right/Option/Easy").GetComponent<UICheckbox>().onStateChange = (state) =>
        {
            if (state)
            {
                Debug.Log("Easy Select on - " + currentMinMapId + "," + passList.Contains(currentMinMapId.ToString()));
                UpdateRewardDesc(0);
                SetEnableWipeButton(passList.Contains(currentMinMapId.ToString()));
            }
            model = state ? 0 : 1;
        };
        transform.Find("right/Option/Hard").GetComponent<UICheckbox>().onStateChange = (state) =>
        {
            if (state)
            {
                Debug.Log("Hard Select on - " + (passedHardList.Contains(XMLManager.MissionMap.GetMissionMapInfo(currentMinMapId).HardModelNo.ToString())));
                UpdateRewardDesc(1);
                SetEnableWipeButton(passedHardList.Contains(XMLManager.MissionMap.GetMissionMapInfo(currentMinMapId).HardModelNo.ToString()));
            }
            model = state ? 1 : 0;
        };
        hardModelTrigger = transform.Find("right/Option/Hard").GetComponent<BoxCollider>();

        mapParentChild.onFinished += OnFinished;
    }


    private void ClealUILabel()
    {
        currentMapLabel.text = "";
        currentMinMapContentLabel.text = "";
        currentMinMapNameLabel.text = "";
        currentMinMapProgressLabel.text = "";
        //revenueCrystalLabel.text = "";
        //revenueGold.text = "";
        //revenueRock.text = "";
        //revenueWood.text = "";
    }

    private void OnButtonClick(GameObject go)
    {
        int mapId = model == 0 ? currentMinMapId : XMLManager.MissionMap.GetMissionMapInfo(currentMinMapId).HardModelNo;
        if (mapId <= 0)
            mapId = currentMinMapId;
        switch (go.name)
        {
            case "enter"://进入PVE场景申请
                //panel.MoveRelative(new Vector3(0f, 77f, 0f));
                //mapParentChild.Recenter();    
                //return;
                Global.PVE_LEVEL_NO = mapId;//currentMinMapId;
                EventManager.PostEvent(ObjectEvent.PVE_INTO_COPY_SCENE, new NextLevelBean() { nextLevelNo = mapId }); //发送进入副本消息
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_jinruguanka);
                break;
            case "mop"://扫荡申请
                PveWipePanelControl wipeControl = GUIManager.Instance.AddAndGetUIView(UIConfig.PveWipePanel).GetComponent<PveWipePanelControl>();
                wipeControl.SetPlanelData(mapId);//currentMinMapId);
                wipeControl.SetWipeBtnState(true);
                CityControl cc = FindObjectOfType(typeof(CityControl)) as CityControl;
                break;
            case "leftMap"://左边一个地图申请
                SwapMap(currentMaxInfo.Previous);
                break;
            case "rightMap":
                SwapMap(currentMaxInfo.Next);
                break;
            case "close":
                //if (GUISceneConfig.CURRENT_SCENE != UIConfig.GameCityScenes)
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_huicheng);
                if(Application.loadedLevelName != "3_GameCity")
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
            default:
                break;
        }
    }

    private void SwapMap(int mapId)
    {
        if (mapId == 0 || mapId == -1 || XMLManager.MissionMap.GetMissionByAreaMapNo(mapId) == null || XMLManager.MissionMap.GetMissionByAreaMapNo(mapId).Count <= 0)
            return;
        ShowMaxMap(mapId, XMLManager.MissionMap.GetMissionByAreaMapNo(mapId)[0].No);
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_guankaxuanze);
    }
}
