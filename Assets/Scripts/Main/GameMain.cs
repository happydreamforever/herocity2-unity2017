using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using Resource;
using System.Net;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

public class GameMain : MonoBehaviour {

    private static volatile bool isQuitting;
    public static bool IsQuitting { get { return isQuitting; } }

    private int screenHeight;
    private int screenWidth;
    private bool _isInit = false;
    private float time_update_per_30s;

    void Awake()
    {
        # if UNITY_IPHONE
            if (Global.CLIENT_APP_PUSH_OPEN == 1)
                DeviceManager.Instance.Init(this);

            if (Global.CLIENT_COLLECTION_OPEN == 1)
                DataCollectionManager.Instance.init();
        #endif
    }

    void Start()
    {
        PreLoadGlobalParam();
        this.StartCoroutine(StartGame());
    }

    private IEnumerator StartGame()
    {
        if (Client.StartEngine(this))
        {
            yield return StartCoroutine(Client.SynLoadStartupParams());
            this._isInit = true;
        }

        yield return StartCoroutine(Client.SynLoadLoadInitFiles());

        while (!Client.LoadInitFile1Done || !Client.LoadInitFile2Done || !this._isInit)
        {
            if (GameException.HasError)
            {
                List<string> errorList = GameException.GetErrorList();
                Debug.LogError("GameException...." + errorList[errorList.Count - 1]);
            }
            yield return null;
        }
        PluginTools.GetMacAdress("GameInit");
        yield return StartCoroutine(LoadConfigs.LoadConfigFromAB());
        InitGame.Instance.Init();
        if (this.IsLoadDone())
        {
            InitModules();
        }
        yield return true;
    }

    public void sendMacAddress(string macAdd)
    {
        ServiceInfo.deviceToken = macAdd;
    }
    
    void Update()
    {
#if DEVELOPMENT_BUILD
        MigrationInputDiagnostics.Capture();
#endif
        if (!_isInit) return;
        Client.frame_current_server_datetime = ServiceInfo.CurrentServerDateTime;
        UpdateGame();
        TempTest();
#if UNITY_ANDROID
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            DialogBoxControl dialog = GUIManager.Instance.AddAndGetUIViewComponent<DialogBoxControl>(UIConfig.DialogBoxPanel);
            dialog.SetDialogBoxTitle("");
            dialog.SetDialogBoxContent(UITextConfig.Instance.GetUIText("QuitGame"));
            dialog.ShowButton(true);
            dialog.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, QuitGame);
        }
#endif
    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    /// <param name="go"></param>
    void QuitGame(GameObject go)
    {
        Application.Quit();
    }

    private void TempTest()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            //AddicitionPreventionControl apc = GUIManager.Instance.AddAndGetUIViewComponent<AddicitionPreventionControl>(UIConfig.AddicitionPrevention);
            //apc.RefreshTime(432026000000);
            GUIManager.Instance.AddUIView(UIConfig.GiftPanel);
            //DataCollectionManager.Instance.StartCollect(DataCollectType.LOGIN);
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            //XMLManager.AreaMap.GetAreaMapInfo(170001).Previous = 0;
            //DataCollectionManager.Instance.SubmitCollect(DataCollectType.LOGIN);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log("GetKeyDown(KeyCode.S)");
           // XMLManager.AreaMap.GetAreaMapInfo(170001).Previous = 170000;
            //GUIManager.Instance.AddUIView(UIConfig.ShopPanel);
        }
    }

    private void UpdateGame()
    {
        try
        {
            EventManager.Update();
            ViewManager.Update();
            ControlManager.Update();
        }
        catch (Exception exception)
        {
            #region exception info
            string log = string.Empty;
            if (exception.InnerException != null)
            {
                string[] textArray1 = new string[] { exception.InnerException.Message, "\n", exception.StackTrace, "\n", exception.Source };
                log = string.Concat(textArray1);
            }
            else
            {
                string[] textArray2 = new string[] { exception.Message, "\n", exception.StackTrace, "\n", exception.Source };
                log = string.Concat(textArray2);
            }
            Debugging.Log(log, 3);
            #endregion
        }

        this.UpdateLowFreq();
    }

    private bool InitModules()
    {
        try
        {
            this.InitMvcModules();
            ViewManager.PostInit();
            ControlManager.PostInit();
            ModelManager.PostInit();
            OpcodeMap.OptimizeOpcodeMap();
        }
        catch (Exception e)
        {
            Debugging.LogError("InitModules is Failed." + e.Message);
            return false;
        }

        Debugging.Log("Load InitModules success!");
        return true;
    }

    /// <summary>
    /// 初始化MVC模型(ControlBase、ModelBase、ViewBase 子类)
    /// </summary>
    private void InitMvcModules()
    {
        new Control();
        new Model();
        new RoleControlManager();
        new SceneControl();
        new RoleModelManager();
        new ActorModelManager();
        new ReceiveMessageOfFight();
        //UI逻辑
        new CreateRoleCanvas();
        new ReceiveMessageOfEmbattle();
        new BackpackEventManager();
        //new ReceiveMessageOfBackpack();
        new ReceiveMessageOfHeroPanel();
        new ReceiveMessageOfArmyFuse();
        new ReceiveMessageOfMagicTower();
        new ReceiveMessageOfMission();
        new ReceiveMessageOfSportField();
        new ReceiveMessageOfHeroTower();
        new ReceiveMessageOfEquipEnhance();
        new ChatControl();
        new ChatModel();
        new ReceiveMessageOfTavern();
        new FightLevelControl();
        new FightLevelModel();
        new UISocketControl();
        new ReceiveMessageOfTrialTower();
        new ReceiveMessageOfGift();
        new OnlineRewardControl();
        new OnlineRewardModel();
        new ReceiveMessageOfShop();
        new ReceiveMessageOfWarCollege();
        new ReceiveMessageOfMonsterInvade();
        new GameSystemControl();
        new ServerTimeControl();
        new ServerTimeModel();
        new ReceiveMessageOfScientifiCenter();
        new ReceiveMessageOfAddicitionPrevention();
        new ReceiveMessageOfTheSiege();
    }

    private void UpdateLowFreq()
    {
        float time = Time.time;
        if (time >= this.time_update_per_30s)
        {
            this.time_update_per_30s = time + 30f;
            this.ReleaseRes();
        }
    }

    private void ReleaseRes()
    {
        Resources.UnloadUnusedAssets();
        System.GC.Collect();
    }

    private bool IsLoadDone()
    {
        return Client.LoadInitFile1Done && Client.LoadInitFile2Done && _isInit;
    }

    private bool PreLoadGlobalParam()
    {
        if (gameObject.GetComponent<StartScript>() == null)
        {
            gameObject.AddComponent(typeof(StartScript));
        }
        Input.imeCompositionMode = IMECompositionMode.On;
        this.screenWidth = Screen.width;
        this.screenHeight = Screen.height;
        Application.runInBackground = true;  // 允许背景运行
        Screen.sleepTimeout = SleepTimeout.NeverSleep;  // 关闭屏幕休眠
        Application.targetFrameRate = 30; //锁定帧率上限
        Application.RegisterLogCallback(new Application.LogCallback(GameException.OnLogCallback));
        GameException.ErrorEvent += new Action<string>(Statistics.ReportBug);
        return true;
    }

    void OnDisable()
    {
        Debug.Log("OnDisable");
        Client.network.ReConnect();
        //退出游戏，关闭平台SDK
        PlatformLink.QuitGame();
        Application.RegisterLogCallback(null);
    }

    void OnApplicationQuit()
    {
        isQuitting = true;
        Debug.Log("OnApplicationQuit");
    }

    void OnApplicationPause(bool pauseStatus)
    {
        DeviceManager.Instance.OnApplicationPause(pauseStatus);
    }
}
