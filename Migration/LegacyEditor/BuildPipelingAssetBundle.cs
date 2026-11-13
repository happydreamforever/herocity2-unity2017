using UnityEngine;
using System.Collections;
using UnityEditor;

public class BUildPipelingAssetBundle
{
    [MenuItem("Assets/Build AB - Web")]
    static void ExecuteForWeb()
    {
        bool createdBundle = false;   //true-创建成功
        int count = 0;                //记录创建assetBundle数量
        string assetBundleName = null;

        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!AssetDatabase.GetAssetPath(o).Contains("/Models/"))
                continue;
            if (!(o is GameObject))
                continue;

            string[] fileOfNameLength = AssetDatabase.GetAssetPath(o).ToString().Split('/');
            string fileOfName = fileOfNameLength[fileOfNameLength.Length - 2] + "/";

            GameObject model = (GameObject)o;
            if (o.name.Contains("@"))
            {
                string[] aniOfFileName = o.name.Split('@');
                assetBundleName = aniOfFileName[1];
            }
            else
            {
                assetBundleName = model.name.ToLower();
            }


            UnityTool.CreateFold(ASSETBUNDLEFORWEB_PATH + fileOfName);
            UnityTool.DeleteFile(ASSETBUNDLEFORWEB_PATH + fileOfName, assetBundleName, ASSETBUNDLE_SUFFIX);
            GameObject modelClone = (GameObject)Object.Instantiate(model);

            Object modelPrefab = GetPrefab(modelClone, assetBundleName);
            string modelPath = ASSETBUNDLEFORWEB_PATH + fileOfName + assetBundleName + ASSETBUNDLE_SUFFIX;
            BuildPipeline.BuildAssetBundle(
                modelPrefab,
                null,
                modelPath,
                BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets, BuildTarget.WebPlayer);
            AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(modelPrefab));

            createdBundle = true;
            count++;
        }


        string message = "";
        if (createdBundle)
        {
            message = "共创建" + count + "个assetBundles";
        }
        else
        {
            message = "AssetBundle未被创建！选择Project视图中的Models文件夹处理所有的模型或者子文件夹处理指定的某个模型.";
        }
        EditorUtility.DisplayDialog("CreateAssetBundle", message, "Ok");
    }

    [MenuItem("Assets/Build AB - Android")]
    static void ExecuteForAndroid()
    {
        bool createdBundle = false;   //true-创建成功
        int count = 0;                //记录创建assetBundle数量
        string assetBundleName = null;

        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!AssetDatabase.GetAssetPath(o).Contains("/Models/"))
                continue;
            if (!(o is GameObject))
                continue;

            string[] fileOfNameLength = AssetDatabase.GetAssetPath(o).ToString().Split('/');
            string fileOfName = fileOfNameLength[fileOfNameLength.Length - 2] + "/";

            GameObject model = (GameObject)o;
            if (o.name.Contains("@"))
            {
                string[] aniOfFileName = o.name.Split('@');
                assetBundleName = aniOfFileName[1];
            }
            else
            {
                assetBundleName = model.name.ToLower();
            }


            UnityTool.CreateFold(ASSETBUNDLEFORANDROID_PATH + fileOfName);
            UnityTool.DeleteFile(ASSETBUNDLEFORANDROID_PATH + fileOfName, assetBundleName, ASSETBUNDLE_SUFFIX);
            GameObject modelClone = (GameObject)Object.Instantiate(model);

            Object modelPrefab = GetPrefab(modelClone, assetBundleName);
            string modelPath = ASSETBUNDLEFORANDROID_PATH + fileOfName + assetBundleName + ASSETBUNDLE_SUFFIX;
            BuildPipeline.BuildAssetBundle(
                modelPrefab,
                null,
                modelPath,
                BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets, BuildTarget.Android);
            AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(modelPrefab));

            createdBundle = true;
            count++;
        }


        string message = "";
        if (createdBundle)
        {
            message = "共创建" + count + "个assetBundles";
        }
        else
        {
            message = "AssetBundle未被创建！选择Project视图中的Models文件夹处理所有的模型或者子文件夹处理指定的某个模型.";
        }
        EditorUtility.DisplayDialog("生成AssetBundle", message, "Ok");
    }

    [MenuItem("Assets/Build AB - IOS")]
    static void ExecuteForIOS()
    {
        bool createdBundle = false;   //true-创建成功
        int count = 0;                //记录创建assetBundle数量
        string assetBundleName = null;

        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!AssetDatabase.GetAssetPath(o).Contains("/Models/"))
                continue;
            if (!(o is GameObject))
                continue;

            string[] fileOfNameLength = AssetDatabase.GetAssetPath(o).ToString().Split('/');
            string fileOfName = fileOfNameLength[fileOfNameLength.Length - 2] + "/";

            GameObject model = (GameObject)o;
            if (o.name.Contains("@"))
            {
                string[] aniOfFileName = o.name.Split('@');
                assetBundleName = aniOfFileName[1];
            }
            else
            {
                assetBundleName = model.name.ToLower();
            }


            UnityTool.CreateFold(ASSETBUNDLEFORIOS_PATH + fileOfName);
            UnityTool.DeleteFile(ASSETBUNDLEFORIOS_PATH + fileOfName, assetBundleName, ASSETBUNDLE_SUFFIX);
            GameObject modelClone = (GameObject)Object.Instantiate(model);

            Object modelPrefab = GetPrefab(modelClone, assetBundleName);
            string modelPath = ASSETBUNDLEFORIOS_PATH + fileOfName + assetBundleName + ASSETBUNDLE_SUFFIX;
            BuildPipeline.BuildAssetBundle(
                modelPrefab,
                null,
                modelPath,
                BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets, BuildTarget.iPhone);
            AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(modelPrefab));

            createdBundle = true;
            count++;
        }


        string message = "";
        if (createdBundle)
        {
            message = "共创建" + count + "个assetBundles";
        }
        else
        {
            message = "AssetBundle未被创建！选择Project视图中的Models文件夹处理所有的模型或者子文件夹处理指定的某个模型.";
        }
        EditorUtility.DisplayDialog("生成AssetBundle", message, "Ok");
    }
    /// <summary>
    /// 获取Prefabs
    /// </summary>
    /// <param name="go"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    private static Object GetPrefab(GameObject go, string name)
    {
        Object tempPrefab = PrefabUtility.CreateEmptyPrefab("Assets/" + name + ".prefab");
        tempPrefab = PrefabUtility.ReplacePrefab(go, tempPrefab);
        Object.DestroyImmediate(go);
        return tempPrefab;
    }

    public static string ASSETBUNDLE_SUFFIX = ".assetBundle";

    public static string ASSETBUNDLEFORWEB_PATH = "AssetBundlesForWeb/";

    public static string ASSETBUNDLEFORANDROID_PATH = "AssetBundlesForAndroid/";

    public static string ASSETBUNDLEFORIOS_PATH = "AssetBundlesForIOS/";
}
