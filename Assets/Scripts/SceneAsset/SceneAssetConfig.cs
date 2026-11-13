using UnityEngine;
using System.Collections;
using System.Xml;
using System.Collections.Generic;

public class SceneAssetConfig{
    private const string DOWN_LOAD_XML_URL = "Config/Games/sceneAsset";
    private static SceneAssetConfig mInstance;
    public static SceneAssetConfig Instance
    {
        get
        {
            if (mInstance == null)
            {
                mInstance = new SceneAssetConfig();
            }
            return mInstance;
        }
    }

    public void Open()
    {
        TextAsset xml = Resources.Load(DOWN_LOAD_XML_URL) as TextAsset;
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.LoadXml(xml.text);

        if (xmlDoc != null)
        {
            XmlNode xn = xmlDoc.SelectSingleNode("sceneAsset");
            XmlNodeList xl = xn.ChildNodes;
            if (xl != null && xl.Count > 0)
            {
                Dictionary<string, SSceneConfig> dic = new Dictionary<string, SSceneConfig>();
                foreach (XmlNode node in xl)
                {
                    SSceneConfig sceneConfig = new SSceneConfig();
                    string sceneId = ((XmlElement)node).GetAttribute("ID");
                    Dictionary<string, SAssetConfig> assetChild = new Dictionary<string, SAssetConfig>();
                    XmlNodeList list = node.ChildNodes;
                    if (list != null && list.Count > 0)
                    {
                        foreach (XmlNode listNode in list)
                        {
                            XmlElement xe = (XmlElement)listNode;
                            string assetId = xe.GetAttribute("ID");
                            string assetName = xe.GetAttribute("Name");
                            string assetPath = xe.GetAttribute("Path");
                            string assetColligation = xe.GetAttribute("colligation");
                            string assetIsDefault = xe.GetAttribute("isDefault");
                            string loadingContent = xe.GetAttribute("loadingContent");
                            SAssetConfig sa = new SAssetConfig();
                            sa.AssetID = assetId;
                            sa.Name = assetName;
                            sa.Path = assetPath;
                            sa.IsDefault = bool.Parse(assetIsDefault);
                            sa.Colligation = assetColligation;
                            sa.LoadingContent = loadingContent;
                            assetChild.Add(assetId, sa);
                        }
                    }
                    sceneConfig.SceneId = sceneId;
                    sceneConfig.Dic = assetChild;
                    dic.Add(sceneId, sceneConfig);
                }

                SSceneConfig.SceneConfigDic = dic;

                foreach (string keys in SSceneConfig.SceneConfigDic.Keys)
                {
                    if (keys != "public" && SSceneConfig.SceneConfigDic.ContainsKey("public"))
                    {
                        foreach (string assetkeys in SSceneConfig.SceneConfigDic["public"].Dic.Keys)
                        {
                            if (!SSceneConfig.SceneConfigDic[keys].Dic.ContainsKey(assetkeys))
                            {
                                SSceneConfig.SceneConfigDic[keys].Dic.Add(assetkeys, SSceneConfig.SceneConfigDic["public"].Dic[assetkeys]);
                            }
                        }
                    }
                }
            }
        }
    }
}