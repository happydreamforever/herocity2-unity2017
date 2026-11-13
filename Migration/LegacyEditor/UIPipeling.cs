using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;

public class UIPipelingTest
{
    public static BuildAssetBundleOptions options = BuildAssetBundleOptions.CollectDependencies |
        BuildAssetBundleOptions.CompleteAssets |
        BuildAssetBundleOptions.DeterministicAssetBundle;
    [MenuItem("Assets/HeroCity UI PackUP - Web")]
    public static void PackUpWeb()
    {
        PackUp(BuildTarget.StandaloneWindows);
    }
    [MenuItem("Assets/HeroCity UI PackUP - Android")]
    public static void PackUpAndroid()
    {
        PackUp(BuildTarget.Android);
    }
    [MenuItem("Assets/HeroCity UI PackUP - IOS")]
    public static void PackUpIOS()
    {
        PackUp(BuildTarget.iPhone);
    }



    [MenuItem("Assets/HeroCity Single Asset - Web")]
    //打包单个文件(用于非UI，不经常更换的打包，打包后提交资源包)
    public static void SingleAssetWeb()
    {
        SingleAsset(BuildTarget.StandaloneWindows);
    }
    [MenuItem("Assets/HeroCity Single Asset - Android")]
    //打包单个文件(用于非UI，不经常更换的打包，打包后提交资源包)
    public static void SingleAssetAndroid()
    {
        SingleAsset(BuildTarget.Android);
    }
    [MenuItem("Assets/HeroCity Single Asset - IOS")]
    //打包单个文件(用于非UI，不经常更换的打包，打包后提交资源包)
    public static void SingleAssetIOS()
    {
        SingleAsset(BuildTarget.iPhone);
    }
    private static void SingleAsset(BuildTarget target)
    {
        //Object obj = Selection.activeObject;
        //foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        //{
        //}
        Object[] objs = Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets);
        if (objs.Length == 1 && objs[0] != null)
        {
            if (objs[0] is GameObject)
            {
                GameObject go = objs[0] as GameObject;

                UILabel[] labels = go.GetComponentsInChildren<UILabel>(true);
                foreach (UILabel label in labels)
                {
                    label.font = null;
                }
            }
            string path = EditorUtility.SaveFilePanel("", "", objs[0].name, "assetBundle");
            //string pathFolder = EditorUtility.SaveFolderPanel("", "", "");
            //string paths= EditorUtility.
            if (!path.Equals(""))
                BuildPipeline.BuildAssetBundle(objs[0], null, path, options, target);
        }
        else if(objs.Length >= 2)
        {
            string pathFolder = EditorUtility.SaveFolderPanel("", "", "");
            foreach (Object aObj in objs)
            {
                if (aObj is GameObject)
                {
                    GameObject go = aObj as GameObject;

                    UILabel[] labels = go.GetComponentsInChildren<UILabel>(true);
                    foreach (UILabel label in labels)
                    {
                        label.font = null;
                    }
                }
                if (!pathFolder.Equals(""))
                    BuildPipeline.BuildAssetBundle(aObj, null, pathFolder + "/" + aObj.name + ".assetBundle", options, target);
            }
           
            //string path = EditorUtility.SaveFilePanel("", "", "", "assetBundle");
            //if (!path.Equals(""))
            //    BuildPipeline.BuildAssetBundle(null, objs, path, options, target);
        }
    }
    [MenuItem("Assets/HeroCity MultiAssetsInOne - PC")]
    //打包单个文件(用于非UI，不经常更换的打包，打包后提交资源包)
    public static void MultiAssetsInOneWeb()
    {
        MultiAssetsInOne(BuildTarget.StandaloneWindows);
    }
    [MenuItem("Assets/HeroCity MultiAssetsInOne - Android")]
    //打包单个文件(用于非UI，不经常更换的打包，打包后提交资源包)
    public static void MultiAssetsInOneAndroid()
    {
        MultiAssetsInOne(BuildTarget.Android);
    }
    [MenuItem("Assets/HeroCity MultiAssetsInOne - IOS")]
    //打包单个文件(用于非UI，不经常更换的打包，打包后提交资源包)
    public static void MultiAssetsInOneIOS()
    {
        MultiAssetsInOne(BuildTarget.iPhone);
    }
    private static void MultiAssetsInOne(BuildTarget target)
    {
        Object[] objs = Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets);
        List<Object> objects = new List<Object>();
        foreach (Object aObj in objs)
        {
            if (aObj is GameObject)
            {
                GameObject go = aObj as GameObject;

                UILabel[] labels = go.GetComponentsInChildren<UILabel>(true);
                foreach (UILabel label in labels)
                {
                    label.font = null;
                }
            }
            objects.Add(aObj);
        }
        string folderName = AssetDatabase.GetAssetPath(objs[0]);
        folderName = folderName.Substring(0,folderName.LastIndexOf('/'));
        folderName = folderName.Substring(folderName.LastIndexOf('/')+1);
        string path = EditorUtility.SaveFilePanel("", "", folderName, "assetBundle");
        if (!path.Equals(""))
        {
            BuildPipeline.BuildAssetBundle(null, objects.ToArray(), path, options, target);
        }
    }
    //[MenuItem("Assets/HeroCity UI PackUP Single Panel - Web")]
    //public static void PackUpSinglePanel()
    //{
    //    PackUpSingle(BuildTarget.WebPlayer);
    //}
    /// <summary>
    /// 单个打包文件
    /// </summary>
    /// <param name="target"></param>
    private static void PackUpSingle(BuildTarget target)
    {
        GameObject gameobject = Selection.activeGameObject;
        string content = "";
        if (GUISceneConfig.GUISceneDic != null && GUISceneConfig.GUISceneDic.Count > 0)
        {
            foreach (GUISceneConfig scene in GUISceneConfig.GUISceneDic.Values)
            {
                if (scene.Dic != null && scene.Dic.Count > 0)
                {
                    foreach (GUIAssetConfig asset in scene.Dic.Values)//开始打包单个界面
                    {
                        //缓存图集信息
                        Object obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + asset.Path + ".prefab", typeof(Object));
                        GameObject child = obj as GameObject;
                        content += child.name + "#" + GetUISpriteOfChildren(child, "") + "$";
                    }
                }
            }
        }
        SaveSpriteAtlasInfo(content, target);


        //删除图集和字体
        UILabel[] labels = gameobject.GetComponentsInChildren<UILabel>(true);
        foreach (UILabel label in labels)
            label.font = null;
        UISprite[] sprites = gameobject.GetComponentsInChildren<UISprite>(true);
        foreach (UISprite sprite in sprites)
            sprite.atlas = null;
        UnityTool.DeleteFile(GlobalUI.DependAssetBundleURL + "/UI", gameobject.name, GlobalUI.DependAssetSuffix);
        BuildPipeline.BuildAssetBundle(gameobject, null, GlobalUI.DependAssetBundleURL + gameobject.name + GlobalUI.DependAssetSuffix, options, target);
    }
    /// <summary>
    /// 保存图集数据信息
    /// </summary>
    /// <param name="content"></param>
    private static void SaveSpriteAtlasInfo(string content, BuildTarget target)
    {
        //  panel name#url:atlasname;
        UnityTool.DeleteFile("Assets/HeroCityAsset/UIAsset", "SpriteAtlasInfo", GlobalUI.DependAssetSuffix);

        SysUIData sd = ScriptableObject.CreateInstance<SysUIData>();
        sd.content = content;
        string p = "Assets/HeroCityAsset/UIAsset/SpriteAtlasInfo.asset";
        AssetDatabase.CreateAsset(sd, p);
        Object o = AssetDatabase.LoadAssetAtPath(p, typeof(SysUIData));
        BuildPipeline.BuildAssetBundle(o, null, "Assets/HeroCityAsset/UIAsset/SpriteAtlasInfo" + GlobalUI.DependAssetSuffix, options, target);
        AssetDatabase.DeleteAsset(p);
        AssetDatabase.Refresh();
    }
    private static void PackUp(BuildTarget target)
    {
        Caching.CleanCache();
        //AtlasLoad.instance.Open();//加载图集配置信息
        GUIConfig.Instance.Open();//加载ui XML配置文件
        UIDependLoad.Instance.Open();

        //Dictionary<string, UIAtlasInfo> atlas = AtlasLoad.instance.GetAtlas();
        Dictionary<string, UIDependConfig> atlas = UIDependLoad.Instance.GetAllAssetList();
        //打包图集
        UnityTool.CreateFold(GlobalUI.DependAssetBundleURL + "/atlas");
        foreach (UIDependConfig info in atlas.Values)
        {
            UnityTool.DeleteFile(GlobalUI.DependAssetBundleURL + "/atlas", info.Name, GlobalUI.DependAssetSuffix);
            Object obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + info.Url + ".prefab", typeof(Object));
            BuildPipeline.BuildAssetBundle(obj, null, GlobalUI.DependAssetBundleURL + "/atlas/" + info.Name + GlobalUI.DependAssetSuffix, options, target);
            AssetDatabase.Refresh();
        }

        //打包UI并且保存UI信息
        string content = "";
        UnityTool.CreateFold(GlobalUI.DependAssetBundleURL + "/UI");//创建子文件夹
        if (GUISceneConfig.GUISceneDic != null && GUISceneConfig.GUISceneDic.Count > 0)
        {
            foreach (GUISceneConfig scene in GUISceneConfig.GUISceneDic.Values)
            {
                if (scene.Dic != null && scene.Dic.Count > 0)
                {
                    Object[] objects = new Object[scene.Dic.Count];
                    int idx = 0;
                    foreach (GUIAssetConfig asset in scene.Dic.Values)//开始打包单个界面
                    {
                        //删除文件
                        //UnityTool.DeleteFile(GlobalUI.DependAssetBundleURL + "/UI/", asset.Name, GlobalUI.DependAssetSuffix);
                        //缓存图集信息
                        Object obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + asset.Path + ".prefab", typeof(Object));
                        GameObject child = obj as GameObject;
                        content += child.name + "#" + GetUISpriteOfChildren(child, "") + "$";
                        //删除图集和字体
                        UILabel[] labels = child.GetComponentsInChildren<UILabel>(true);
                        foreach (UILabel label in labels)
                            label.font = null;
                        UISprite[] sprites = child.GetComponentsInChildren<UISprite>(true);
                        foreach (UISprite sprite in sprites)
                            sprite.atlas = null;
                        objects[idx] = obj;
                        idx++;
                        //开始打包
                        //BuildPipeline.BuildAssetBundle(obj, null, GlobalUI.DependAssetBundleURL + "/UI/" + asset.Name + GlobalUI.DependAssetSuffix, options, target);
                        //AssetDatabase.Refresh();
                    }
                    BuildPipeline.BuildAssetBundle(null, objects, GlobalUI.DependAssetBundleURL + "/UI/" + scene.SceneId + GlobalUI.DependAssetSuffix, options, target);
                }
            }
        }
        //  panel name#url:atlasname;

        SaveSpriteAtlasInfo(content, target);
        EditorUtility.DisplayDialog("提醒", "UI打包成功。", "OK");
    }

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
                    //if (UIDependLoad.Instance.HasAtlas(ui.atlas.name))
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
    //[MenuItem("Assets/Test")]
    //public static void UITest()
    //{
    //    Object obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/UI/Prefab/ArrangArmy.prefab", typeof(Object));
    //    GameObject go = obj as GameObject;
    //    UISprite[] ui = go.GetComponentsInChildren<UISprite>(true);
    //    foreach (UISprite sprite in ui)
    //    {
    //        sprite.atlas = null;
    //    }
    //    UILabel[] uiLabel = go.GetComponentsInChildren<UILabel>(true);
    //    foreach (UILabel label in uiLabel)
    //        label.font = null;

    //    BuildPipeline.BuildAssetBundle(go, null, "Assets/test.assetBundile", BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets, BuildTarget.WebPlayer);
    //}

    //[MenuItem("Assets/ArrayTest")]
    //public static void ArrayTest()
    //{
    //    List<string> list = new List<string>();
    //    for (int idx = 0; idx < 100; idx++)
    //    {
    //        list.Add(idx.ToString());
    //    }
    //    UISpriteData sd = ScriptableObject.CreateInstance<UISpriteData>();
    //    sd.list = list;
    //    string p = "Assets/uiData.asset";
    //    AssetDatabase.CreateAsset(sd, p);
    //    Object o = AssetDatabase.LoadAssetAtPath(p, typeof(UISpriteData));
    //    BuildPipeline.BuildAssetBundle(o, null, "Assets/sprite.assetBundile", BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets, BuildTarget.WebPlayer);
    //    AssetDatabase.DeleteAsset(p);
    //}
}
