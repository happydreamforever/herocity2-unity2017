using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SceneAssetManager  {
    private static SceneAssetManager mInstance;
    public static SceneAssetManager Instance
    {
        get
        {
            if (mInstance == null)
            {
                mInstance = new SceneAssetManager();
            }
            return mInstance;
        }
    }
    //加载过来的资源保存数组 还未显示
    private Dictionary<string, GameObject> sceneAssetDic = new Dictionary<string, GameObject>();
    public void AddSceneAsset(string id, GameObject go)
    {
        if (sceneAssetDic.ContainsKey(id))
        {
            sceneAssetDic.Remove(id);
        }
        sceneAssetDic.Add(id, go);
    }
    public void ClearScenePanelDic()
    {
        sceneAssetDic.Clear();
    }

    //已经显示的资源数组的gameobject
    public Dictionary<string, GameObject> sceneAssetShowDic = new Dictionary<string, GameObject>();


    //显示资源
    public Dictionary<string, GameObject> ShowAssetOfGame(string id)
    {
        if (sceneAssetShowDic.ContainsKey(id))
        {
            NGUITools.Destroy(sceneAssetShowDic[id]);
            sceneAssetShowDic.Remove(id);
        }

        if (!sceneAssetDic.ContainsKey(id))
        {
            return null;
        }
        GameObject child = Object.Instantiate(sceneAssetDic[id]) as GameObject;
        sceneAssetShowDic.Add(id, child);
        if (!SSceneConfig.SceneConfigDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Colligation.Equals(""))
        {
            string className = SSceneConfig.SceneConfigDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Colligation;
            child.AddComponent(System.Type.GetType(className));
        }
        return sceneAssetShowDic;
    }
    //删除所有资源
    public void DestoryAllAsset()
    {
        foreach (GameObject go in sceneAssetShowDic.Values)
        {
            NGUITools.Destroy(go);
        }
        sceneAssetShowDic.Clear();
    }
}
