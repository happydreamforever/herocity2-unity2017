using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using Resource;

public class GlobalUI
{
    public const int LoadType = 1;//1www加载 0 Reources加载
    public const int LoadConfigType = 1; //0-本地 1服务器
    public const string LoadingPanelURL = "Panel/LoadingPanel";//loading条的路径

    //Editor
    public static string PanelURL = Application.dataPath + "/UI/Prefab";//UI的prefab路径
    public static string PipelingURL = Application.dataPath + "/HeroCityAsset/UI";//UI的打包路径
    public static string PipelingFontURL = Application.dataPath + "/UI/Font/FangSontTi";

    public static string DependXMLUrl = "Config/UI/UIDependenceConfig";
    public static string DependAssetBundleURL = Application.dataPath + "/HeroCityAsset/UIAsset";//UI的打包路径
    public static string ConfigXMLs = "Assets/StreamingAssets/Config";//"Assets/HeroCityAsset/Config"
    public static string DependFontAssetURL = "Assets/Resources/UI/Font/FangSontTi.prefab";
    public static string DependSuffix = ".assetBundle";//依赖图集的后缀名
    public static string DependAssetSuffix = ".assetBundle";
    public static string AssetServerURL = "";//资源服务器地址

    public static Dictionary<string, UIAtlas> PublicAtlas;//公用UI所需图集
    public static Dictionary<string, UIAtlas> SceneAtlas;//场景UI所需图集
    //public static Dictionary<string, GameObject> PublicPanelPrefab;//公共UI
    //public static Dictionary<string, GameObject> ScenePanelPrefab;//场景UI
    public static Dictionary<string, Dictionary<string, string>> UISpriteAtlasInfo;//UI依赖图集数据缓存
    public static Dictionary<string, VersionAssetData> m_ServerRVLDic = null;//服务器资源服务器列表
    public static int GetServerAssetSize(string id)
    {
        //if (m_ServerRVLDic != null && m_ServerRVLDic.ContainsKey(id))
        //{
        //    return m_ServerRVLDic[id].Size;
        //}
        foreach (VersionAssetData data in m_ServerRVLDic.Values)
        {
            if (data.ID.Equals(id))
                return data.Size;
        }
        return 0;
    }
    public static UIFont uiFont;
    public static UIFont GetUIFont()
    {
        if (uiFont == null)
            uiFont = (Resources.Load("UI/Font/FangSontTi") as GameObject).GetComponent<UIFont>();
        return uiFont;
    }

    public static void SetSysUIData(string content)//设置依赖关系信息
    {
        UISpriteAtlasInfo = new Dictionary<string, Dictionary<string, string>>();
        string[] panelData = content.Split('$');
        if (panelData != null)
        {
            for (int idx = 0; idx < panelData.Length; idx++)
            {
                string childPanelData = panelData[idx];
                string[] childPanels = childPanelData.Split('#');
                if (childPanels.Length == 2)
                {
                    Dictionary<string, string> childDic = new Dictionary<string, string>();
                    string childPanelName = childPanels[0];
                    string childPanelContent = childPanels[1];
                    string[] childPanelContents = childPanelContent.Split(';');
                    if (childPanelContents != null)
                    {
                        for (int idy = 0; idy < childPanelContents.Length; idy++)
                        {
                            string[] childPanelAtlas = childPanelContents[idy].Split(':');
                            if (childPanelAtlas.Length == 2 && !childPanelAtlas.Equals(""))
                            {
                                if (childDic.ContainsKey(childPanelAtlas[0]))
                                {
                                    //Debug.Log(childPanelAtlas[0] + ":::::::");//解析出来那个路径一致的，prefab需要修改
                                }
                                else
                                    childDic.Add(childPanelAtlas[0], childPanelAtlas[1]);
                            }
                        }
                    }
                    if (childDic.Count > 0 && !UISpriteAtlasInfo.ContainsKey(childPanelName))
                    {
                        UISpriteAtlasInfo.Add(childPanelName, childDic);
                    }
                }
            }
        }
    }

    public static void RefAtlasAndFont(GameObject go, bool isPublicPanel)
    {
        if (GlobalUI.UISpriteAtlasInfo != null && GlobalUI.UISpriteAtlasInfo.ContainsKey(go.name))
        {
            foreach (string key in GlobalUI.UISpriteAtlasInfo[go.name].Keys)
            {
                UISprite ui = go.transform.Find(key).GetComponent<UISprite>();
                if (ui != null && !GlobalUI.UISpriteAtlasInfo[go.name][key].Equals(""))
                {
                    GameObject atlas = null;
                    string atlasName = GlobalUI.UISpriteAtlasInfo[go.name][key];
                    if (isPublicPanel)
                    {
                        if (GlobalUI.PublicAtlas.ContainsKey(atlasName))
                            atlas = GlobalUI.PublicAtlas[atlasName].gameObject;
                    }
                    else
                    {
                        if (GlobalUI.SceneAtlas.ContainsKey(atlasName))
                            atlas = GlobalUI.SceneAtlas[atlasName].gameObject;
                    }
                    if (atlas != null)
                    {
                        UIAtlas uiAtlas = atlas.GetComponent<UIAtlas>();
                        if (uiAtlas != null)
                            ui.atlas = uiAtlas;
                    }
                }
                else
                {
                    return;
                }
            }
        }
        UIFont font = GlobalUI.GetUIFont();
        UILabel[] label = go.GetComponentsInChildren<UILabel>(true);
        for (int idx = 0; idx < label.Length; idx++)
        {
            label[idx].font = font;
        }
    }
    public static List<AssetConfig> GetCreateRoleStyleBG()
    {
        List<AssetConfig> _list = new List<AssetConfig>();
        string[] styles = new string[] { "eidolonCityBG", "heroCityBG", "wanglingbeijing", "yemanbeijing" };
        foreach (string style in styles)
        {
            AssetConfig config = new AssetConfig();
            config.AssetId = "";
            config.AssetType = "other";
            config.AssetName = style;
            config.AssetPath = ResourceManager.GetParamFullPathAtMD5("Texture", style);
            _list.Add(config);
        }
        return _list;
    }
    /// <summary>
    /// 获得内城建筑的URL
    /// 0-人类、1-精灵、2-野蛮人、3-亡灵
    /// </summary>
    /// <param name="castleStyle"></param>
    /// <returns></returns>
    public static List<AssetConfig> GetCityAsset(int castleStyle)
    {
        List<AssetConfig> _list = new List<AssetConfig>();
        AssetConfig config = new AssetConfig();
        config.AssetId = "";
        config.AssetType = "other";
        switch (castleStyle)
        { 
            case 0:
                config.AssetName = "HumanGameObject";
                config.AssetPath = ResourceManager.GetParamFullPathAtMD5("City", "HumanGameObject");
                break;
            case 1:
                config.AssetName = "EidolonGameObject";
                config.AssetPath = ResourceManager.GetParamFullPathAtMD5("City", "EidolonGameObject");
                break;
            case 2:
                config.AssetName = "BrutehoodGameObject";
                config.AssetPath = ResourceManager.GetParamFullPathAtMD5("City", "BrutehoodGameObject");
                break;
            case 3:
                config.AssetName = "DeathGameObject";
                config.AssetPath = ResourceManager.GetParamFullPathAtMD5("City", "DeathGameObject");
                break;
            default:
                return null;
        }
        _list.Add(config);
        return _list;
    }

    [Obsolete("The resource-server path is obsolete.")]
    public static string GetServerURL()
    { 
        string m_ServerRootPath = "";
#if UNITY_EDITOR || UNITY_STANDALONE
        m_ServerRootPath = "http://10.101.2.103/HeroCity2/CityAsset/StreamingAssetsHeroPC";
#elif UNITY_IPHONE
        m_ServerRootPath = "http://10.101.2.103/HeroCity2/CityAsset/StreamingAssetsHeroIOS";
#else
        m_ServerRootPath = "http://10.101.2.103/HeroCity2/CityAsset/StreamingAssetsHeroPC";
#endif
        return m_ServerRootPath;
    }

    /// <summary>
    /// 获得本地资源包的路径
    /// </summary>
    /// <returns></returns>
    public static string GetLocalResRootPath()
    {
        string m_LocalResRootPath = "";
#if UNITY_EDITOR || UNITY_STANDALONE
        m_LocalResRootPath = Application.persistentDataPath + "/HeroCity2-Unity2017";
#elif UNITY_IPHONE || UNITY_ANDROID
        m_LocalResRootPath = Application.persistentDataPath;
#else
        m_LocalResRootPath = Application.persistentDataPath;
#endif
        return m_LocalResRootPath;
    }
    /// <summary>
    /// 获得当前UI的最深层级
    /// </summary>
    /// <returns></returns>
    public static float GetUIMaxDepth()
    {
        float depeth = 0;
        Transform t = GameObject.Find("UI/UICamera").transform;
        if (t != null)
        {
            for (int idx = 0; idx < t.childCount; idx++)
            {
                if (depeth > t.GetChild(idx).localPosition.z)
                    depeth = t.GetChild(idx).localPosition.z;
            }
        }
        return depeth;
    }


    public static string GetMacAdress()
    {
#if UINITY_ANDROID
         System.Net.NetworkInformation.NetworkInterface[] allInterface = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
         foreach (System.Net.NetworkInformation.NetworkInterface adapter in allInterface)
         {
             System.Net.NetworkInformation.PhysicalAddress adress = adapter.GetPhysicalAddress();
             if (adress.ToString() != "")
                 return adress.ToString();
         }
#endif
         return "";
    }
}
