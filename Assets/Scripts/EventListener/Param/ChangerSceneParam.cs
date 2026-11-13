using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ChangerSceneParam : EventManager.EventParamInterface{
    private string loadSceneName;
    public string LoadSceneName
    {
        get
        {
            return loadSceneName;
        }
        set
        {
            loadSceneName = value;
        }
    }
    private string changerScene;
    public string ChangerScene
    {
        get
        {
            return changerScene;
        }
        set
        {
            changerScene = value;
        }
    }
    private List<AssetConfig> assetList;
    public List<AssetConfig> AssetList
    {
        get
        {
            return assetList;
        }
        set
        {
            assetList = value;
        }
    }

    private int nextLevelNo;

    public int NextLevelNo
    {
        get { return nextLevelNo; }
        set { nextLevelNo = value; }
    }
}
