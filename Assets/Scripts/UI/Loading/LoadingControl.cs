using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;

public class LoadingControl : MonoBehaviour {
    public static List<GameObject> DependAtlas = new List<GameObject>();
    //public static string LoadSceneName = "";
    public static string UIAssetSceneName = "";
    public static int nextLevelNo = 0;
    private static bool hasInitFont = false;
    private AsyncOperation async;



    private UISlider slider;
    private Transform sliderHandle;
    private Transform sliderFore;
    private UILabel labelContent;
    private UILabel labelTips;
    private UILabel assetSize;
    void Awake()
    {
        //Debug.Log("加载开始了。。。。。。。。。。。");
        slider = transform.Find("Bottom/Progress Bar").GetComponent<UISlider>();
        sliderHandle = transform.Find("Bottom/Progress Bar/Sprite");
        sliderFore = transform.Find("Bottom/Progress Bar/Foreground");
        labelContent = transform.Find("Bottom/content").GetComponent<UILabel>();
        labelTips = transform.Find("Bottom/loadingTipLabel").GetComponent<UILabel>();
        assetSize = transform.Find("Bottom/assetSize").GetComponent<UILabel>();
        //sliderHandle.transform.localPosition = new Vector3(sliderFore.transform.localPosition.x + sliderFore.transform.localScale.x, sliderHandle.transform.localPosition.y, sliderHandle.transform.localPosition.z);
        InvokeRepeating("ShowLoadingTips", 0.1f, 5f);
        labelTips.text = "";
        ShowLoadingTips();

        if(GameObject.Find("Guide"))
        {
            if ((GuideStatic.GuideNo == "100001" || GuideStatic.GuideNo == "100002") && (RoleInfo.title == 1))
            {
                GameObject.Find("Guide").SendMessage("ReceivedMessage", false, SendMessageOptions.DontRequireReceiver);
            }
        }
        int ran = Random.Range(0, 6);
        transform.Find("bgs/bg" + ran).gameObject.SetActive(true);
    }

    private void ShowLoadingTips()
    {
        int tipsLength = XMLManager.Loading.GetLoadingTipsLength();
        if(tipsLength == 0)
            return;
        int random = Random.Range(1, tipsLength);
        labelTips.text = XMLManager.Loading.GetLoadingTips(random);
    }
    //设置loading数据

    private string loadSceneName;
    private string UISceneName;
    public void SetData(string sceneName, string uiSceneName, List<AssetConfig> loadData)
    {
        UISceneName = uiSceneName;
        loadSceneName = sceneName;
        DependAtlas.Clear();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (EnglishLoadingArtworkAudit.TryStart(this, LoadLoadingScene(loadData))) return;
#endif
        StartCoroutine(LoadLoadingScene(loadData));//切换场景，移除被切换场景的资源，并回收
    }
    private int AssetSize = 0;
    private int currentAssetSize = 0;
    private IEnumerator LoadLoadingScene(List<AssetConfig> loadData)
    {
        AsyncOperation asyncLoading = Application.LoadLevelAsync("4_Loading");
        while (!asyncLoading.isDone)
        {
            yield return null;
        }

        foreach (AssetConfig config in loadData)
        { 
            string[] str = config.AssetPath.Split('/');
            int size = GlobalUI.GetServerAssetSize(str[str.Length - 1].Split('.')[0]);
            AssetSize += size;
        }
        if (AssetSize >= 0)
            assetSize.LabelText = (currentAssetSize / (1024f * 1024f)).ToString() + "mb /" + (AssetSize / 1024f) + "mb";
        if (loadData != null && loadData.Count > 0)
            StartCoroutine(StartLoadSceneAsset(loadData));
        else
            LoadScene();
    }



    private int assetNum = 1;
    private int assetLoadYet = 0;
    private string showContent = "";
    private Dictionary<string, GUISceneConfig> publicDic = GUISceneConfig.GUISceneDic;
    private IEnumerator StartLoadSceneAsset(List<AssetConfig> loadData)
    {
        if (!hasInitFont)
        {
            GlobalUI.GetUIFont().dynamicFont.RequestCharactersInTexture(Global.Text.GetText("Register_Agreement_Content"), 100, FontStyle.Normal);
            hasInitFont = true;
        }
        assetNum += loadData.Count;
        foreach (AssetConfig config in loadData)
        {
            //string assetPath = ResourceManager.GetParamFullPathAtLocal(config.AssetPath);
            string assetPath = config.AssetPath;
            showContent = config.LoadingContent;
            WWW www = new WWW(assetPath);
            yield return www;
            if (www.error != null)
            {
                EventManager.PostEvent(ObjectEvent.GAME_DOWNLOAD_ERROR, null);
                UnityTimer.Start(this, 2f, delegate {
                    Application.Quit();
                });
                yield return null;
            }
            //System.IO.File.Open(assetPath, System.IO.FileMode.Open);
            assetLoadYet++;
            currentAssetSize += www.size;
            // The entry references every root used below. Await Unity's asset
            // request before reading those roots and closing their archive;
            // one rendered frame after a synchronous LoadAsset can still race
            // texture streaming on Unity 2017 (native issue 1181323).
            yield return www.assetBundle.LoadAssetAsync<HeroCityBundleEntry>(BundleMainAssetShim.EntryName);
            //Debug.Log("____________________________________");
            switch (config.AssetType)//缓存各类资源包
            {
                case "SpriteAtlasInfo":
                    //GUIManager.Instance.SetSysUIData((www.assetBundle.MainAsset() as SysUIData).content);
                    GlobalUI.SetSysUIData((www.assetBundle.MainAsset() as SysUIData).content);
                    break;
                case "font":
                    //GameObject fontParent = GameObject.Find("UITips/Depend");
                    //GameObject fontPrefab = www.assetBundle.MainAsset() as GameObject;
                    //GameObject child = NGUITools.AddChild(fontParent, fontPrefab);
                    //child.name = "font";
                    break;
                case "publlicDepend"://公共UI依赖
                    if (GlobalUI.PublicAtlas == null)
                        GlobalUI.PublicAtlas = new Dictionary<string, UIAtlas>();
                    GameObject atlas = www.assetBundle.MainAsset() as GameObject;
                    GlobalUI.PublicAtlas.Add(atlas.name, atlas.GetComponent<UIAtlas>());
                    break;
                case "publicUI":
                    if (publicDic.ContainsKey("public") && publicDic["public"].Dic != null)//加载公共UI
                    {
                        foreach (GUIAssetConfig publicAsset in publicDic["public"].Dic.Values)
                        {
                            GameObject publicPrefab = www.assetBundle.LoadAsset(publicAsset.Name) as GameObject;
                            GlobalUI.RefAtlasAndFont(publicPrefab, true);
                            GUIManager.Instance.AddPublicDefultUIView(publicPrefab, publicAsset.Name);
                        }
                    }
                    //GameObject publicPrefab = www.assetBundle.MainAsset() as GameObject;
                    //GlobalUI.RefAtlasAndFont(publicPrefab, true);
                    //GUIManager.Instance.AddPublicDefultUIView(publicPrefab, config.AssetName);
                    break;
                case "sceneDepend":
                    if (GlobalUI.SceneAtlas == null)
                        GlobalUI.SceneAtlas = new Dictionary<string, UIAtlas>();
                    GameObject sceneAtlas = www.assetBundle.MainAsset() as GameObject;
                    GlobalUI.SceneAtlas.Add(sceneAtlas.name, sceneAtlas.GetComponent<UIAtlas>());
                    break;
                case "sceneUI":
                     Dictionary<string, GUISceneConfig> sceneDic = GUISceneConfig.GUISceneDic;
                     if (sceneDic.ContainsKey(UISceneName) && sceneDic[UISceneName].Dic != null)//加载场景UI
                     {
                         foreach (GUIAssetConfig sceneAsset in sceneDic[UISceneName].Dic.Values)
                         {
                             GameObject scenePrefab = www.assetBundle.LoadAsset(sceneAsset.Name) as GameObject;
                             GlobalUI.RefAtlasAndFont(scenePrefab, false);
                             GUIManager.Instance.AddScenePanelDic(sceneAsset.AssetID, scenePrefab);
                         }
                     }
                    //GameObject scenePrefab = www.assetBundle.MainAsset() as GameObject;
                    //GlobalUI.RefAtlasAndFont(scenePrefab, false);
                    //GUIManager.Instance.AddScenePanelDic(config.AssetId, scenePrefab);
                    break;
                case "other":
                    //Debug.Log("Fuck~:"+config.AssetName);
                    InitGame.Instance.SetCurrentSceneAssetPrefab(config.AssetName, www.assetBundle.MainAsset());
                    break;
                case "otherAll":
                    Object[] objects = www.assetBundle.ContentAssets();
                    foreach (Object item in objects)
                    {
                        if (item is GameObject)
                        {
                            InitGame.Instance.SetCurrentSceneAssetPrefab(item.name, item);
                        }
                    }
                    break;
                default:
                    break;
            }
            if (assetSize != null && GlobalUI.m_ServerRVLDic != null && GlobalUI.m_ServerRVLDic.Count > 0)
            {
                if (AssetSize >= 0)
                    assetSize.LabelText = (currentAssetSize / (1024f * 1024f)).ToString() + "mb /" + (AssetSize / 1024f) + "mb";
            }
            // Unity 2017 can still be uploading a freshly loaded texture after
            // LoadAsset returns (native LoadAsset/Unload race, issue 1181323).
            // Let the render frame consume those uploads before closing its
            // archive, then finish cleanup before starting the next resource.
            yield return new WaitForEndOfFrame();
            www.assetBundle.Unload(false);
            www.Dispose();
            yield return Resources.UnloadUnusedAssets();
        }
        LoadScene();
    }


    

    private void LoadScene()
    {
        //Debug.Log("+++++++++++++++++++++++++++++++++++++++++++++");
        if (!loadSceneName.Equals(""))
            StartCoroutine(loadingScene());
        else
            LoadSceneComplete(UISceneName);
    }

    IEnumerator loadingScene()
    {
        //Debug.Log("++++++++++++++++++++++++++++++");
        async = Application.LoadLevelAsync(loadSceneName);
        while (!async.isDone)
        {
            yield return null;
        }
        LoadSceneComplete(UISceneName);
    }

    private void LoadSceneComplete(string uiSceneName)
    {
        if (GameObject.Find("Guide"))
        {
            if((GuideStatic.GuideNo == "100001" || GuideStatic.GuideNo == "100002")&&(RoleInfo.title == 1))
            {
                GameObject.Find("Guide").SendMessage("ReceivedMessage", true,SendMessageOptions.DontRequireReceiver);
            }
        }

        if (!uiSceneName.Equals(""))
        {
            InitGame.Instance.ShowUIPanel(uiSceneName);
        }
        if (string.Compare(loadSceneName, Global.PVE_COPY_SCENE_NAME) == 0) //如果加载的是pve副本场景
        {
            EventManager.PostEvent(ObjectEvent.PVE_COPY_SCENE_LOAD_COMP, new NextLevelBean() { nextLevelNo = nextLevelNo });
        }
        else if (string.Compare(loadSceneName, Global.SCENE_INSIDE_CITY) == 0)
        {
            EventManager.PostEvent(ObjectEvent.SCENE_LOADCOMP_CITY, null);
        }
        if (string.Compare(loadSceneName, "3_GameCity") == 0)
        {
            //Debug.Log("now in the game city, prepare show gift panel， and GuideStatic.GuideNo = " + GuideStatic.GuideNo);
            //if (RoleInfo.giftOpenFlag == 2 && RoleInfo.title >= 3)//(GuideStatic.GuideNo.Equals(GuideStatic.GUIDE_COMPLETE)))
            //{
            //    GUIManager.Instance.AddUIView(UIConfig.GiftPanel);
            //    GiftPanelControl giftPanelControl = GUIManager.Instance.GetUIView(UIConfig.GiftPanel).GetComponent<GiftPanelControl>();
            //    giftPanelControl.SetDailyPanel(RoleInfo.giftDay - 1, RoleInfo.giftGetFlag == 0 ? false : true);
            //    RoleInfo.giftOpenFlag = 0;
            //}
            //查询礼包。显示闪动按钮
            Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_DAILY_REWARD_REQ, null);
            Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_LEVEL_REWARD_REQ, null);
            //2.18增加主城内 “怪物入侵” 弹窗
            //请求
            Utility.SendNetPacket(MSGID_C2S.C2S_MONSTER_INVADE_REQ, null);
            //2.22增加可能正在进行的“扫荡” 弹窗，查询
            CleanMonstersStateReq cmsr = new CleanMonstersStateReq();
            cmsr.setCommand(0);
            Utility.SendNetPacket(MSGID_C2S.C2S_PVE_CLEAN_MONSTERS_STATE_REQ, cmsr);
        }
        //每次进PVE或主城时请求一次以同步战斗勋章和行动点数
        if (string.Compare(loadSceneName, "3_GameCity") == 0 || (string.Compare(loadSceneName, "2_GamePVE") == 0))
        {
            Debug.Log("in city or pve, so synchronize the fight and move points!!");
            Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_MFPOINT_REQ, null);
        }
        else
        {
            //Debug.Log("......纪洪超.........");
            GuideStatic.StartGuide();
        }
        NGUITools.Destroy(gameObject);
    }
	// Update is called once per frame
	void Update () {
        slider.sliderValue = (float)((float)assetLoadYet / (float)assetNum);
        sliderHandle.transform.localPosition = new Vector3(sliderFore.transform.localPosition.x + sliderFore.transform.localScale.x, sliderHandle.transform.localPosition.y, sliderHandle.transform.localPosition.z);
        labelContent.text = showContent;
    }
}

public class AssetConfig
{   
    /// <summary>
    /// 资源的路径
    /// </summary>
    private string assetPath;
    public string AssetPath
    {
        get 
        {
            return assetPath;
        }
        set
        {
            assetPath = value;
        }
    }
    /// <summary>
    /// 资源的名称
    /// </summary>
    private string assetName;
    public string AssetName
    {
        get
        {
            return assetName;
        }
        set
        {
            assetName = value;
        }
    }
    /// <summary>
    /// 资源的类型，分别为UI，场景资源，其他资源
    /// </summary>
    private string assetType;
    //ui  ---  uiPanel
    //asset
    public string AssetType
    {
        get
        {
            return assetType;
        }
        set
        {
            assetType = value;
        }
    }
    /// <summary>
    /// 资源ID
    /// </summary>
    private string assetId;
    public string AssetId
    {
        get
        {
            return assetId;
        }
        set
        {
            assetId = value;
        }
    }
    /// <summary>
    /// 加载资源时所显示的内容
    /// </summary>
    private string loadingContent;
    public string LoadingContent
    {
        get
        {
            return loadingContent;
        }
        set
        {
            loadingContent = value;
        }
    }
}
