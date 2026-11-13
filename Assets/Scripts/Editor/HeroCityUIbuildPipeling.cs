//using UnityEngine;
//using UnityEditor;
//using System.Collections;
//using System.Collections.Generic;

//public class HeroCityUIbuildPipeling{
//    public const string UIFontPath = "Assets/Resources/UI/Font/FangSontTi.prefab";//字体库存放路径
    
//    [MenuItem("Assets/HeroCity2 UIPanel - Web")]
//    static void ExecuteUIPanelForWeb()
//    {
//        CreateAssetBuilde(BuildTarget.WebPlayer);
//    }
//    [MenuItem("Assets/HeroCity2 UIPanel - IOS")]
//    static void ExecuteUIPanelForIOS()
//    {
//        CreateAssetBuilde(BuildTarget.iPhone);
//    }
//    [MenuItem("Assets/HeroCity2 UIPanel - Android")]
//    static void ExecuteUIPanelForAndroid()
//    {
//        CreateAssetBuilde(BuildTarget.Android);
//    }

//    private static void CreateAssetBuilde(BuildTarget target)
//    {
//        Caching.CleanCache();
//        BuildAssetBundleOptions options = BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets;
//        if (HeroCityUIConfigEditorLoader.Instance.UIDic != null && HeroCityUIConfigEditorLoader.Instance.UIDic.Count > 0)
//        {
//            Dictionary<string, HeroCityUISceneConfig> dic = HeroCityUIConfigEditorLoader.Instance.UIDic;//获得UI配置文件(缩减版)

//            UnityTool.CreateFold(GlobalUI.PipelingURL);//创建文件夹

//            BuildPipeline.PushAssetDependencies();//(开始依赖字体库)
//            BuildPipeline.BuildAssetBundle(AssetDatabase.LoadMainAssetAtPath(UIFontPath), null, GlobalUI.PipelingURL + "/font" + UIConfig.AssetSuffixal, options, target);
//            foreach (string sceneName in dic.Keys)
//            {
//                HeroCityUISceneConfig config = dic[sceneName];
//                Dictionary<string, HeroCityUIPanelConfig> panelDic = config.Dic;
//                if (panelDic != null && panelDic.Count > 0)
//                {
//                    string[] levels = new string[panelDic.Count];
//                    Object[] asset = new Object[panelDic.Count];
//                    int temp = 0;
//                    foreach (HeroCityUIPanelConfig panelConfig in panelDic.Values)
//                    {
//                        levels[temp] = "Assets/Resources/" + panelConfig.Path + ".prefab";
//                        asset[temp] = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + panelConfig.Path + ".prefab", typeof(Object));
//                        if (levels[temp].Equals("") || asset[temp] == null)
//                        {
//                            EditorUtility.DisplayDialog("UI打包提示", "打包错误:" + "Assets/Resources/" + panelConfig.Path, "Ok");
//                            return;
//                        }
//                        temp++;
//                    }
//                    BuildPipeline.PushAssetDependencies();
//                    BuildPipeline.BuildAssetBundle(null, asset, GlobalUI.PipelingURL + "/" + config.SceneId + UIConfig.AssetSuffixal, options, target);
//                    AssetDatabase.Refresh();
//                    BuildPipeline.PopAssetDependencies();
//                }
//            }
//            BuildPipeline.PopAssetDependencies();
//        }
//    }
//}
