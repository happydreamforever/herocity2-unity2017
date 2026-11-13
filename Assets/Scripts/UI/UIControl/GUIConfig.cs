using UnityEngine;
using System.Collections;
using System.Xml;
using System.Collections.Generic;

public class GUIConfig
{

    private static string DOWN_LOAD_XML_URL = "Config/UI/UIConfig";
    private static GUIConfig mInstance;
    public static GUIConfig Instance
    {
        get
        {
            if (mInstance == null)
            {
                mInstance = new GUIConfig();
            }
            return mInstance;
        }
    }

    public void Open()
    {
        TextAsset text = Resources.Load(DOWN_LOAD_XML_URL) as TextAsset;
        XmlDocument xmldoc = new XmlDocument();
        xmldoc.LoadXml(text.text);
        if (xmldoc != null)
        {
            XmlNode xn = xmldoc.SelectSingleNode("UIConfig");
            XmlNodeList xl = xn.ChildNodes;
            if (xl != null && xl.Count > 0)
            {
                Dictionary<string, GUISceneConfig> dicScene = new Dictionary<string, GUISceneConfig>();
                foreach (XmlNode node in xl)
                {
                    GUISceneConfig sceneConfig = new GUISceneConfig();
                    //Debug.Log(((XmlElement)node).GetAttribute("ID") + "     dd");
                    string sceneID = ((XmlElement)node).GetAttribute("ID");
                    Dictionary<string, GUIAssetConfig> dicAsset = new Dictionary<string, GUIAssetConfig>();
                    XmlNodeList list = node.ChildNodes;
                    if (list != null && list.Count > 0)
                    {
                        foreach (XmlNode listNode in list)
                        {
                            XmlElement xe = (XmlElement)listNode;
                            string assetId = xe.GetAttribute("ID");
                            string assetName = xe.GetAttribute("Name");
                            //string assetPath = xe.GetAttribute("Path");
                            string assetNeed = xe.GetAttribute("Need");
                            string assetLocked = xe.GetAttribute("Locked");
                            string assetColligation = xe.GetAttribute("colligation");
                            string assetIsDefault = xe.GetAttribute("isDefault");
                            string dontDestroy = xe.GetAttribute("dontDestroy");
                            string hierarchy = xe.GetAttribute("hierarchy"); 
                            string loadingContent = xe.GetAttribute("loadingContent");
                            GUIAssetConfig assConfig = new GUIAssetConfig();
                            assConfig.AssetID = assetId;
                            assConfig.Name = assetName;
                            assConfig.Path = "UI/Prefab/" + assetName;
                            assConfig.Need = bool.Parse(assetNeed);
                            assConfig.Locked = bool.Parse(assetLocked);
                            assConfig.Colligation = assetColligation;
                            assConfig.IsDefault = bool.Parse(assetIsDefault);
                            assConfig.DontDestroy = bool.Parse(dontDestroy);
                            //add hierarchy attribute
                            int hierarchyNum = -1;
                            if(int.TryParse(hierarchy, out hierarchyNum))
                                assConfig.Hierarchy = hierarchyNum;
                            assConfig.LoadingContent = loadingContent;
                            if (dicAsset.ContainsKey(assetId))
                            {
                                Debugging.LogError("GUIConfig Load Failed, assedId already exist! assedId:" + assetId);
                                return;
                            }
                            dicAsset.Add(assetId, assConfig);
                        }
                    }
                    sceneConfig.SceneId = sceneID;
                    sceneConfig.Dic = dicAsset;
                    dicScene.Add(sceneID, sceneConfig);
                }
                GUISceneConfig.GUISceneDic = dicScene;
                //if (GlobalUI.LoadType == 0)//如果是reouscers加载，就把公共UI也加载进去
                //{
                //    foreach (string keys in GUISceneConfig.GUISceneDic.Keys)
                //    {
                //        if (keys != "public" && GUISceneConfig.GUISceneDic.ContainsKey("public"))
                //        {
                //            foreach (string assetkeys in GUISceneConfig.GUISceneDic["public"].Dic.Keys)
                //            {
                //                if (!GUISceneConfig.GUISceneDic[keys].Dic.ContainsKey(assetkeys))
                //                {
                //                    GUISceneConfig.GUISceneDic[keys].Dic.Add(assetkeys, GUISceneConfig.GUISceneDic["public"].Dic[assetkeys]);
                //                }
                //            }
                //        }
                //    }
                //}
            }
        }
    }
}
