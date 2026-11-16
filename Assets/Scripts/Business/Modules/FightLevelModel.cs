using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 战斗副本地图模型
/// </summary>
public class FightLevelModel : ModelBase
{
    public float fogRadius = 25f;
    private Dictionary<int, MissionPointInfo> missionDic; //关卡数据<missNo, missInfo>
    private Dictionary<int, List<int>> areaSubLevelDic = new Dictionary<int, List<int>>();
    private EventPointManager _eventPointManager; //所以EventPoint GameObject对象
    private LandMapData _landMapData; //当前关卡地图数据

    private int currPassToLevelNo; //当前通关到的关卡
    private int currLocationLevel; //当前所在关卡

    private PVEAnimationController heroAnim; //英雄动画控制

    //传送门在地图之间传送标识
    private bool tranportMaps = false;

    /// <summary>
    /// 传送门在地图之间传送标识
    /// </summary>
    public bool TranportMaps
    {
        get
        {
            bool tmp = this.tranportMaps;
            if (this.tranportMaps)
                tranportMaps = false;
            return tmp;
        }
    }

    public FightLevelModel() : base()
    {
    }

    public override void PostInit()
    {
        missionDic = new Dictionary<int, MissionPointInfo>();
        _landMapData = null;
    }

    /// <summary>
    /// 初始化所有关卡信息
    /// </summary>
    /// <param name="currLevelNo">当前关卡(当前关卡之前的进度全部100%，之后的 0)</param>
    /// <param name="progress">进度</param>
    private void LoadAndInitMission(int currLevelNo, int progress, string hardPass = "")
    {
        int setProgress;
        MissionMapXMLLoader xmlLoader = XMLManager.MissionMap;
        foreach (int levelNo in xmlLoader.Datas.Keys)
        {
            if (levelNo > currLevelNo)
                setProgress = 0;
            else if (levelNo < currLevelNo)
                setProgress = Global.MISSION_PASS_PROGRESS;
            else
                setProgress = progress;

            missionDic.Add(levelNo, new MissionPointInfo(levelNo, setProgress));
            int hardStageId = XMLManager.MissionMap.GetMissionMapInfo(levelNo).HardModelNo;
            if (!missionDic.ContainsKey(hardStageId))
                missionDic.Add(hardStageId, new MissionPointInfo(hardStageId, 0));
        }
        if (string.IsNullOrEmpty(hardPass))
            return;
        string[] hardPassStrs = hardPass.Split(',');
        foreach (string hardStageIdStr in hardPassStrs)
        {
            int hardStageId;
            if (int.TryParse(hardStageIdStr, out hardStageId))
            {
                missionDic[hardStageId] = new MissionPointInfo(hardStageId, Global.MISSION_PASS_PROGRESS);
            }
        }
    }

    /// <summary>
    /// 检查并更新关卡进度
    /// </summary>
    /// <param name="currLevelNo">关卡ID</param>
    /// <param name="progress">进度</param>
    /// <returns></returns>
    public void CheckAndUpdateMission(int currLevelNo, int progress, string hardPass = "")
    {
        this.currPassToLevelNo = currLevelNo;
        MissionPointInfo missionInfo = GetMissionBean(currLevelNo);
        if (missionInfo != null) //对象不等null,表示非第一次初始化.
        {
            missionInfo.Progress = progress;
            return;
        }

        LoadAndInitMission(currLevelNo, progress);
    }

    /// <summary>
    /// 打开关卡面板(Set数据)
    /// </summary>
    /// <param name="missionNo"></param>
    public void OpenMissionLevel(int missionNo)
    {
        MissionMapXMLInfo levelXmlInfo = XMLManager.MissionMap.GetMissionMapInfo(missionNo);
        if (levelXmlInfo != null)
        {
            FightLevelModel levelModel = ModelManager.GetModel<FightLevelModel>();
            if (levelModel != null)
            {
                MissionPointInfo missionInfo = levelModel.GetMissionBean(missionNo);
            }
        }
    }

    /// <summary>
    /// 加载pve场景英雄资源
    /// </summary>
    /// <param name="heroInfo"></param>
    public void LoadHeroAsset(HeroCurInfo heroInfo)
    {

        GameObject empty = new GameObject() { name = "Player" };
        //解决层级问题，将player 游戏物体的z坐标设为-1
        Vector3 heroPos = PathUtils.GridToWorld(heroInfo.CurrX, heroInfo.CurrY);
        heroPos.z = -1;
        empty.transform.localPosition = heroPos;//PathUtils.GridToWorld(heroInfo.CurrX, heroInfo.CurrY);
        empty.AddComponent<UIPanel>();

        HeroInfo heroXmlInfo = XMLManager.HeroInfo.GetHeroInfoByNo(heroInfo.ID);
        if (heroXmlInfo == null)
        {
            Debug.LogError("LoadHeroAsset failed: ID not found in hero.xml: " + heroInfo.ID);
            return;
        }

        Object heroAsset =  InitGame.Instance.GetCurrentSceneAssetPrefabObjectType(heroXmlInfo.HeroSequenceImge);//Resources.Load(UrlManager.GAME_PVE_HERO_DIRECTORY + heroXmlInfo.HeroSequenceImge); 
        if (heroAsset == null)
        {
            Debug.Log("LoadHeroAsset Failed! Prefab is not find，No=" + heroInfo.ID);
            return;
        }
        GameObject roleAsset = UnityEngine.Object.Instantiate(heroAsset, new Vector3(0, 0, 0), Quaternion.identity) as GameObject;
        roleAsset.name = "" + heroXmlInfo.HeroSequenceImge;
        
        ////加一层节点以固定角色英雄资源的z为-1
        //GameObject pivot = new GameObject() { name = "Pivot" };
        //pivot.AddComponent<UIPanel>();
        //GameObjectTools.SetParent(pivot, empty, true);
        //pivot.transform.localPosition = new Vector3(0, 0, -1);
        //GameObjectTools.SetParent(roleAsset, pivot, false);
        GameObjectTools.SetParent(roleAsset, empty, false);
        GameObjectTools.SetLayers(empty, LayerMask.NameToLayer("Player"), -1);
        GameObject heroEffect = AddHeroEffect(empty, new Vector3(0, -18f, 0.1f)).gameObject;
        //加行走特效
        Object smokeAsset = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("effect_yanchen");//Resources.Load(UrlManager.GAME_PVE_HERO_SMOKE_EFFECT_PATH);
        if (smokeAsset == null)
        {
            Debug.Log("LoadSmokeAsset Failed! Prefab is not find");
            return;
        }
        GameObject smoke = UnityEngine.Object.Instantiate(smokeAsset, new Vector3(0, 0, 0), Quaternion.identity) as GameObject;
        GameObjectTools.SetParent(smoke, empty, false);
        smoke.transform.localPosition = new Vector3(14, -20, 0);
        smoke.SetActive(false);
        //相机跟随
        Utility.GetMainCamera().SetidealPos(empty.transform.position);

        //增加动画控制组件
        heroAnim = empty.AddComponent<PVEAnimationController>();

        FogOfWarBase fogOfWar = Object.FindObjectOfType(typeof(FogOfWarBase)) as FogOfWarBase;
        if (fogOfWar)
        {
            Vector2 center = new Vector2(empty.transform.localPosition.x / 1024f, -empty.transform.localPosition.y / 1536f);
            fogOfWar.PostCircle(center, fogRadius);
        }
        //GameObject revealer = new GameObject() { name = "Revealer" };
        //revealer.AddComponent<FOWRevealer>();
        //GameObjectTools.SetParent(revealer, empty, false);
        //revealer.transform.localRotation = Quaternion.Euler(new Vector3(90, 0, 0));
        if (heroAnim != null)
        {
            heroAnim.heroGameObject = roleAsset;
            heroAnim.heroEffect = heroEffect;
            heroAnim.heroSmoke = smoke;
            heroAnim.AddHeroShowEffect(empty.transform);
            return;
        }
        
        Debug.LogError("Add PVEAnimationController Component Filed!");
    }

    private bool IsExploreComplete(int missionNo, int restNum, int passBuildingNum)
    {
        MissionMapXMLInfo levelMapXml = XMLManager.MissionMap.GetMissionMapInfo(missionNo);
        if (levelMapXml == null)
            return false;
        LandMapData mapData = GameMapCache.getLandMapData(levelMapXml.MapData);
        if (mapData == null)
            return false;
        int allNum = mapData.Goods.Values.Count;
        int passNum = allNum - restNum + passBuildingNum;
        allNum -= mapData.GetGoodsByType(EventPointType.Transport).Count;
        return passNum >= allNum;
    }

    public float ShowProgress(int missionNo, int restNum, int passBuildingNum)//int eventNum, int passBuildingNum)
    {
        MissionMapXMLInfo levelMapXml = XMLManager.MissionMap.GetMissionMapInfo(missionNo);
        if (levelMapXml == null)
            return 0;
        LandMapData mapData = GameMapCache.getLandMapData(levelMapXml.MapData);
        if (mapData == null)
            return 0;
        int allNum = mapData.Goods.Values.Count;
        
        int passNum = allNum - restNum + passBuildingNum;
        Debug.Log(string.Format("allNum = {0}, restNum = {1}, passBuildingNum = {2}", allNum, restNum, passBuildingNum));
        allNum -= mapData.GetGoodsByType(EventPointType.Transport).Count;
        if (Singleton<MonsterInvadeInfoCareTaker>.Instance.HasBoss(missionNo))
            allNum++;
        //eventNum -= mapData.GetGoodsByType(EventPointType.Transport).Count;
        PVEProcessFacade.SetProgress(passNum, allNum);
        return passNum / (float)allNum;
    }

    public List<string> CaculateDestroyedMonster(int missionNo, string[] restEventId)
    {
        HashSet<string> fightEventIds = new HashSet<string>();
        MissionMapXMLInfo levelMapXml = XMLManager.MissionMap.GetMissionMapInfo(missionNo);
        if (levelMapXml == null)
            return null;
        LandMapData mapData = GameMapCache.getLandMapData(levelMapXml.MapData);
        foreach (MapGoodsInfo mgi in mapData.GetGoodsByType(EventPointType.Fight))
            fightEventIds.Add(mgi.no);
        fightEventIds.ExceptWith(restEventId);
        return new List<string>(fightEventIds);
    }

    /// <summary>
    /// 加载pve场景中事件点资源
    /// </summary>
    /// <param name="eventPointParams"></param>
    public void LoadEventPointAsset(int missionNo, List<string> eventPointParams, List<string> resBuildingPointParams, List<string> armyBuildingPointParams, byte fogFlag)
    {
        MissionMapXMLInfo levelMapXml = XMLManager.MissionMap.GetMissionMapInfo(missionNo);
        if (levelMapXml == null)
        return;

        LandMapData mapData;
        if (XMLManager.MissionMap.IsHardModel(missionNo))
            mapData = GameMapCache.getLandMapData("map_" + missionNo);
        else
            mapData = GameMapCache.getLandMapData(levelMapXml.MapData);
        if (mapData == null)
            return;

        List<MapGoodsInfo> eventPointGoods = new List<MapGoodsInfo>();
        List<MapGoodsInfo> resBuildingGoods = new List<MapGoodsInfo>();
        List<MapGoodsInfo> armyBuildingGoods = new List<MapGoodsInfo>();

        foreach (MapGoodsInfo entityValue in mapData.Goods.Values)
        {
            switch (entityValue.eventType)
            {
                case (int)EventPointType.Res_Building:
                    resBuildingGoods.Add(entityValue);
                    break;

                case (int)EventPointType.Army_Building:
                    armyBuildingGoods.Add(entityValue);
                    break;
                //add fightable building type
                case 6:
                    Debug.Log("type 6 ~~ fightable building~~~entityValue.nextEventType = " + entityValue.nextEventType);
                    if(entityValue.nextEventType == (int)EventPointType.Res_Building)
                        resBuildingGoods.Add(entityValue);
                    else if(entityValue.nextEventType == (int)EventPointType.Army_Building)
                        armyBuildingGoods.Add(entityValue);
                    break;
                //end add fightable building type
                default:
                    if (eventPointParams.Contains(entityValue.no))
                    {
                        eventPointGoods.Add(entityValue); //取到所有eventPoint
                    }
                    break;
            }
        }

        //生成根目录
        GameObject baseEmpty = new GameObject() { name = "EventPoints" };
        baseEmpty.AddComponent<UIPanel>();
        _eventPointManager = baseEmpty.AddComponent<EventPointManager>();
        //添加hover检测器
        ScreenRaycaster ray = baseEmpty.AddComponent<ScreenRaycaster>();
        ray.Cameras = new Camera[]{ Camera.main};
        FingerHoverDetector fhd = baseEmpty.AddComponent<FingerHoverDetector>();
        fhd.Raycaster = ray;

        InstanceOtherPointObj(eventPointGoods, baseEmpty);
        InstanceBuildingObj(resBuildingGoods, resBuildingPointParams, baseEmpty);
        InstanceBuildingObj(armyBuildingGoods, armyBuildingPointParams, baseEmpty);
        InstanceBoss(missionNo, baseEmpty);
        //初始化迷雾
        //11.22修改关闭迷雾条件为探索完所有地图事件点
        InitFogOfWar(missionNo, fogFlag == 1);
        _eventPointManager.StartTalkTimer();
        int npcLayer = LayerMask.NameToLayer("NPC");
        GameObjectTools.SetLayers(baseEmpty, npcLayer, -1);
    }

    private void InitFogOfWar(int missionNo, bool exploreComplete)
    {
        FogOfWarBase fogOfWar = Object.FindObjectOfType(typeof(FogOfWarBase)) as FogOfWarBase;
        //Debug.Log("missionNo = " + missionNo);
        //pass
        if (exploreComplete)//CheckMissionUnlock(missionNo))// 11.22
        {
            Debug.Log("is pass and fogOfWar = " + fogOfWar);
            if (fogOfWar)
            {
                fogOfWar.Deserialize(null);
            }
        }
        else
        {
            //Debug.Log("is not pass and fogOfWar =" + fogOfWar + ", progress is " + GetMissionBean(missionNo).Progress);
            if (fogOfWar)//&& RoleInfo.ResetFog == false)/////因为已经有服务器的标志和本地迷雾分为各自一个了，于是不需要判断条件&& GetMissionBean(missionNo).Progress != 0 
            {
                byte[] data;
                if(missionNo > 0)
                    data = StorageFoWData.Read(StorageFoWData.saveFileName + RoleInfo.roleId + missionNo);
                else
                    data = StorageFoWData.Read(StorageFoWData.saveFileName + RoleInfo.roleId);
                if(data != null)
                    fogOfWar.Deserialize(data);
            }
        }
        if (fogOfWar != null)
        {
            GameObject fogLayer = UnityEngine.GameObject.Find("/Terrain/Fog");
            if (fogLayer != null)
            {
                UnityTimer.Start(fogOfWar, 10f, delegate
                {
                GameObject cloudCopy = NGUITools.AddChild(fogLayer, fogLayer.transform.Find("FlowCloud").gameObject);
                cloudCopy.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, 270));
                cloudCopy.transform.localPosition = new Vector3(-289f, -200, -80);
                GameObject yun = cloudCopy.transform.Find("yun0").gameObject;
                if(yun != null)
                    Object.Destroy(yun);
                });
            }
        }
    }

    /// <summary>
    /// 防止异常情况：强制退出程序时迷雾没有保存但英雄坐标点已更新到服务器，导致再登陆时英雄处于迷雾中看不到
    /// </summary>
    /// <param name="heroInfo"></param>
    public void ExploreHeroPosition(HeroCurInfo heroInfo)
    {
        Vector3 heroPos = PathUtils.GridToWorld(heroInfo.CurrX, heroInfo.CurrY);
        heroPos.z = -1;
        FogOfWarBase fogOfWar = Object.FindObjectOfType(typeof(FogOfWarBase)) as FogOfWarBase;
        if (fogOfWar)
        {
            Vector2 center = new Vector2(heroPos.x / 1024f, -heroPos.y / 1536f);
            FogOfWar fow = fogOfWar as FogOfWar;
            if (!fow.IsExplored(center, true))
                fogOfWar.PostCircle(center, fogRadius);
        }
    }

    private void InstanceBuildingObj(List<MapGoodsInfo> allList, List<string> occupyList, GameObject parent)
    {
        foreach (MapGoodsInfo goodInfo in allList)
        {
            //string assetFullPath = UrlManager.GAME_PVE_GOODS_PATHDOT_PATH + goodInfo.icon;
            if (goodInfo.no.Equals("400022"))
                Debug.Log("goodInfo.no == 400022");
            GameObject eventPointObj = InitGame.Instance.GetCurrentSceneAssetPrefab("building");//Resources.Load(assetFullPath) as GameObject;
            if (eventPointObj == null)
            {
                Debug.Log("==InstanceResBuildingObj is null==" + goodInfo.icon);//assetFullPath);
                continue;
            }
            GameObject empty = new GameObject() { name = goodInfo.no.ToString() };
            empty.transform.position = PathUtils.GridToWorld(goodInfo.gridX, goodInfo.gridY);

            GameObject assetGameObject = UnityEngine.GameObject.Instantiate(eventPointObj) as GameObject;
            if (assetGameObject.GetComponent<UISprite>() != null)
            {
                UISprite sprite = assetGameObject.GetComponent<UISprite>();
                sprite.spriteName = goodInfo.icon;
                sprite.MakePixelPerfect();
            }
            assetGameObject.transform.parent = empty.transform;
            assetGameObject.transform.localPosition = Vector3.zero;
            assetGameObject.transform.localRotation = Quaternion.identity;
            assetGameObject.name = goodInfo.no.ToString();           

            //Vector3 baseVect = assetGameObject.transform.localScale;
            //assetGameObject.transform.localScale = new Vector3(baseVect.x * Global.IN_PVE_EVENTPOINT_ICON_SCALE_RATE, baseVect.y * Global.IN_PVE_EVENTPOINT_ICON_SCALE_RATE, 0f);

            AddCollideBox(assetGameObject, false);

            Object nameLabel = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("NameLabel");//Resources.Load(UrlManager.GAME_PVE_MAP_SINGLE_PATH + "NameLabel");
            if (occupyList.Contains(goodInfo.no))
            {
                Object occupyObj = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType(Global.GAME_PVE_OCCUPY_FLAG_NAME);//Resources.Load(UrlManager.GAME_PVE_MAP_SINGLE_PATH + Global.GAME_PVE_OCCUPY_FLAG_NAME);
                if (occupyObj != null)
                {
                    GameObject occupyGameObject = UnityEngine.GameObject.Instantiate(occupyObj) as GameObject;
                    occupyGameObject.name = Global.GAME_PVE_OCCUPY_FLAG_NAME;
                    occupyGameObject.transform.parent = empty.transform;
                    occupyGameObject.transform.localPosition = new Vector3(0, assetGameObject.transform.localScale.y / 2 + Global.GAME_PVE_OCCUPY_FLAG_OFFSET_Y, 0);
                    occupyGameObject.transform.localRotation = Quaternion.identity;
                    occupyGameObject.transform.Find("text").GetComponent<UILabel>().font = GlobalUI.GetUIFont();
                     Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@will occupy!!!");
                }
            }
                //add building's name
            else
            {
                GameObject labelObject = UnityEngine.GameObject.Instantiate(nameLabel) as GameObject;
                labelObject.transform.parent = empty.transform;

                //UILabel label = labelObject.GetComponentInChildren<UILabel>();
                //label.text = goodInfo.name;
                UISprite labelBg = labelObject.GetComponentInChildren<UISprite>();
                if (!string.IsNullOrEmpty(goodInfo.tips))
                {
                    labelBg.spriteName = goodInfo.tips;
                    labelBg.MakePixelPerfect();
                    //labelBg.transform.localScale = new Vector3(label.transform.localScale.x * label.relativeSize.x, label.transform.localScale.y * label.relativeSize.y, 0) + Vector3.one * 10;
                    labelObject.transform.localPosition = new Vector3(0, (assetGameObject.transform.localScale.y + labelBg.transform.localScale.y) * 0.5f, -1.3f);
                    //label.color = Color.gray;
                }
                else//
                    labelBg.enabled = false;//
            }

            GameObjectTools.SetParent(empty, parent, false);

            if (_eventPointManager != null)
            {
                _eventPointManager.AddChild(goodInfo.eventType, empty);
            }
        }
    }

    private void AddCollideBox(GameObject gameObj, bool isTrigger)
    {
        // Flat sprite geometry still needs nonzero depth for PhysX event contact.
        Vector3 scale = gameObj.transform.localScale;
        if (Mathf.Abs(scale.z) < 0.0001f)
        {
            scale.z = 1f;
            gameObj.transform.localScale = scale;
        }
        gameObj.AddComponent<BoxCollider>();
        gameObj.GetComponent<BoxCollider>().isTrigger = isTrigger;
        gameObj.GetComponent<BoxCollider>().size = new Vector3(this._landMapData.CollideRate, this._landMapData.CollideRate, 50f);
    }

    private void InstanceBoss(int stageId,GameObject parent)
    {
        if (!Singleton<MonsterInvadeInfoCareTaker>.Instance.HasBoss(stageId))
        {
            return;
        }
        Debug.Log("stageId = " + stageId);
        Object nameLabel = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("NameLabel");
        GameObject eventPointObj = InitGame.Instance.GetCurrentSceneAssetPrefab("building");
        GameObject npcEmpty = new GameObject() { name = stageId.ToString() };
        Vector2 pos = Singleton<MonsterInvadeInfoCareTaker>.Instance.CoordForStage(stageId);
        npcEmpty.transform.position = PathUtils.GridToWorld((int)pos.x, (int)pos.y);
        GameObject npcAsset = UnityEngine.GameObject.Instantiate(eventPointObj) as GameObject;
        npcAsset.transform.parent = npcEmpty.transform;
        npcAsset.transform.localPosition = Vector3.zero;
        //npcAsset.transform.localRotation = Quaternion.identity;
        npcAsset.name = stageId.ToString();

        UISprite monsterSprite = npcAsset.GetComponent<UISprite>();
        Debug.Log((GlobalUI.SceneAtlas == null) + "~~~~lalalalalala");
        if (!GlobalUI.SceneAtlas.ContainsKey("Army"))
            return;
        monsterSprite.atlas = GlobalUI.SceneAtlas["Army"];
        MonsterInvasionInfo mii = XMLManager.MonsterInvasionInfo.GetInfoById(stageId);
        monsterSprite.spriteName = XMLManager.ArmyInfo.GetArmyById(mii.MonsterId).getFullImage();
        monsterSprite.MakePixelPerfect();
        Vector3 npc = npcAsset.transform.localScale;
        npcAsset.transform.localScale = new Vector3(npc.x * Global.IN_PVE_EVENTPOINT_ICON_SCALE_RATE, npc.y * Global.IN_PVE_EVENTPOINT_ICON_SCALE_RATE, 0f);
        GameObject labelObject = UnityEngine.GameObject.Instantiate(nameLabel) as GameObject;
        labelObject.transform.parent = npcEmpty.transform;

        //UILabel label = labelObject.GetComponentInChildren<UILabel>();//.GetComponent<UILabel>()
        //label.text = "Boss " + mii.Name;
        //Debug.Log("label.relativeSize.y = " + label.relativeSize.y);
        //
        UISprite labelBg = labelObject.GetComponentInChildren<UISprite>();
        Transform bossMask = labelObject.transform.Find("Mask");
        bossMask.gameObject.SetActive(true);
        if (!string.IsNullOrEmpty(mii.LabelName))
        {
            labelBg.spriteName = mii.LabelName;
            labelBg.MakePixelPerfect();
            bossMask.localPosition = new Vector3(-(bossMask.localScale.x + labelBg.transform.localScale.x) * 0.5f, 0, 0);
            labelObject.transform.localPosition = new Vector3(bossMask.localScale.x * 0.5f, (npcAsset.transform.localScale.y + labelBg.transform.localScale.y) * 0.5f, -1.3f);
        }
        //
        AddMonsterEffect(npcEmpty, new Vector3(0, -25f, 0.1f));//Vector3.down * 25);
        AddCollideBox(npcAsset, false);

        GameObjectTools.SetParent(npcEmpty, parent, false);

        //if (_eventPointManager != null)
        //{
        //    _eventPointManager.AddChild(goodInfo.eventType, npcEmpty);
        //}

        //删除多余的panel
        UIPanel needlessPanel = npcEmpty.GetComponent<UIPanel>();
        if (needlessPanel)
            Object.Destroy(needlessPanel);
    }

    private void InstanceOtherPointObj(List<MapGoodsInfo> list, GameObject parent)
    {
        Object nameLabel = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("NameLabel");//Resources.Load(UrlManager.GAME_PVE_MAP_SINGLE_PATH + "NameLabel");

        foreach (MapGoodsInfo goodInfo in list)
        {
            //string assetPath = string.Empty;
            //if (goodInfo.eventType == 1)
            //    assetPath = UrlManager.GAME_PVE_MONSTER_DIRECTORY;
            //else
            //    assetPath = UrlManager.GAME_PVE_GOODS_PATHDOT_PATH;

            //string assetFullPath = assetPath + goodInfo.icon;
            GameObject eventPointObj = null;
            if (goodInfo.eventType != 2)
                eventPointObj = InitGame.Instance.GetCurrentSceneAssetPrefab("building");//Resources.Load(assetFullPath) as GameObject;
            else
                eventPointObj = InitGame.Instance.GetCurrentSceneAssetPrefab("build_chuansongmen");
            if (eventPointObj == null)
            {
                Debug.Log("==eventPointAsset is null==" + goodInfo.icon);//assetFullPath);
                continue;
            }
            GameObject npcEmpty = new GameObject() { name = goodInfo.no.ToString() };
            npcEmpty.transform.position = PathUtils.GridToWorld(goodInfo.gridX, goodInfo.gridY);

            GameObject npcAsset = UnityEngine.GameObject.Instantiate(eventPointObj) as GameObject;
            npcAsset.transform.parent = npcEmpty.transform;
            npcAsset.transform.localPosition = Vector3.zero;
            //npcAsset.transform.localRotation = Quaternion.identity;
            npcAsset.name = goodInfo.no.ToString();

            //Debug.Log("???" + npcAsset.name);
            //if (npcAsset.GetComponent<UISprite>() != null)
            //{
            //    Debug.Log(npcAsset.name + "!!!!!!!");
            //    npcAsset.GetComponent<UISprite>().MakePixelPerfect();//
            //}

            //怪物
            if (goodInfo.eventType == 1)
            {
               UISprite monsterSprite =  npcAsset.GetComponent<UISprite>();
               Debug.Log((GlobalUI.SceneAtlas == null) + "~~~~lalalalalala");
               if (!GlobalUI.SceneAtlas.ContainsKey("Army"))
                   continue;
               monsterSprite.atlas = GlobalUI.SceneAtlas["Army"];
               monsterSprite.spriteName = goodInfo.icon;
               monsterSprite.MakePixelPerfect();
                Vector3 npc = npcAsset.transform.localScale;
                npcAsset.transform.localScale = new Vector3(npc.x * Global.IN_PVE_EVENTPOINT_ICON_SCALE_RATE, npc.y * Global.IN_PVE_EVENTPOINT_ICON_SCALE_RATE, 0f);
                GameObject labelObject = UnityEngine.GameObject.Instantiate(nameLabel) as GameObject;
                labelObject.transform.parent = npcEmpty.transform;

                //UILabel label = labelObject.GetComponentInChildren<UILabel>();//.GetComponent<UILabel>()
                //label.text = goodInfo.name;
                //Debug.Log("label.relativeSize.y = " + label.relativeSize.y);
                UISprite labelBg = labelObject.GetComponentInChildren<UISprite>();
                if (!string.IsNullOrEmpty(goodInfo.tips))//
                {
                    labelBg.spriteName = goodInfo.tips;//
                    labelBg.MakePixelPerfect();//
                    //labelBg.transform.localScale = new Vector3(label.transform.localScale.x * label.relativeSize.x, label.transform.localScale.y * label.relativeSize.y, 0) + Vector3.one * 10;
                    labelObject.transform.localPosition = new Vector3(0, (npcAsset.transform.localScale.y + labelBg.transform.localScale.y) * 0.5f, -1.3f);
                }
                else//
                    labelBg.enabled = false;//
                AddMonsterEffect(npcEmpty, new Vector3(0, -25f, 0.1f));//Vector3.down * 25);
            }
            else if (goodInfo.eventType == 2)
            {
                Debug.Log("chuan song men");
            }
            else if (goodInfo.eventType != 2)
            {
                UISprite sourceSprite = npcAsset.GetComponent<UISprite>();
                sourceSprite.spriteName = goodInfo.icon;
                sourceSprite.MakePixelPerfect();
                AddSourceEffect(npcEmpty);
            }

            if (goodInfo.eventType != (int)EventPointType.Transport)  //传送门为3D模型，已自带碰撞
                AddCollideBox(npcAsset, false);

            GameObjectTools.SetParent(npcEmpty, parent, false);

            if (_eventPointManager != null)
            {
                _eventPointManager.AddChild(goodInfo.eventType, npcEmpty);
            }

            //删除多余的panel
            UIPanel needlessPanel = npcEmpty.GetComponent<UIPanel>();
            if (needlessPanel)
                Object.Destroy(needlessPanel);
        }
    }

    private void AddSourceEffect(GameObject parent)
    {
        Add2DSequenceEffect(parent, "SourceEffect").localPosition = Vector3.forward * 0.1f;//UrlManager.GAME_PVE_SOURCE_EFFECT_PATH).localPosition = Vector3.forward * 0.1f;
        //Object effectAsset = Resources.Load(UrlManager.GAME_PVE_SOURCE_EFFECT_PATH);
        //GameObject effect = NGUITools.AddChild(parent, effectAsset as GameObject);
        //UISpriteAnimation uiAnim = effect.AddComponent<UISpriteAnimation>();
        ////uiAnim.namePrefix = ;
        //uiAnim.framesPerSecond = 8;
        //uiAnim.loop = true;
    }

    private void AddMonsterEffect(GameObject parent, Vector3 offest)
    {
        Add2DSequenceEffect(parent, "MonsterEffect").localPosition = offest;//UrlManager.GAME_PVE_MONSTER_EFFECT_PATH).localPosition = offest;
    }

    public Transform AddHeroEffect(GameObject parent, Vector3 offest)
    {
        Transform effect = Add2DSequenceEffect(parent, "HeroEffect");//UrlManager.GAME_PVE_HERO_EFFECT_PATH);
        effect.localPosition = offest;
        return effect;
    }

    private Transform Add2DSequenceEffect(GameObject parent, string sourcePath, bool hasOffset = true)
    {
        Debug.Log(sourcePath);
        Object effectAsset = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType(sourcePath);//Resources.Load(sourcePath);
        Debug.Log("effectAsset == null ? " + (effectAsset == null));
        GameObject effect = NGUITools.AddChild(parent, effectAsset as GameObject);
        UISpriteAnimation uiAnim;
        if (!hasOffset)
            uiAnim = effect.AddComponent<UISpriteAnimation>();
        else
            uiAnim = effect.GetComponentInChildren<UISprite>().gameObject.AddComponent<UISpriteAnimation>();
        uiAnim.framesPerSecond = 8;
        uiAnim.loop = true;
        return effect.transform;
    }

    /// <summary>
    /// 查询该关卡是否解锁
    /// </summary>
    /// <param name="missionNo">关卡ID</param>
    /// <returns>true-解锁  false-未解锁</returns>
    public bool CheckMissionUnlock(int missionNo)
    {
        MissionPointInfo info = GetMissionBean(missionNo);
        if (info != null)
        {
            return info.IsPass;
        }
        return false;
    }

    /// <summary>
    /// 获取关卡对象
    /// </summary>
    /// <param name="missionNo">关卡No</param>
    /// <returns></returns>
    public MissionPointInfo GetMissionBean(int missionNo)
    {
        if (missionDic.ContainsKey(missionNo))
        {
            return missionDic[missionNo];
        }
        return null;
    }

    /// <summary>
    /// 当前可进入的最大关卡
    /// </summary>
    public int CurrPassToLevelNo
    {
        get { return currPassToLevelNo; }
        set { currPassToLevelNo = value; }
    }

    /// <summary>
    /// 当前所在关卡
    /// </summary>
    public int CurrLocationLevel
    {
        get { return currLocationLevel; }
        set { currLocationLevel = value; }
    }

    /// <summary>
    /// 处理pve场景中宝箱奖励
    /// </summary>
    /// <param name="dropItems">奖励列表</param>
    public void TreasureRewardHandle(int eventPointNo, List<DropItemEntity> dropItems)
    {
        if (!this._landMapData.Goods.ContainsKey(eventPointNo.ToString()))
        {
            Debug.LogError("Event point not found in map XML. ID: " + eventPointNo);
            return;
        }
        ////9.27需求改成通用提示框进行提示
        ////EventPointManager.GetInstance.CallRewardShow(eventPointNo, dropItems);
        //EventPointManager.GetInstance.CallRewardShowDialog(eventPointNo, dropItems);
        //11月需求变更，改为上升式渐隐弹出
        EventPointManager.GetInstance.CallRewardShow(eventPointNo, dropItems);
    }

    public void HandleObstruct(RaycastHit hit)
    {
        HandleObstruct(hit.collider);
    }

    public bool IsMapEventCollider(Collider collider)
    {
        int eventId;
        return collider != null && _eventPointManager != null &&
            collider.transform.IsChildOf(_eventPointManager.transform) &&
            int.TryParse(collider.name, out eventId);
    }

    public void HandleObstruct(Collider collider)
    {
        if (!string.IsNullOrEmpty(collider.gameObject.name))
        {
            //增加新手地图传送门跨关卡
            if (!XMLManager.MissionMap.IsHardModel(this.currLocationLevel))
            {
                MissionMapXMLInfo mmxi = XMLManager.MissionMap.GetMissionMapInfo(this.currLocationLevel);
                if (mmxi != null)
                {
                    LandMapData mapData = GameMapCache.getLandMapData(mmxi.MapData);
                    if (mapData.Goods.ContainsKey(collider.gameObject.name))
                    {
                        if (mapData.Goods[collider.gameObject.name].eventType == 2)
                        {
                            //传送门，
                            int missionMapNo = XMLManager.TransmitInfo.GetInfoByNo(mapData.Goods[collider.gameObject.name].eventDataNo).MissionMapNo;
                            if (missionMapNo != this.currLocationLevel)
                            {
                                Utility.SendNetPacket(MSGID_C2S.C2S_PVE_LEAVE_LEVEL_REQ, null);
                                this.tranportMaps = true;
                                Global.PVE_LEVEL_NO = missionMapNo;
                                //Singleton<MonsterInvadeInfoCareTaker>.Instance.InvadeFlag = true;
                                EventManager.PostEvent(ObjectEvent.PVE_INTO_COPY_SCENE, new NextLevelBean() { nextLevelNo = missionMapNo }); //发送进入副本消息
                                return;
                            }
                        }
                    }
                }
            }
            EventReq req = new EventReq();
            req.setEventId(int.Parse(collider.gameObject.name));
            if (GUIManager.Instance.GetUIView(UIConfig.PVETalkPanel) == null)
                Utility.SendNetPacket(MSGID_C2S.C2S_PVE_EVENT_TRIGGER_REQ, req);
            Debug.Log("==HandleObstruct====" + collider.gameObject.name);
        }
    }

    /// <summary>
    /// 加载当前关卡Map数据
    /// </summary>
    /// <param name="missionNo"></param>
    /// <returns></returns>
    public bool InitLevelMapData(int missionNo)
    {
        MissionMapXMLInfo info = XMLManager.MissionMap.GetMissionMapInfo(missionNo);
        if (info != null)
        {
            if (XMLManager.MissionMap.IsHardModel(missionNo))
                _landMapData = GameMapCache.getLandMapData("map_" + missionNo);
            else
                _landMapData = GameMapCache.getLandMapData(info.MapData);
            if (_landMapData != null)
            {
                new PointExchange(_landMapData.getTileWidth(), _landMapData.getTileHeight(), _landMapData.getCol(), _landMapData.getRow());
                return true;
            }
            Debug.Log("==InitLevelMapData==" + info + "," + info.MapData + "," + _landMapData);
        }
        
        return false;
    }

    /// <summary>
    /// 获取关卡内指定EventType的物件列表
    /// </summary>
    /// <param name="levelNo">关卡No</param>
    /// <param name="eventType">eventType</param>
    /// <returns></returns>
    public List<MapGoodsInfo> GetMapGoodsByMissionNoAndType(int levelNo, EventPointType eventType )
    {
        MissionMapXMLInfo info = XMLManager.MissionMap.GetMissionMapInfo(levelNo);
        if (info == null) return null;

        LandMapData mapData = GameMapCache.getLandMapData(info.MapData);
        if (mapData == null) return null;

        return mapData.GetGoodsByType(eventType);
    }

    /// <summary>
    /// 检查并占领建筑物
    /// </summary>
    /// <param name="eventPointNo"></param>
    public void CheckAndOccupy(string eventPointNo)
    {
        if (string.IsNullOrEmpty(eventPointNo)) return;

        MapGoodsInfo mapGoodInfo;
        if(_landMapData.Goods.TryGetValue(eventPointNo, out mapGoodInfo))
        {
            if(this._eventPointManager != null)
            {
                GameObject eventPointGameObject = this._eventPointManager.GetEventPointByTypeAndNo(mapGoodInfo.eventType, mapGoodInfo.no);
                if (eventPointGameObject != null)
                {
                    //判断其是否有占领旗帜
                    GameObject occupyFlag = GameObjectTools.FindChildByName(eventPointGameObject, Global.GAME_PVE_OCCUPY_FLAG_NAME);
                    if (occupyFlag == null)
                    {
                        //10.15 add building name 
                        //UIWidget[] widgets = eventPointGameObject.GetComponentsInChildren<UIWidget>();
                        //foreach (UIWidget widget in widgets)
                        //    widget.enabled = false;
                        //eventPointGameObject.GetComponentInChildren<UILabel>().enabled = false;
                        GameObject nameLabel =  eventPointGameObject.transform.Find("NameLabel(Clone)").gameObject;
                        if (nameLabel != null)
                            nameLabel.SetActive(false);
                        //添加占领旗帜
                        Object assetObject = InitGame.Instance.GetCurrentSceneAssetPrefab("building_occupy");//Resources.Load(UrlManager.GAME_PVE_MAP_SINGLE_PATH + Global.GAME_PVE_OCCUPY_FLAG_NAME);
                        if (assetObject != null)
                        {
                            occupyFlag = UnityEngine.GameObject.Instantiate(assetObject) as GameObject;
                            occupyFlag.name = Global.GAME_PVE_OCCUPY_FLAG_NAME;
                            occupyFlag.transform.parent = eventPointGameObject.transform;
                            occupyFlag.transform.localRotation = Quaternion.identity;
                            occupyFlag.transform.Find("text").GetComponent<UILabel>().font = GlobalUI.GetUIFont();
                            //设置位置
                            Transform buildingTransform = eventPointGameObject.transform.Find(eventPointNo);
                            if (buildingTransform != null)
                            {
                                occupyFlag.transform.localPosition = new Vector3(0, buildingTransform.localScale.y / 2 + Global.GAME_PVE_OCCUPY_FLAG_OFFSET_Y, 0);
                            }
                            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhanlingjianzhu);
                        }
                    }
                }
                else
                {
                    Debug.Log("gameObject is not find! eventPointNo:" + eventPointNo);
                }
                
            }
        }
    }

    /// <summary>
    /// 获取当前关卡地图数据
    /// </summary>
    public LandMapData LandMapData
    {
        get { return _landMapData; }
    }
}


/// <summary>
/// 区域(三级地图)信息
/// </summary>
public class AreaInfo
{
    private int mapNo;
    private bool isLock;

    public AreaInfo() { }
    public AreaInfo(int mapNo, bool isLoad)
    {
        this.mapNo = mapNo;
        this.isLock = isLoad;
    }

    public int MapNo
    {
        get { return mapNo; }
        set { mapNo = value; }
    }
    public bool IsLock
    {
        get { return isLock; }
        set { isLock = value; }
    }
}

/// <summary>
/// 关卡点信息
/// </summary>
public class MissionPointInfo
{
    private int no;
    private int progress;
    private bool isPass;

    public MissionPointInfo(){}
    public MissionPointInfo(int no, int progress)
    {
        this.no = no;
        Progress = progress;
    }

    /// <summary>
    /// 关卡编号
    /// </summary>
    public int No
    {
        get { return no; }
        set { no = value; }
    }

    /// <summary>
    /// 当前进度
    /// </summary>
    public int Progress
    {
        get { return progress; }
        set { 
            progress = value;
            if (progress >= Global.MISSION_PASS_PROGRESS)
            {
                this.isPass = true;
            }
        }
    }

    /// <summary>
    /// 是否通关
    /// </summary>
    public bool IsPass
    {
        get { return isPass; }
    }
}

public class NextLevelBean : EventManager.EventParamInterface
{
    public int nextLevelNo;
}

