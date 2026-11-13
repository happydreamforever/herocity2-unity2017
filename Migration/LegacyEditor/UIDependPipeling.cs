using UnityEngine;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class UIDependPipeling{
    //[MenuItem("Assets/HeroCity2 Depend - Web")]
    //static void ExecuteDependUIPanelForWeb()
    //{
    //    CreateUIDependBuilde(BuildTarget.WebPlayer);
    //    CreateUIDataBuilde(BuildTarget.WebPlayer);
    //}
    //[MenuItem("Assets/HeroCity2 Depend - IOS")]
    //static void ExecuteDependUIPanelForIOS()
    //{
    //    CreateUIDependBuilde(BuildTarget.iPhone);
    //    CreateUIDataBuilde(BuildTarget.iPhone);
    //}

    private static void CreateUIDataBuilde(BuildTarget target)
    {
        UIDependLoad.Instance.Open();//加载依赖关系XML配置文件
        GUIConfig.Instance.Open();//加载ui XML配置文件
        BuildAssetBundleOptions options = BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets;


        Caching.CleanCache();
        //Dictionary<string, Dictionary<string, string>> uiDic = new Dictionary<string, Dictionary<string, string>>();
        string content = "";
        if (GUISceneConfig.GUISceneDic != null && GUISceneConfig.GUISceneDic.Count > 0)
        {
            foreach (GUISceneConfig scene in GUISceneConfig.GUISceneDic.Values)
            {
                if (scene.Dic != null && scene.Dic.Count > 0)
                {
                    List<UIDependConfig> list = UIDependLoad.Instance.GetSceneAssetList(scene.SceneId);
                    if (list != null && list.Count > 0)//存在依赖图集，打包图集并产生依赖
                    {
                        foreach (GUIAssetConfig asset in scene.Dic.Values)//开始打包单个界面
                        {
                            Object obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + asset.Path + ".prefab", typeof(Object));
                            Dictionary<string, string> childDic = new Dictionary<string, string>();
                            GameObject gameobject = obj as GameObject;
                            content += gameobject.name + "#" + GetUISpriteOfChildren(gameobject, "") + "$";
                        }
                    }
                }
            }
        }
        SysUIData sd = ScriptableObject.CreateInstance<SysUIData>();
        sd.content = content;
        string p = "Assets/HeroCityAsset/UIAsset/uiData.asset";
        AssetDatabase.CreateAsset(sd, p);
        Object o = AssetDatabase.LoadAssetAtPath(p, typeof(SysUIData));
        BuildPipeline.BuildAssetBundle(o, null, "Assets/HeroCityAsset/UIAsset/uiData" + GlobalUI.DependAssetSuffix, options, target);
        AssetDatabase.DeleteAsset(p);
    }

    private static void CreateUIDependBuilde(BuildTarget target)
    {
        UIDependLoad.Instance.Open();//加载依赖关系XML配置文件
        GUIConfig.Instance.Open();//加载ui XML配置文件


        Caching.CleanCache();
        BuildAssetBundleOptions options = BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets;
        BuildAssetBundleOptions options1 = BuildAssetBundleOptions.CollectDependencies;
        if (!Directory.Exists(GlobalUI.DependAssetBundleURL))
            Directory.CreateDirectory(GlobalUI.DependAssetBundleURL);//创建总文件夹

        BuildPipeline.PushAssetDependencies();//(开始依赖字体库)
        BuildPipeline.BuildAssetBundle(AssetDatabase.LoadMainAssetAtPath(GlobalUI.DependFontAssetURL), null, GlobalUI.DependAssetBundleURL + "/font" + GlobalUI.DependSuffix, options, target);
        if (GUISceneConfig.GUISceneDic != null && GUISceneConfig.GUISceneDic.Count > 0)
        {
            foreach (GUISceneConfig scene in GUISceneConfig.GUISceneDic.Values)
            {
                if (scene.Dic != null && scene.Dic.Count > 0)
                {
                    UnityTool.CreateFold(GlobalUI.DependAssetBundleURL + "/" + scene.SceneId);//创建子文件夹
                    List<UIDependConfig> list = UIDependLoad.Instance.GetSceneAssetList(scene.SceneId);
                    if (list != null && list.Count > 0)//存在依赖图集，打包图集并产生依赖
                    {
                        Object[] dependAsset = new Object[list.Count];
                        for (int idx = 0; idx < list.Count; idx++)
                        {
                            dependAsset[idx] = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + list[idx].Url + ".prefab", typeof(Object));
                        }
                        BuildPipeline.PushAssetDependencies();
                        BuildPipeline.BuildAssetBundle(null, dependAsset, GlobalUI.DependAssetBundleURL + "/" + scene.SceneId + "/" + scene.SceneId + GlobalUI.DependSuffix, options, target);
                        //AssetDatabase.Refresh();
                        
                        foreach (GUIAssetConfig asset in scene.Dic.Values)//开始打包单个界面
                        {
                            Object obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + asset.Path + ".prefab", typeof(Object));
                            BuildPipeline.PushAssetDependencies();
                            BuildPipeline.BuildAssetBundle(obj, null, GlobalUI.DependAssetBundleURL + "/" + scene.SceneId + "/" + asset.Name + GlobalUI.DependAssetSuffix, options, target);
                            BuildPipeline.PopAssetDependencies();
                        }
                        BuildPipeline.PopAssetDependencies();
                    }
                    else
                    {
                        foreach (GUIAssetConfig asset in scene.Dic.Values)//开始打包单个界面
                        {
                            Object obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + asset.Path + ".prefab", typeof(Object));
                            BuildPipeline.PushAssetDependencies();
                            BuildPipeline.BuildAssetBundle(obj, null, GlobalUI.DependAssetBundleURL + "/" + scene.SceneId + "/" + asset.Name + GlobalUI.DependAssetSuffix, options, target);
                            BuildPipeline.PopAssetDependencies();
                        }
                    }
                }
            }
        }
        BuildPipeline.PopAssetDependencies();//结束依赖字体
    }
    /// <summary>
    /// 查询并且缓存UISprite的路径和图集名称
    /// </summary>
    /// <param name="go"></param>
    /// <param name="url"></param>
    /// <returns></returns>
    private static string GetUISpriteOfChildren(GameObject go, string url = "")
    {
        string content = "";
        Transform goT = go.transform;
        for (int idx = 0; idx < goT.childCount; idx++)
        {
            string tmpUrl;
            GameObject child = goT.GetChild(idx).gameObject;
            if (url.Equals(""))
                tmpUrl = child.name;
            else
                tmpUrl = url + "/" + child.name;

            UISprite ui = child.GetComponent<UISprite>();
            if (ui != null)
            {
                if (ui.atlas != null)
                {
                    if(UIDependLoad.Instance.HasAtlas(ui.atlas.name))
                        content += tmpUrl + ":" + ui.atlas.name + ";";
                }
            }
            if (child.transform.childCount > 0)
            {
                content += GetUISpriteOfChildren(child, tmpUrl);
            }
        }
        return content;
    }
}



//if (list == null) break;
//if (list.Count > 0) UnityTool.CreateFold(GlobalUI.DependAssetBundleURL + "/" + scene.SceneId + "/depend");
////BuildPipeline.PushAssetDependencies();
//for (int i = 0; i < list.Count; i++)
//{
//    Object obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + list[i].Url + ".prefab", typeof(Object));
//    BuildPipeline.BuildAssetBundle(obj, null, GlobalUI.DependAssetBundleURL + "/" + scene.SceneId + "/depend/" + list[i].Name + GlobalUI.DependSuffix, options1, target);
//}
//foreach (GUIAssetConfig asset in scene.Dic.Values)//开始打包单个界面
//{
//    Object obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + asset.Path + ".prefab", typeof(Object));
//    BuildPipeline.PushAssetDependencies();
//    BuildPipeline.BuildAssetBundle(obj, null, GlobalUI.DependAssetBundleURL + "/" + scene.SceneId + "/" + asset.Name + GlobalUI.DependAssetSuffix, options, target);
//    BuildPipeline.PopAssetDependencies();
//}
//for (int i = 0; i < list.Count; i++)
//{

//}
//BuildPipeline.PopAssetDependencies();