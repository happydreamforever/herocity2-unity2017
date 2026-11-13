using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GUISceneConfig
{
    public static Dictionary<string, GUISceneConfig> GUISceneDic = new Dictionary<string, GUISceneConfig>();
    public static string CURRENT_SCENE = "";
    public static string CHANGER_SCENE = "";

    private string sceneID;
    public string SceneId
    {
        get { return sceneID; }
        set { sceneID = value; }
    }
    private Dictionary<string, GUIAssetConfig> dic;
    public Dictionary<string, GUIAssetConfig> Dic
    {
        get { return dic; }
        set { dic = value; }
    }

    public static void RemoveUIPanel(string panelId)
    {
        if (GUIManager.Instance.GetUIView(panelId) != null)
            GUIManager.Instance.RemoveUIView(panelId);
        foreach (string s in GUISceneDic.Keys)
        {
            if (GUISceneDic[s].Dic.ContainsKey(panelId))
            {
                GUISceneDic[s].Dic.Remove(panelId);
            }
        }
    }
}