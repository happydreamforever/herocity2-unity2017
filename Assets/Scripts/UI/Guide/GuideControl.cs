using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
using Resource;
public class GuideControl : MonoBehaviour, EventManager.EventProcessInterface
{
    private GameObject type1;
    private GameObject type2;
    private GameObject type3;
    private GameObject type4;
    private GameObject type5;
    private GameObject bg;
    private GameObject skipButton;

    private MapPathController mapPathController;
    //private FightLevelModel _model;
    private bool isNext = false;
    private bool isStart = true;

    private List<GuideInfo> mInfoList;//引导数组
    private int guideIndex = 0;//当前引导到第几步

    public int GuideIndex
    {
        get { return guideIndex; }
        set { guideIndex = value; }
    }
    private string mGuideNo;//当前引导的ID
    private StarOfArmPanel waitingStarPanel;
    private int waitingStarVersion;
    private int waitingStarGuideIndex;
    private GuideInfo waitingStarInfo;
    private GameObject waitingStarClone;
	// Use this for initialization
	void Awake () {
        type1 = transform.Find("type1").gameObject;
        type2 = transform.Find("type2").gameObject;
        type3 = transform.Find("type3").gameObject;
        type4 = transform.Find("type4").gameObject;
        type5 = transform.Find("type5").gameObject;
        bg = transform.Find("bg").gameObject;
        skipButton = transform.Find("button/Image Button").gameObject;
        HideGuide();
        //CheckGuide();
        Debug.Log("guide control awake!!!!!!!!======================== start check guide");
        EventManager.RegisterEvent(ObjectEvent.GAME_CONTENT_ERROR, this);
        EventManager.RegisterEvent(ObjectEvent.GAME_NETWORD_CONNECT_ERROR, this);
        UIEventListener.Get(skipButton).onClick += delegate 
        {
            try
            {
                PlayerPrefs.SetString("GuideNo" + RoleInfo.roleId, GuideStatic.GuideNo);
                PlayerPrefs.SetInt("GuideMinStep" + RoleInfo.roleId, 0);
            }
            catch
            {

            }
        };
        //UIEventListener.Get(bg).onClick += delegate { HidePanel(); };
	}

    public void SkipGuide() 
    {
        StopCoroutine("showGuide");
        int skip = XMLManager.Guide.GetCurrentSkipStep(mGuideNo);        //获取下一步的新手引导。
        if (skip != 0 && skip >= int.Parse(mGuideNo))   //判断是否需要跳过当前步骤的条件。
        {
            NewFishGuideReq req = new NewFishGuideReq();
            req.setStep(skip);
            req.setSkipFlag(1);
            Utility.SendNetPacket(MSGID_C2S.C2S_GUIDE_REQ, req);
        }
        else      //如果skip为0，则表示有异常，则跳过所有引导步骤。
        {
            NewFishGuideReq req = new NewFishGuideReq();
            req.setStep(XMLManager.Guide.GetLastGuideNo());
            req.setSkipFlag(1);
            Utility.SendNetPacket(MSGID_C2S.C2S_GUIDE_REQ, req);
        }
        //guideIndex = 0;
        Debug.Log("guideIndex: " + guideIndex);
        //SendMessage();
        HideGuide();
        if (bg.activeSelf)
        {
            bg.SetActive(false);
        }
    }

    void ReceivedMessage(bool isEnable) 
    {
        skipButton.SetActive(false);
    }

    void OnDestroy()
    {
        ClearStarGuideWait();
        EventManager.UnRegisterEvent(ObjectEvent.GAME_CONTENT_ERROR, this);
        EventManager.UnRegisterEvent(ObjectEvent.GAME_NETWORD_CONNECT_ERROR, this);
    }
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.GAME_CONTENT_ERROR:
            case ObjectEvent.GAME_NETWORD_CONNECT_ERROR:
                StopAllCoroutines();
                HideGuide();
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// 检查是否开始新手引导
    /// </summary>
    private void CheckGuide()
    {
        if (!GuideStatic.GuideNo.Equals("") && GuideStatic.GuideNo != GuideStatic.GUIDE_COMPLETE)
        {
            GuideStatic.StartGuide();
        }
        else 
        {
           //XMLManager.AreaMap.GetAreaMapInfo(170001).Previous = 0;
        }
    }

    private void HideOther()
    {
        type1.SetActive(false);
        type2.SetActive(false);
        type3.SetActive(false);
        type4.SetActive(false);
        type5.SetActive(false);
        //skipButton.SetActive(false);
        transform.Find("Mouse1").gameObject.SetActive(false);
        transform.Find("Mouse0").gameObject.SetActive(false);
        transform.Find("Mouse2").gameObject.SetActive(false);
    }
    /// <summary>
    /// 隐藏所有引导内容
    /// </summary>
    private void HideGuide()
    {
        ClearStarGuideWait();
        StopAllCoroutines();
        isNext = false;
        UIEventListener.Get(bg).onClick = null;
        ClearGameObject();
        type1.SetActive(false);
        type2.SetActive(false);
        type3.SetActive(false);
        type4.SetActive(false);
        type5.SetActive(false);
        bg.SetActive(false);
        skipButton.SetActive(false);
        transform.Find("Mouse1").gameObject.SetActive(false);
        transform.Find("Mouse0").gameObject.SetActive(false);
        transform.Find("Mouse2").gameObject.SetActive(false);
    }
    /// <summary>
    /// 第一种引导的内容，美女讲话显示文本框
    /// </summary>
    /// <param name="info"></param>
    /// <returns></returns>
    private bool SetType1Data(GuideInfo info)
    {
        UIEventListener.Get(bg).onClick = null;
        type1.GetComponent<UIAnchor>().uiCamera = GameObject.Find("UITips/UICamera").GetComponent<Camera>();   //设置第一类型新手引导的相机。
        type1.transform.Find("leadContent").GetComponent<UILabel>().text = info.SpeakText;               //设置文字提示。 

        GameObject child = type1.transform.Find("nextBtn").gameObject;
        child.GetComponent<BoxCollider>().center = new Vector3(child.GetComponent<BoxCollider>().center.x, child.GetComponent<BoxCollider>().center.y, -50f);
        UIEventListener.Get(bg).onClick += delegate    //为整个新手引导界面注册事件。
        {
            UIEventListener.Get(bg).onClick = null; 
            type1.SetActive(false);
            CheckAddUIView(info);
            NextGuide();
        };
        return true;
    }

    private void CheckAddUIView(GuideInfo info)
    {
        if(!info.AddUIView.Equals(""))
        {
            if (GUIManager.Instance.GetUIView(info.AddUIView) != null)
                GUIManager.Instance.RemoveUIView(info.AddUIView);
            GUIManager.Instance.AddUIView(info.AddUIView);
        }
        if (!info.RemoveUIView.Equals(""))
        {
            GUIManager.Instance.RemoveUIView(info.RemoveUIView);
        }
        UpdataLay();
    }
    /// <summary>
    /// 规正游戏对象的z轴，即将所有引导界面的层设置在靠前部位。
    /// </summary>
    private void UpdataLay()
    {
        //float maxLayer = GUIManager.Instance.GetMaxLayer();
        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, -12f);
        //bg.transform.localPosition = new Vector3(bg.transform.localPosition.x, bg.transform.localPosition.y, maxLayer);
        //type1.transform.localPosition = new Vector3(type1.transform.localPosition.x, type1.transform.localPosition.y, maxLayer);
        //type2.transform.localPosition = new Vector3(type2.transform.localPosition.x, type2.transform.localPosition.y, maxLayer);
        //type3.transform.localPosition = new Vector3(type3.transform.localPosition.x, type3.transform.localPosition.y, maxLayer);
    }

    private IEnumerator WaitForSecond(int second)
    {
        yield return new WaitForSeconds(second);
    }
    /// <summary>
    /// 第二种引导的内容，点击按钮或者其他
    /// </summary>
    /// <param name="info"></param>
    /// <returns></returns>
    private bool SetType2Data(GuideInfo info)
    {
        Debug.Log("------------------" + info.No+"--------------------------");
        if (info.ObjectUrl.Equals("") || info.IsChild == null)
            return false;
        //GameObject uiTarget = GameObject.Find("UI/UICamera").gameObject;
        GameObject type2Target = null;    //需要超链接的父物体的游戏对象
        string parentStr = info.ObjectUrl.Split('/')[0];
        if (info.IsChild)
            type2Target = GameObject.Find(info.ObjectUrl).transform.GetChild(0).gameObject;
            //type2Target = uiTarget.transform.FindChild(info.ObjectUrl).GetChild(0).gameObject;
        else
            type2Target = GameObject.Find(info.ObjectUrl);          //图片位置
            //type2Target = uiTarget.transform.FindChild(info.ObjectUrl).gameObject;
        //Debug.Log("child:================-------" + type2Target.name);
        GameObject parent = type2.transform.Find("content").gameObject;   //需要嫁接到的父物体的游戏对象
        while (parent.transform.childCount > 0)
            NGUITools.Destroy(parent.transform.GetChild(0).gameObject);
        //while (parent.transform.childCount > 0)
        //    NGUITools.Destroy(parent.transform.GetChild(0));
        if (type2Target == null || type2 == null)
            return false;
        
        //float maxLayer = GUIManager.Instance.GetMaxLayer();
        //type2.transform.localPosition = new Vector3(type2.transform.localPosition.x, type2.transform.localPosition.y, maxLayer);
        //parent.transform.localPosition = new Vector3(parent.transform.localPosition.x, parent.transform.localPosition.y, maxLayer);
        GameObject child = NGUITools.AddChild(parent, type2Target);    //嫁接过来的子对象。
        child.transform.position = type2Target.transform.position;
        child.transform.localPosition = new Vector3(child.transform.localPosition.x, child.transform.localPosition.y, 0f);
        //child.transform.localScale = new Vector3(type2Target.transform.localScale.x/, type2Target.transform.localScale.y, type2Target.transform.localScale.z);
        if (child.GetComponentsInChildren<UILabel>().Length > 0)
        {
            for (int idx = 0; idx < child.GetComponentsInChildren<UILabel>().Length; idx++)
            {
                Transform t = child.GetComponentsInChildren<UILabel>()[idx].transform;
                t.localPosition = new Vector3(t.localPosition.x, t.localPosition.y, -.1f);
            }
        }

        Transform targetT = type2Target.transform;
        Transform bgT = type2.transform.Find("bg").transform;
        Transform circle = type2.transform.Find("circle").transform;
        Transform fingure = type2.transform.Find("mFingure").transform;
        
        if (info.IsCircle == "0")//是否需要圆圈特效
        {
            BoxCollider bc = type2Target.GetComponent<BoxCollider>();
            circle.gameObject.SetActive(false);
            bgT.gameObject.SetActive(true);
            bgT.position = new Vector3(targetT.position.x, targetT.position.y, targetT.position.z);
            bgT.localPosition = new Vector3(bgT.localPosition.x, bgT.localPosition.y, -1f);
            if (bc != null)
            {
                bgT.localScale = new Vector3(bc.size.x * targetT.localScale.x + 10f, bc.size.y * targetT.localScale.y + 10f, bc.size.z * targetT.localScale.z);
                bgT.localPosition = new Vector3(bc.center.x + bgT.localPosition.x, bc.center.y + bgT.localPosition.y, bgT.localPosition.z);                
            }
            else
                bgT.localScale = Vector3.one;
        }
        else
        {
            GameObject cityPanel = GUIManager.Instance.GetUIView(UIConfig.CityPanel);
            if (cityPanel)
            {
                cityPanel.GetComponent<CityUIControl>().UpdateButtons(true);
            }

            Debug.Log(circle.position);
            Debug.Log(circle.localPosition);
            bgT.gameObject.SetActive(false);
            circle.gameObject.SetActive(true);
            circle.position = new Vector3(targetT.position.x, targetT.position.y, targetT.position.z);
            circle.localPosition = new Vector3(circle.localPosition.x, circle.localPosition.y, -1f);

            if (fingure.gameObject.activeSelf)
            {
                fingure.gameObject.SetActive(false);
            }
        }

        if (info.IsFingure == "0" && info.IsCircle == "0")//是否需要手指特效
        {
            BoxCollider bc = type2Target.GetComponent<BoxCollider>();
            fingure.gameObject.SetActive(false);
            bgT.gameObject.SetActive(true);
            bgT.position = new Vector3(targetT.position.x, targetT.position.y, targetT.position.z);
            bgT.localPosition = new Vector3(bgT.localPosition.x, bgT.localPosition.y, -1f);
            if (bc != null)
            {
                bgT.localScale = new Vector3(bc.size.x * targetT.localScale.x + 10f, bc.size.y * targetT.localScale.y + 10f, bc.size.z * targetT.localScale.z);
                bgT.localPosition = new Vector3(bc.center.x + bgT.localPosition.x, bc.center.y + bgT.localPosition.y, bgT.localPosition.z);
            }
            else
                bgT.localScale = Vector3.one;
        }
        else if(info.IsCircle == "0")
        {
            GameObject cityPanel = GUIManager.Instance.GetUIView(UIConfig.CityPanel);
            if (cityPanel)
            {
                cityPanel.GetComponent<CityUIControl>().UpdateButtons(false);
            }
            //if(child == null)
            //{
            //    NextGuide();
            //    return false;
            //}
            
            GameObject eventPoints = GameObject.Find("EventPoints");
            GameObject terrain = GameObject.Find("Terrain");

            Vector3 pos = Vector3.zero;
            pos.x = Convert.ToSingle(info.Position.Split(',')[0]);
            pos.y = Convert.ToSingle(info.Position.Split(',')[1]);

            Debug.Log("[0] :" + pos.x + "[1] :" + pos.y);
            //Vector3 startPosition = pos;
            ////startPosition = new Vector3(startPosition.x, startPosition.y, 0);
            //Vector3 endPosition = Camera.main.transform.position;
            //endPosition = new Vector3(endPosition.x, endPosition.y, 0);
            //Vector3 direction = endPosition - startPosition;

            //Camera mCamera = Camera.main;

            //mCamera.transform.Translate((endPosition - startPosition), Space.World);
            //eventPoints.transform.Translate(-startPosition + endPosition, Space.World);
            //terrain.transform.Translate(startPosition - endPosition, Space.World);
            Utility.GetMainCamera().SetidealPos(child.transform.position); //相机跟随
            //Camera.main.transform.position = new Vector3(Camera.main.transform.position.x + 70, Camera.main.transform.position.y, Camera.main.transform.position.z);

            child.transform.position = type2Target.transform.position;
            child.transform.localPosition = new Vector3(child.transform.localPosition.x, child.transform.localPosition.y, 0f);

            if (child.name != "410001") child.transform.localScale = new Vector3(92, 78, 1);
            else child.transform.localScale = new Vector3(1,1,1);
            //(endPosition.position - startPosition.position,Vector3.Distance(startPosition,endPosition));
            //Debug.Log("-----=======--jhc----======-----" + child.name);
            //parent.transform.localScale = new Vector3(1 / 0.004166667F, 1 / 0.004166667F, 1 / 0.004166667F);
            //child.transform.localScale = new Vector3(1 / transform.root.localScale.x, 1 / transform.root.localScale.y, 1 / transform.root.localScale.z); //new Vector3(type2Target.transform.localScale.x / 0.004166667F, type2Target.transform.localScale.y / 0.004166667F, type2Target.transform.localScale.z / 0.004166667F);
            //child.renderer.enabled = false;
            // Debug.Log(transform.root.localScale.x);
            bgT.gameObject.SetActive(false);
            if(child != null)
            {
                StartCoroutine(Switch(type2Target, child, fingure, info));
            }

            //type2.transform.FindChild("mFingure").localScale = child.transform.lossyScale;
            //new Vector3(type2Target.transform.localScale.x / 0.004166667F, type2Target.transform.localScale.x / 0.004166667F, type2Target.transform.localScale.x / 0.004166667F);
            //fingure.localPosition = new Vector3(fingure.localPosition.x, fingure.localPosition.y, -1f);
        }

        child.name = type2Target.name;
        Debug.Log("Hyperlink parent object: " + type2Target + "Position: " + type2Target.transform.lossyScale);
        Debug.Log("Attached child object: " + child + "Position: " + child.transform.lossyScale);
        Debug.Log("Target parent game object: " + parent + "Position: " + parent.transform.lossyScale);
        //if (child.name == "311001")//特殊处理背包
        //    Destroy(child.GetComponent<UIBackpackItem>());
        if(child.GetComponent<UIBackpackItem>() != null)
            Destroy(child.GetComponent<UIBackpackItem>());
        Debug.Log("-------------------------");
        // The background's front face is -21. Flat button colliders need a
        // definite depth offset instead of a coplanar Physics.Raycast tie.
        child.GetComponent<BoxCollider>().center = new Vector3(child.GetComponent<BoxCollider>().center.x, child.GetComponent<BoxCollider>().center.y, -22f);
        if(child.name == "410001")
            child.GetComponent<BoxCollider>().size = Vector3.one;
        SetMouseTypeData(info, child);
        //Debug.Log("JJJJ"+child.name+","+info.EventType);
        switch (info.EventType)
        {
            case "click":
                UIEventListener.Get(child).onClick += delegate
                {
                    if (mGuideNo == "100010" && info.ObjectUrl == "UI/UICamera/StarOfArm/StarUp/StarUpButton")
                    {
                        BeginStarGuideRequest(info, type2Target, child);
                        return;
                    }
                    UIEventListener.Get(child).onClick = null;
                    NGUITools.Destroy(child);
                    CheckAddUIView(info);
                    Debug.Log(info.IsCircle);
                    if (info.IsFingure != "1")
                    {
                        type2Target.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
                        NextGuide();
                    }

                    if (info.IsFingure == "1")
                    {
                       // if(info.IsRequire == "1")
                       // GameObject.Find("OccupyGoldBuildingPanel").SendMessage("OnClosePanel", SendMessageOptions.DontRequireReceiver);
                        
                        // Atlas sizes and collider bounds changed during migration.
                        // Walk to the actual highlighted event, using the normal
                        // path/collision/server response instead of stale guide coordinates.
                        if (type2Target == null) return;
                        Collider eventCollider = type2Target.GetComponent<Collider>();
                        Vector3 pos = eventCollider != null ? eventCollider.bounds.center : type2Target.transform.position;

                        GameObject terrainObj = GameObject.Find("Terrain");
                        TerrainManager terrainManager = terrainObj.GetComponent<TerrainManager>();
                        //GUIManager.Instance.GetUIView(UIConfig
                        //StartCoroutine(terrainManager
                        //StartCoroutine(CaculatePathAndMove(_model.LandMapData, PVEAnimationController.GetInstance().GetMyLocation(),PathUtils.WorldToGrid(pos), terrainManager));
                        //terrainObj.SendMessage("ReceivedMessage", true, SendMessageOptions.DontRequireReceiver);
                        //Debug.Log("sjdghedlghlkdeghdlghdflhgdflkghfdlghldfklghkfdlghdfgldfhglhdfghl");
                       
                        terrainObj.SendMessage("ReceivedMessage02", PathUtils.WorldToGrid(pos), SendMessageOptions.RequireReceiver);

                        if (child.name == "410001")
                        {
                            SendMessage();
                        }

                        if(fingure.gameObject.activeSelf)
                        {
                            fingure.gameObject.SetActive(false);
                        }

                        isNext = true;
                    }
                    //sss
                    //Debug.Log(GameObject.Find("Terrain").name);
                };
                break;
            default:
                return false;
        }
        return true;
    }

    private void BeginStarGuideRequest(GuideInfo info, GameObject target, GameObject clone)
    {
        if (!isActiveAndEnabled || mGuideNo != "100010" || mInfoList == null ||
            guideIndex < 0 || guideIndex >= mInfoList.Count || !object.ReferenceEquals(mInfoList[guideIndex], info) ||
            target == null || clone == null || !clone.activeInHierarchy) return;
        StarOfArmPanel panel = StarOfArmPanel.Instance;
        if (waitingStarPanel != null || panel == null) return;
        // A confirmed upgrade can arrive while this view/guide is closed.
        // Consume its evidence instead of asking for another paid mutation.
        if (panel.ConsumeConfirmedStarGuideCompletion())
        {
            NextGuide();
            return;
        }
        if (panel.HasPendingStarRequest) return;
        waitingStarPanel = panel;
        waitingStarVersion = panel.NextStarRequestVersion;
        waitingStarGuideIndex = guideIndex;
        waitingStarInfo = info;
        waitingStarClone = clone;
        panel.StarUpgradeSucceeded += OnStarGuideSucceeded;
        panel.StarUpgradeRecovered += OnStarGuideRecovered;
        Collider collider = clone.GetComponent<Collider>();
        if (collider != null) collider.enabled = false;
        target.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
        // Invalid/disabled attempts stay on this step and can be corrected normally.
        if (waitingStarPanel != null && !panel.HasPendingStarRequest)
        {
            ClearStarGuideWait();
            if (collider != null) collider.enabled = true;
        }
    }

    private bool IsCurrentStarGuideResponse(StarOfArmPanel panel, int version)
    {
        return isActiveAndEnabled && waitingStarPanel == panel && waitingStarVersion == version &&
            mGuideNo == "100010" && guideIndex == waitingStarGuideIndex;
    }

    private void OnStarGuideSucceeded(StarOfArmPanel panel, int version)
    {
        if (!IsCurrentStarGuideResponse(panel, version)) return;
        panel.ConsumeConfirmedStarGuideCompletion();
        ClearStarGuideWait();
        NextGuide();
    }

    private void OnStarGuideRecovered(StarOfArmPanel panel, int version)
    {
        if (!IsCurrentStarGuideResponse(panel, version)) return;
        GuideInfo info = waitingStarInfo;
        GameObject clone = waitingStarClone;
        ClearStarGuideWait();
        if (clone != null)
        {
            // Disable before deferred destruction so old callbacks cannot send again.
            clone.SetActive(false);
            NGUITools.Destroy(clone);
        }
        SetType2Data(info);
    }

    private void ClearStarGuideWait()
    {
        if (waitingStarPanel != null)
        {
            waitingStarPanel.StarUpgradeSucceeded -= OnStarGuideSucceeded;
            waitingStarPanel.StarUpgradeRecovered -= OnStarGuideRecovered;
        }
        waitingStarPanel = null;
        waitingStarInfo = null;
        waitingStarClone = null;
        waitingStarVersion = 0;
    }

    void OnDisable()
    {
        ClearStarGuideWait();
    }

    private IEnumerator IsNextGuide() 
    {
        //if (!transform.FindChild("bg").gameObject.activeSelf)
        //{
        //    transform.FindChild("bg").gameObject.SetActive(true);
        //}

        Debug.Log("wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwww;");
        if(isNext)
        {
            isNext = false;
            yield return new WaitForSeconds(0.35F);
            NextGuide();
        }
    }

    //void Update() 
    //{
    //    Debug.Log(GuideStatic.GuideNo);
    //}

    private IEnumerator Switch(GameObject target, GameObject child, Transform fingure, GuideInfo info)
    {
        yield return new WaitForSeconds(0.5F);
        if (target == null || child == null || Camera.main == null) yield break;
        Camera uiCamera = transform.parent.GetComponent<Camera>();
        if (uiCamera == null) yield break;
        Vector3 viewport = Camera.main.WorldToViewportPoint(target.transform.position);
        child.transform.position = uiCamera.ViewportToWorldPoint(viewport);
        Vector3 local = child.transform.localPosition;
        local.z = 0f;
        child.transform.localPosition = local;
        UISprite sprite = child.GetComponent<UISprite>();
        if (child.name != "410001" && sprite != null) sprite.enabled = false;
        fingure.position = child.transform.position;
        local = fingure.localPosition;
        local.z = -1f;
        fingure.localPosition = local;
        fingure.gameObject.SetActive(true);
        SetMouseTypeData(info, child);
    }

    private void OnclickChild(GameObject go) 
    {
        Debug.Log("==========================");
    }
    private IEnumerator LoadAndCreatePic(string[] images, GameObject type3Parent, GameObject type3Prefab)
    {
        List<float> list = new List<float>();
        for (int idx = 0; idx < images.Length; idx++)
        {
            if (!images[idx].Equals(""))
            {
                string url = ResourceManager.GetParamFullPathAtMD5("Texture", images[idx]);
                //WWW www = new WWW("UI/Texture/" + images[idx]);
                WWW www = new WWW(url);
                yield return www;

                GameObject child = NGUITools.AddChild(type3Parent, type3Prefab);
                child.SetActive(true);
                child.GetComponentInChildren<UITexture>().shader = Shader.Find("Unlit/Transparent Colored");
                child.transform.localPosition = new Vector3(idx * 680f, 0f, 0f);
                //child.GetComponentInChildren<UITexture>().mainTexture = Resources.Load("UI/Texture/" + images[idx]) as Texture;
                //child.GetComponentInChildren<UISprite>().spriteName = images[idx];
                list.Add(child.transform.localPosition.x);
                //child.GetComponentInChildren<UITexture>().mainTexture = Resources.Load("UI/Texture/" + images[idx]) as Texture;
                child.GetComponentInChildren<UITexture>().mainTexture = www.assetBundle.MainAsset() as Texture;

                www.assetBundle.Unload(false);
                www.Dispose();
            }
        }

        int tempIndex = 1;
        UIEventListener.Get(bg).onClick = null;
        UIEventListener.Get(bg).onClick += delegate
        {
            if (tempIndex < list.Count)
            {
                TweenPosition.Begin(type3Parent, 0.8f, new Vector3(list[tempIndex] * -1f, 0f, 0f));
                tempIndex++;
            }
            else
            {
                StopAllCoroutines();
                UIEventListener.Get(bg).onClick = null;
                NextGuide();
                //SendMessage();
                ClosePanel();
            }
        };
    }
    /// <summary>
    /// 第三种引导的内容，图片浏览
    /// </summary>
    /// <param name="info"></param>
    /// <returns></returns>
    private bool SetType3Data(GuideInfo info)
    {
        //播放图片引导
        GameObject type3Prefab = transform.Find("type3Item").gameObject;
        GameObject type3Parent = type3.transform.Find("grid").gameObject;
        while (type3Parent.transform.childCount > 0)
            NGUITools.Destroy(type3Parent.transform.GetChild(0).gameObject);
        if (type3Parent == null || info.Pictures.Equals("") || info.Pictures.Split(';').Length <= 0)
            return false;
        string[] images = info.Pictures.Split(';');
        if (images.Length == 0)
        {
            return false;
        }
        StartCoroutine(LoadAndCreatePic(images, type3Parent, type3Prefab));
        return true;
    }
    /// <summary>  
    /// 设置拖拽和按钮箭头的显示  只有type2, typt4有该功能
    /// </summary>
    /// <param name="info"></param>
    /// <param name="target"></param>
    /// <returns></returns>
    private bool SetMouseTypeData(GuideInfo info, GameObject target)
    {
        //Debug.Log("jhc==================" + info.Drag1);
        if (info == null || target == null || info.MouseIconPic == "-1" || info.MouseIconPos.Equals(""))
            return false;
        GameObject child;
        switch (info.MouseIconPic)
        {
            case "0"://0表示手指或者箭头
                child = transform.Find("Mouse0").gameObject;
                break;
            case "1"://拖拽序列帧
                child = transform.Find("Mouse1").gameObject;
                break;
            case "2":
                child = transform.Find("Mouse2").gameObject;
                child.GetComponent<UILabel>().text = info.SpeakText;
                break;
            default:
                return false;
        }
        Vector3 vec = StrToVector3(info.MouseIconPos);
        child.SetActive(true);
        child.transform.localPosition = new Vector3(target.transform.localPosition.x + vec.x, target.transform.localPosition.y + vec.y, target.transform.localPosition.z - 2f);
        return true;
    }

    private Vector3 StrToVector3(string str)
    {
        Vector3 vec = new Vector3();
        if (str.Equals(""))
            return vec;
        
        string[] s = str.Split(':');
        vec.x = float.Parse(s[0]);
        vec.y = float.Parse(s[1]);
        vec.z = float.Parse(s[2]);
        return vec;
    }
    /// <summary>
    /// 第五种引导方式，滑动条引导
    /// </summary>
    /// <param name="info"></param>
    /// <returns></returns>
    private bool SetType5Data(GuideInfo info)
    {
        if (info.ObjectUrl.Equals("") || info.Pictures.Equals("") || type5 == null)
            return false;
        GameObject uiTarget = GameObject.Find("UI/UICamera").gameObject;
        string parentStr = info.ObjectUrl.Split('/')[0];
        //while (uiTarget.transform.FindChild(parentStr) == null)
        //{
        //    StartCoroutine(WaitForSecond(1));
        //}
        //GameObject type5Target = uiTarget.transform.FindChild(info.ObjectUrl).gameObject;
        GameObject type5Target = GameObject.Find(info.ObjectUrl);
        UISlider sliderTarget = type5Target.GetComponent<UISlider>();
        if (type5Target == null || uiTarget == null)
            return false;
        GameObject child = NGUITools.AddChild(type5, type5Target);
        BoxCollider childBox = child.GetComponent<BoxCollider>();
        sliderTarget.sliderValue = 1f;
        childBox.size = new Vector3(childBox.size.x, childBox.size.y, -20);
        child.transform.position = type5Target.transform.position;
        child.transform.localPosition = new Vector3(child.transform.localPosition.x, child.transform.localPosition.y, -10);

        Transform targetT = type5Target.transform;
        Transform bgT = type5.transform.Find("bg").transform;
        BoxCollider bc = type5Target.GetComponent<BoxCollider>();
        targetT = type5Target.transform;
        bgT.gameObject.SetActive(true);
        bgT.position = new Vector3(targetT.position.x, targetT.position.y, targetT.position.z);
        bgT.localPosition = new Vector3(bgT.localPosition.x, bgT.localPosition.y, -1f);
        if (bc != null)
        {
            bgT.localScale = new Vector3(bc.size.x * targetT.localScale.x + 100f, bc.size.y * targetT.localScale.y + 50f, bc.size.z * targetT.localScale.z);
            bgT.localPosition = new Vector3(bc.center.x + bgT.localPosition.x, bc.center.y + bgT.localPosition.y, bgT.localPosition.z);
        }
        SetMouseTypeData(info, child);
        child.GetComponent<UISlider>().onValueChange = (float f, GameObject go) =>
        {
            sliderTarget.sliderValue = f;
            //child.GetComponent<UISlider>().sliderValue = sliderTarget.sliderValue;
            child.transform.Find("Foreground").transform.localScale = type5Target.transform.Find("Foreground").transform.localScale;
            child.transform.Find("Thumb").transform.localPosition = type5Target.transform.Find("Thumb").transform.localPosition;
            if(f >= float.Parse(info.Pictures))
            {
                sliderTarget.sliderValue = float.Parse(info.Pictures);
                Destroy(child);
                NextGuide();
            }
        };
        return true;
    }
    /// <summary>
    /// 第四种引导 拖拽引导
    /// </summary>
    /// <param name="info"></param>
    /// <returns></returns>
    private bool SetType4Data(GuideInfo info)
    {
        if (info.Drag1.Equals("") || info.Drag2.Equals("") || type4 == null)
            return false;
        GameObject dragTarget;
        GameObject dropTarget;
        GameObject drag = type4Instance(info.Drag1, info.DragIsChild, type4.transform.Find("dragbg").gameObject, out dragTarget);
        GameObject drop = type4Instance(info.Drag2, info.Drag2IsChild, type4.transform.Find("dropbg").gameObject, out dropTarget);
        if (drag == null || drop == null || dragTarget == null || dropTarget == null)
            return false;
        SetMouseTypeData(info, drag);
        UIEventListener.Get(drag).onPress = (GameObject go, bool isPressed)=> 
        {
            if (dragTarget == null)
            {
                return;
            }
            //dragTarget.SetActive(false);
            dragTarget.SendMessage("OnPress", isPressed, SendMessageOptions.DontRequireReceiver);
        };
        UIEventListener.Get(drag).onDrag = (GameObject go, Vector2 delta)=>
        {
            if (dragTarget == null)
            {
                return;
            }
            dragTarget.SendMessage("OnDrag", delta, SendMessageOptions.DontRequireReceiver);
        };
        UIEventListener.Get(drop).onDrop = (GameObject go, GameObject draggedObject) =>
        {
            if (dropTarget == null || dragTarget == null || draggedObject != drag)
            {
                return;
            }
            GameObject curosr = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel);
            CurosrIconControl cursorControl = curosr != null ? curosr.GetComponent<CurosrIconControl>() : null;
            if (cursorControl != null && (cursorControl.CurosrIconType == info.DragEvent || info.DragEvent.Equals("")))//如果拖拽type等于配置的拖拽type或者拖拽type等于空，结束引导
            {
                //结束引导
                UIEventListener.Get(drag).onPress = null;
                UIEventListener.Get(drag).onDrag = null;
                UIEventListener.Get(drop).onDrop = null;
                drag.SetActive(false);
                drop.SetActive(false);
                NGUITools.Destroy(drag);
                NGUITools.Destroy(drop);
                //dragTarget.SetActive(true);
                CheckAddUIView(info);
                dropTarget.SendMessage("OnDrop", dragTarget, SendMessageOptions.DontRequireReceiver);
                NextGuide();
            }
        };
        return true;
    }

    private GameObject type4Instance(string url, bool isChild, GameObject bg, out GameObject childTrage)
    {
        GameObject uiTarget = GameObject.Find("UI/UICamera").gameObject;
        //childTrage = null;
        GameObject target = null;
        if(isChild)
            target = GameObject.Find(url).transform.GetChild(0).gameObject;
            //target = uiTarget.transform.FindChild(url).GetChild(0).gameObject;
        else
            target = GameObject.Find(url);
            //target = uiTarget.transform.FindChild(url).gameObject;
        childTrage = target;
        GameObject parent = type4.transform.Find("content").gameObject;

        if (uiTarget == null || target == null || type4 == null)
            return null;

        GameObject child = NGUITools.AddChild(parent, target);
        child.transform.position = target.transform.position;
        child.transform.localPosition = new Vector3(child.transform.localPosition.x, child.transform.localPosition.y, 0f);
        //if (child.name == "ArmInfo0")//特殊处理背包
        if(child.GetComponent<ArmChooseItem>() != null)
            Destroy(child.GetComponent<ArmChooseItem>());
        Transform targetT = target.transform;
        Transform bgT = bg.transform;
        BoxCollider bc = target.GetComponent<BoxCollider>();
        bgT.position = new Vector3(targetT.position.x, targetT.position.y, targetT.position.z);
        bgT.localPosition = new Vector3(bgT.localPosition.x, bgT.localPosition.y, -1f);

        if (bc != null)
        {
            bgT.localScale = new Vector3(bc.size.x * targetT.localScale.x + 10f, bc.size.y * targetT.localScale.y + 10f, bc.size.z * targetT.localScale.z);
            bgT.localPosition = new Vector3(bc.center.x + bgT.localPosition.x, bc.center.y + bgT.localPosition.y, bgT.localPosition.z);
        }
        else
            bgT.localScale = Vector3.one;

        child.name = target.name;
        child.GetComponent<BoxCollider>().center = new Vector3(child.GetComponent<BoxCollider>().center.x, child.GetComponent<BoxCollider>().center.y, -50f);
        return child;
    }
    private IEnumerator WaitOneSecond(Action a)
    {
        yield return new WaitForSeconds(0.8F);
        a();
    }
    /// <summary>
    /// 执行下一个引导，如果引导完成则发送消息                       
    /// </summary>
    private void NextGuide()
    {
        ClearStarGuideWait();
        StopAllCoroutines();
        isNext = false;
        UIEventListener.Get(bg).onClick = null;
        HideOther();
        ClearGameObject();
        guideIndex++;
        //Debug.Log("踩踩踩踩踩踩踩踩踩踩踩踩踩踩踩踩踩踩踩踩踩踩踩踩" +  guideIndex);
        if (guideIndex >= mInfoList.Count)
        {
            Debug.Log("((((((((" +guideIndex + "))))))))))))))" + mInfoList.Count);
            SendMessage();
            HideGuide();
            
            if(bg.activeSelf)
            {
                bg.SetActive(false);
            }
            guideIndex= 0;
            //ClosePanel();
            return;
        }
        StartCoroutine(showGuide(mInfoList[guideIndex]));
        Debug.Log("nnnnnnnnnnnnnnnnnnnnnnnnnnnnnn");
    }

    public int StoreNextMinStep()
    {
        int tmpIndex = guideIndex + 1;
        if (tmpIndex >= mInfoList.Count)
        {
            return -1;
        }
        return tmpIndex;
    }
    /// <summary>
    /// 销毁所有的子物体
    /// </summary>
    private void ClearGameObject()
    {
        ClearTypeGameObject(type2.transform.Find("content").gameObject);
        ClearTypeGameObject(type3.transform.Find("grid").gameObject);
        ClearTypeGameObject(type4.transform.Find("content").gameObject);
        ClearTypeGameObject(type4.transform.Find("dragbg").gameObject);
        ClearTypeGameObject(type4.transform.Find("dropbg").gameObject);
    }
    /// <summary>
    /// 设置引导的内容
    /// </summary>
    /// <param name="infoList">引导的数组</param>
    /// <param name="GuideNo">引导的ID</param>
    public void SetGuideData(List<GuideInfo> infoList, string GuideNo)
    {
        ClearStarGuideWait();
        StopAllCoroutines();
        isNext = false;
        HideOther();
        ClearGameObject();
        mInfoList = infoList;
        mGuideNo = GuideNo;
        if (mInfoList == null || mInfoList.Count <= 0)
        {
            ClosePanel();
            return;
        }
        ClearGameObject();
        //Debug.Log("mmmmmmmmmmmmmmmmmmmmmmmmmm");
        //guideIndex = 0;
        Debug.Log("guideIndex=========" + guideIndex);
        if (guideIndex < 0 || guideIndex >= mInfoList.Count) guideIndex = 0;
        GuideInfo info = mInfoList[guideIndex];
        Debug.Log("guideIndex=========" + guideIndex);
        UIEventListener.Get(bg).onClick = null;
        if (GUIManager.Instance.GetUIView(UIConfig.CityPanel) != null)
        {
            CityUIControl cityUI = GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>();
            if (cityUI != null)
            {
                if (Application.loadedLevelName == "2_GamePVE")
                {
                    cityUI.UpdateButtons(info.IsCircle == "1");
                }
                else 
                {
                    cityUI.UpdateButtons(true);
                }
            }
        }
        GuideItemInfo iteminfo = XMLManager.Guide.GetGuideItemInfo(GuideNo);
        if (iteminfo == null)
            return;
        if(iteminfo.CloseActivePanel == 1)
            GUIManager.Instance.RemoveAllActivePanel();
        StartCoroutine(showGuide(info));
        Debug.Log("kkkkkkkkkkkkkkkkkkkkkkkkkkkkkk");
    }
    private void ClearTypeGameObject(GameObject child)
    {
        while (child.transform.childCount > 0)
        {
            GameObject clone = child.transform.GetChild(0).gameObject;
            clone.SetActive(false);
            NGUITools.Destroy(clone);
        }
    }
    private const float time = 0.2f;
    /// <summary>
    /// 显示引导
    /// </summary>
    /// <param name="info"></param>
    private IEnumerator showGuide(GuideInfo info)
    {
        GameObject uiTarget = GameObject.Find("UI/UICamera").gameObject;
        //HideGuide();
        //skipButton.SetActive(true);
        UpdataLay();
        if (!info.ObjectUrl.Equals(""))  //如果要点击的物体的路径不为空。
        {
            while (GameObject.Find(info.ObjectUrl) == null)   //程序等待，直到找到该路径下的游戏对象。
            {
                yield return new WaitForSeconds(time);
            }
            string[] str = info.ObjectUrl.Split('/');
            string tempStr = "";
            for (int idx = 0; idx < str.Length; idx++)      //遍历所有该路径下的游戏对象，若游戏对象未被激活，则程序一直等待。
            {
                if(tempStr.Equals(""))
                    tempStr = str[idx];
                else
                    tempStr = tempStr + "/" + str[idx];
                while (!NGUITools.GetActive(GameObject.Find(tempStr)))
                {
                    yield return new WaitForSeconds(time);
                }
            }
            //while (!NGUITools.GetActive(GameObject.Find(info.ObjectUrl)))
            //{
            //    yield return new WaitForSeconds(time);
            //}
        }
        if (!info.Drag1.Equals(""))
        {
            while(GameObject.Find(info.Drag1) == null)
            {
                yield return new WaitForSeconds(time);
            }
        }
        if (!info.Drag2.Equals(""))
        {
            while(GameObject.Find(info.Drag2) == null)
            {
                yield return new WaitForSeconds(time);
            }
        }
        bg.SetActive(true);
        StartCoroutine(WaitOneSecond(delegate{//等待0.4秒出现（因为UI出现会从无到有渐变）

            GameObject pvePanel = GUIManager.Instance.GetUIView(UIConfig.OccupyGoldBuildingPanel);
            if (pvePanel)
            {
                pvePanel.GetComponent<OccupyGoldBuildingPanelControl>().OnClosePanel(null);
                pvePanel = null;
            }
            pvePanel = GUIManager.Instance.GetUIView(UIConfig.OccupyArmyBuildingPanel);
            if (pvePanel)
            {
                pvePanel.GetComponent<OccupyArmyBuildingPanelControl>().OnCloseEventHandle(null);
                pvePanel = null;
            }
            pvePanel = GUIManager.Instance.GetUIView(UIConfig.PassRewardPanel);
            if (pvePanel)
            {
                if (pvePanel.GetComponent<PassRewardPanelControl>().CloseDelegate != null)
                    pvePanel.GetComponent<PassRewardPanelControl>().CloseDelegate();
                GUIManager.Instance.RemoveUIView(UIConfig.PassRewardPanel);
                pvePanel = null;
            }
            pvePanel = GUIManager.Instance.GetUIView(UIConfig.AchieveTargetPanel);
            if (pvePanel)
            {
                if (pvePanel.GetComponent<AchieveTargetPanelControl>().CloseDelegate != null)
                    pvePanel.GetComponent<AchieveTargetPanelControl>().CloseDelegate();
                GUIManager.Instance.RemoveUIView(UIConfig.AchieveTargetPanel);
                pvePanel = null;
            }

            switch (info.Type)
            {
                case "1"://出现新手引导（美女哦亲）
                    type1.SetActive(true);
                    if (!SetType1Data(info))//引导失败，注销界面
                        ClosePanel();
                    break;
                case "2"://点击东西的引导
                    type2.SetActive(true);
                    if (!SetType2Data(info))//引导失败，注销界面
                        ClosePanel();
                    break;
                case "3"://播放图片引导
                    type3.SetActive(true);
                    if (!SetType3Data(info))//引导失败，直销界面
                        ClosePanel();
                    break;
                case "4"://拖拽引导
                    type4.SetActive(true);
                    if (!SetType4Data(info))//引导失败，直销界面
                        ClosePanel();
                    break;
                case "5"://滑动条引导  滑动条的值用Pictures字段代替
                    type5.SetActive(true);
                    if (!SetType5Data(info))
                        ClosePanel();
                    break;
                default:
                    ClosePanel();
                    break;
            }
            skipButton.SetActive(false);
            //bg.SetActive(true);
        }));
    }
 
    /// <summary>
    /// 发送当前新手指引完成的信息.
    /// </summary>
    public void SendMessage()
    {
        Debug.Log("Current guide ID: " + mGuideNo);
        NewFishGuideReq req = new NewFishGuideReq();
        req.setStep(int.Parse(mGuideNo));
        req.setSkipFlag(0);
        Utility.SendNetPacket(MSGID_C2S.C2S_GUIDE_REQ, req);
    }

    //void OnApplicationQuit()
    //{
    //    if (GuideStatic.GuideNo.Equals("100003"))
    //    {
    //        PlayerPrefs.SetString("GuideNo" + RoleInfo.roleId, "100003");
    //        PlayerPrefs.SetString("ServiceInfoip", ServiceInfo.ip);
    //        PlayerPrefs.SetInt("GuideMinStep" + RoleInfo.roleId, -1); 
           
    //        //Debug.Log("5555555555555555dddddddddddddddddddd");
    //        //NewFishGuideReq req = new NewFishGuideReq();
    //        //req.setStep(100003);
    //        //req.setSkipFlag(0);
    //        //Utility.SendNetPacket(MSGID_C2S.C2S_GUIDE_REQ, req);
    //    }
    //}

    private void HidePanel()
    {
        gameObject.SetActive(false);
    }
    private void ClosePanel()
    {
        HideGuide();
        //if (GUIManager.Instance.GetUIView(UIConfig.GuidePanel) != null)
        //    GUIManager.Instance.RemoveUIView(UIConfig.GuidePanel);
    }
}
