using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GiftPanelControl : MonoBehaviour {

    private GameObject dailyGiftPrompt;
    private GameObject subPanelGrid;
    private GiftType nowCategory;
    private int operateId;
    private int operateLevelId;
    private GameObject spreadPage;
    private GameObject codePage;

    private static GiftPanelControl mInstance;
    public static GiftPanelControl GetInstance()
    {
        if (mInstance == null)
        {
            mInstance = Object.FindObjectOfType(typeof(GiftPanelControl)) as GiftPanelControl;
        }
        return mInstance;
    }

    void Awake()
    {
        mInstance = this;
        dailyGiftPrompt = transform.Find("DailyGiftPrompt").gameObject;
        codePage = transform.Find("CodePage").gameObject;
        spreadPage = transform.Find("SpreadPage").gameObject;
        subPanelGrid = transform.Find("SubPanel/Grid").gameObject;
#if !PLATFORM_PP && !PLATFORM_UC
        transform.Find("Category/SpreadGift").gameObject.SetActive(true);
#endif
        //transform.FindChild("Background").GetComponent<UITexture>().shader = Shader.Find("Unlit/Transparent Colored");
        GiftCategory[] giftCates = transform.Find("Category").GetComponentsInChildren<GiftCategory>();
        foreach (GiftCategory gc in giftCates)
        {
            gc.action = this.SetSubPanel;
        }
        UIEventListener.Get(transform.Find("CloseButton").gameObject).onClick += OnClosePanel;
        
    }

    void OnDestroy()
    {
        mInstance = null;
    }

	// Use this for initialization
	void Start () {
        //XMLManager.Create();
        //transform.FindChild("Background").GetComponent<UITexture>().shader = Shader.Find("Unlit/Transparent Colored");
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
	}

    private void OnClosePanel(GameObject go)
    {
        //查询礼包。显示主城闪动按钮
        Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_DAILY_REWARD_REQ, null);
        Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_LEVEL_REWARD_REQ, null);
        GUIManager.Instance.RemoveUIView(UIConfig.GiftPanel);
        //if (GUISceneConfig.CURRENT_SCENE == UIConfig.GameCityScenes)
        //{
        //    CityControl cc = FindObjectOfType(typeof(CityControl)) as CityControl;
        //    cc.RemoveSubWin();
        //}
    }


    SubPanelSetter panelSetter = null;

    private void SetSubPanel(GiftType giftType)
    {
        //记录现在的分类栏
        nowCategory = giftType;
        Debug.Log("giftType = " + giftType);
        for (int i = 0; i < subPanelGrid.transform.childCount; i++)
        {
            Destroy(subPanelGrid.transform.GetChild(i).gameObject);
        }
        if (giftType == GiftType.Daily || giftType == GiftType.Level)
            transform.Find("SubPanel").GetComponent<UIDraggablePanel>().ResetPosition();
        if (giftType != GiftType.Spread)
        {
            spreadPage.SetActive(false);
        }
        if (giftType != GiftType.Code)
        {
            codePage.SetActive(false);
        }

        dailyGiftPrompt.SetActive((giftType == GiftType.Daily) || (giftType == GiftType.Level));
        if (giftType == GiftType.Daily)
            dailyGiftPrompt.GetComponent<UILabel>().LabelText = "DailyGiftPrompt";
        else if (giftType == GiftType.Level)
            dailyGiftPrompt.GetComponent<UILabel>().LabelText = "LevelGiftPrompt";

        switch (giftType)
        {
            case GiftType.Online:
                break;
            case GiftType.Daily:
                DailyGiftInfoReq();
                //SetDailyPanel(7, true);
                break;
            case GiftType.VIP:
                break;
            case GiftType.CDKey:
                break;
            case GiftType.Level:
                LevelGiftInfoReq();
                break;
            case GiftType.Spread:
                SpreadGiftQuery();
                spreadPage.SetActive(true);
                break;
            case GiftType.Code:
                codePage.SetActive(true);
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="getBtnState"></param>
    public void SetSpreadPanel(int getBtnState)
    {
        GameObject spreadPanelObject = transform.Find("SpreadPage").gameObject;
        spreadPanelObject.SetActive(true);
        SpreadGiftPanel spreadPanel = spreadPanelObject.GetComponent<SpreadGiftPanel>();
        if (spreadPanel)
            spreadPanel.SetGetBtnState(getBtnState);
    }

    public void SetDailyPanel(int day, bool flag)
    {
        if (nowCategory != GiftType.Daily)
            return;
        if (subPanelGrid.transform.childCount > 0)
            return;
        panelSetter = new DailyPanelSetter();

        if (day < 0)
            day = 0;
        if (day > 6)
            day = 6;

        List<ItemStatus> list = new List<ItemStatus>();
        if (flag)
            day++;
        int i = 0;
        while (i++ < day)
        {
            list.Add(new ItemStatus(0, 1));
        } 
        if (!flag)
        {
            list.Add(new ItemStatus(0, 2));
            i++;
        }
        while (i++ < 31)
        {
            list.Add(new ItemStatus(0, 0));
        }
        Debug.Log("list.Count = " + list.Count);

        Dictionary<ClickEvent, System.Action<int>> actions = new Dictionary<ClickEvent, System.Action<int>>();
        actions.Add(ClickEvent.GetGift, GetGiftRequest);
        panelSetter.SetContents(transform.Find("SubPanel/Grid").gameObject, transform.Find("SubPanel/DailyGiftItem").gameObject, list, actions);
    }

    public void SetLevelPanel(string[] gots, string[] cans, string[] unreachs)
    {
        if (nowCategory != GiftType.Level)
            return;
        if (subPanelGrid.transform.childCount > 0)
            return;
        panelSetter = new LevelGiftPanelSetter();
        //SortedDictionary<int, int> type = new SortedDictionary<int, int>();
        int level = -1;
        List<ItemStatus> list = new List<ItemStatus>();
        foreach (string s in gots)
        {
            if (int.TryParse(s, out level))
            {
                list.Add( new ItemStatus(level, 1));
            }
        }
        foreach (string s in cans)
        {
            if (int.TryParse(s, out level))
            {
                list.Add(new ItemStatus(level, 2));
            }
        }
        foreach (string s in unreachs)
        {
            if (int.TryParse(s, out level))
            {
                list.Add(new ItemStatus(level, 0));
            }
        }
        list.Sort(ItemStatus.SortById);
        Dictionary<ClickEvent, System.Action<int>> actions = new Dictionary<ClickEvent, System.Action<int>>();
        actions.Add(ClickEvent.GetGift, GetLevelGiftRequest);
        panelSetter.SetContents(transform.Find("SubPanel/Grid").gameObject, transform.Find("SubPanel/LevelGiftItem").gameObject, list, actions);
    }

    public void DailyGiftDoGet()
    {
        if (nowCategory != GiftType.Daily)
            return;
        Debug.Log("operateId = " + operateId);
        transform.Find("SubPanel/Grid/Item" + operateId.ToString().PadLeft(2, '0') + "/Status/GetButton").gameObject.SetActive(false);
        transform.Find("SubPanel/Grid/Item" + operateId.ToString().PadLeft(2, '0') + "/Status/HaveGot").gameObject.SetActive(true);
    }

    public void LevelGiftDoGet()
    {
        if (nowCategory != GiftType.Level)
            return;
        Debug.Log("operateLevelId = " + operateLevelId);
        transform.Find("SubPanel/Grid/Item" + operateLevelId + "/Status/GetButton").gameObject.SetActive(false);
        transform.Find("SubPanel/Grid/Item" + operateLevelId + "/Status/HaveGot").gameObject.SetActive(true);
    }

    private void GetGiftRequest(int dayId)
    {
        ////
        //operateId = 4;
        //DailyGiftDoGet();
        ////
        GetGiftReq request = new GetGiftReq();
        request.setGetGiftDay(dayId);
        Utility.SendNetPacket(MSGID_C2S.C2S_GET_DAILY_REWARD_REQ, request);
        operateId = dayId;
        Debug.Log("i want to get " + dayId + "'s gift");
    }

    private void DailyGiftInfoReq()
    {
        Debug.Log("DailyGiftInfoReq");
        Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_DAILY_REWARD_REQ, null);
    }

    private void LevelGiftInfoReq()
    {
        Debug.Log("LevelGiftInfoReq");
        Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_LEVEL_REWARD_REQ, null);
    }

    private void SpreadGiftQuery()
    {
        Debug.Log("SpreadGiftQuery");
        Utility.SendNetPacket(MSGID_C2S.C2S_SPREAD_GIFT_QUERY_REQ, null);
    }

    private void GetLevelGiftRequest(int level)
    {
        GetTitleGiftReq request = new GetTitleGiftReq();
        request.setTitleGift(level);
        Utility.SendNetPacket(MSGID_C2S.C2S_GET_LEVEL_REWARD_REQ, request);
        operateLevelId = level;
        Debug.Log("i want to get " + level + " level's gift");
    }
}
