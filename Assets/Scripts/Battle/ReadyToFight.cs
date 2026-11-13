using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using Resource;

public class ReadyToFight : MonoBehaviour, EventManager.EventProcessInterface
{
    public Dictionary<int, StartFightRes> mStartFightResData = new Dictionary<int, StartFightRes>();    //缓存人物的基本信息
    public Dictionary<int, int> mSurplus = new Dictionary<int, int>();                                  //缓存剩余血量

    public List<AroundInfo> mCarrierOfTrendList = new List<AroundInfo>();
    public List<AroundInfo> mRunInfoList = new List<AroundInfo>();

    public MapOfGrid[,] mapOfGridPlan = new MapOfGrid[10, 8];

    public Material matActivate;       //可行走区域
    public Material matNoActivate;     //不可行走区域
    public Material matAttackActive;   //攻击区域

    public int girdX;
    public int girdY;
    public bool bCloseAll = true;
    
    GameObject fightOfGrid;
    GameObject everyGrid;

    static private Shader terrainShader;
    static private Shader mapOfGridShader;

    static private ReadyToFight mInstance;
    static public ReadyToFight Instance
    {
        get
        {
            return mInstance;
        }
        set
        {
            mInstance = value;
        }
    }

    // Use this for initialization
    void Awake()
    {
        mInstance = this;
        terrainShader = Resources.Load("Shader/" + "T4M 4 Textures", typeof(Shader)) as Shader;
        mapOfGridShader = Shader.Find("GridOfMap");
        EventManager.RegisterEvent(ObjectEvent.SCENE_LOAD_COMP, this);      
    }

    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.SCENE_LOAD_COMP, this);
    }
    /// <summary>
    /// 监听资源加载完成
    /// </summary>
    /// <param name="evt"></param>
    /// <param name="param"></param>
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.SCENE_LOAD_COMP:
                CreateFightOfMapGrid();
                //if (AssetBuildData.OtherAssetBuildList.ContainsKey(Global.FIGHT_MAP))
                //{
                //    AddChild(this.gameObject, AssetBuildData.OtherAssetBuildList[Global.FIGHT_MAP].assetBundle.mainAsset as GameObject);
                //}
                if (InitGame.Instance.GetCurrentSceneAssetPrefab(Global.FIGHT_MAP) != null)
                {
                    var battleMap = AddChild(this.gameObject, InitGame.Instance.GetCurrentSceneAssetPrefab(Global.FIGHT_MAP));
                    OnLoadLightMap(Global.FIGHT_LIGHTMAP);
                    BattleLightmapBindings.Apply(battleMap, battleMap.name);
                }
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// 生成战斗地图
    /// </summary>
    /// <param name="fightOfMapName"></param>
    private IEnumerator CreateFightOfMap(string fightOfMapName)
    {
        string assetPath = "MapOfFight/" + fightOfMapName + ".assetBundle";
        DownloadItem item = ResourceManager.GetDownload(assetPath);
        item.LoadCompletedEvent += new DownloadItem.LoadCompletedDelegate(OnLoadAssetOfFightMap);
        yield return true;
    }

    private void OnLoadAssetOfFightMap(DownloadItem item)
    {
        
    }

    private void OnLoadLightMap(string lightMapName)
    {
        LightmapData[] temp = LightmapSettings.lightmaps;
        // Bundle-loaded battle scenes have no baked lightmap slots in Unity 2017.
        if (temp == null || temp.Length == 0)
            temp = new LightmapData[1];
        temp[0] = new LightmapData();
        temp[0].lightmapColor = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType(lightMapName) as Texture2D;
        if (temp[0].lightmapColor == null)
            throw new InvalidOperationException("Missing battle color lightmap: " + lightMapName);
        Debug.Log("Migration battle color lightmap: " + lightMapName + " size=" +
            temp[0].lightmapColor.width + "x" + temp[0].lightmapColor.height + " format=" + temp[0].lightmapColor.format);
        LightmapSettings.lightmaps = temp;
    }


    /// <summary>
    /// 生成战斗区域的网格
    /// </summary>
    private void CreateFightOfMapGrid()
    {
        fightOfGrid = GameObject.Find("MapOfGrid");
        everyGrid = Resources.Load("Terrain/MapofGird") as GameObject;
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                foreach (MeshRenderer mr in everyGrid.GetComponentsInChildren<MeshRenderer>())
                {
                    mr.material.shader = mapOfGridShader;
                }
                GameObject mapOfGrid = AddChild(fightOfGrid, everyGrid);
                Transform t = mapOfGrid.transform;
                t.localScale = new Vector3(0.0095f,0.0095f,1);
                t.localPosition = new Vector3((i * 0.41f), (j * 0.41f), 0.0f);
                MapOfGrid mapOfGridControl = mapOfGrid.AddComponent<MapOfGrid>() as MapOfGrid;
                mapOfGridControl.SetGridPos(i, j);
                mapOfGridPlan[i, j] = mapOfGridControl;
            }
        }
    }

    /// <summary>
    /// 显示可行走区域
    /// </summary>
    /// <param name="rows"></param>
    /// <param name="clos"></param>
    public void SetMapOpen(int rows, int clos)
    {
        mRunInfoList.Clear();
        AroundInfo aroundInfo = new AroundInfo();
        for (int i = 0; i < girdX + 1; i++)
        {
            if (rows - i - 1 >= 0)
            {
                for (int k = 0; k < girdY - i; k++)
                {
                    if (clos - k >= 0&&rows - i - 1>=0)
                    {
                        mapOfGridPlan[rows - i - 1, clos - k].Open();
                        aroundInfo.setAroundX(rows - i - 1);
                        aroundInfo.setAroundY(clos - k);
                        if (!mRunInfoList.Contains(aroundInfo))
                        {
                            mRunInfoList.Add(aroundInfo);
                        }
                    }
                    if (8 > clos + k && 10 > rows - i + 1 && rows - i + 1>=0)
                    {
                        mapOfGridPlan[rows - i + 1, clos + k].Open();
                        aroundInfo.setAroundX(rows - i + 1);
                        aroundInfo.setAroundY(clos + k);
                        if (!mRunInfoList.Contains(aroundInfo))
                        {
                            mRunInfoList.Add(aroundInfo);
                        }
                    }
                }
            }
            if (10 > rows + i + 1)
            {
                for (int k = 0; k < girdY - i; k++)
                {
                    if (clos - k >= 0)
                    {
                        mapOfGridPlan[rows + i + 1, clos - k].Open();
                        aroundInfo.setAroundX(rows + i + 1);
                        aroundInfo.setAroundY(clos - k);
                        if (!mRunInfoList.Contains(aroundInfo))
                        {
                            mRunInfoList.Add(aroundInfo);
                        }
                    }
                    if (8 > clos + k)
                    {
                        mapOfGridPlan[rows + i + 1, clos + k].Open();
                        aroundInfo.setAroundX(rows + i + 1);
                        aroundInfo.setAroundY(clos + k);
                        if (!mRunInfoList.Contains(aroundInfo))
                        {
                            mRunInfoList.Add(aroundInfo);
                        }
                    }
                }

            }
        }
        for (int j = 0; j < girdY + 1; j++)
        {

            if (clos - j >= 0)
            {
                for (int k = 0; k < girdY - j; k++)
                {
                    if (rows - k - 1 >= 0)
                    {
                        mapOfGridPlan[rows - k - 1, clos - j].Open();
                        aroundInfo.setAroundX(rows - k - 1);
                        aroundInfo.setAroundY(clos - j);
                        if (!mRunInfoList.Contains(aroundInfo))
                        {
                            mRunInfoList.Add(aroundInfo);
                        }
                    }
                    if (10 > rows + k + 1)
                    {
                        mapOfGridPlan[rows + k + 1, clos - j].Open();
                        aroundInfo.setAroundX(rows + k + 1);
                        aroundInfo.setAroundY(clos - j);
                        if (!mRunInfoList.Contains(aroundInfo))
                        {
                            mRunInfoList.Add(aroundInfo);
                        }
                    }
                }
            }
            if (8 > clos + j)
            {
                for (int k = 0; k < girdY - j; k++)
                {
                    if (rows - k - 1 >= 0)
                    {
                        mapOfGridPlan[rows - k - 1, clos + j].Open();
                        aroundInfo.setAroundX(rows - k - 1);
                        aroundInfo.setAroundY(clos + j);
                        if (!mRunInfoList.Contains(aroundInfo))
                        {
                            mRunInfoList.Add(aroundInfo);
                        }
                    }
                    if (10 > rows + k + 1)
                    {
                        mapOfGridPlan[rows + k + 1, clos + j].Open();
                        aroundInfo.setAroundX(rows + k + 1);
                        aroundInfo.setAroundY(clos + j);
                        if (!mRunInfoList.Contains(aroundInfo))
                        {
                            mRunInfoList.Add(aroundInfo);
                        }
                    }
                }
            }
        }
        for (int i = 0; i < girdY + 1; i++)
        {
            if (8 > clos + i)
            {
                mapOfGridPlan[rows, clos + i].Open();
                aroundInfo.setAroundX(rows);
                aroundInfo.setAroundY(clos + i);
                if (!mRunInfoList.Contains(aroundInfo))
                {
                    mRunInfoList.Add(aroundInfo);
                }
            }
            if (clos - i >= 0)
            {
                mapOfGridPlan[rows, clos - i].Open();
                aroundInfo.setAroundX(rows);
                aroundInfo.setAroundY(clos - i);
                if (!mRunInfoList.Contains(aroundInfo))
                {
                    mRunInfoList.Add(aroundInfo);
                }
            }
        }
    }


    /// <summary>
    /// 可以攻击的点
    /// </summary>
    /// <param name="rows"></param>
    /// <param name="clos"></param>
    public void CanAttackPoint(int rows, int clos)
    {
        mapOfGridPlan[rows, clos].Attack();
    }

    /// <summary>
    /// 如果当前网格有部队则关闭
    /// </summary>
    /// <param name="rows"></param>
    /// <param name="clos"></param>
    public void CloseCurArmy(int rows, int clos)
    {
        mapOfGridPlan[rows, clos].CloseCarrierOfTrends();
    }

    /// <summary>
    /// 人物的动态阻挡坐标
    /// </summary>
    /// <param name="carrierOfTrends"></param>
    public void CarrierOfTrends(string carrierOfTrends)
    {
        if (mCarrierOfTrendList.Count >= 0 && mCarrierOfTrendList != null)
        {
            mCarrierOfTrendList.Clear();
        }
        mCarrierOfTrendList = new List<AroundInfo>();
        string[] resistOfMap = carrierOfTrends.Split(';');
        for (int i = 0; i < resistOfMap.Length - 1; i++)
        {
            string[] resistOfXY = resistOfMap[i].Split(',');
            CloseCurArmy(int.Parse(resistOfXY[0]), int.Parse(resistOfXY[1]));
            AroundInfo aroundInfo = new AroundInfo();
            aroundInfo.setAroundX(int.Parse(resistOfXY[0]));
            aroundInfo.setAroundY(int.Parse(resistOfXY[1]));
            if (!mCarrierOfTrendList.Contains(aroundInfo))
            {
                mCarrierOfTrendList.Add(aroundInfo);            
            }
        }
    }

    /// <summary>
    /// 可攻击的点
    /// </summary>
    /// <param name="canAttackOfTrends"></param>
    public void CanAttackOfTrends(string canAttackOfTrends)
    {
        if (canAttackOfTrends == "")
            return;
        string[] canAttackPoint = canAttackOfTrends.Split(';');
        for (int i = 0; i < canAttackPoint.Length; i++)
        {
            string[] canAttackXandY = canAttackPoint[i].Split(',');
            CanAttackPoint(int.Parse(canAttackXandY[0]), int.Parse(canAttackXandY[1]));
            if (int.Parse(canAttackXandY[0]) == 5)
            {
                if (Global.BATTLESTATE == Global.BattleState.PveAndSiegeBattle || Global.BATTLESTATE == Global.BattleState.TheSiegeBattle)
                    mapOfGridPlan[int.Parse(canAttackXandY[0]), int.Parse(canAttackXandY[1])].Close();
            }
        }
    }

    /// <summary>
    /// 关闭不可行走点
    /// </summary>
    public void CloseNoRun()
    {
        if (TheSiegeOfBattle.Instance)
        {
            if (!TheSiegeOfBattle.Instance.mIsCollapse)
            {
                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < 8; j++)
                    {
                        if (i > 5)
                        {
                            mapOfGridPlan[i, j].Close();
                        }
                    }
                }
            }
        }
    }
    /// <summary>
    /// 关闭所有网格
    /// </summary>
    public void CloseAll()
    {
        InitToFight.Instance.mAction.transform.localPosition = new Vector3(0,0,0);
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                mapOfGridPlan[i, j].Close();
            }
        }
    }

    /// <summary>
    /// 创建网格
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="prefab"></param>
    /// <returns></returns>
    static public GameObject AddChild(GameObject parent, GameObject prefab)
    {
        GameObject go = GameObject.Instantiate(prefab) as GameObject;
        if (go.name.StartsWith("herocity2"))
        {
            go.AddComponent<CombineFightMap>();
        }
        if (go != null && parent != null)
        {
            Transform t = go.transform;
            t.parent = parent.transform;
            t.localPosition = new Vector3(0, 0, 0);
            t.localRotation = Quaternion.identity;
            t.localScale = Vector3.one;
            go.layer = parent.layer;
            foreach (MeshRenderer mr in go.GetComponentsInChildren<MeshRenderer>())
            {
                if (mr.name == "Hero2_dimian")
                {
                    mr.material.shader = terrainShader;
                }
            }
        }
        return go;
    }

    /// <summary>
    /// 缓存开始战斗服务器发来的数据
    /// </summary>
    /// <param name="response"></param>
    public void CacheStartFightResInfo(ArrayList response)
    {
        foreach (StartFightRes responseList in response)
        {
            if (!mStartFightResData.ContainsKey(responseList.getGroupId()))
            {
                mStartFightResData.Add(responseList.getGroupId(), responseList);
            }
        }
    }

    /// <summary>
    /// 获取剩余血量
    /// </summary>
    /// <param name="destGroup"></param>
    public void GetSurplus(string destGroup)
    {
        if (destGroup == "")
            return;
        string[] destGroupInfo = destGroup.Split(':');
        int groupId = int.Parse(destGroupInfo[0]);
        int hp = int.Parse(destGroupInfo[1]);
        if (mSurplus.ContainsKey(groupId))
            mSurplus.Remove(groupId);
        mSurplus.Add(groupId, hp);
    }

    /// <summary>
    /// 根据GroupId获取人物信息
    /// </summary>
    /// <param name="groupId"></param>
    /// <returns></returns>
    public StartFightRes GetStartFightResInfoByGroupId(int groupId)
    {
        if (mStartFightResData.ContainsKey(groupId))
        {
            return mStartFightResData[groupId];
        }
        return null;
    }

    /// <summary>
    /// 根据GroupId获取HP
    /// </summary>
    /// <param name="groupId"></param>
    /// <returns></returns>
    public int GetHpByGroupId(int groupId)
    {
        if (mSurplus.ContainsKey(groupId))
        {
            return mSurplus[groupId];
        }
        return 0;
    }
}
