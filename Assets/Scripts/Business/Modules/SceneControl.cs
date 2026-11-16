using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Resource;

public class SceneControl : ControlBase, EventManager.EventProcessInterface, ISceneControl
{
    private IRoleControlManager _roleControl;
    private Dictionary<int, SceneBehavior> _scene_behavior_list;
    private List<Hashtable> _msgList;
    private RoleModelManager _roleModel;
    private ActorControl _mainRole;
    private ChatModel _chatModel;

    public int entry_count;
    public float time_start_entry;

    private bool isNewPlayer = false;

    public SceneControl() : base()
    {
        this._scene_behavior_list = new Dictionary<int, SceneBehavior>();
        this._msgList = new List<Hashtable>();

        OpcodeMap.AddCallback(MSGID_S2C.S2C_SCENE_OBJ_APPEAR, new OpcodeMap.NetPackBinaryCallback(this.S2C_SceneObjAppear));
        OpcodeMap.AddCallback(MSGID_S2C.S2C_SCENE_OBJ_DISAPPEAR, new OpcodeMap.NetPackBinaryCallback(this.S2C_SceneObjDisappear));
        OpcodeMap.AddCallback(MSGID_S2C.S2C_SCENE_START_MOVE_TO_DEST, new OpcodeMap.NetPackBinaryCallback(this.S2C_StartMove));

        //OpcodeMap.AddCallback(MSGID_S2C.S2C_SCENE_CHANGE_COPY_SCENE, new OpcodeMap.NetPackBinaryCallback(this.OnChangeScene));
        //OpcodeMap.AddCallback(MSGID_S2C.S2C_SCENE_EVENT_EXECUTE, new OpcodeMap.NetPackBinaryCallback(this.OnEventExecute));
        EventManager.RegisterEvent(ObjectEvent.LOGIN_VERIFY, this);
        EventManager.RegisterEvent(ObjectEvent.GAME_DID_BECOME_ACTIVE, this);
    }
    ~SceneControl()
    {
        EventManager.UnRegisterEvent(ObjectEvent.LOGIN_VERIFY, this);
        EventManager.UnRegisterEvent(ObjectEvent.GAME_DID_BECOME_ACTIVE, this);
    }

    public override void PostInit()
    {
        this._roleControl = ControlManager.GetControl<RoleControlManager>();
        this._roleModel = ModelManager.GetModel<RoleModelManager>();
        this._chatModel = ModelManager.GetModel<ChatModel>();
    }

    public override void Update()
    {
        //....
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.LOGIN_VERIFY:
                this.SendLoginToServer();
                break;
            case ObjectEvent.GAME_DID_BECOME_ACTIVE:
//#if UNITY_IPHONE && PLATFORM_PP
//                if (!Client.network.IsConnected())
//                    OnQuitGame();
//#endif

                break;
            default:
                break;
        }
    }

    private void S2C_SceneObjAppear(MessageBody messageBody)
    {
        
    }

    private void S2C_SceneObjDisappear(MessageBody messageBody)
    {

    }

    private void S2C_StartMove(MessageBody messageBody)
    {

    }

    public void Add(MessageBody messageBodu)
    { 
    
    }

    public void SendUserVerifyReq()
    {
        RoleVerifyReq req = new RoleVerifyReq();
        req.setIP(0); //客户端IP
        req.setAccount(ServiceInfo.account); //玩家登录帐号
        req.setMd5Pass(ServiceInfo.MD5Pass); //MD5密码 
        req.setVerifyType(1); //验证类型
        req.setExtendPass("");
        req.setValidate(ServiceInfo.validate);
        req.setClientType(ServiceInfo.clientType);
        req.setReserved("");

        Utility.SendNetPacket(MSGID_C2S.C2S_USER_VERIFY_REQ, req);
    }


    public void OnUserVerifyResp(MessageBody messageBody)
    {
        RoleVerifyResp resp = messageBody as RoleVerifyResp;
        if (ResultInfo.SUCCESS != resp.getResult()) //失败
        {
            GUIManager.Instance.ShowDialogBox(Global.Result.getErrorInfo(resp.getResult()));
            Debug.Log(Global.Result.getErrorInfo(resp.getResult()));
            return;
        }

        ServiceInfo.account = resp.getAccount();
        ServiceInfo.serverId = resp.getServerId();
        //ServiceInfo.validate = resp.getValidate();
        //初始化其他参数
        DataCollectionManager.Instance.DataCollectionInit(ServiceInfo.serverId, ServiceInfo.ip, ServiceInfo.account, "");
        //发送登录
//#if UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP
//        PPHelperBehaviour.Instance.verifyType = PPHelperBehaviour.VerifyType.Login;
//        PlatformLink.ShowLoginView();
//#else
        this.SendLoginToServer();
//#endif

    }

    public void SendLoginToServer()
    {
        UserLoginReq req = new UserLoginReq();
        req.setIP(0); //客户端IP
        req.setAccount(ServiceInfo.account); //玩家登录帐号
        req.setToken(ServiceInfo.deviceToken);
        req.setMd5Pass(ServiceInfo.MD5Pass); //MD5密码 
        req.setVerifyType(ServiceInfo.clientType); //验证类型1-IOS 2-ANDROID 3-P
        req.setLoginFlag("");
        req.setValidate(ServiceInfo.validate);
        req.setCilentType(ServiceInfo.clientType);
        req.setReserved("");
        req.setChargeAccount(ServiceInfo.account);
        req.setVersion(Global.Game_Version);
        Utility.SendNetPacket(MSGID_C2S.C2S_USER_LOGIN_REQ, req);
        DataCollectionManager.Instance.StartCollect(DataCollectType.LOGIN);
        Debug.Log(string.Format("@@@account:{0}, pwd:{1}, validate:{2}", ServiceInfo.account, ServiceInfo.MD5Pass, ServiceInfo.validate));
    }

    /// <summary>
    /// 处理角色登录消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnUserLoginResp(MessageBody messageBody)
    {
        ServerOption.logining = false;
        UserLoginResp resp = messageBody as UserLoginResp;
        int result = resp.getResult();
        ChangerSceneParam sceneParam = new ChangerSceneParam();
        sceneParam.ChangerScene = "";
        switch (result)
        {
            case 0:
                if (!string.IsNullOrEmpty(resp.getAccount()))
                    ServiceInfo.account = resp.getAccount();
                if (resp.getServerId() != 0)
                    ServiceInfo.serverId = resp.getServerId();
                DataCollectionManager.Instance.RemoveType(DataCollectType.LOGIN);

                EventManager.PostEvent(ObjectEvent.CHARACTER_CREATE_NEW_CHARACTER, null);
                sceneParam.ChangerScene = UIConfig.GameCreactRoleScenes;
                sceneParam.AssetList = GlobalUI.GetCreateRoleStyleBG();
                sceneParam.LoadSceneName = "";
                isNewPlayer = true;
                Debugging.Log("==OnUserLoginResp SUCC! Need Create New Character.==");
                break;

            case ResultInfo.SUCCESS:
                DataCollectionManager.Instance.DataCollectionInit(ServiceInfo.serverId, ServiceInfo.ip, ServiceInfo.account, resp.getRoleName());
                DataCollectionManager.Instance.SubmitCollect(DataCollectType.LOGIN);
                DataCollectionManager.Instance.SubmitCollect(DataCollectType.CREATE_ROLE);

                if (!string.IsNullOrEmpty(resp.getAccount()))
                    ServiceInfo.account = resp.getAccount();
                if (resp.getServerId() != 0)
                    ServiceInfo.serverId = resp.getServerId();

                this._roleModel.MainRoleId = resp.getRoleId();
                //RoleControl roleControl = (RoleControl)this._roleControl.AddObj(resp);
                //切换到city场景
                sceneParam.ChangerScene = UIConfig.GameCityScenes;
                //sceneParam.AssetList = null;
                sceneParam.AssetList = GlobalUI.GetCityAsset(resp.getCastleStyle());
                sceneParam.LoadSceneName = "3_GameCity";
                Utility.SendNetPacket(MSGID_C2S.C2S_HERO_INFOLIST_REQ, null);
                Utility.SendNetPacket(MSGID_C2S.C2S_TASK_LISTINFO_REQ, null);
                Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null);
                Utility.SendNetPacket(MSGID_C2S.C2S_BACKPACK_FULL_REQ, null);
                //获取服务器时间
                ModelManager.GetModel<ServerTimeModel>().SendGetServerTime();
                //RoleInfo.giftOpenFlag = 1;
                //Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_DAILY_REWARD_REQ, null);
                //Debugging.Log("==OnUserLoginResp SUCC!==" + roleControl);

                //缓存玩家数据
                RoleInfo.crystalCost = resp.getCrystal();
                RoleInfo.goldCost = resp.getGold();
                RoleInfo.rockCost = resp.getMine();
                RoleInfo.woodCost = resp.getWood();
                RoleInfo.diamondNum = resp.getDiamondNum();
                RoleInfo.castleStyle = resp.getCastleStyle();
                RoleInfo.title = resp.getTitle();
                //RoleInfo.portrait = resp.getPortrait();
                RoleInfo.vipLevel = resp.getVipLevel();
                RoleInfo.action = resp.getAction();
                RoleInfo.maxAction = resp.getMaxAction();
                RoleInfo.honor = resp.getRepute();
                RoleInfo.charge = resp.getCharge();
                RoleInfo.heroNum = resp.getHeroNum();
                RoleInfo.moveSpeed = resp.getMoveSpeed();
                RoleInfo.roleName = resp.getRoleName();
                RoleInfo.roleId = resp.getRoleId();
                RoleInfo.rolePackageSize = resp.getRolePackageSize();
                RoleInfo.roleSex = resp.getSex();
                RoleInfo.chatStatus = resp.getChatStatus();
                RoleInfo.chatTime = resp.getChatTime();
                RoleInfo.vendorId = resp.getVendorId();
                RoleInfo.loginFlag = resp.getLoginFlag();
                RoleInfo.gateServerId = resp.getGateServerId();
                RoleInfo.fightServerId = resp.getFightServerId();
                RoleInfo.trainNum = resp.getTrainNum();
                RoleInfo.actionCount = resp.getActionCount();

                RoleInfo.fightValue = resp.getAction();
                RoleInfo.moveValue = resp.getMoveAction();
                RoleInfo.moveCanBuyCount = resp.getMoveActionCount();
                RoleInfo.fightCanBuyCount = resp.getActionCount();
                RoleInfo.honour = resp.getHonor();
                //初始化背包格子数
                BackpackCache.InitActiveNum(resp.getRolePackageSize());
                Debug.Log("resp.getVipNo() = " + resp.getVipNo());
                RoleInfo.vipNo = resp.getVipNo();
                RoleInfo.vipEndPoint = resp.getVipEndPoint();
                RoleInfo.contractCount = resp.getContractCount();
                GuideStatic.GuideNo = resp.getGuideFlag().ToString();
                Debug.Log("GuideNo : &&&&&&&&&&&&" + resp.getGuideFlag());
                //GuideStatic.CheckGuide();
                Debug.Log(GuideStatic.GuideNo + "============================");
                // GameInit persists across logout and reconnect. Replace all
                // previous role timers before registering this session's pair.
                LoopTimer.RemoveAll(GameObject.Find("GameInit"));
                //开启行动力&战斗勋章自动回复定时器
                RoleInfo.lastSynchroMF = Time.realtimeSinceStartup - resp.getActionTime();
                ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_TITLE_INFO_REQ, null);//发送内政大厅请求事件
                //战斗勋章，每指定时间回复一点点数
                LoopTimer.Run(XMLManager.baseInfo.GetBaseInfo().ResumeFight * 60, GameObject.Find("GameInit").GetComponent<GameMain>(), () =>
                {
                    Debug.Log("LoopTimer.Run -- RoleInfo.fightValue = " + RoleInfo.fightValue);
                    if (RoleInfo.fightValue < XMLManager.baseInfo.GetBaseInfo().MaxFightValue)
                    {
                        RoleInfo.fightValue++;
                        EventManager.PostEvent(ObjectEvent.FIGHTPOINT_RESUME, null);
                        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_TITLE_INFO_REQ, null);//发送内政大厅请求事件,暂时写成去服务器请求，也可以自己加
                    }
                    if (RoleInfo.knightLastTimer <= 23 * 60 * 60 * 1000)
                    {
                        EventManager.PostEvent(ObjectEvent.KNIGHT_LAST_TIMER_RESOURCES, null);
                    }
                }, false, XMLManager.baseInfo.GetBaseInfo().ResumeFight * 60 - resp.getActionTime(), "FightValue");

                LoopTimer.Run(XMLManager.baseInfo.GetBaseInfo().ResumeFight * 60, GameObject.Find("GameInit").GetComponent<GameMain>(), () =>
                {
                    if (RoleInfo.knightLastTimer <= 23 * 60 * 60 * 1000)
                    {
                        EventManager.PostEvent(ObjectEvent.KNIGHT_LAST_TIMER_RESOURCES, null);
                    }
                }, true);


                ChatControl _control = ControlManager.GetControl<ChatControl>();
                _control.SendGMCCChat("#EXTE#regard");//获得GMCC聊天内容
                //11.19 移除
                ////行动力，每分钟回复指定的点数
                //LoopTimer.Run(60, GameObject.Find("GameInit").GetComponent<GameMain>(), () =>
                //{
                //    //if (RoleInfo.moveValue < XMLManager.baseInfo.GetBaseInfo().MaxMoveValue)
                //    //{
                        
                //    //}
                //    RoleInfo.moveValue += XMLManager.baseInfo.GetBaseInfo().ResumeMove;
                //    if (RoleInfo.moveValue > XMLManager.baseInfo.GetBaseInfo().MaxMoveValue)
                //        RoleInfo.moveValue = XMLManager.baseInfo.GetBaseInfo().MaxMoveValue;
                //    EventManager.PostEvent(ObjectEvent.MOVEPOINT_RESUME, null);
                //}, true);

                //ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_EMBATTLE_ARMYLAY_REQ, null);//发送请求，缓存玩家兵种信息
                break;
            case 51012://账号未激活
                if (Application.platform != RuntimePlatform.Android || Application.platform != RuntimePlatform.IPhonePlayer)
                {
                    this._chatModel.BroadcastSystemInfo(UITextConfig.Instance.GetUIText("ActiveUseNumTips5"));
                    return;
                }
                GameObject loginPanel = GUIManager.Instance.GetUIView(UIConfig.LoginPanelAssetId);
                GameObject serverOptionPanel = GUIManager.Instance.GetUIView(UIConfig.ServerOptionPanel);
                if (loginPanel != null && serverOptionPanel != null)
                {
                    loginPanel.SetActive(false);
                    serverOptionPanel.transform.Find("ServerOne").gameObject.SetActive(false);
                    serverOptionPanel.transform.Find("ServerTwo").gameObject.SetActive(false);
                    GUIManager.Instance.AddUIView(UIConfig.ActiveUseNamePanel);
                }
                break;
            default://如果出现报错信息
                this._chatModel.BroadcastSystemInfo(Global.Result.getErrorInfo(resp.getResult()));
                //Debugging.LogError("OnUserLoginResp Result Failed!" + Global.Result.getErrorInfo(result));
                //return;
                //sceneParam.ChangerScene = UIConfig.GameStartScenes;
                //sceneParam.AssetList = null;
                //sceneParam.LoadSceneName = UIConfig.GameLoginScenes;
                return;
        }
        //如果是由于熄屏等情况导致在游戏中socket中断，那么就简化登录流程为点击后重连，故这边就不需要再切场景了
        if (Application.loadedLevelName.Equals("3_GameCity"))
            return;
        //
        if (RoleInfo.title == 1)//开始播放动画
        {
            int stageId = 181001;
            if (GuideStatic.GuideNo.Equals("100001"))
            {
                if (isNewPlayer)
                {
                    //播放开场动画
#if UNITY_ANDROID
                    Handheld.PlayFullScreenMovie("HeroCityCGMovie.mp4", Color.black, FullScreenMovieControlMode.Hidden);
#elif UNITY_IPHONE
                    Handheld.PlayFullScreenMovie("HeroCityCGMovie.mp4", Color.black, FullScreenMovieControlMode.Hidden);
#endif
                    isNewPlayer = false;
                }
//                        //播放开场动画
//#if UNITY_ANDROID
//                    Handheld.PlayFullScreenMovie("HeroCityCGMovie.mp4", Color.black, FullScreenMovieControlMode.Hidden);
//#elif UNITY_IPHONE
//                    Handheld.PlayFullScreenMovie("HeroCityCGMovie.mp4", Color.black, FullScreenMovieControlMode.Hidden);
//#endif   

                Global.PVE_LEVEL_NO = stageId;
                //Singleton<MonsterInvadeInfoCareTaker>.Instance.InvadeFlag = true;
                //IntoPveLevelReq req = new IntoPveLevelReq();
                //req.setMissionId(181001);
                //Utility.SendNetPacket(MSGID_C2S.C2S_PVE_ASK_INTO_LEVEL_REQ, req);
                Utility.SendNetPacket(MSGID_C2S.C2S_PVE_QUERY_CURR_PASSMISSION_REQ, null);
                EventManager.PostEvent(ObjectEvent.PVE_INTO_COPY_SCENE, new NextLevelBean() { nextLevelNo = stageId }); //发送进入副本消息

                XMLManager.AreaMap.GetAreaMapInfo(170001).Previous = 170000;

                return;
            }
            else if (GuideStatic.GuideNo.Equals("100002") || GuideStatic.GuideNo.Equals("100003") || GuideStatic.GuideNo.Equals("100004") || GuideStatic.GuideNo.Equals("100005") || GuideStatic.GuideNo.Equals("100006"))
            {
                stageId = 181002;

                Global.PVE_LEVEL_NO = stageId;
                //Singleton<MonsterInvadeInfoCareTaker>.Instance.InvadeFlag = true;
                //IntoPveLevelReq req = new IntoPveLevelReq();
                //req.setMissionId(181001);
                //Utility.SendNetPacket(MSGID_C2S.C2S_PVE_ASK_INTO_LEVEL_REQ, req);
                Utility.SendNetPacket(MSGID_C2S.C2S_PVE_QUERY_CURR_PASSMISSION_REQ, null);
                EventManager.PostEvent(ObjectEvent.PVE_INTO_COPY_SCENE, new NextLevelBean() { nextLevelNo = stageId }); //发送进入副本消息

                XMLManager.AreaMap.GetAreaMapInfo(170001).Previous = 170000;

                return;
            }
            else if (GuideStatic.GuideNo.Equals("100007"))
            {
                NewFishGuideReq req = new NewFishGuideReq();
                req.setStep(100007);
                req.setSkipFlag(0);
                Utility.SendNetPacket(MSGID_C2S.C2S_GUIDE_REQ, req); 
            }
        }
        else
        {
            XMLManager.AreaMap.GetAreaMapInfo(170001).Previous = 0;
        }
        if(!sceneParam.ChangerScene.Equals(""))
            EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
    }
    /// <summary>
    /// 处理进入场景消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnEntry(MessageBody messageBody)
    {
        this.entry_count++;
        this.time_start_entry = Time.time;
    }

    //public void OnChangeScene(MessageBody messageBody)
    //{
    //    ShiftSeceneResp resp = messageBody as ShiftSeceneResp;
    //    int result = resp.getResult();

    //    if (result == ResultInfo.SUCCESS)
    //    {
    //        int roleCurrX = resp.getX();
    //        int roleCurrY = resp.getY();
    //        float moveSpeed = resp.getMoveSpeed();
    //        string mapId = resp.getMapId();

    //        _roleControl.CreateRole(resp);
    //        Debug.Log("=====roleCurrX=" + roleCurrX + "," + roleCurrY);
    //    }
    //}

    /// <summary>
    /// 处理场景事件消息
    /// </summary>
    /// <param name="messageBody"></param>
    //public void OnEventExecute(MessageBody messageBody)
    //{
    //    EventResp resp = messageBody as EventResp;
    //    int eventId = resp.getEventId();

    //    FightXMLInfo fightXmlInfo = XMLManager.Event.GetFightXMLByEventId(eventId);
    //    Global.TargetId = fightXmlInfo.No;
    //    if (fightXmlInfo != null)
    //    {
    //        List<FightOverInfo> enemyArmyList = new List<FightOverInfo>();

    //        enemyArmyList.Add(new FightOverInfo(""+fightXmlInfo.Monster1, fightXmlInfo.MonsterNum1));
    //        enemyArmyList.Add(new FightOverInfo("" + fightXmlInfo.Monster2, fightXmlInfo.MonsterNum2));
    //        enemyArmyList.Add(new FightOverInfo("" + fightXmlInfo.Monster3, fightXmlInfo.MonsterNum3));
    //        enemyArmyList.Add(new FightOverInfo("" + fightXmlInfo.Monster4, fightXmlInfo.MonsterNum4));
    //        enemyArmyList.Add(new FightOverInfo("" + fightXmlInfo.Monster5, fightXmlInfo.MonsterNum5));

    //        List<FightOverInfo> myArmyList = new List<FightOverInfo>();

    //        GUIManager.Instance.AddUIView(UIConfig.FightReadyPanel);
    //        GUIManager.Instance.GetUIView(UIConfig.FightReadyPanel).GetComponent<FightReadyControl>().SetDate(myArmyList, enemyArmyList);
    //    }
    //}
    

    /// <summary>
    ///处理服务器强制下线通知
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnUserLoginoutResp(MessageBody messageBody)
    {
        UserLogoutResp resp = messageBody as UserLogoutResp;
        int result = resp.getResult();
        if (result != ResultInfo.SUCCESS)
        {
            QuitToLogin(Global.Result.getErrorInfo(result));
        }
    }

    public void QuitToLogin(string msg)
    {
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        GameObject view = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel);
        if (null != view)
        {
            DialogBoxControl control = view.GetComponent<DialogBoxControl>();
            if (null != control)
            {
                control.SetDialogBoxContent(msg);
                control.onRemove += OnQuitGame;
                control.ShowButton(true, 1);  
            }
        }
    }

    public void ReConnectToGame(string msg)
    {
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        GameObject view = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel);
        if (null != view)
        {
            DialogBoxControl control = view.GetComponent<DialogBoxControl>();
            control.enabled = false;
            control.enabled = true;
            if (null != control)
            {
                control.ShowButton(true);
                control.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Cancel, (go) => OnQuitGame());
                control.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, (go) =>
                {
                    if (!PlatformLink.ShowLoginView())
                    {

                        Client.network.AsyncConnectToServer();
#if UNITY_ANDROID && COH_LEGACY_ANDROID_SDK
                        EventManager.PostEvent(ObjectEvent.GAME_NETWORK_CONNECT_SUCC, null);
#endif
                        Debug.Log("==toLoginGame==");
                        ////安卓的特殊处理，不知道以后网络功能完善后是否可以去掉。同LoginControl.toLoginGame(GameObject go) line 268 的平台判定
                        //if (Application.platform == RuntimePlatform.Android)
                        //{
                        //    if (!string.IsNullOrEmpty(ServiceInfo.validate))
                        //    {
                        //        SceneControl sceneControl = ControlManager.GetControl<SceneControl>();
                        //        if (sceneControl != null)
                        //        {
                        //            sceneControl.SendUserVerifyReq();
                        //            Debug.Log(string.Format("account:{0}, pwd:{1}, validate:{2}", ServiceInfo.account, ServiceInfo.MD5Pass, ServiceInfo.validate));
                        //        }
                        //    }
                        //    Debug.Log("==toLoginGameAndroid==");
                        //}
                    }
                });
                control.SetDialogBoxContent(msg);
                control.onRemove -= OnQuitGame;//
            }
        }
    }

    private void OnQuitGame()
    {
        if (Application.loadedLevelName != UIConfig.GameLoginScenes)
        {
            ChangerSceneParam sceneParam = new ChangerSceneParam();
            sceneParam.ChangerScene = UIConfig.GameStartScenes;
            sceneParam.AssetList = null;
            sceneParam.LoadSceneName = UIConfig.GameLoginScenes;
            Debug.Log("==OnQuitGame==");
            Client.network.ReConnect(); //关闭Socket
            EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
        }

        GameSystemControl control = ControlManager.GetControl<GameSystemControl>();
        if (control != null)
        {
            control.ColseTryConnect();
        }

        //Application.Quit();
    }

    /// <summary>
    /// 处理服务器返回全局错误消息
    /// </summary>
    /// <param name="mesageBody"></param>
    public void OnGlobalErrResp(MessageBody mesageBody)
    {
        ResultResp resp = (mesageBody != null) ? mesageBody as ResultResp : null;
        if (resp != null)
        {
            // The generic packet has no request ID. Do not call it a Star failure
            // or infer success; only ask for authoritative state if that action waits.
            if (resp.getResult() != 1 && StarOfArmPanel.Instance != null)
                StarOfArmPanel.Instance.RequestStarStateRecovery();
            if(this._chatModel != null)
            {
                this._chatModel.BroadcastSystemInfo(Global.Result.getErrorInfo(resp.getResult()));
                if(resp.getResult()==72764)
                {
                    Global.mIsUseSkill = false;
                    Global.mYetUsedSkill = false;
                    if (RunToFight.Instance != null)
                    {
                        RunToFight.Instance.CurAtionArmy(Global.mGroupTurnResp);
                    }
                }
            }
        }
    }
    /// <summary>
    /// 刷新资源数据
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public void OnRoleReFreshResp(MessageBody messageBody)
    {
        RoleRefreshResp resp = messageBody as RoleRefreshResp;
        if (resp != null)
        {
            if(RoleInfo.title != resp.getTitles())
            {
                MissionListManager.Update4LevelUp(RoleInfo.title, resp.getTitles());
            }
            if (RoleInfo.title < resp.getTitles())
                OpenTowerTipsPanel.isOpenTower = false;
            RoleInfo.goldCost = resp.getGold();
            RoleInfo.woodCost = resp.getWood();
            RoleInfo.crystalCost = resp.getCrystal();
            RoleInfo.rockCost = resp.getRock();
            RoleInfo.vipLevel = resp.getVipLevel();
            RoleInfo.title = resp.getTitles();
            RoleInfo.diamondNum = resp.getDiamondNum();
            RoleInfo.honor = resp.getRepute();
            RoleInfo.action = resp.getAction();
            RoleInfo.contractCount = resp.getContractCount();
            RoleInfo.honour = resp.getHonour();
        }
        EventManager.PostEvent(ObjectEvent.ROLE_RES_CHANGE, null);
    }
    public static ActorType AOITypeToActorType(int type)
    {
        switch (type)
        {
            case 1:
                return ActorType.Player;

            case 2:
                return ActorType.NPC;

            case 4:
                return ActorType.Monster;

            case 0x40:
                return ActorType.Soldier;

            case 0x80:
                return ActorType.Animal;

            case 0x200:
                return ActorType.Player;
        }
        return ActorType.NoType;
    }
}
