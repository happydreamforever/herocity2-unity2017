using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using System.IO;
using System.Xml;
using System.Security.Cryptography;
using System.Text;

public class ConstParams
{
    public static string ConfigXMLs = Application.dataPath + "/HeroCityAsset/Config";
}

public class BuildConfigFilesAB {
    private static BuildTarget buildTarget = BuildTarget.WebPlayer;
    private static List<Object> objects = new List<Object>();
    private static char separatorChar = '\\';
    private static void BuildAssetBundle(string parentPath)
    {

        Caching.CleanCache();
        if (objects.Count > 0)
            objects.Clear();
        string[] configDirectories = Directory.GetDirectories(parentPath);
        if (!Directory.Exists(ConstParams.ConfigXMLs))
            Directory.CreateDirectory(ConstParams.ConfigXMLs);
        string[] generateABs = Directory.GetFiles(ConstParams.ConfigXMLs);
        foreach (string generateAB in generateABs)
            File.Delete(generateAB);
        Dictionary<string, string> md5s = new Dictionary<string, string>();
        foreach (string configDirectory in configDirectories)
        {
            //mac上会读取隐藏文件夹.svn
            if (configDirectory.Contains("svn"))
                continue;
            objects.Clear();
            //Debug.Log("START --------------------------------- configDirectory = " + configDirectory);
            string[] configXmlPathes = Directory.GetFiles(configDirectory, "*.xml", SearchOption.AllDirectories);
            //Debug.Log("configXmlPathes.Length = " + configXmlPathes.Length);
            foreach (string configXmlPath in configXmlPathes)
            {
                //Debug.Log(configXmlPath);
                Object o = AssetDatabase.LoadAssetAtPath(configXmlPath, typeof(TextAsset));
                if (o != null)
                {
                    objects.Add(o);
                    //Debug.Log("add one object " + o.name);
                }
            }
            //Debug.Log("END --------------------------------- configDirectory = " + configDirectory);
            BuildPipeline.BuildAssetBundle(null, objects.ToArray(), ConstParams.ConfigXMLs + System.IO.Path.DirectorySeparatorChar + configDirectory.Substring(configDirectory.LastIndexOf(separatorChar) + 1) + ".assetbundle", BuildAssetBundleOptions.CollectDependencies, buildTarget);
            MD5 md5 = MD5.Create();

            byte[] md5b = md5.ComputeHash(File.ReadAllBytes(ConstParams.ConfigXMLs + System.IO.Path.DirectorySeparatorChar + configDirectory.Substring(configDirectory.LastIndexOf(separatorChar) + 1) + ".assetbundle"));
            StringBuilder md5sb = new StringBuilder();
            for (int i = 0; i < md5b.Length; i++)
            {
                md5sb.Append(md5b[i].ToString("X"));
            }
            md5s.Add(configDirectory.Substring(configDirectory.LastIndexOf(separatorChar) + 1), md5sb.ToString());
        }
        using (StreamWriter file = new StreamWriter(ConstParams.ConfigXMLs + System.IO.Path.DirectorySeparatorChar + "configList.bin"))
        {
            foreach (KeyValuePair<string, string> pair in md5s)
            {
                file.WriteLine(pair.Key + "-" + pair.Value);
            }
        }
        
    }
    [MenuItem("Assets/HeroCity2 ConfigFiles - Web")]
    static void ExecuteBuildConfigBundle4Web()
    {
        buildTarget = BuildTarget.StandaloneWindows;
        BuildAssetBundle("Assets/Resources/Config");
    }

    [MenuItem("Assets/HeroCity2 ConfigFiles - IOS")]
    static void ExecuteBuildConfigBundle4IOS()
    {
        buildTarget = BuildTarget.iPhone;
        separatorChar = '/';
        BuildAssetBundle("Assets/Resources/Config");
    }

    [MenuItem("Assets/HeroCity2 ConfigFiles - Android")]
    static void ExecuteBuildConfigBundle4Android()
    {
        buildTarget = BuildTarget.Android;
        BuildAssetBundle("Assets/Resources/Config");
    }
}
