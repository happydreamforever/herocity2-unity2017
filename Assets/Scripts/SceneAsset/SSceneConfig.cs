using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SSceneConfig{
    public static Dictionary<string, SSceneConfig> SceneConfigDic = new Dictionary<string, SSceneConfig>();
    private string sceneID;
    public string SceneId
    {
        get { return sceneID; }
        set { sceneID = value; }
    }
    private Dictionary<string, SAssetConfig> dic;
    public Dictionary<string, SAssetConfig> Dic
    {
        get { return dic; }
        set { dic = value; }
    }
}
