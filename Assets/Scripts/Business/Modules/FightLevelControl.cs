using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Resource;

/// <summary>
/// 战斗副本管理
/// </summary>
public class FightLevelControl : ControlBase, EventManager.EventProcessInterface
{
    public static int currentTargetId = -1;
    private int fightTargetId = -1;
    private FightLevelModel _levelModel;
    //added by gaochao for task's skip level
    private int levelId;
    private UnlockedAreaResp pendingUnlockedArea;

    //已占领的建筑
    private List<string> occupiedBuildingId = new List<string>();
    //已消灭的怪物
    private List<string> destroyedMonster = new List<string>();

    public override void PostInit()
    {
        _levelModel = ModelManager.GetModel<FightLevelModel>();

        EventManager.RegisterEvent(ObjectEvent.PVE_INTO_WORLD_MAP, this);
        EventManager.RegisterEvent(ObjectEvent.PVE_WIPE_BEGIN, this);
        EventManager.RegisterEvent(ObjectEvent.PVE_INTO_COPY_SCENE, this);
        EventManager.RegisterEvent(ObjectEvent.PVE_COPY_SCENE_LOAD_COMP, this);
        EventManager.RegisterEvent(ObjectEvent.PVE_RETURN_CITY, this);
    }

    public override void Update()
    {
        if (pendingUnlockedArea != null && WorldMapUiReady())
        {
            UnlockedAreaResp response = pendingUnlockedArea;
            pendingUnlockedArea = null;
            Debug.Log("Applying deferred unlocked-area response after scene UI initialization.");
            OnQueryPassMission(response);
        }
    }

    private bool WorldMapUiReady()
    {
        return GUIManager.Instance.IsSceneViewReady(UIConfig.WorldMapPanel) &&
            GUIManager.Instance.GetUIView(UIConfig.CityPanel) != null;
    }


    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.PVE_INTO_WORLD_MAP:
                //added by gaochao for task's skip level
                if (param == null)
                    levelId = -1;
                else
                {
                    MissionTrackParam mpfp = param as MissionTrackParam;
                    levelId = mpfp.LevelId;
                }
                //end add
                SendQueryPassMission();
                break;

            case ObjectEvent.PVE_WIPE_BEGIN:
                SendClearMonsters(param as WipeData);
                break;
            case ObjectEvent.PVE_INTO_COPY_SCENE:
                SendAskIntoLevel(param as NextLevelBean);
                //if (_levelModel != null && _levelModel.GetMissionBean(_levelModel.CurrLocationLevel) != null)
                //{
                //    if (_levelModel.GetMissionBean(_levelModel.CurrLocationLevel).Progress == 0)
                //    {
                //        Debug.Log("Set (_levelModel.CurrLocationLevel).Progress = 1");
                //        _levelModel.GetMissionBean(_levelModel.CurrLocationLevel).Progress = 1;
                //    }
                //}
                break;
            case ObjectEvent.PVE_COPY_SCENE_LOAD_COMP:
                LoadTerrainData(param as NextLevelBean);
                //战斗完成后的剧情对话
                if (PVETalkControl.DelayTalkNo != -1 && PVETalkControl.DelayTalkNo != 0)
                {
                    Debug.Log("Delayed dialogue triggered.");
                    PVETalkControl ptc = PVETalkControl.GetInstance();
                    ptc.StartTalk();
                }
                break;
            case ObjectEvent.PVE_RETURN_CITY:
                if (Application.loadedLevelName != "3_GameCity")
                {
                    ChangerSceneParam sceneParam = new ChangerSceneParam();
                    sceneParam.ChangerScene = UIConfig.GameCityScenes;
                    sceneParam.AssetList = GlobalUI.GetCityAsset(RoleInfo.castleStyle);
                    sceneParam.LoadSceneName = "3_GameCity";
                    EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
                }
                break;
            default :
                break;
        }
    }

    /// <summary>
    /// 加载该关卡地图数据
    /// </summary>
    /// <param name="nextLevelBean"></param>
    private void LoadTerrainData(NextLevelBean nextLevelBean)
    {
        if (this._levelModel.InitLevelMapData(nextLevelBean.nextLevelNo))
        {
            //加载Tile地图资源
            if (!InitMapAsset())
            {
                Debug.Log("InitMapAsset is failed!");
                return;
            }
            //向Server请求地图中对象
            SendLevelDataDemand(nextLevelBean.nextLevelNo); //向服务器请求pev内动态数据
            return;
        }        
        Debug.LogError("loadTerrain map data failed! mapId=" + nextLevelBean.nextLevelNo);
    }

    private bool InitMapAsset()
    {
        GameObject terrainObj = GameObject.Find("Terrain");
        if (terrainObj != null)
        {
            TerrainManager terrainMainager = terrainObj.AddComponent<TerrainManager>();
            if (terrainMainager != null)
            {
                return terrainMainager.LoadTileMap(this._levelModel.LandMapData);
            }
        }
        return false;
    }
    /// <summary>
    /// 询问是否允许进入副本关卡
    /// </summary>
    /// <param name="messionNo"></param>
    public void SendAskIntoLevel(NextLevelBean bean)
    {
        if (bean.nextLevelNo <= 0) return;
        IntoPveLevelReq req = new IntoPveLevelReq();
        req.setMissionId(bean.nextLevelNo);
       // Debug.Log("wwwwwwwwwwwwwggggggggggggggggggggggggwwwwwwwwwwwwwwwww:" + bean.nextLevelNo);
        Utility.SendNetPacket(MSGID_C2S.C2S_PVE_ASK_INTO_LEVEL_REQ, req);
    }

    public  List<AssetConfig> GetPVEAsset(int missionId)
    {
        List<AssetConfig> list = new List<AssetConfig>();

        //加载PVE必须资源
        //string[] assetNames = new string[] { "build_chuansongmen", "building", "building_occupy", "effect_chuansongdian 1", "effect_GuangHuan", "effect_yanchen", "HeroEffect", "MonsterEffect", "monsterTalkPanel", "NameLabel", "SourceEffect", "MapPath" };
        //foreach (string assetName in assetNames)
        //{
        //    AssetConfig config = new AssetConfig();
        //    config.AssetId = "";
        //    config.AssetType = "other";
        //    config.AssetName = assetName;
        //    config.AssetPath = ResourceManager.GetParamFullPathAtMD5("PVE/Other", assetName);
        //    list.Add(config);
        //}

        AssetConfig config = new AssetConfig();
        config.AssetId = "";
        config.AssetType = "otherAll";
        config.AssetName = "Single";
        config.AssetPath = ResourceManager.GetParamFullPathAtMD5("PVE/Other", "Single");
        list.Add(config);
        AssetConfig config0 = new AssetConfig();
        config0.AssetId = "";
        config0.AssetType = "otherAll";
        config0.AssetName = "Effects";
        config0.AssetPath = ResourceManager.GetParamFullPathAtMD5("PVE/Other", "Effects");
        list.Add(config0);

        //选择性加载英雄序列帧资源
        HeroInfo heroXmlInfo = XMLManager.HeroInfo.GetHeroInfoByNo(HeroListManager.mHeroList[0].ID);
        Debug.Log("HeroListManager.mHeroList[0].ID = " + HeroListManager.mHeroList[0].ID);
        AssetConfig config1 = new AssetConfig();
        config1.AssetId = "";
        config1.AssetType = "other";
        config1.AssetName = heroXmlInfo.HeroSequenceImge;
        config1.AssetPath = ResourceManager.GetParamFullPathAtMD5("PVE/HeroMove", heroXmlInfo.HeroSequenceImge);
        Debug.Log("heroXmlInfo.HeroSequenceImge = " + heroXmlInfo.HeroSequenceImge);
        list.Add(config1);
        //选择性加载PVE地图资源
        MissionMapXMLInfo info = XMLManager.MissionMap.GetMissionMapInfo(missionId);
        LandMapData landMapData = null;
        if (info != null)
        {
            landMapData = GameMapCache.getLandMapData(info.MapData);
        }
        AssetConfig mapConfig1 = new AssetConfig();
        mapConfig1.AssetId = "";
        mapConfig1.AssetType = "other";
        mapConfig1.AssetName = landMapData.BottomTileName;
        Debug.Log("landMapData.BottomTileName = " + landMapData.BottomTileName);
        mapConfig1.AssetPath = ResourceManager.GetParamFullPathAtMD5("PVE/Tiles", landMapData.BottomTileName);
        Debug.Log("mapConfig1.AssetName = " + mapConfig1.AssetName);
        list.Add(mapConfig1);
        AssetConfig mapConfig2 = new AssetConfig();
        mapConfig2.AssetId = "";
        mapConfig2.AssetType = "other";
        mapConfig2.AssetName = landMapData.TopTileName;
        mapConfig2.AssetPath = ResourceManager.GetParamFullPathAtMD5("PVE/Tiles", landMapData.TopTileName);
        Debug.Log("mapConfig2.AssetName = " + mapConfig2.AssetName);
        list.Add(mapConfig2);
        return list;
    }
    /// <summary>
    /// 处理询问是否允许进入副本关卡消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnAskIntoLevel(MessageBody messageBody)
    {
        IntoPveLevelResp resp = messageBody as IntoPveLevelResp;

        ChangerSceneParam sceneParam = new ChangerSceneParam();
        sceneParam.ChangerScene = UIConfig.GameCityScenes;
        sceneParam.AssetList = GlobalUI.GetCityAsset(RoleInfo.castleStyle);
        Debug.Log("OnAskIntoLevel" + resp.getMissionId());
        sceneParam.AssetList = GetPVEAsset(resp.getMissionId());
        sceneParam.LoadSceneName = Global.PVE_COPY_SCENE_NAME;
        sceneParam.NextLevelNo = resp.getMissionId();
        EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
    }

    /// <summary>
    /// 发送获取关卡数据请求
    /// </summary>
    private void SendLevelDataDemand(int levelNo)
    {
        ShiftSeceneReq req = new ShiftSeceneReq();
        req.setMissionId(levelNo);

        Utility.SendNetPacket(MSGID_C2S.C2S_PVE_INTO_MISSION_COPY_REQ, req);
    }

    /// <summary>
    /// 接收返回进入关卡消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnLevelDataDemand(MessageBody messageBody)
    {
        ShiftSeceneResp resp = messageBody as ShiftSeceneResp;
        int missionId = resp.getMissionId();
        int npcNum = resp.getNpcNum(); //场景中初始NPC数量
        string[] eventPointIds = resp.getEventPointIds().Split(','); //10001,10002 逗号分隔,建筑物的话用  10005:0    0-未占领 1-占领
        string[] resBuildingIds = resp.getResourcesBuildIds().Split(','); //已占领列表  矿点资源 10001,10002;
        string[] armyBuildingIds = resp.getRecruitBuildIds().Split(','); //已占领列表   兵营id-flag(10002-1,10003-2) ，1-占领未招兵，2-占领并招兵;

        Debug.Log("eventPointIds=" + eventPointIds.Length + "|" + resp.getEventPointIds());
        Debug.Log("resBuildingIds=" + resp.getResourcesBuildIds());
        Debug.Log("armyBuildingIds=" + resp.getRecruitBuildIds());

        Debug.Log(string.Format("Receive pve level data: missionId:{0} # npcNum:{1} \n eventPointIds:{2} \n resBuildingIds:{3} \n armyBuildingIds:{4}", missionId, npcNum,string.Concat(eventPointIds), string.Concat(resBuildingIds), string.Concat(armyBuildingIds)));

        HeroCurInfo heroInfo = HeroListManager.GetHeroInfo(resp.getHeroId());
        Debug.Log("resp.getHeroId() = " + resp.getHeroId());
        if (heroInfo != null)
        {
            heroInfo.CurrX = resp.getX();
            heroInfo.CurrY = resp.getY();
            this._levelModel.LoadHeroAsset(heroInfo); //加载英雄数据
        }

        this._levelModel.LoadEventPointAsset(missionId, new List<string>(eventPointIds), new List<string>(resBuildingIds), new List<string>(armyBuildingIds), resp.getIsFogFlag()); //加载关卡事件点、资源事件点、兵营事件点
        ///显示当前关卡实时进度
        int occupyBuildingNum = 0;
        if (!(resBuildingIds.Length == 1 && string.IsNullOrEmpty(resBuildingIds[0].Trim())))
            occupyBuildingNum += resBuildingIds.Length;
        if (!(armyBuildingIds.Length == 1 && string.IsNullOrEmpty(armyBuildingIds[0].Trim())))
            occupyBuildingNum += armyBuildingIds.Length;
        float progress = this._levelModel.ShowProgress(missionId, eventPointIds.Length, occupyBuildingNum);//resBuildingIds.Length + armyBuildingIds.Length);
        this.occupiedBuildingId.Clear();
        this.occupiedBuildingId.AddRange(resBuildingIds);
        //foreach (string armyBuildingId in armyBuildingIds)
        //{
        //    //string[] tmp
        //    this.occupiedBuildingId.Add(armyBuildingId.Split('-')[0]);
        //}
        this.occupiedBuildingId.AddRange(armyBuildingIds);
        this.destroyedMonster = _levelModel.CaculateDestroyedMonster(missionId, eventPointIds);
        if ((!this._levelModel.CheckMissionUnlock(missionId)) && Singleton<MonsterInvadeInfoCareTaker>.Instance.InvadeFlag == false)
        {
            StageClearManager.GetInstance().Init(missionId, OccupyedBuildingIds, DestroyMonsterIds, Mathf.FloorToInt(progress * 100));
            PVETargetProcessFacade.GetInstance().InitShowConditions();
        }
        this._levelModel.ExploreHeroPosition(heroInfo);//处理异常情况英雄跑到迷雾范围内
        this._levelModel.CurrLocationLevel = missionId; //更新当前所在关卡
    }

    public List<int> DestroyMonsterIds
    {
        get
        {
            List<int> eventIds = new List<int>();
            int tmpId = -1;
            for (int i = 0; i < destroyedMonster.Count; i++)
            {
                if (int.TryParse(destroyedMonster[i].Trim(), out tmpId))
                    eventIds.Add(tmpId);
            }
            return eventIds;
        }
    }

    public List<int> OccupyedBuildingIds
    {
        get
        {
            List<int> eventIds = new List<int>();
            int tmpId = -1;
            for (int i = 0; i < occupiedBuildingId.Count; i++)
            {
                if (int.TryParse(occupiedBuildingId[i].Trim(), out tmpId))
                    eventIds.Add(tmpId);
            }
            return eventIds;
        }
    }

    private List<int> ClearEventIds
    {
        get
        {
            List<int> eventIds = new List<int>();
            int tmpId = -1;
            for (int i = 0; i < occupiedBuildingId.Count; i++)
            {
                if(int.TryParse(occupiedBuildingId[i].Trim(), out tmpId))
                    eventIds.Add(tmpId);
            }
            for (int i = 0; i < destroyedMonster.Count; i++)
            {
                if (int.TryParse(destroyedMonster[i].Trim(), out tmpId))
                    eventIds.Add(tmpId);
            }
            return eventIds;
        }
    }
    /// <summary>
    /// 请求初始化关卡信息(原则: 只调用一次)
    /// </summary>
    public void SendQueryPassMission()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_PVE_QUERY_CURR_PASSMISSION_REQ, null);
    }

    /// <summary>
    /// 成功加入地图兵种后方可更新实时进度和"占领"图标
    /// </summary>
    /// <param name="messagebody"></param>
    public void OnArmyJionResp(MessageBody messagebody)
    {
        ArmyJoinResp resp = messagebody as ArmyJoinResp;
        Debug.Log("Castle occupied.");
        if (resp != null)
        {
            Debug.Log("OnArmyJionResp: " + resp.getEventId());
            if (!occupiedBuildingId.Contains(resp.getEventId().ToString()))
            {
                //加一个进度
                PVEProcessFacade.ImproveProgress();
                occupiedBuildingId.Add(resp.getEventId().ToString());//Remove
            }
            _levelModel.CheckAndOccupy(resp.getEventId().ToString());
        }
    }

    /// <summary>
    /// 请求扫荡
    /// </summary>
    public void SendClearMonsters(WipeData wipeData)
    {
        if (wipeData.missionId <= 0 || wipeData.count <= 0) 
            return;

        CleanMonstersReq req = new CleanMonstersReq();
        req.setMissionId(wipeData.missionId);
        req.setCount(wipeData.count);
        req.setActionValue(wipeData.actionValue);
        Utility.SendNetPacket(MSGID_C2S.C2S_PVE_CLEAN_MONSTERS_REQ, req);
    }

    /// <summary>
    /// 响应初始化关卡信息(原则: 只调用一次)
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnQueryPassMission(MessageBody messageBody)
    {
        if (GuideStatic.GuideNo.Equals("100001") || GuideStatic.GuideNo.Equals("100002") && RoleInfo.title == 1) return;
        if (!WorldMapUiReady())
        {
            pendingUnlockedArea = messageBody as UnlockedAreaResp;
            Debug.Log("Deferred unlocked-area response until destination scene UI is ready.");
            return;
        }
        pendingUnlockedArea = null;
        
        UnlockedAreaResp resp = messageBody as UnlockedAreaResp;
        int areaMapNo = resp.getAreaMapId();
        int missionNo = resp.getMissionMapId();
        int progress = resp.getProgress();
        bool end = false;
        Debug.Log("resp.getProgress() = " + resp.getProgress() + ", missionNo =" + missionNo);
        if (missionNo >= 999999)
        {
            List<MissionMapXMLInfo> missionMaps =  XMLManager.MissionMap.GetMissionByAreaMapNo(areaMapNo);
            missionNo = -1;
            foreach (MissionMapXMLInfo mmsi in missionMaps)
            {
                if (mmsi.No > missionNo)
                    missionNo = mmsi.No;
            }
            //missionMaps.Sort();
           // missionNo = missionMaps[missionMaps.Count - 1].No;
            end = true;
        }
        AreaMapsXMLInfo areaXmlInfo = XMLManager.MissionMap.GetAreaMapsXmlInfoByMissionNo(missionNo);
        if (areaXmlInfo != null)
        {
            _levelModel.CheckAndUpdateMission(missionNo, progress, resp.getPassedHardMission());

            if (GUIManager.Instance.GetUIView(UIConfig.WorldMapPanel) != null)
                GUIManager.Instance.RemoveUIView(UIConfig.WorldMapPanel);
            GUIManager.Instance.AddUIView(UIConfig.WorldMapPanel);
            GUIManager.Instance.GetUIView(UIConfig.WorldMapPanel).GetComponent<NewWorldMapControl>().PassedMission(resp.getPassedMission());
            GUIManager.Instance.GetUIView(UIConfig.WorldMapPanel).GetComponent<NewWorldMapControl>().PassedHardMission(resp.getPassedHardMission());
            GUIManager.Instance.GetUIView(UIConfig.WorldMapPanel).GetComponent<NewWorldMapControl>().SetData(areaMapNo, missionNo, progress, end);
            if (resp.getIsNewChapter() == 1)
                GUIManager.Instance.GetUIView(UIConfig.WorldMapPanel).GetComponent<NewWorldMapControl>().OpenNewChapter();

            //GUIManager.Instance.GetUIView(UIConfig.WorldMapPanel).GetComponent<NewWorldMapControl>().ShowMaxMap(areaMapNo, missionNo);
            Debug.Log("areaMapNo:" + areaMapNo + "missionNo:" + missionNo);
            if (levelId <= 0)
            {
                //Debug.Log("Out City - areaMapNo : " + areaMapNo + ", missionNo : " + missionNo);
                RoleInfo.currentMinMap = missionNo;
                GUIManager.Instance.GetUIView(UIConfig.WorldMapPanel).GetComponent<NewWorldMapControl>().ShowMaxMap(areaMapNo, missionNo);
            }
            else
            {
                MissionMapXMLInfo missionXmlInfo = XMLManager.MissionMap.GetMissionMapInfo(levelId);
                int areaMapNo2 = missionXmlInfo.AreaMapsNo;
                //Debug.Log("Out City - areaMapNo : " + areaMapNo + ", missionNo : " + missionXmlInfo.No);
                RoleInfo.currentMinMap = missionXmlInfo.No;
                GUIManager.Instance.GetUIView(UIConfig.WorldMapPanel).GetComponent<NewWorldMapControl>().ShowMaxMap(areaMapNo2, missionXmlInfo.No);
                levelId = -1;
            }
        }
        
                
            //GUIManager.Instance.GetUIView(UIConfig.WorldMapPanel).GetComponent<WorldMapsControl>().SetMapData(areaXmlInfo.PlaceAreaNo, areaMapNo, missionNo);
            //added by gaochao for task's skip level
            //if (levelId > 0)
               // GUIManager.Instance.GetUIView(UIConfig.WorldMapPanel).GetComponent<WorldMapsControl>().SkipToLevelMap(levelId);
            ////end add

            return;

        Debug.Log(string.Format("Invalid server data; message discarded. areaMapNo:{0}, missionNo:{1}, progress:{2}",areaMapNo,missionNo, progress));
    }

    public void OnClearMonstersStateResp(MessageBody messageBody)
    {
        CleanMonstersStateResp response = messageBody as CleanMonstersStateResp;
        if (response == null)
            return;
        PveWipePanelControl wipeControl;
        Debug.Log("OnClearMonstersStateResp - response.getMissionId() = " + response.getTime()+ "," + response.getMissionId()+ "," + response.getCleanTimes() + ","+ response.getCommand());
        if (response.getCommand() == 0 && response.getMissionId() == 0)
            return;
        if (GUIManager.Instance.GetUIView(UIConfig.PveWipePanel) == null)
        {
            wipeControl = GUIManager.Instance.AddAndGetUIView(UIConfig.PveWipePanel).GetComponent<PveWipePanelControl>();
            
        }
        else
        {
            wipeControl = GUIManager.Instance.GetUIView(UIConfig.PveWipePanel).GetComponent<PveWipePanelControl>();
        }
        // 0-查询 1-开始扫荡 2-取消
        switch (response.getCommand())
        {
            case 0:
                wipeControl.SetPlanelData(response.getMissionId());
                wipeControl.SetWipeTimes(response.getCleanTimes());
                wipeControl.SetLeftTime(response.getTime());
                wipeControl.SetWipeBtnState(false);
                break;
            case 1:
                Debug.Log("response.getCleanTimes() * XMLManager.baseInfo.GetBaseInfo().ClearMonsterTime * 60 = " + (response.getCleanTimes() * XMLManager.baseInfo.GetBaseInfo().ClearMonsterTime * 60));
                wipeControl.SetLeftTime(response.getCleanTimes() * XMLManager.baseInfo.GetBaseInfo().ClearMonsterTime * 60);
                wipeControl.SetWipeBtnState(false);
                break;
            case 2:
                wipeControl.SetLeftTime(-1);
                wipeControl.SetWipeBtnState(true);
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// 响应服务器扫荡信息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnClearMonsters(MessageBody messageBody)
    {
        CleanMonstersResp resp = messageBody as CleanMonstersResp;
        PveWipePanelControl uiPanelControl = PveWipePanelControl.GetInstance();

        int missionNo = resp.getMissionId();
        int clearNum = resp.getCount();
        int actionValue = resp.getActionValue();
        string dropItems = resp.getItems();
        string exp = resp.getExp();
        string[] exps = exp.Split(',');
        dropItems = dropItems + ",302:" + exps[0] + ",301:" + exps[1];
        

        //从缓存扣除对应行动值
        ///战斗勋章&行动力 更改 - 同步无需自己扣
        //RoleInfo.action = RoleInfo.action - actionValue < 0 ? 0 : RoleInfo.action - actionValue;
        RoleInfo.fightValue = RoleInfo.fightValue - actionValue < 0 ? 0 : RoleInfo.fightValue - actionValue;
        RoleInfo.FightFacadeState = 1;
        EventManager.SendEvent(ObjectEvent.FIGHTPOINT_RESUME, null);

        if (uiPanelControl != null)
        {
            uiPanelControl.SetWipeRewards(clearNum, TransformDropStr(dropItems));
            uiPanelControl.SetWipeBtnState(true);
        }
    }

    /// <summary>
    /// 处理场景事件消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnEventExecute(MessageBody messageBody)
    {
        EventResp resp = messageBody as EventResp;
        Debug.Log("resp.getEventType()  = " + resp.getEventType() + " resp.getBuildingState() = " + resp.getBuildingState());
     
        try
        {
            if (GuideStatic.GuideNo.Equals("100001") || GuideStatic.GuideNo.Equals("100002") && RoleInfo.title == 1)
            {
                PlayerPrefs.SetString("GuideNo" + RoleInfo.roleId, GuideStatic.GuideNo);
                PlayerPrefs.SetString("ServiceInfoip", ServiceInfo.ip);
                PlayerPrefs.SetInt("GuideMinStep" + RoleInfo.roleId, GUIManager.Instance.GetUIView(UIConfig.GuidePanel).GetComponent<GuideControl>().StoreNextMinStep()); 
                GameObject.Find("Guide").SendMessage("IsNextGuide", SendMessageOptions.DontRequireReceiver);
            }
        }
        catch 
        {
            
        }
        //}
        //add fightable building type
        if (resp.getEventType() == 6)
        {
            if (resp.getBuildingState() == 0)
            {
                resp.setEventType(1);
            }
            else
            {
                Dictionary<string, MapGoodsInfo> goods = this._levelModel.LandMapData.Goods;
                if (goods == null)
                    return;
                MapGoodsInfo mapInfo;
                if (!goods.TryGetValue(resp.getEventPointId().ToString(), out mapInfo))
                    return;
                resp.setEventType(mapInfo.nextEventType);
            }
        }
        //end add fightable building type
        EventPointType eventType = (EventPointType)resp.getEventType(); // 1-战斗 2-传送 3-宝箱 
        int toNextMessionNo = resp.getToMissionId(); //去往哪一个PVE地图 

        Debug.Log(string.Format("Receive pve event data: eventType:{0} # eventPointId:{1} \n items:{2}  @ coordinate:{3} @ toMissionId:{4}", eventType, resp.getEventPointId(),resp.getItems(),resp.getCoordinate(), resp.getToMissionId()));

        switch (eventType)
        {
            case EventPointType.Fight:
                Debug.Log("resp.getPveTalk() = " + resp.getPveTalk());
                if (XMLManager.PVETalk.GetNPCTalkContentByNo(resp.getPveTalk()) == null)
                    FightEventPointHandle(resp.getEventPointId(), resp.getList(), resp.getFastFight());
                else
                {
                    PVETalkControl ptc = PVETalkControl.GetInstance();
                    ptc.completeDel = () => FightEventPointHandle(resp.getEventPointId(), resp.getList(), resp.getFastFight());
                    ptc.StartTalk(resp.getPveTalk());
                }
                break;

            case EventPointType.Transport:
                TransportEventPointHandle(resp.getCoordinate()); //x,y
                break;

            case EventPointType.Treasure:
                TreasureEventPointHandle(resp.getEventPointId(), resp.getItems()); //掉落 id:num;id:num
                //加一个进度
                PVEProcessFacade.ImproveProgress();
                PVETargetProcessFacade.GetInstance().UpdateTargetProgress(OccupyedBuildingIds, DestroyMonsterIds, PVEProcessFacade.NowProgress);
                break;

            case EventPointType.Res_Building:
                Debug.Log("Res_Building --- resp.getBuildingState() = " + resp.getBuildingState());
                ResourceBuildingEventHandle(resp.getEventPointId(), resp.getBuildingState());
                if (!occupiedBuildingId.Contains(resp.getEventPointId().ToString()))
                {
                    //加一个进度
                    PVEProcessFacade.ImproveProgress();
                    occupiedBuildingId.Add(resp.getEventPointId().ToString());////Remove
                    //加过关进度
                    PVETargetProcessFacade.GetInstance().UpdateTargetProgress(OccupyedBuildingIds, DestroyMonsterIds, PVEProcessFacade.NowProgress);
                }
                break;

            case EventPointType.Army_Building:
                ArmyBuildingEventHandle(resp.getEventPointId(), resp.getBuildingState());
                ///10.08 改成领取兵种后才计数
                //if (!occupiedBuildingId.Contains(resp.getEventPointId().ToString()))
                //{
                //    //加一个进度
                //    PVEProcessFacade.ImproveProgress();
                //    occupiedBuildingId.Add(resp.getEventPointId().ToString());//Remove
                //}

                //11.19 取消“接受兵种加入”流程，直接获取
                if (!occupiedBuildingId.Contains(resp.getEventPointId().ToString()))
                {
                    //加一个进度
                    //Debug.Log("啦啦！占领，拿兵 ！resp.getEventPointId().ToString() = " + resp.getEventPointId());
                    PVEProcessFacade.ImproveProgress();
                    occupiedBuildingId.Add(resp.getEventPointId().ToString());//Remove
                    //加过关进度
                    PVETargetProcessFacade.GetInstance().UpdateTargetProgress(OccupyedBuildingIds, DestroyMonsterIds, PVEProcessFacade.NowProgress);
                }
                _levelModel.CheckAndOccupy(resp.getEventPointId().ToString());
                break;

            default:
                break;
        }        
    }

    /// <summary>
    /// 更新探索进度，过关进度，删除怪点
    /// </summary>
    public void QuickFightWin()
    {
        if ((fightTargetId != -1) && (!destroyedMonster.Contains(fightTargetId.ToString())))
        {
            //加一个进度
            PVEProcessFacade.ImproveProgress();
            destroyedMonster.Add(fightTargetId.ToString());////Remove
            //加过关进度
            //PVETargetProcessFacade.GetInstance().UpdateTargetProgress(OccupyedBuildingIds, DestroyMonsterIds, PVEProcessFacade.NowProgress);
            EventPointManager.GetInstance.DestroyEventPoint(fightTargetId.ToString());
            fightTargetId = -1;
        }
    }

    /// <summary>
    /// 原通关奖励，现在的探索完成奖励
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnExplorePassRewardExecute(MessageBody messageBody)
    {
        PassRewardResp resp = messageBody as PassRewardResp;
        int flag = resp.getFlag();
        if (flag == 0)
            return;
        int missionNo = resp.getMissionId();
        string rewards = resp.getReward();
        Debug.Log("==OnPassRewardExecute==" + flag + "," + missionNo + "," + rewards);
        //PassRewardPanelControl uiPanelControl = GUIManager.Instance.AddAndGetUIView(UIConfig.PassRewardPanel).GetComponent<PassRewardPanelControl>();
        //if (uiPanelControl != null)
        //    uiPanelControl.SetData(flag, TransformDropStr(rewards));
        DelayTimeTipsData.flagE = resp.getFlag();
        DelayTimeTipsData.rewardsE = resp.getReward();
        DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.ExplorePass;

        GameObject viewObject = GUIManager.Instance.GetUIView(UIConfig.DelayTimeTipsPanel);
        if (viewObject)
        {
            viewObject.GetComponent<DelayTimeTipsControl>().SetPanel();
        }
        ////现在不强行离开关卡，故为了让服务器刷新关卡缓存，离开--解决可以重复探索通关的bug
        //Utility.SendNetPacket(MSGID_C2S.C2S_PVE_LEAVE_LEVEL_REQ, null);
    }

    /// <summary>
    /// 新过关奖励——指达成condition表中的要求
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnPassTargetRewardResp(MessageBody messageBody)
    {
        PassTargetRewardResp response = messageBody as PassTargetRewardResp;

        if (response != null)
        {
            Debug.Log("Map completed!");
            //string rewards = response.getReward();
            //DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.AchieveTarget;
            //AchieveTargetPanelControl uiPanelControl = GUIManager.Instance.AddAndGetUIView(UIConfig.AchieveTargetPanel).GetComponent<AchieveTargetPanelControl>();
            //if (uiPanelControl != null)
            //    uiPanelControl.SetData(response.getMissionId(), TransformDropStr(rewards));//this._levelModel.CurrLocationLevel 由于PassTargetRewardResp 可能比 进入关卡 消息先发送过来，故CurrLocationLevel可能未被赋值，不可靠11.22
            DelayTimeTipsData.missionId = response.getMissionId();
            DelayTimeTipsData.rewards = response.getReward();
            DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.AchieveTarget;
            
            GameObject viewObject = GUIManager.Instance.GetUIView(UIConfig.DelayTimeTipsPanel);
            if (viewObject)
            {
                viewObject.GetComponent<DelayTimeTipsControl>().SetPanel();
            }
        }
    }

    public void OnPVETalkMsg(MessageBody messageBody)
    {
        PveTalkResp response = messageBody as PveTalkResp;
        if (response != null )
        {
            if (XMLManager.PVETalk.GetNPCTalkContentByNo(response.getPveTalk()) == null)
                return;
            if (Application.loadedLevelName.Equals("2_GamePVE"))
            {
                Debug.Log("Automatic dialogue triggered." + response.getPveTalk());
                int talkNo = response.getPveTalk();
                Debug.Log("talkNo = " + talkNo);
                PVETalkControl ptc = PVETalkControl.GetInstance();
                ptc.StartTalk(talkNo);
            }
            else
            {
                Debug.Log("Automatic dialogue triggered.");
                PVETalkControl.DelayTalkNo = response.getPveTalk();
            }
        }
    }

    /// <summary>
    /// 处理服务器传回的
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnLeavePveScene(MessageBody messageBody)
    {
        Debug.Log("===OnLeavePVEScene===  levelId = " + levelId);

        if (this._levelModel != null && levelId  <= 0)//10.28 阻止在进行任务引导关卡时二次请求跳转主关卡界面..前提：改了最最后一关的“已通关”显示（原机制下必须有nextmap才算此关通关）. levelId == -1
        {
            //EventManager.PostEvent(ObjectEvent.PVE_INTO_WORLD_MAP, new MissionTrackParam() { LevelId = this._levelModel.CurrLocationLevel });
            //11.20 修改成直接回城
            if (!this._levelModel.TranportMaps)
                EventManager.PostEvent(ObjectEvent.PVE_RETURN_CITY, null);
        }
    }

    private void FightEventPointHandle(int eventPointId, ArrayList list, byte fastFight)
    {
        if (this._levelModel == null || eventPointId <= 0) 
            return;
        currentTargetId = eventPointId;
        fightTargetId = eventPointId;
        Dictionary<string, MapGoodsInfo> goods = this._levelModel.LandMapData.Goods;
        if (goods == null)
            return;
        MonsterInvasionInfo monsterInvasionInfo = XMLManager.MonsterInvasionInfo.GetInfoById(eventPointId);
        MapGoodsInfo mapInfo;
        if ((!goods.TryGetValue(eventPointId.ToString(), out mapInfo)) && (monsterInvasionInfo == null))
            return;
        FightXMLInfo fightXmlInfo;
        if (monsterInvasionInfo != null)
        {
            fightXmlInfo = XMLManager.FightInfo.GetFightInfo(monsterInvasionInfo.FightArmy);
            fastFight = 0;
        }
        else
        {
            fightXmlInfo = XMLManager.FightInfo.GetFightInfo(mapInfo.eventDataNo);
        }

        if (fightXmlInfo == null)
            return;

        Global.TargetId = fightXmlInfo.No;
        Global.FIGHT_MAP = fightXmlInfo.Map;
        Global.FIGHT_LIGHTMAP = fightXmlInfo.Lightmap;
        if (fightXmlInfo.CompaignMap != 0)
        {
            Global.BATTLESTATE = Global.BattleState.PveAndSiegeBattle;
            CompaignMapXMLInfo compaignMapXmlInfo = XMLManager.CompaignMapInfo.GetCompaignMapInfo(fightXmlInfo.CompaignMap);
            Global.SiegeRace = compaignMapXmlInfo.WallType;
        }
        else
        {
            Global.BATTLESTATE = Global.BattleState.PveBattle;
        }
        if (fightXmlInfo != null)
        {
            List<FightOverInfo> enemyArmyList = new List<FightOverInfo>(); //敌方列表
            enemyArmyList.Add(new FightOverInfo("" + fightXmlInfo.Monster1, fightXmlInfo.MonsterNum1, 0, 0, fightXmlInfo.MonsterStart1));
            enemyArmyList.Add(new FightOverInfo("" + fightXmlInfo.Monster2, fightXmlInfo.MonsterNum2, 1, 0, fightXmlInfo.MonsterStart2));
            enemyArmyList.Add(new FightOverInfo("" + fightXmlInfo.Monster3, fightXmlInfo.MonsterNum3, 2, 0, fightXmlInfo.MonsterStart3));
            enemyArmyList.Add(new FightOverInfo("" + fightXmlInfo.Monster4, fightXmlInfo.MonsterNum4, 3, 0, fightXmlInfo.MonsterStart4));
            enemyArmyList.Add(new FightOverInfo("" + fightXmlInfo.Monster5, fightXmlInfo.MonsterNum5, 4, 0, fightXmlInfo.MonsterStart5));
            HeroCurInfo myHeroInfo = null;
            foreach (HeroCurInfo heroInfo in HeroListManager.mHeroList)
            {
                if (heroInfo.Status == 1)
                {
                    myHeroInfo = heroInfo;
                    break;
                }
            }
            List<FightOverInfo> myArmyList = new List<FightOverInfo>(); //我方列表
            if (myHeroInfo != null)
            {
                foreach(AssignArmyInfo assinfo in list)
                {
                    AssignArmyInfo armyInfo = assinfo;
                    if (armyInfo.getHeroId() == myHeroInfo.ID)
                    {
                        string armyStr = armyInfo.getArmyInfo();
                        string[] armys = armyStr.Split(';');
                        if (armys != null && armys.Length > 0)
                        {
                            for (int idx = 0; idx < armys.Length; idx++)
                            {
                                string[] armyItem = armys[idx].Split(':');
                                if (armyItem.Length == 5)
                                {
                                    FightOverInfo fi = new FightOverInfo(armyItem[1], int.Parse(armyItem[3]), int.Parse(armyItem[0]), int.Parse(armyItem[2]), int.Parse(armyItem[4]));
                                    myArmyList.Add(fi);
                                }
                            }
                        }
                    }
                }
            }
            //string majorArmy = HeroListManager.majorArmy;
            //if (majorArmy != null && !majorArmy.Equals(""))
            //{
            //    string[] contents = majorArmy.Split(';');
            //    for (int idx = 0; idx < contents.Length; idx++)
            //    {
            //        if (contents[idx].Length < 1)
            //            continue;
            //        if (int.Parse(contents[idx].Split(':')[2]) == 0)
            //        {
            //            //英雄
            //        }
            //        else
            //        {
            //            FightOverInfo armyInfo = new FightOverInfo(contents[idx].Split(':')[0], int.Parse(contents[idx].Split(':')[1]), int.Parse(contents[idx].Split(':')[2]));
            //            myArmyList.Add(armyInfo);
            //        }
            //    }
            //}
            MonsterHeroInfo enemyHeroInfo = XMLManager.MonsterHero.GetMonsterHeroInfo(fightXmlInfo.HeroId);
            ///战斗勋章&行动力 更改 - 改为判断战斗勋章
            if(RoleInfo.fightValue >= XMLManager.baseInfo.GetBaseInfo().ConsumeFight)
            //if (RoleInfo.action >= XMLManager.baseInfo.GetBaseInfo().ActionUse)
            {
                GUIManager.Instance.AddUIView(UIConfig.FightReadyPanel);
                GUIManager.Instance.GetUIView(UIConfig.FightReadyPanel).GetComponent<FightReadyControl>().SetDate(myArmyList, enemyArmyList, enemyHeroInfo, fastFight);
            }
            else
            {
                ///战斗勋章&行动力 更改 - 弹出购买战斗勋章窗口 - 待改
                //if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) != null)
                //    GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
                //GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
                //GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>().SetDialogBoxContent(UITextConfig.Instance.GetUIText("RoleActionError"));
                //UnityTimer.Start(GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>(), 3.0f, delegate 
                //{
                //    if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) != null)
                //        GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
                //});
                UISocketControl.ShowBuyMFPointDialogBox(1);
            }
        }
    }

    private void TransportEventPointHandle(string transTo)
    {
        Debug.Log("==@@TransportEventPointHandle@@==transTo:" + transTo);
        string[] trans = transTo.Split(',');
        PVEAnimationController animController = PVEAnimationController.GetInstance();
        if (animController != null)
        {
            animController.SetResetLocation(int.Parse(trans[0]), int.Parse(trans[1]));   
        }
        AudioManagerControl.Instance.PlayAudio(AudioType.Transmit);
    }

    private void TreasureEventPointHandle(int eventPointNo, string dropItemStr)
    {
        Debug.Log("==@@TreasureEventPointHandle@@==eventPointNo:" + eventPointNo + "," + dropItemStr);
        List<DropItemEntity> dropItems = TransformDropStr(dropItemStr);
        if (dropItems != null)
        {
            this._levelModel.TreasureRewardHandle(eventPointNo, dropItems);
            int dropItemId = int.Parse(dropItemStr.Split(':')[0]);
            if (dropItemId != 101 && dropItemId != 102 &&
                dropItemId != 103 && dropItemId != 104)
            {
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_baoxiang);
            }
        } ///防沉迷， 即使不掉落也销毁宝箱
        else
        {
            EventPointManager.GetInstance.DestroyEventPoint(eventPointNo.ToString());
        }
    }

    public void ResourceBuildingEventHandle(int eventPointNo, int state)
    {
        Debug.Log("==@@ResourceBuildingEventHandle@@==eventPointNo:" + eventPointNo);
        if (this._levelModel.LandMapData != null)
        {
            MapGoodsInfo mapGoodInfo;
            if (this._levelModel.LandMapData.Goods.TryGetValue("" + eventPointNo, out mapGoodInfo))
            {
                //GUIManager.Instance.AddAndGetUIView(UIConfig.OccupyGoldBuildingPanel).GetComponent<OccupyGoldBuildingPanelControl>().SetData(mapGoodInfo, state);
                DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.ResourceBuildingTip;
                DelayTimeTipsData.goodsOfResource = mapGoodInfo;
                DelayTimeTipsData.stateR = state;
                GameObject viewObject = GUIManager.Instance.GetUIView(UIConfig.DelayTimeTipsPanel);
                if (viewObject)
                {
                    viewObject.GetComponent<DelayTimeTipsControl>().SetPanel();
                }
            }
        }
    }

    public void ArmyBuildingEventHandle(int eventPointNo, int state)
    {
        Debug.Log("==@@ArmyBuildingEventHandle@@==eventPointNo:" + eventPointNo + "," + state);
        if (this._levelModel.LandMapData != null)
        {
            MapGoodsInfo mapGoodInfo;
            if (this._levelModel.LandMapData.Goods.TryGetValue("" + eventPointNo, out mapGoodInfo))
            {
                ////if(state == 1) //已占领
                ////{
                ////    ; //GUIManager.Instance.AddAndGetUIView(UIConfig.OccupyArmyTipPanel).GetComponent<OccupyArmyTipPanelControl>();
                ////}
                ////else
                ////{
                //    GUIManager.Instance.AddAndGetUIView(UIConfig.OccupyArmyBuildingPanel).GetComponent<OccupyArmyBuildingPanelControl>().SetData(this._levelModel.CurrLocationLevel, mapGoodInfo, state);
                ////}
                DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.ArmyBuildingTip;
                DelayTimeTipsData.missionIdA = this._levelModel.CurrLocationLevel;
                DelayTimeTipsData.goodsOfArmy = mapGoodInfo;
                DelayTimeTipsData.stateA = state;
                GameObject viewObject = GUIManager.Instance.GetUIView(UIConfig.DelayTimeTipsPanel);
                if (viewObject)
                {
                    viewObject.GetComponent<DelayTimeTipsControl>().SetPanel();
                }
            }
        }
        
    }

    public void OnHeroMove(MessageBody messageBody)
    {
        

        CoordinateRecordResp resp = messageBody as CoordinateRecordResp;
        
        if (resp.getResult() != ResultInfo.SUCCESS)
        {
            //移动失败
            ChatModel chatModel = ModelManager.GetModel<ChatModel>();
            if (chatModel != null)
                chatModel.BroadcastSystemInfo(Global.Result.getErrorInfo(resp.getResult()));

            //玩家坐标
            PVEAnimationController animController = PVEAnimationController.GetInstance();
            if (animController != null)
                animController.SetResetLocation(resp.getX(), resp.getY(), false);


            Debug.Log(string.Concat(new object[] { "==OnHeroMove==" , Global.Result.getErrorInfo(resp.getResult()), "|", resp.getAction()}));

            return;
        }

        //扣除行动力
        //int newAction = RoleInfo.action - resp.getAction();
        //if (newAction < 0) newAction = 0;

        //RoleInfo.action = newAction;
        ////int movePoint = RoleInfo.moveValue - resp.getAction();
        ////if (movePoint < 0) movePoint = 0;
        ////RoleInfo.moveValue = movePoint;
        ////Debug.Log("RoleInfo.moveValue = " + RoleInfo.moveValue);
        //////刷新UI
        ////EventManager.PostEvent(ObjectEvent.MOVEPOINT_RESUME, null);
        //刷新UI
        //EventManager.PostEvent(ObjectEvent.ROLE_RES_CHANGE, null);
    }

    /// <summary>
    /// 转换服务器传来的扫荡掉落
    /// </summary>
    /// <param name="dropItemStr">格式: id1:num,id2:num,id3:num; ":"分隔Id与数量 ","分隔每次产生的金币等等 ";"分隔不同的扫荡次数</param>
    /// <returns></returns>
    public List<DropItemEntity> TransformDropStr(string dropItemStr)
    {
        if (dropItemStr == null || dropItemStr.Trim().Length == 0)
            return null;

        List<DropItemEntity> list = new List<DropItemEntity>();
        string[] dropItems = CheckPartitionString(dropItemStr, ';');
        for (int i = 0; i < dropItems.Length; i++)
        {
            string[] dropParams = CheckPartitionString(dropItems[i], ',');
            for (int j = 0; j < dropParams.Length; j++)
            {
                string[] dropAttributes = CheckPartitionString(dropParams[j], ':');
                list.Add(new DropItemEntity(int.Parse(dropAttributes[0]), int.Parse(dropAttributes[1])));
            }
        }

        return list;
    }

    /// <summary>
    /// 检查分割字符串
    /// </summary>
    /// <param name="formatString">原字符串</param>
    /// <param name="sqlit">截取字符</param>
    /// <returns></returns>
    private string[] CheckPartitionString(string formatString, char sqlit)
    {
        if (formatString.LastIndexOf(sqlit) == formatString.Length - 1)
            return formatString.Substring(0, formatString.Length - 1).Split(sqlit);

        return formatString.Split(sqlit);
    }
}

public enum EventPointType
{
    /// <summary>
    /// 未知
    /// </summary>
    Unknown,
    /// <summary>
    /// 战斗 - Fightinfo.xml
    /// </summary>
    Fight,
    /// <summary>
    /// 传送 - Transmit.xml
    /// </summary>
    Transport,
    /// <summary>
    /// 宝箱/掉落 - Drop.xml
    /// </summary>
    Treasure,
    /// <summary>
    /// 资源建筑 - ResourcesBuild.xml
    /// </summary>
    Res_Building,
    /// <summary>
    /// 招兵建筑 - RecruitBuild.xml
    /// </summary>
    Army_Building
}
