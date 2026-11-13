using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Text;

public class PassRewardPanelControl : MonoBehaviour {

    public Action CloseDelegate;
    private GameObject gridParent;
    private GameObject gridPrefab;
    private GameObject noRewardTips;
    private GameObject topLabel;
    private GameObject dragArea;


    //first window
    private GameObject rewardWin;
    //second window
    private GameObject flauntWin;

    private ItemLoader itemLoader = null;
    void Awake()
    {
        gridParent = transform.Find("Anchor - Center/Window Root/UIPanel (Clipped View)/Grid").gameObject;
        gridPrefab = transform.Find("Anchor - Center/Window Root/UIPanel (Clipped View)/Template/Item").gameObject;
        noRewardTips = transform.Find("Anchor - Center/Window Root/UIPanel (Clipped View)/UILable").gameObject;
        topLabel = transform.Find("Anchor - Center/Window Root/UIPanel (Window)/Tips/TopLabel").gameObject;
        dragArea = transform.Find("Anchor - Center/Window Root/UIPanel (Window)/DragArea").gameObject;
        rewardWin = transform.Find("Anchor - Center/Window Root").gameObject;
        flauntWin = transform.Find("Anchor - Center/ShareWindow").gameObject;
        AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_huodejiangli);
    }

    void Start()
    {
        this.itemLoader = XMLManager.Item;
#if !PLATFORM_PP && !PLATFORM_UC
        GameObject flauntBtn = transform.Find("Anchor - Center/Window Root/UIPanel (Window)/FlauntBtn").gameObject;
        flauntBtn.SetActive(true);
        GameObject ensureBtn = transform.Find("Anchor - Center/Window Root/UIPanel (Window)/EnsureBtn").gameObject;
        ensureBtn.SetActive(true);
        UIEventListener.Get(ensureBtn).onClick = CloseBtnEvent;
        UIEventListener.Get(flauntBtn).onClick = (go) => ShowFlauntWin();
        transform.Find("Anchor - Center/Window Root/UIPanel (Window)/Tips/UILable").gameObject.SetActive(false);
        UIEventListener.Get(transform.Find("Anchor - Center/ShareWindow").gameObject).onClick += CloseBtnEvent;
#else
        UIEventListener.Get(transform.FindChild("Anchor - Center/Window Root").gameObject).onClick += CloseBtnEvent;
#endif

        UIEventListener.Get(transform.Find("Anchor - Center/ShareWindow/UIPanel/Buttons/WeChat").gameObject).onClick = OnShareBtnClick;
        UIEventListener.Get(transform.Find("Anchor - Center/ShareWindow/UIPanel/Buttons/FriendCircle").gameObject).onClick = OnShareBtnClick;
        //UIEventListener.Get(transform.Find("Anchor - Center/ShareWindow/UIPanel/Buttons/Sina").gameObject).onClick = OnShareBtnClick;
        //UIEventListener.Get(transform.Find("Anchor - Center/ShareWindow/UIPanel/Buttons/Tencent").gameObject).onClick = OnShareBtnClick;

        RepositionNow();
    }

    private void ShowFlauntWin()
    {
        flauntWin.transform.localPosition = new Vector3(-1280f, 0, 0);
        flauntWin.SetActive(true);
        TweenPosition.Begin(rewardWin, 0.8f, new Vector3(1280f, 0, 0));
        TweenPosition.Begin(flauntWin, 0.8f, Vector3.zero);
    }

    void OnShareBtnClick(GameObject go)
    {
        ScreenCapture.CaptureScreenshot("sreeenshot.png");
        switch (go.name)
        {
            case "WeChat":
                PluginTools.changeShareScene(ShareSceneType.WX_SESSION);
                break;
            case "FriendCircle":
                PluginTools.changeShareScene(ShareSceneType.WX_TIMELINE);
                break;
            case "Sina":
                PluginTools.changeShareScene(ShareSceneType.XINLANGWEIBO);
                break;
            case "Tencent":
                PluginTools.changeShareScene(ShareSceneType.TENXUNWEIBO);
                break;
            default:
                break;
        }
        PluginTools.sendImageContent(Global.Text.GetText("SharePlatform_Title"), Global.Text.GetText("SharePlatform_Content"), Application.persistentDataPath + "/sreeenshot.png", null);
    }

   /// <summary>
    /// 设置掉落列表
   /// </summary>
    /// <param name="flag">0-已领过奖励 1:首次奖励 </param>
   /// <param name="dropItems"></param>
    public void SetData(int flag, List<DropItemEntity> dropItems)
    {
        if (flag > 0 && dropItems == null)
        {
            this.ActiveView(0);
            return;
        }

        this.ActiveView(flag);
        
        if (flag == 1)
        {
            ClearAllChild();
            for (int i = 0; i < dropItems.Count; i++)
            {
                GameObject itemGameObject = NGUITools.AddChild(gridParent, gridPrefab);
                itemGameObject.SetActive(true);
                itemGameObject.name = "" + dropItems[i].DropItemNo;
                UIEventListener.Get(itemGameObject).onClick += OnItemClick;

                UILabel uilable = itemGameObject.transform.Find("UILabel").gameObject.GetComponent<UILabel>();
                UISprite uiSprte = itemGameObject.transform.Find("UISprite").gameObject.GetComponent<UISprite>();


                if (itemLoader == null)
                    this.itemLoader = XMLManager.Item;
                Debug.Log("dropItems[i].DropItemNo = " + dropItems[i].DropItemNo);
                BaseItem item = itemLoader.GetItemById(dropItems[i].DropItemNo);
                if (item == null)
                    continue;
                if (uilable != null)
                    uilable.text = item.Name;
                if (uiSprte != null)
                    uiSprte.spriteName = item.IconID;
            }
            RepositionNow();
        }

        ////10稍后消失
        //UnityTimer.Start(this, 10f, delegate()
        //{
        //    CloseBtnEvent(null);
        //});
    }

    void OnItemClick(GameObject go)
    {
        if(itemLoader != null)
        {
            BaseItem item = itemLoader.GetItemById(int.Parse(go.name));
            
            UIItemTip.ShowText(item.GetFullDesc());
        }
    }

    void CloseBtnEvent(GameObject go)
    {
        Debug.Log("===CloseBtnEvent===");
        GUIManager.Instance.RemoveUIView(UIConfig.PassRewardPanel);
        if (CloseDelegate != null)
            CloseDelegate();
        ////09.27通关关卡跳回地图选择时使下一关选择高亮
        //FightLevelModel _levelModel = ModelManager.GetModel<FightLevelModel>();
        //_levelModel.CurrLocationLevel = 0;
        //Utility.SendNetPacket(MSGID_C2S.C2S_PVE_LEAVE_LEVEL_REQ, null);
    }

    void RepositionNow()
    {
        if (gridParent != null)
        {
            gridParent.GetComponent<UIGrid>().repositionNow = true;
        }
    }

    void ActiveView(int flag)
    {
        if (flag == 0)
        {
            //if (!noRewardTips.activeSelf)
            //    noRewardTips.SetActive(true);
            if (gridParent.activeSelf)
                gridParent.SetActive(false);
            if (dragArea.activeSelf)
                dragArea.SetActive(false);
            if (topLabel.activeSelf)
                topLabel.SetActive(false);
        }
        else
        {
            if (noRewardTips.activeSelf)
                noRewardTips.SetActive(false);
            if (!gridParent.activeSelf)
                gridParent.SetActive(true);
            if (!dragArea.activeSelf)
                dragArea.SetActive(true);
            if (!topLabel.activeSelf)
                topLabel.SetActive(true);
        }
    }

    void ClearAllChild()
    {
        while (gridParent.transform.childCount > 0)
        {
            NGUITools.Destroy(gridParent.transform.GetChild(0).gameObject);
        }
    }
}
