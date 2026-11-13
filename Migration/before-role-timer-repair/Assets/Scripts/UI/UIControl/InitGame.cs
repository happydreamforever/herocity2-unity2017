using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;

public class InitGame : EventManager.EventProcessInterface
{
    private static InitGame mInstance;

    public static InitGame Instance
    {
        get 
        {
            if (mInstance == null)
            {
                mInstance = new InitGame();
            }
            return mInstance;
        }
    }
    private Dictionary<string, Object> currentSceneAssetPrefab;//当前场景需要的预制件
    /// <summary>
    /// 获得当前场景所需的object
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public Object GetCurrentSceneAssetPrefabObjectType(string name)
    {
        if (currentSceneAssetPrefab != null)
            return currentSceneAssetPrefab.ContainsKey(name) ? currentSceneAssetPrefab[name] : null;
        return null;
    }
    /// <summary>
    /// 获得当前场景所需的gameobject
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public GameObject GetCurrentSceneAssetPrefab(string name)
    {
        if (currentSceneAssetPrefab != null)
            return currentSceneAssetPrefab.ContainsKey(name) ? currentSceneAssetPrefab[name] as GameObject : null;
        return null;
    }
    public void SetCurrentSceneAssetPrefab(string name, Object prefab)
    {
        if (currentSceneAssetPrefab == null)
            currentSceneAssetPrefab = new Dictionary<string, Object>();
        if (!currentSceneAssetPrefab.ContainsKey(name))
            currentSceneAssetPrefab.Add(name, prefab);
    }
	// Use this for initialization
	 public void Init(){
        GUIConfig.Instance.Open();//加载ui XML配置文件
        UIDependLoad.Instance.Open();//依赖关系XMML配置文件加载

        //SceneAssetConfig.Instance.Open();//加载场景资源XML配置文件
        EventManager.RegisterEvent(ObjectEvent.CHARACHER_SCENE, this);

        //EnterLoginScene();
         GameObject.Find("CheckAssetBundle").GetComponent<CheckAssetBundle>().OnStartCheckAsset(); //暂时这样写，以后会写个发送事件的东西
	}

     public void EnterLoginScene()
     {
         ChangerSceneParam sceneParam = new ChangerSceneParam();
         sceneParam.ChangerScene = UIConfig.GameStartScenes;
         sceneParam.AssetList = null;
         sceneParam.LoadSceneName = UIConfig.GameLoginScenes;
         EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
     }
     public void ProcessEvent(string evt, EventManager.EventParamInterface param)
     {
         switch (evt)
         {
             case ObjectEvent.CHARACHER_SCENE:
                 if (GameObject.Find("UI/UICamera/LoadingPanel(Clone)") != null)
                     return;
                 ChangerSceneParam sceneparam = (ChangerSceneParam)param;
                 if (sceneparam.ChangerScene.Equals("1_GameStart"))
                 {
                     if(GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) != null)
                        GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).SetActive(false);
                 }
                 SawpScene(sceneparam.LoadSceneName, sceneparam.ChangerScene, sceneparam.AssetList);
                 LoadingControl.nextLevelNo = sceneparam.NextLevelNo;
                 
                 if (Application.loadedLevelName == "2_GamePVE")
                 {
                     //保存迷雾信息
                     FogOfWarBase fogOfWar = Object.FindObjectOfType(typeof(FogOfWarBase)) as FogOfWarBase;
                     FightLevelModel fightLevelModel = ModelManager.GetModel<FightLevelModel>();
                     Debug.Log(fogOfWar + " == " + "fightLevelModel.CurrLocationLevel = " + fightLevelModel.CurrLocationLevel + "fightLevelModel.CurrPassToLevelNo = " + fightLevelModel.CurrPassToLevelNo);
                     if (fogOfWar)// && (fightLevelModel.CurrLocationLevel == fightLevelModel.CurrPassToLevelNo))
                     {
                         Debug.Log("Save fog data");
                         int missionId = ModelManager.GetModel<FightLevelModel>().CurrLocationLevel;
                         if(missionId > 0)
                             StorageFoWData.Write(StorageFoWData.saveFileName + RoleInfo.roleId + missionId, fogOfWar.Serialize());
                         else
                             StorageFoWData.Write(StorageFoWData.saveFileName + RoleInfo.roleId, fogOfWar.Serialize());
                     }
                 }
                 //ChangerSceneParam sceneparam = (ChangerSceneParam)param;
                 //Application.LoadLevel("4_Loading");
                 //LoadingControl.LoadSceneName = sceneparam.LoadSceneName;
                 //LoadingControl.UIAssetSceneName = sceneparam.ChangerScene;
                 
                 //ShowUIPanel(UIConfig.GameLoadingScenes);
                 break;
             default:
                 break;
         }
     }
     private string previouSceneName = "";//记录上一个UI场景名称

     private void WWWLoadType(List<AssetConfig> list, string uiSceneName)
     {
         if (GlobalUI.UISpriteAtlasInfo == null || GlobalUI.UISpriteAtlasInfo.Count <= 0)//添加依赖关系数据
         {
             AssetConfig SpriteAtlasInfo = new AssetConfig();
             SpriteAtlasInfo.AssetId = "SpriteAtlasInfo";
             SpriteAtlasInfo.AssetName = "SpriteAtlasInfo.assetBundle";
             SpriteAtlasInfo.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset", "SpriteAtlasInfo");
             SpriteAtlasInfo.AssetType = "SpriteAtlasInfo";
             SpriteAtlasInfo.LoadingContent = UITextConfig.Instance.GetUIText("LoadingFontContent");
             list.Add(SpriteAtlasInfo);
         }
         if (GUIManager.Instance.mPublicUIViewDic == null || GUIManager.Instance.mPublicUIViewDic.Count <= 0)
         {
             //先查询是否有依赖文件存在,再添加UI
             List<UIDependConfig> dependPublic = UIDependLoad.Instance.GetSceneAssetList("public");
             foreach (UIDependConfig item in dependPublic)
             {
                 if (!item.Equals(""))
                 {
                     AssetConfig publicConfig = new AssetConfig();
                     publicConfig.AssetId = item.Name;
                     publicConfig.AssetName = item.Name;
                     publicConfig.AssetType = "publlicDepend";
                     publicConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset/atlas", item.Name);
                     publicConfig.LoadingContent = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LoadingContent"), item.Name);
                     list.Add(publicConfig);
                 }
             }
             Dictionary<string, GUISceneConfig> publicDic = GUISceneConfig.GUISceneDic;
             AssetConfig publicConfig1 = new AssetConfig();
             publicConfig1.AssetId = "public";
             publicConfig1.AssetName = "public";
             publicConfig1.AssetType = "publicUI";
             publicConfig1.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset/UI", "public");
             publicConfig1.LoadingContent = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LoadingContent"), "public");
             list.Add(publicConfig1);
             //if (publicDic.ContainsKey("public") && publicDic["public"].Dic != null)//加载公共UI
             //{
             //    foreach (GUIAssetConfig publicAsset in publicDic["public"].Dic.Values)
             //    {
             //        AssetConfig publicConfig = new AssetConfig();
             //        publicConfig.AssetId = publicAsset.AssetID;
             //        publicConfig.AssetName = publicAsset.Name;
             //        publicConfig.AssetType = "publicUI";
             //        publicConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset/UI", publicAsset.Name);
             //        publicConfig.LoadingContent = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LoadingContent"), publicAsset.LoadingContent);
             //        list.Add(publicConfig);
             //    }
             //}
         }
         if (previouSceneName != uiSceneName)//判断改场景的UI是否需要加载
         {
             GUIManager.Instance.ClearScenePanelDic();
             List<UIDependConfig> dependScene = UIDependLoad.Instance.GetSceneAssetList(uiSceneName);//加载依赖图集
             List<string> tmpList = new List<string>();//不用重复加载的图集
             foreach (UIDependConfig item in dependScene)
             {
                 if(GlobalUI.SceneAtlas == null || !GlobalUI.SceneAtlas.ContainsKey(item.Name))
                 {
                     AssetConfig sceneConfig = new AssetConfig();
                     sceneConfig.AssetId = item.Name;
                     sceneConfig.AssetName = item.Name;
                     sceneConfig.AssetType = "sceneDepend";
                     sceneConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset/atlas", item.Name);
                     //sceneConfig.LoadingContent = "start loading scene panel" + sceneAsset.Name;
                     sceneConfig.LoadingContent = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LoadingContent"), item.Name);
                     list.Add(sceneConfig);
                 }
                 else if (GlobalUI.SceneAtlas != null && GlobalUI.SceneAtlas.ContainsKey(item.Name))//不用加载的图集
                 {
                     tmpList.Add(item.Name);
                 }
             }
             if (GlobalUI.SceneAtlas != null)//判断不用重复加载的资源
             {
                 List<string> tmp = new List<string>();//需要消除的图集
                 foreach (string key in GlobalUI.SceneAtlas.Keys)
                 {
                     if (!tmpList.Contains(key))
                         tmp.Add(key);
                         //GlobalUI.SceneAtlas.Remove(key);
                 }
                 foreach (string key in tmp)
                     GlobalUI.SceneAtlas.Remove(key);
             }


             Dictionary<string, GUISceneConfig> sceneDic = GUISceneConfig.GUISceneDic;
             if (sceneDic.ContainsKey(uiSceneName) && sceneDic[uiSceneName].Dic != null)//加载场景UI
             {
                 AssetConfig sceneConfig = new AssetConfig();
                 sceneConfig.AssetId = uiSceneName;
                 sceneConfig.AssetName = uiSceneName;
                 sceneConfig.AssetType = "sceneUI";
                 sceneConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset/UI", uiSceneName);
                 //sceneConfig.LoadingContent = "start loading scene panel" + sceneAsset.Name;
                 sceneConfig.LoadingContent = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LoadingContent"), uiSceneName);
                 list.Add(sceneConfig);
                 //foreach (GUIAssetConfig sceneAsset in sceneDic[uiSceneName].Dic.Values)
                 //{
                 //    AssetConfig sceneConfig = new AssetConfig();
                 //    sceneConfig.AssetId = sceneAsset.AssetID;
                 //    sceneConfig.AssetName = sceneAsset.Name;
                 //    sceneConfig.AssetType = "sceneUI";
                 //    sceneConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset/UI", sceneAsset.Name);
                 //    //sceneConfig.LoadingContent = "start loading scene panel" + sceneAsset.Name;
                 //    sceneConfig.LoadingContent = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LoadingContent"), sceneAsset.LoadingContent);
                 //    list.Add(sceneConfig);
                 //}
             }
         }

         Resources.UnloadUnusedAssets();
     }

     private void ResourceLoadType(string uiSceneName)
     {
         if (GameObject.Find("UITips/UICamera").transform.childCount < 1)//查询公共UI是否被加载
         {
             Dictionary<string, GUISceneConfig> publicDic = GUISceneConfig.GUISceneDic;
             if (publicDic.ContainsKey("public") && publicDic["public"].Dic != null)//加载公共UI
             {
                 foreach (GUIAssetConfig publicAsset in publicDic["public"].Dic.Values)
                 {
                     GUIManager.Instance.AddPublicDefultUIView(Resources.Load(publicAsset.Path) as GameObject, publicAsset.Name);
                 }
             }
         }
         if (previouSceneName != uiSceneName)//判断改场景的UI是否需要加载
         {
             GUIManager.Instance.ClearScenePanelDic();
             Dictionary<string, GUISceneConfig> sceneDic = GUISceneConfig.GUISceneDic;
             if (sceneDic.ContainsKey(uiSceneName) && sceneDic[uiSceneName].Dic != null)//加载场景UI
             {
                 foreach (GUIAssetConfig sceneAsset in sceneDic[uiSceneName].Dic.Values)
                 {
                     GUIManager.Instance.AddScenePanelDic(sceneAsset.AssetID, Resources.Load(sceneAsset.Path) as GameObject);//缓存资源
                 }
             }
         }
     }
     //判断资源缓存列表，添加删除资源
     public void SawpScene(string sceneName, string uiSceneName, List<AssetConfig> list)
     {
         ClearMemory();
         List<AssetConfig> assetList;
         if (list == null)
             assetList = new List<AssetConfig>();
         else
             assetList = list;
         //GUIManager.Instance.ClearScenePanelDic();
         switch (GlobalUI.LoadType)
         { 
             case 0:
                 ResourceLoadType(uiSceneName);
                 break;
             case 1:
                 WWWLoadType(assetList, uiSceneName);
                 break;
             default:
                 Application.Quit();
                 break;
         }
         //if (GlobalUI.LoadType == 1)//WWW加载方式
         //{
         //    if (GUIManager.Instance.sysUIData == null)//添加依赖关系数据
         //    {
         //        AssetConfig fontConfig = new AssetConfig();
         //        fontConfig.AssetId = "uidata";
         //        fontConfig.AssetName = "uiData.assetBundle";
         //        fontConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset", "uiData");
         //        fontConfig.AssetType = "uidata";
         //        fontConfig.LoadingContent = UITextConfig.Instance.GetUIText("LoadingFontContent");
         //        assetList.Add(fontConfig);
         //    }
         //    if (GameObject.Find("UITips/Depend/font") == null)//如果没有load出来font的话，就加载字体文件
         //    {
         //        AssetConfig fontConfig = new AssetConfig();
         //        fontConfig.AssetId = "font";
         //        fontConfig.AssetName = "font.assetBundle";
         //        fontConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset", "font");
         //        fontConfig.AssetType = "font";
         //        fontConfig.LoadingContent = UITextConfig.Instance.GetUIText("LoadingFontContent");
         //        assetList.Add(fontConfig);
         //    }
         //    if (GameObject.Find("UITips/UICamera").transform.childCount < 1)//查询公共UI是否被加载
         //    { 
         //       //先查询是否有依赖文件存在,再添加UI
         //       List<UIDependConfig> dependPublic = UIDependLoad.Instance.GetSceneAssetList("public");
         //       if (dependPublic != null || dependPublic.Count > 0)
         //       {
         //           AssetConfig publicDependConfig = new AssetConfig();
         //           publicDependConfig.AssetId = "public";
         //           publicDependConfig.AssetName = "public";
         //           publicDependConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset/public", "public");
         //           publicDependConfig.AssetType = "publlicDepend";
         //           publicDependConfig.LoadingContent = UITextConfig.Instance.GetUIText("PublicDependAssetLoad");
         //           assetList.Add(publicDependConfig);
         //       }
         //       Dictionary<string, GUISceneConfig> publicDic = GUISceneConfig.GUISceneDic;
         //       if (publicDic.ContainsKey("public") && publicDic["public"].Dic != null)//加载公共UI
         //       {
         //           foreach (GUIAssetConfig publicAsset in publicDic["public"].Dic.Values)
         //           {
         //               AssetConfig publicConfig = new AssetConfig();
         //               publicConfig.AssetId = publicAsset.AssetID;
         //               publicConfig.AssetName = publicAsset.Name;
         //               publicConfig.AssetType = "publicUI";
         //               publicConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset/public", publicAsset.Name);
         //               //publicConfig.LoadingContent = "start loading public panel " + publicAsset.Name;
         //               publicConfig.LoadingContent = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LoadingContent"), publicAsset.LoadingContent); 
         //               assetList.Add(publicConfig);
         //           }
         //       }
         //    }
         //    if (previouSceneName != uiSceneName)//判断改场景的UI是否需要加载
         //    {
         //        GUIManager.Instance.ClearScenePanelDic();
         //        GameObject uiDepend = GameObject.Find("UI/Depend");
         //        while (uiDepend.transform.childCount > 0)
         //        {
         //            NGUITools.Destroy(uiDepend.transform.GetChild(0).gameObject);
         //        }
         //        List<UIDependConfig> dependScene = UIDependLoad.Instance.GetSceneAssetList(uiSceneName);//加载依赖图集
         //        if (dependScene != null && dependScene.Count > 0)//加载场景依赖图集
         //        {
         //            AssetConfig sceneDependConfig = new AssetConfig();
         //            sceneDependConfig.AssetId = "scene";
         //            sceneDependConfig.AssetName = uiSceneName;
         //            sceneDependConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset/" + uiSceneName, uiSceneName);
         //            sceneDependConfig.AssetType = "sceneDepend";
         //            sceneDependConfig.LoadingContent = UITextConfig.Instance.GetUIText("SceneDependAssetLoad");
         //            assetList.Add(sceneDependConfig);
         //        }
         //        Dictionary<string, GUISceneConfig> sceneDic = GUISceneConfig.GUISceneDic;
         //        if (sceneDic.ContainsKey(uiSceneName) && sceneDic[uiSceneName].Dic != null)//加载场景UI
         //        {
         //            foreach (GUIAssetConfig sceneAsset in sceneDic[uiSceneName].Dic.Values)
         //            {
         //                AssetConfig sceneConfig = new AssetConfig();
         //                sceneConfig.AssetId = sceneAsset.AssetID;
         //                sceneConfig.AssetName = sceneAsset.Name;
         //                sceneConfig.AssetType = "sceneUI";
         //                sceneConfig.AssetPath = ResourceManager.GetParamFullPathAtMD5("UIAsset/" + uiSceneName, sceneAsset.Name);
         //                //sceneConfig.LoadingContent = "start loading scene panel" + sceneAsset.Name;
         //                sceneConfig.LoadingContent = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("LoadingContent"), sceneAsset.LoadingContent); 
         //                assetList.Add(sceneConfig);
         //            }
         //        }
         //    }
         //}
         //else if (GlobalUI.LoadType == 0)//reousrces加载
         //{
             //if (GameObject.Find("UITips/UICamera").transform.childCount < 1)//查询公共UI是否被加载
             //{
             //    Dictionary<string, GUISceneConfig> publicDic = GUISceneConfig.GUISceneDic;
             //    if (publicDic.ContainsKey("public") && publicDic["public"].Dic != null)//加载公共UI
             //    {
             //        foreach (GUIAssetConfig publicAsset in publicDic["public"].Dic.Values)
             //        {
             //            GUIManager.Instance.AddPublicDefultUIView(Resources.Load(publicAsset.Path) as GameObject, publicAsset.Name);
             //        }
             //    }
             //}
             //if (previouSceneName != uiSceneName)//判断改场景的UI是否需要加载
             //{
             //    GUIManager.Instance.ClearScenePanelDic();
             //    Dictionary<string, GUISceneConfig> sceneDic = GUISceneConfig.GUISceneDic;
             //    if (sceneDic.ContainsKey(uiSceneName) && sceneDic[uiSceneName].Dic != null)//加载场景UI
             //    {
             //        foreach (GUIAssetConfig sceneAsset in sceneDic[uiSceneName].Dic.Values)
             //        {
             //            GUIManager.Instance.AddScenePanelDic(sceneAsset.AssetID, Resources.Load(sceneAsset.Path) as GameObject);//缓存资源
             //        }
             //    }
             //}
         //}
         //else
         //{
         //    Application.Quit();
         //}
         ShowLoadingPanel(sceneName, uiSceneName, assetList);
         previouSceneName = uiSceneName;
     }
     private void ShowLoadingPanel(string sceneName, string uiSceneName, List<AssetConfig> loadData)
     {
         GameObject parent = GUIManager.Instance.GetUIParentGameObject();
         GameObject loadingChild = NGUITools.AddChild(parent, Resources.Load("Panel/LoadingPanel") as GameObject);
         loadingChild.GetComponent<LoadingControl>().SetData(sceneName, uiSceneName, loadData);//开始显示LOADING条，并且加载缓存资源
     }

     public void ShowUIPanel(string temp)
     {
         GUISceneConfig.CURRENT_SCENE = temp;
         if (!temp.Equals(""))
         {
             InitDefaultPanel();
         }
     }
     private void ClearMemory()
     {
         GUIManager.Instance.DestroyAllView();
         if(currentSceneAssetPrefab != null)
            currentSceneAssetPrefab.Clear();
         //Resources.UnloadUnusedAssets();
     }

     private void InitDefaultPanel()
     {
         if (GUISceneConfig.GUISceneDic != null && GUISceneConfig.GUISceneDic.Count > 0 && !GUISceneConfig.CURRENT_SCENE.Equals(""))
         {
             if (GUISceneConfig.GUISceneDic.ContainsKey(GUISceneConfig.CURRENT_SCENE))
             {
                 Dictionary<string, GUIAssetConfig> dic = GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic;
                 if (dic != null && dic.Count > 0)
                 {
                     foreach (GUIAssetConfig asset in dic.Values)
                     {
                         if (asset.IsDefault)
                         {
                             GUIManager.Instance.AddDefaultUIView(asset.AssetID);
                         }
                     }
                 }
             }
         }


         SendLoadSceneCompleteEvent();
     }

     private void SendLoadSceneCompleteEvent()
     {
         EventManager.PostEvent(ObjectEvent.SCENE_LOAD_COMP, new CurrSceneName());
         //if (Application.loadedLevelName == "2_GamePVE")
         //{
         //    ShiftSeceneReq req = new ShiftSeceneReq();
         //    req.setMissionId(10001);
         //    Utility.SendNetPacket(MSGID_C2S.C2S_PVE_INTO_MISSION_COPY_REQ, req);
         //}
     }
}

//public class AssetBuildData
//{
//    public static WWW FontAssetBuild;//字体的缓存
//    public static WWW PublicAssetBuild;//公共UI的缓存
//    public static WWW SceneAssetBuild;
//    public static Dictionary<string, WWW> OtherAssetBuildList;

//    public static GameObject GetUIPrefab(string type, string name)
//    {
//        GameObject go = null;
//        switch (type)
//        { 
//            case "public":
//                go = PublicAssetBuild.assetBundle.Load(name) as GameObject;
//                break;
//            case "scene":
//                go = SceneAssetBuild.assetBundle.Load(name) as GameObject;
//                break;
//            default:
//                break;
//        }
//        return go;
//    }
//}
