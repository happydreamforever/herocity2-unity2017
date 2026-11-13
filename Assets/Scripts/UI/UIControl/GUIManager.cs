using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class GUIManager
{
    public static GameObject UIParentGameObject;
    //获得UI的父物体
    public GameObject GetUIParentGameObject()
    { 
        if(UIParentGameObject == null)
            UIParentGameObject = GameObject.Find(UIParentGameObjectPath).gameObject;
        return UIParentGameObject;
    }
    public const string UIParentGameObjectPath = "UI/UICamera";
    private Dictionary<string, GameObject> mScenePanelDic = new Dictionary<string, GameObject>();//场景UI prefab缓存
    private Dictionary<string, GameObject> mLockPanel = new Dictionary<string, GameObject>();//当提示框显示的时候，不让切换界面,这个数组就是用来保存对话框的数组
    public const int UIPanelDepth = 2;
    public void AddScenePanelDic(string id, GameObject go)
    {
        if (mScenePanelDic.ContainsKey(id))
        {
            mScenePanelDic.Remove(id);
        }
        mScenePanelDic.Add(id, go);
    }
    public void ClearScenePanelDic()
    {
        mScenePanelDic.Clear();
        //Resources.UnloadUnusedAssets();
    }
    // Network responses can arrive while the previous scene's UI is still
    // registered. Require the destination definition and cached prefab;
    // callers can also require the default views they depend on.
    public bool IsSceneViewReady(string id)
    {
        GUISceneConfig scene;
        GameObject prefab;
        return UIParentGameObject != null && mLockPanel.Count == 0 &&
            GUISceneConfig.GUISceneDic.TryGetValue(GUISceneConfig.CURRENT_SCENE, out scene) &&
            scene.Dic.ContainsKey(id) && mScenePanelDic.TryGetValue(id, out prefab) && prefab != null;
    }
    public Dictionary<string, GameObject> sceneDependDic = new Dictionary<string, GameObject>();//缓存场景UI依赖  实例化出来的图集
    public void AddSceneDependDic(string name, GameObject go)
    {
        if (sceneDependDic.ContainsKey(name))
            sceneDependDic.Remove(name);
        sceneDependDic.Add(name, go);
    }
    public Dictionary<string, Dictionary<string, string>> sysUIData;//UI依赖图集数据缓存
    public void SetSysUIData(string content)//设置依赖关系信息
    {
        sysUIData = new Dictionary<string, Dictionary<string, string>>();
        string[] panelData = content.Split('$');
        if (panelData != null)
        {
            for (int idx = 0; idx < panelData.Length; idx++)
            { 
                string childPanelData = panelData[idx];
                string[] childPanels = childPanelData.Split('#');
                if (childPanels.Length == 2)
                {
                    Dictionary<string, string> childDic = new Dictionary<string, string>();
                    string childPanelName = childPanels[0];
                    string childPanelContent = childPanels[1];
                    string[] childPanelContents = childPanelContent.Split(';');
                    if (childPanelContents != null)
                    {
                        for (int idy = 0; idy < childPanelContents.Length; idy++)
                        {
                            string[] childPanelAtlas = childPanelContents[idy].Split(':');
                            if (childPanelAtlas.Length == 2 && !childPanelAtlas.Equals(""))
                            {
                                if (childDic.ContainsKey(childPanelAtlas[0]))
                                {
                                    //Debug.Log(childPanelAtlas[0] + ":::::::");//解析出来那个路径一致的，prefab需要修改
                                }
                                else
                                    childDic.Add(childPanelAtlas[0], childPanelAtlas[1]);
                            }
                        }
                    }
                    if (childDic.Count > 0 && !sysUIData.ContainsKey(childPanelName))
                    {
                        sysUIData.Add(childPanelName, childDic);
                    }
                }
            }
        }
    }


    public Dictionary<string, GameObject> mUIViewDic = new Dictionary<string, GameObject>();//场景UI缓存
    public Dictionary<string, GameObject> mPublicUIViewDic = new Dictionary<string, GameObject>();//公共UI缓存
    private static GUIManager mInstance;
    private float mCurrentLay = 0f;
    public float MCurrentLay
    {
        get
        {
            return mCurrentLay;
        }
    }

    public static GUIManager Instance
    {
        get
        {
            if (mInstance == null)
            {
                mInstance = new GUIManager();
                ScreenEvent.OnScreenChangEvent += ScreenChange;
                ScreenChange(new Vector2(Screen.width, Screen.height));
            }
            return mInstance;
        }
    }
    /// <summary>
    /// 返回最高层
    /// </summary>
    /// <returns></returns>
    public float GetMaxLayer()
    {
        return GUIManager.Instance.MCurrentLay - GUIManager.UIPanelDepth;
    }


    public void RemoveAllActivePanel()
    {
        List<string> list = new List<string>();
        foreach (string key in mUIViewDic.Keys)
        {
            if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault)
            {
                list.Add(key);
            }
        }
        foreach (string tmp in list)
            RemoveUIView(tmp);
        list.Clear();
    }
    /// <summary>
    /// 是某一个界面移至最上层
    /// </summary>
    /// <param name="id"></param>
    public void SwapView(string id)
    {
        //if(GlobalUI.LoadType == 1 && UIIsPublic(id))//????
        if (UIIsPublic(id))
            return;
        if (mUIViewDic[id].transform.localPosition.z == mCurrentLay || mLockPanel.Count > 0)
        {
            return;
        }
        //切换方式1
        HideView(id);
        ShowView(id);
        CheckCurrentDepth();
        //切换方式2
        //GameObject child = mUIViewDic[id];
        //foreach (string key in mUIViewDic.Keys)
        //{
        //    if (key != id)
        //    {
        //        GameObject go = mUIViewDic[key];
        //        if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault && go.transform.localPosition.z < child.transform.localPosition.z)
        //        {
        //            go.transform.localPosition = new Vector3(go.transform.localPosition.x, go.transform.localPosition.y, go.transform.localPosition.z + 1f);
        //        }
        //    }
        //}
        //child.transform.localPosition = new Vector3(child.transform.localPosition.x, child.transform.localPosition.y, mCurrentLay);
    }

    public void HideView(string id)
    {
        lock (mInstance)
        {
            float viewLay = 0f;
            if (mUIViewDic.ContainsKey(id))
            {
                mCurrentLay += UIPanelDepth;
                viewLay = mUIViewDic[id].transform.localPosition.z;
                mUIViewDic[id].SetActive(false);
            }
            else { return; }
            foreach (string key in mUIViewDic.Keys)
            {
                GameObject go = mUIViewDic[key];
                if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault && go.transform.localPosition.z <= viewLay)
                {
                    go.transform.localPosition = new Vector3(go.transform.localPosition.x, go.transform.localPosition.y, go.transform.localPosition.z + UIPanelDepth);
                }
            }

            CloseShieldCollider();
        }
    }

    /// <summary>
    /// 隐藏所有除id = “id” 以外所有的非Default view
    /// </summary>
    /// <param name="id"></param>
    public void HideAllView(string id = null)
    {
        List<string> removeList = new List<string>();

        if (id == null || !mUIViewDic.ContainsKey(id))
        {
            foreach (string key in mUIViewDic.Keys)
            {
                GameObject go = mUIViewDic[key];
                if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault) //&& go.transform.localPosition.z <= viewLay)
                {
                    if (go.activeSelf == true)
                    {
                        //UnsafeRemoveView(key);
                        NGUITools.Destroy(go);
                        removeList.Add(key);
                    }
                    //go.SetActive(false);//transform.localPosition = new Vector3(go.transform.localPosition.x, go.transform.localPosition.y, go.transform.localPosition.z + UIPanelDepth);
                }
            }
            foreach (string removeKey in removeList)
            {
                mUIViewDic.Remove(removeKey);
                mLockPanel.Remove(removeKey);
            }
        }
        else
        {   
            int showViewHierarchy = GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Hierarchy;
            if(showViewHierarchy <= 0)
                return;
            foreach (string key in mUIViewDic.Keys)
            {
                GameObject go = mUIViewDic[key];
                if ((!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault) && !key.Equals(id))
                {
                    
                    int tmpViewHierarchy = GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].Hierarchy;
                    if (go.activeSelf == true && (tmpViewHierarchy > 0 && tmpViewHierarchy >= showViewHierarchy))
                    {
                        //UnsafeRemoveView(key);
                        //go.SetActive(false);
                        NGUITools.Destroy(go);
                        removeList.Add(key);
                    }
                }
            }
            foreach (string removeKey in removeList)
            {
                mUIViewDic.Remove(removeKey);
                mLockPanel.Remove(removeKey);
            }
        }
        // Batch removal must release the same modal state as RemoveUIView.
        // Keep shielding when another non-default view is still active.
        CloseShieldCollider();
    }

    public void OpenShieldCollider()
    {
        GameObject shieldCollider = GameObject.Find("UI/UICamera/ShieldCollider");
        if (shieldCollider == null)
        {
            GameObject go = NGUITools.AddChild(GameObject.Find("UI/UICamera"));
            go.name = "ShieldCollider";
            BoxCollider bc = go.AddComponent<BoxCollider>();
            bc.size = new Vector3(1280, 800, 0);
            bc.center = new Vector3(0, 0, -1);//2
        }
        else
        {
            shieldCollider.GetComponent<BoxCollider>().enabled = true;
        }
    }

    public void CloseShieldCollider()
    {
        bool hasOtherOpenView = false;
        foreach (string key in mUIViewDic.Keys)
        {
            if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault && (mUIViewDic[key].activeSelf == true))
            {
                hasOtherOpenView = true;
                break;
            }
        }
        if (!hasOtherOpenView)
        {
            GameObject shieldCollider = GameObject.Find("UI/UICamera/ShieldCollider");
            if (shieldCollider != null)
            {
                shieldCollider.GetComponent<BoxCollider>().enabled = false;
            }
        }
    }

    public void UnsafeRemoveView(string id)
    {
        if (mPublicUIViewDic.ContainsKey(id))
        {
            mPublicUIViewDic[id].SetActive(false);
            return;
        }

        if (!mUIViewDic.ContainsKey(id))
        {
            return;
        }
        mCurrentLay += UIPanelDepth;
        float viewLay = 0f;
        if (mUIViewDic.ContainsKey(id))
        {
            viewLay = mUIViewDic[id].transform.localPosition.z;
            NGUITools.Destroy(mUIViewDic[id]);
        }
        if (GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Locked)
        {
            mLockPanel.Remove(id);
        }
        mUIViewDic.Remove(id);
        foreach (string key in mUIViewDic.Keys)
        {
            GameObject go = mUIViewDic[key];
            if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault && go.transform.localPosition.z <= viewLay)
            {
                go.transform.localPosition = new Vector3(go.transform.localPosition.x, go.transform.localPosition.y, go.transform.localPosition.z + UIPanelDepth);
            }
        }
        CheckCurrentDepth();

        Resources.UnloadUnusedAssets();
    }

    public void ShowView(string id)
    {
        lock (mInstance)
        {
            if (mUIViewDic.ContainsKey(id))
            {
                mUIViewDic[id].SetActive(true);
                mCurrentLay -= UIPanelDepth;
                mUIViewDic[id].transform.localPosition = new Vector3(mUIViewDic[id].transform.localPosition.x, mUIViewDic[id].transform.localPosition.y, mCurrentLay);
            }
            HideAllView(id);
            if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].IsDefault)
            {
                OpenShieldCollider();
            }
        }
        
    }
    private void CheckCurrentDepth()//每次添加，注销，切换界面的时候去判断DEPTH，并且修改
    {
        foreach (string key in mUIViewDic.Keys)
        {
            if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault && Mathf.RoundToInt(mUIViewDic[key].transform.localPosition.z) >= 0f)
            {
                foreach (string key1 in mUIViewDic.Keys)
                {
                    if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key1].IsDefault && !GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault)//所有动态UIz轴往前进1
                    {
                        GameObject go1 = mUIViewDic[key1];
                        if (Mathf.RoundToInt(mUIViewDic[key].transform.localPosition.z) >= 0f)
                        {
                            go1.transform.localPosition = new Vector3(go1.transform.localPosition.x, go1.transform.localPosition.y, go1.transform.localPosition.z - UIPanelDepth);
                        }
                        if (mCurrentLay > go1.transform.localPosition.z)
                        {
                            mCurrentLay = go1.transform.localPosition.z;
                        }
                    }
                }
                CheckCurrentDepth();
                return;
            }

            foreach (string key2 in mUIViewDic.Keys)
            {
                if (GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault)
                    continue;
                GameObject go2 = mUIViewDic[key2];
                if (key != key2 && (Mathf.RoundToInt(go2.transform.localPosition.z) == Mathf.RoundToInt(mUIViewDic[key].transform.localPosition.z)))
                {
                    //如果有重叠的UI，把当前UI往前进1，再重新检测
                    go2.transform.localPosition = new Vector3(go2.transform.localPosition.x, go2.transform.localPosition.y, go2.transform.localPosition.z - UIPanelDepth);
                    if (mCurrentLay > go2.transform.localPosition.z)
                    {
                        mCurrentLay = go2.transform.localPosition.z;
                    }
                    CheckCurrentDepth();
                    return;
                }
            }
        }
    }
    /// <summary>
    /// 添加公共UI,只添加一次
    /// </summary>
    /// <param name="go"></param>
    /// <param name="name"></param>
    public void AddPublicDefultUIView(GameObject go, string name)
    {
        GameObject publicParent = GameObject.Find("UITips/UICamera");
        for (int idx = 0; idx < publicParent.transform.childCount; idx++)//判断是否已经存在公共UI
        {
            if (name.Equals(publicParent.transform.GetChild(idx).name))
                return;
        }
        Dictionary<string, GUISceneConfig> publicDic = GUISceneConfig.GUISceneDic;
        if (publicDic.ContainsKey("public") && publicDic["public"].Dic != null)//实例化公共UI
        {
            foreach (GUIAssetConfig publicAsset in publicDic["public"].Dic.Values)
            {
                if (publicAsset.Name.Equals(name))
                {
                    GameObject child = NGUITools.AddChild(publicParent, go);
                    child.name = name;
                    RefAtlasAndFont(child, true);
                    if(!publicAsset.Colligation.Equals(""))
                        child.AddComponent(System.Type.GetType(publicAsset.Colligation));
                    mPublicUIViewDic.Add(publicAsset.AssetID, child);
                    if (!publicAsset.IsDefault)
                        child.SetActive(false);
                }
            }
        }
    }
    /// <summary>
    /// 添加场景初始化就有的 最底层的UI
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Dictionary<string, GameObject> AddDefaultUIView(string id)
    {
        if (mUIViewDic.ContainsKey(id))
        {
            NGUITools.Destroy(mUIViewDic[id]);
            mUIViewDic.Remove(id);
        }
        if (UIParentGameObject == null)
        {
            UIParentGameObject = GameObject.Find(UIParentGameObjectPath).gameObject;
        }
        string name = GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Name;
        GameObject child = NGUITools.AddChild(UIParentGameObject, GetUIPanelPrefab(id, name));
        child.name = mScenePanelDic[id].name;
        //RefAtlasAndFont(child, false);
        mUIViewDic.Add(id, child);
        if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Colligation.Equals(""))
        {
            string className = GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Colligation;
            child.AddComponent(System.Type.GetType(className));
        }
        
        SetChildUIPanelSize(child, id);
        return mUIViewDic;
    }
    /// <summary>
    /// 重新给UI的字体和图集赋值
    /// </summary>
    /// <param name="go"></param>
    private void RefAtlasAndFont(GameObject go, bool isPublicPanel)
    {
        if (GlobalUI.LoadType == 0)
            return;
        //Debug.Log("go Name:" + go.name);
        //if (GlobalUI.UISpriteAtlasInfo != null && GlobalUI.UISpriteAtlasInfo.ContainsKey(go.name))
        //{
        //    foreach (string key in GlobalUI.UISpriteAtlasInfo[go.name].Keys)
        //    {
        //        UISprite ui = go.transform.FindChild(key).GetComponent<UISprite>();
        //        if (ui != null && !GlobalUI.UISpriteAtlasInfo[go.name][key].Equals(""))
        //        {
        //            GameObject atlas = null;
        //            if (isPublicPanel)
        //            {
        //                //atlas = GameObject.Find("UITips/Depend").transform.FindChild(sysUIData[go.name][key]).gameObject;
        //                if (GlobalUI.UISpriteAtlasInfo.ContainsKey(go.name))
        //                { 
        //                    string atlasName = GlobalUI.UISpriteAtlasInfo[go.name][key];
        //                    if(GlobalUI.PublicAtlas.ContainsKey(key))
        //                        atlas = GlobalUI.PublicAtlas[key].gameObject;
        //                }
        //            }
        //            else
        //            {
        //                atlas = GameObject.Find("UI/Depend").transform.FindChild(GlobalUI.UISpriteAtlasInfo[go.name][key]).gameObject;
        //            }
        //            if (atlas != null)
        //            {
        //                UIAtlas uiAtlas = atlas.GetComponent<UIAtlas>();
        //                if (uiAtlas != null)
        //                    ui.atlas = uiAtlas;
        //            }
        //        }
        //        else
        //        {
        //            return;
        //        }
        //    }
        //}

        ////UIFont font = GameObject.Find("UITips/Depend/font").GetComponent<UIFont>();
        //UIFont font = GlobalUI.GetUIFont();
        //UILabel[] label = go.GetComponentsInChildren<UILabel>(true);
        //for (int idx = 0; idx < label.Length; idx++)
        //{
        //    label[idx].font = font;
        //}
    }
    /// <summary>
    /// 判断UI资源是否属于公共UI资源。公共UI资源是只需要加载一次的
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private bool UIIsPublic(string id)
    {
        bool b = false;
        if (GUISceneConfig.GUISceneDic.ContainsKey("public"))
        {
            Dictionary<string, GUIAssetConfig> dic = GUISceneConfig.GUISceneDic["public"].Dic;
            if (dic != null && dic.Count > 0)
            {
                foreach (GUIAssetConfig asset in dic.Values)
                {
                    if (id == asset.AssetID)
                    {
                        b = true;
                        break;
                    }
                }
            }
        }
        return b;
    }
    /// <summary>
    /// 获得UI资源，不管是resources加载和WWW加载，都得在获取UI的prefab之前，把所有prefab取到.GUIManger不做获取资源的操作
    /// </summary>
    /// <param name="id"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    private GameObject GetUIPanelPrefab(string id, string name)
    {
        if(mScenePanelDic.ContainsKey(id))
            RefAtlasAndFont(mScenePanelDic[id], false);
        return mScenePanelDic.ContainsKey(id) ? mScenePanelDic[id] : null;
    }
    /// <summary>
    /// UI自适应的操作。暂时是修改camera的orthographicsize的大小
    /// </summary>
    /// <param name="vec"></param>
    public static void ScreenChange(Vector2 vec)
    {
        //GameObject.Find("UI/UICamera").GetComponent<Camera>().orthographicSize = (float)768f / Screen.height;
        Camera myUICamera = GameObject.Find("UI/UICamera").GetComponent<Camera>();
        Camera publicUICamera = GameObject.Find("UITips/UICamera").GetComponent<Camera>();
        float _height = (float)640f / Screen.height;//768f----consider android device 11.14modify
        float _width = (float)960f / Screen.width;//1024f----consider android device 11.14modify
        //myUICamera.orthographicSize = _height > _width ? _width : _height;
        //publicUICamera.orthographicSize = _height > _width ? _width : _height;
        
        //10.21 UI自适应需求：UI组件和UI背景在1280*800分辨率以下不做缩放，在retina ipad上放大一倍
        if (Screen.width / 1280f > 1 || Screen.height / 640f < 1)//add judge condition later  consider android device 11.14modify
        {
            //总是等比例放大和裁切多余边界
            myUICamera.orthographicSize = _height < _width ? _width : _height;//    > ----consider android device 11.14modify
            publicUICamera.orthographicSize = _height < _width ? _width : _height;//   > ----consider android device 11.14modify
        }
    }
    /// <summary>
    /// UI出现的缓动效果
    /// </summary>
    /// <param name="child"></param>
    /// <param name="id"></param>
    /// <param name="isTween"></param>
    private void SetChildUIPanelSize(GameObject child, string id, bool isTween = false)
    {
        if (isTween)
        {
            //UIAnchor[] anchors = child.GetComponentsInChildren<UIAnchor>();
            //foreach (UIAnchor anchor in anchors)
            //{
            //    anchor.enabled = false;
            //}
            child.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
            TweenScale.Begin(child, .3f, new Vector3(1f, 1f, 1f));
            TweenAlpha tw = TweenAlpha.Begin<TweenAlpha>(child, .3f);
            //tw.onFinished = (UITweener tween) =>
            //{
            //    foreach (UIAnchor anchor in anchors)
            //    {
            //        anchor.enabled = true;
            //    }
            //};
            tw.from = 0f;
            tw.to = 1f;
        }
    }
    /// <summary>
    /// 检查UI的层级关系
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private bool CheckPanelLay(string id)
    {
        mCurrentLay -= UIPanelDepth;
        if (mUIViewDic.ContainsKey(id))
        {
            mCurrentLay += UIPanelDepth;
            float viewLay = mUIViewDic[id].transform.localPosition.z;
            NGUITools.Destroy(mUIViewDic[id]);
            mUIViewDic.Remove(id);
            foreach (string key in mUIViewDic.Keys)
            {
                GameObject go = mUIViewDic[key];
                if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault && go.transform.localPosition.z < viewLay)
                {
                    go.transform.localPosition = new Vector3(go.transform.localPosition.x, go.transform.localPosition.y, go.transform.localPosition.z + UIPanelDepth);
                }
            }
        }
        //if (Mathf.RoundToInt(mCurrentLay) == 0)
        //    mCurrentLay -= UIPanelDepth;
        foreach (string key in mUIViewDic.Keys)
        {
            if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault && Mathf.Abs(mUIViewDic[key].transform.localPosition.z - mCurrentLay) < .5f)
            {
                mCurrentLay -= UIPanelDepth;
                //return true;
            }
        }
        return false;
    }
    /// <summary>
    /// 添加动态UI
    /// </summary>
    /// <param name="name"></param>
    /// <param name="go"></param>
    /// <returns></returns>
    public Dictionary<string, GameObject> AddUIView(string id)
    {
        //if (GlobalUI.LoadType == 1 && UIIsPublic(id))//如果是www加载并且是公共UI
        if (UIIsPublic(id))
        {
            return mPublicUIViewDic;
        }
        lock (mInstance)
        {
            
            if (mLockPanel.Count > 0)//如果有锁定的界面显示，就不添加UI界面
            {
                return null;
            }
            if (UIParentGameObject == null)
            {
                UIParentGameObject = GameObject.Find(UIParentGameObjectPath).gameObject;
            }
            string name = GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Name;
            if (GetUIPanelPrefab(id, name) == null)
                return null;
            CheckPanelLay(id);
            //if (CheckPanelLay(id))
            //{
            //    return AddUIView(id);
            //}
            GameObject child = NGUITools.AddChild(UIParentGameObject, GetUIPanelPrefab(id, name));//获得prefab并且实例化
            child.name = mScenePanelDic[id].name;
            //RefAtlasAndFont(child, false);
            mUIViewDic.Add(id, child);
            child.SetActive(true);
            child.transform.localPosition = new Vector3(child.transform.localPosition.x, child.transform.localPosition.y, mCurrentLay);
            if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Colligation.Equals(""))
            {
                string className = GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Colligation;
                child.AddComponent(System.Type.GetType(className));
            }
            SetChildUIPanelSize(child, id, true);
            if (GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Locked)
            {
                mLockPanel.Add(id, child);
            }
            CheckCurrentDepth();
            HideAllView(id);
            if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].IsDefault)
            {
                //Debug.Log(id + " : OpenShieldCollider");
                OpenShieldCollider();
            }
            return mUIViewDic;
        }
        
    }
    /// <summary>
    /// 移除UI
    /// </summary>
    /// <param name="id"></param>
    public void RemoveUIView(string id)
    {
        if (mPublicUIViewDic.ContainsKey(id))
        {
            mPublicUIViewDic[id].SetActive(false);
            return;
        }
        lock (mInstance)
        {
            if (!mUIViewDic.ContainsKey(id))
            {
                return;
            }
            mCurrentLay += UIPanelDepth;
            float viewLay = 0f;
            if (mUIViewDic.ContainsKey(id))
            {
                viewLay = mUIViewDic[id].transform.localPosition.z;
                NGUITools.Destroy(mUIViewDic[id]);
            }
            if (GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Locked)
            {
                mLockPanel.Remove(id);
            }
            mUIViewDic.Remove(id);
            foreach (string key in mUIViewDic.Keys)
            {
                GameObject go = mUIViewDic[key];
                if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].IsDefault && go.transform.localPosition.z <= viewLay)
                {
                    go.transform.localPosition = new Vector3(go.transform.localPosition.x, go.transform.localPosition.y, go.transform.localPosition.z + UIPanelDepth);
                }
            }
            CheckCurrentDepth();
        }
        CloseShieldCollider();
        Resources.UnloadUnusedAssets();
    }
    /// <summary>
    /// 关闭可以移动的UI界面,此功能暂时不可调用
    /// </summary>
    public void DestroyIsActivityView()
    {
        mCurrentLay = 0f;
        foreach (string id in mUIViewDic.Keys)
        {
            if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[id].Locked)
            {
                NGUITools.Destroy(mUIViewDic[id]);
            }
        }
    }
    /// <summary>
    /// 关闭现在所显示的所有UI界面
    /// </summary>
    public void DestroyAllView(string id = "")
    {
        mCurrentLay = 0f;
        List<string> list = new List<string>();
        foreach (string key in mUIViewDic.Keys)
        {
            if (id.Length != 0)
            {
                if (!GUISceneConfig.GUISceneDic[id].Dic[key].DontDestroy)
                {
                    list.Add(key);
                    //NGUITools.Destroy(mUIViewDic[key]);
                }
            }
            else
            {
                if (!GUISceneConfig.GUISceneDic[GUISceneConfig.CURRENT_SCENE].Dic[key].DontDestroy)
                {
                    list.Add(key);
                    //NGUITools.Destroy(mUIViewDic[key]);
                }
            }
        }
        foreach (string idtemp in list)
        {
            RemoveUIView(idtemp);
        }
    }
    /// <summary>
    /// 获得UI上绑定的组件
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="id"></param>
    /// <returns></returns>
    public T GetUIComponent<T>(string id) where T : Component
    {
        return GetUIView(id) != null ? GetUIView(id).GetComponent<T>() : null;
    }
    /// <summary>
    /// 添加UI并获得gameobject
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public GameObject AddAndGetUIView(string id)
    {
        AddUIView(id);
        return GetUIView(id);
    }
    /// <summary>
    /// 添加UI并获得绑定的组件
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="id"></param>
    /// <returns></returns>
    public T AddAndGetUIViewComponent<T>(string id) where T : Component
    {
        AddUIView(id);
        return GetUIComponent<T>(id);
    }

    //[Obsolete("该函数已经过期, 使用 AddAndGetUIView(string id) 代替")]
    public GameObject GetUIView(string id)
    {
        if (UIIsPublic(id))
            return mPublicUIViewDic.ContainsKey(id) ? mPublicUIViewDic[id] : null;
        return mUIViewDic.ContainsKey(id) ? mUIViewDic[id] : null;
    }

    /// <summary>
    /// 弹出消息
    /// </summary>
    /// <param name="msg"></param>
    public void ShowDialogBox(string msg)
    {
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        GameObject view = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel);
        if (null != view)
        {
            DialogBoxControl control = view.GetComponent<DialogBoxControl>();
            if (null != control)
            {
                control.ShowButton(true, 1);
                control.SetDialogBoxType(DialogBoxControl.Type.Prompt);
                control.SetDialogBoxContent(msg);
            }
        }
    }
}
