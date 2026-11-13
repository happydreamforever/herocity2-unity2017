using UnityEngine;
using System.Collections;
using UnityEditor;

public class BuildPipelingUIAssetBundle 
{
    public const string BuildAssetPathForWeb = "AssetBundles/UIPanel";//web资源保存路径
    public const string BuildAssetPathForAndroid = "Assets/StreamingAssets/UIPanel";//安卓资源保存路径 
    public const string UIFontPath = "Assets/Resources/UI/Font/FangSontTi.prefab";//字体库存放路径
    public const string PublicAtlasPath = "Assets/Resources/UI/Atlas/publicAtlas/PublicAtlas.prefab";//公共资源路径
    //[MenuItem("Assets/Build AssetBundle UIPanel - Web")]
    //static void ExecuteUIPanelForWeb()
    //{
    //    ExecuteUIPanel(BuildTarget.WebPlayer);
    //}
    //[MenuItem("Assets/Build AssetBundle UIPanel - Android")]
    //static void ExecuteUIPanelForAndroid()
    //{
    //    ExecuteUIPanel(BuildTarget.Android);
    //}

    //private static void ExecuteUIPanel(BuildTarget target)
    //{
    //    BuildAssetBundleOptions options = BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets;
    //    string suffix = UIConfig.AssetSuffixal;
    //    bool createdBundle = false;   //true-创建成功
    //    int count = 0;                //记录创建assetBundle数量
    //    UnityTool.CreateFold("AssetBundles/UIPanel/Font");
    //    UnityTool.DeleteFile("AssetBundles", "/UIPanel", suffix);
    //    BuildPipeline.PushAssetDependencies();
    //    BuildPipeline.BuildAssetBundle(AssetDatabase.LoadMainAssetAtPath(UIFontPath), null, BuildAssetPathForWeb + "/Font" + "/font" + suffix, options, target);
    //    BuildPipeline.BuildAssetBundle(AssetDatabase.LoadMainAssetAtPath(PublicAtlasPath), null, BuildAssetPathForWeb + "/public" + suffix, options, target);
    //    foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
    //    {
    //        if (!(o is GameObject))
    //            continue;
    //        GameObject model = (GameObject)o;
    //        //string modelPath = BuildAssetPathForWeb + "/" + model.name + ".assetBundle";
    //        string modelPath = BuildAssetPathForWeb + "/" + model.name + suffix;
    //        BuildPipeline.PushAssetDependencies();
    //        BuildPipeline.BuildAssetBundle(model, null, modelPath, options, target);
    //        BuildPipeline.PopAssetDependencies();
    //        createdBundle = true;
    //        count++;
    //    }
    //    BuildPipeline.PopAssetDependencies();

    //    string message = "";
    //    if (createdBundle)
    //    {
    //        message = "CreateUIPanelAssetBundle   *  " + count + "  *   of  assetBundles";
    //    }
    //    else
    //    {
    //        message = "错误";
    //    }
    //    EditorUtility.DisplayDialog("CreateAssetBundle", message, "Ok");
    //}
    ////[MenuItem("Assets/Build AssetBundle UIPanel - Editor")]
    ////static void ExecuteUIPanelForEditor()
    ////{
    ////    BuildAssetBundleOptions options = BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets;

    ////    bool createdBundle = false;   //true-创建成功
    ////    int count = 0;                //记录创建assetBundle数量
    ////    UnityTool.CreateFold("AssetBundles/UIPanel/Font");
    ////    UnityTool.DeleteFile("AssetBundles", "/UIPanel", ".assetBundle");
    ////    BuildPipeline.PushAssetDependencies();
    ////    BuildPipeline.BuildAssetBundle(AssetDatabase.LoadMainAssetAtPath(UIFontPath), null, BuildAssetPathForWeb + "/Font" + "/font.assetBundle", options, BuildTarget.Android);
    ////    BuildPipeline.BuildAssetBundle(AssetDatabase.LoadMainAssetAtPath(PublicAtlasPath), null, BuildAssetPathForWeb + "/public.assetBundle", options, BuildTarget.Android);
    ////    foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
    ////    {
    ////        if (!(o is GameObject))
    ////            continue;
    ////        GameObject model = (GameObject)o;
    ////        string modelPath = BuildAssetPathForWeb + "/" + model.name + ".assetBundle";
    ////        BuildPipeline.PushAssetDependencies();
    ////        BuildPipeline.BuildAssetBundle(model, null, modelPath, options, BuildTarget.Android);
    ////        BuildPipeline.PopAssetDependencies();
    ////        createdBundle = true;
    ////        count++;
    ////    }
    ////    BuildPipeline.PopAssetDependencies();

    ////    string message = "";
    ////    if (createdBundle)
    ////    {
    ////        message = "CreateUIPanelAssetBundle   *  " + count + "  *   of web assetBundles";
    ////    }
    ////    else
    ////    {
    ////        message = "错误";
    ////    }
    ////    EditorUtility.DisplayDialog("CreateAssetBundle", message, "Ok");
    ////}
    ////[MenuItem("Assets/Build AssetBundle UIPanel - Android")]
    ////static void ExecuteUIPanelForAndroid()
    ////{
    ////    BuildAssetBundleOptions options = BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets;

    ////    bool createdBundle = false;   //true-创建成功
    ////    int count = 0;                //记录创建assetBundle数量
    ////    UnityTool.CreateFold("Assets/StreamingAssets/UIPanel/Font");
    ////    BuildPipeline.PushAssetDependencies();
    ////    BuildPipeline.BuildAssetBundle(AssetDatabase.LoadMainAssetAtPath(UIFontPath), null, BuildAssetPathForAndroid + "/Font" + "/font.assetBundle", options, BuildTarget.Android);
    ////    BuildPipeline.BuildAssetBundle(AssetDatabase.LoadMainAssetAtPath(PublicAtlasPath), null, BuildAssetPathForAndroid + "/public.assetBundle", options, BuildTarget.Android);
    ////    foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
    ////    {
    ////        if (!(o is GameObject))
    ////            continue;
    ////        GameObject model = (GameObject)o;
    ////        string modelPath = BuildAssetPathForWeb + "/" + model.name + ".assetBundle";
    ////        BuildPipeline.PushAssetDependencies();
    ////        BuildPipeline.BuildAssetBundle(model, null, modelPath, options, BuildTarget.Android);
    ////        BuildPipeline.PopAssetDependencies();
    ////        createdBundle = true;
    ////        count++;
    ////    }
    ////    BuildPipeline.PopAssetDependencies();

    ////    string message = "";
    ////    if (createdBundle)
    ////    {
    ////        message = "CreateUIPanelAssetBundle   " + count + "   ofassetBundles";
    ////    }
    ////    else
    ////    {
    ////        message = "错误";
    ////    }
    ////    EditorUtility.DisplayDialog("CreateAssetBundle", message, "Ok");
    ////}
    ////[MenuItem("Assets/xxxxxx")]
    ////static void xxxxxx()
    ////{
    ////    string[] levels = new string[3];
    ////    levels[0] = "Assets/Resources/UI/Prefab/armySetUpPanel";
    ////    levels[1] = "Assets/Resources/UI/Prefab/BackpackPanel";
    ////    levels[1] = "Assets/Resources/UI/Prefab/WorldMap";
    ////    Object[] asset = new Object[3];
    ////    asset[0] = (Object)Resources.Load("UI/Prefab/armySetUpPanel");
    ////    asset[1] = (Object)Resources.Load("UI/Prefab/BackpackPanel");
    ////    asset[2] = (Object)Resources.Load("UI/Prefab/WorldMap");
    ////    BuildPipeline.BuildAssetBundleExplicitAssetNames(asset, levels, "xxx.wly", BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets);
    ////}
    //[MenuItem("Assets/Build AssetBundle UIPanel - IOS")]
    //static void ExecuteUIPanelForIOS()
    //{
    //    ExecuteUIPanel(BuildTarget.iPhone);
    //    //BuildAssetBundleOptions options = BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets;

    //    //bool createdBundle = false;   //true-创建成功
    //    //int count = 0;                //记录创建assetBundle数量
    //    //UnityTool.CreateFold("AssetBundlesForWeb/UIPanel/Font");
    //    //UnityTool.DeleteFile("AssetBundlesForWeb", "/UIPanel", ".assetBundle");
    //    //BuildPipeline.PushAssetDependencies();
    //    //BuildPipeline.BuildAssetBundle(AssetDatabase.LoadMainAssetAtPath(UIFontPath), null, "AssetBundlesForWeb/UIPanel/Font" + "/font.assetBundle", options, BuildTarget.iPhone);
    //    //BuildPipeline.PushAssetDependencies();
    //    //foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
    //    //{
    //    //    if (!(o is GameObject))
    //    //        continue;
    //    //    GameObject model = (GameObject)o;
    //    //    string modelPath = "AssetBundlesForWeb/UIPanel/" + model.name + ".assetBundle";
    //    //    BuildPipeline.BuildAssetBundle(model, null, modelPath, options);
    //    //    createdBundle = true;
    //    //    count++;
    //    //}
    //    //BuildPipeline.PopAssetDependencies();
    //    //BuildPipeline.PopAssetDependencies();

    //    //string message = "";
    //    //if (createdBundle)
    //    //{
    //    //    message = "CreateUIPanelAssetBundle   " + count + "   ofassetBundles";
    //    //}
    //    //else
    //    //{
    //    //    message = "错误";
    //    //}
    //    //EditorUtility.DisplayDialog("CreateAssetBundle", message, "Ok");
    //}
}
