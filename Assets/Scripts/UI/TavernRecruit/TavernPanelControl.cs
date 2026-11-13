using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TavernPanelControl : MonoBehaviour {

    public struct HeroContent
    {
        public UISprite headImage;
        public UISprite qualityColor;
        public UILabel price;
        public int heroId;
    }
    //两个窗口的父节点，可通过控制它们切换两窗口
    private GameObject mainWindow;
    private GameObject heroInfoWindow;

    //主窗口的一些界面组件
    private HeroContent[] lowHeros = new HeroContent[2];
    private HeroContent highHero = new HeroContent();
    private UISprite[] coinIcons = new UISprite[3];
    private UILabel[] hasRecruited = new UILabel[3];
    private CountDown lowHeroCountDown;
    private CountDown highHeroCountDown;
    private UILabel lowHeroConsume;
    private UILabel highHeroConsume;
    //英雄信息界面的一些界面组件
    private UISprite heroImage;
    private UILabel heroName;
    private UILabel heroName2;
    private UILabel attackLabel;
    private UILabel defenseLabel;
    private UILabel[] specialitiesLabel;
    private UILabel introLabel;
    private UILabel priceLabel;
    private UISprite background;

    private GameObject mainCloseBtn;

    private int refreshType;
    private int selectedHeroId;

    private bool initButtons = false;

    private static TavernPanelControl mInstance;

    void Awake()
    {
        mInstance = this;
    }

    void OnDestroy() { mInstance = null; }

    public static TavernPanelControl GetInstance()
    {
        if (mInstance == null)
            mInstance = FindObjectOfType(typeof(TavernPanelControl)) as TavernPanelControl;
        return mInstance;
    }
	// Use this for initialization
	void Start () {

        //全部刷新
        refreshType = 2;
        //两个窗口的父节点
        mainWindow = transform.Find("MainWin").gameObject;
        heroInfoWindow = transform.Find("HeroInfoWin").gameObject;
        //主窗口的一些界面组件
        lowHeros[0].headImage = transform.Find("MainWin/Left/HeroItem0/HeadImage").GetComponent<UISprite>();
        lowHeros[0].price = transform.Find("MainWin/Left/HeroItem0/Label").GetComponent<UILabel>();
        lowHeros[0].qualityColor = transform.Find("MainWin/Left/HeroItem0/Background").GetComponent<UISprite>();
        lowHeros[1].headImage = transform.Find("MainWin/Left/HeroItem1/HeadImage").GetComponent<UISprite>();
        lowHeros[1].price = transform.Find("MainWin/Left/HeroItem1/Label").GetComponent<UILabel>();
        lowHeros[1].qualityColor = transform.Find("MainWin/Left/HeroItem1/Background").GetComponent<UISprite>();
        highHero.headImage = transform.Find("MainWin/Right/HeroItem/HeadImage").GetComponent<UISprite>();
        highHero.price = transform.Find("MainWin/Right/HeroItem/Label").GetComponent<UILabel>();
        highHero.qualityColor = transform.Find("MainWin/Right/HeroItem/Background").GetComponent<UISprite>();
        coinIcons[0] = transform.Find("MainWin/Left/HeroItem0/CoinIcon").GetComponent<UISprite>();
        coinIcons[1] = transform.Find("MainWin/Left/HeroItem1/CoinIcon").GetComponent<UISprite>();
        coinIcons[2] = transform.Find("MainWin/Right/HeroItem/CoinIcon").GetComponent<UISprite>();

        hasRecruited[0] = transform.Find("MainWin/Left/HeroItem0/StrRecruited").GetComponent<UILabel>();
        hasRecruited[1] = transform.Find("MainWin/Left/HeroItem1/StrRecruited").GetComponent<UILabel>();
        hasRecruited[2] = transform.Find("MainWin/Right/HeroItem/StrRecruited").GetComponent<UILabel>();

        lowHeroCountDown = transform.Find("MainWin/Left/TimerLabel").GetComponent<CountDown>();
        highHeroCountDown = transform.Find("MainWin/Right/TimerLabel").GetComponent<CountDown>();

        lowHeroCountDown.countFinished += AutoRefreshLeft;
        highHeroCountDown.countFinished += AutoRefreshRight;

        lowHeroConsume = transform.Find("MainWin/Left/ConsumeLabel").GetComponent<UILabel>();
        highHeroConsume = transform.Find("MainWin/Right/ConsumeLabel").GetComponent<UILabel>();
        SetConsumeLabels();

        //主窗口事件监听，由初次刷新界面时打开 ---SetButtonsEnable
        //UIEventListener.Get(transform.FindChild("MainWin/Left/HeroItem0").gameObject).onClick += OnHeroClick;
        //UIEventListener.Get(transform.FindChild("MainWin/Left/HeroItem1").gameObject).onClick += OnHeroClick;
        //UIEventListener.Get(transform.FindChild("MainWin/Right/HeroItem").gameObject).onClick += OnHeroClick;

        //UIEventListener.Get(transform.FindChild("MainWin/Left/RefreshButton").gameObject).onClick += OnRefreshClick;
        //UIEventListener.Get(transform.FindChild("MainWin/Right/RefreshButton").gameObject).onClick += OnRefreshClick;

        //英雄信息界面的一些界面组件
        heroName = transform.Find("HeroInfoWin/AttributeInfo/NameLabel").GetComponent<UILabel>();
        heroName2 = transform.Find("HeroInfoWin/Portrait/NameLabel").GetComponent<UILabel>();
        heroImage = transform.Find("HeroInfoWin/Portrait/HeroImage").GetComponent<UISprite>();
        attackLabel = transform.Find("HeroInfoWin/AttributeInfo/AttackLabel").GetComponent<UILabel>();
        defenseLabel = transform.Find("HeroInfoWin/AttributeInfo/DefenseLabel").GetComponent<UILabel>();
        introLabel = transform.Find("HeroInfoWin/AttributeInfo/IntroPanel/Content").GetComponent<UILabel>();
        priceLabel = transform.Find("HeroInfoWin/AttributeInfo/PriceLabel").GetComponent<UILabel>();
        background = transform.Find("HeroInfoWin/Portrait/Background").GetComponent<UISprite>();
        specialitiesLabel = new UILabel[3];
        for (int i = 0; i < 3; i++)
        {
            specialitiesLabel[i] = transform.Find("HeroInfoWin/AttributeInfo/PecialityLabel" + i).GetComponent<UILabel>();
        }
        //英雄信息界面事件监听
        UIEventListener.Get(transform.Find("HeroInfoWin/CancelButton").gameObject).onClick += SwapToMainWin;
        UIEventListener.Get(transform.Find("HeroInfoWin/RecruitButton").gameObject).onClick += OnRecruitClick;


        UIEventListener.Get(transform.Find("MainWin/PanelBg").gameObject).onClick += OnSwapPanel;
        UIEventListener.Get(transform.Find("HeroInfoWin/PanelBg").gameObject).onClick += OnSwapPanel;
        UIEventListener.Get(transform.Find("MainWin/CloseBtn").gameObject).onClick += OnClosePanel;

        mainCloseBtn = transform.Find("MainWin/CloseBtn").gameObject;

        //只显示主界面，隐藏英雄属性界面
        heroInfoWindow.SetActive(false);//SwapToMainWin(null);
        
        //test
        //XMLManager.Create();
        //RefreshPanel(new int[] { 210001, 210002, 210100 }, new int[] { 3600, 7200 });
        //
        TavernRefreshReq request = new TavernRefreshReq();
        request.setRefreshType(refreshType);
        Utility.SendNetPacket(MSGID_C2S.C2S_TAVERN_REFRESH_REQ, request);
    }

    private void OnSwapPanel(GameObject go)
    {
        //GUIManager.Instance.SwapView(UIConfig.TavernPanel);
    }

    /// <summary>
    /// 关闭按钮
    /// </summary>
    /// <param name="go"></param>
    private void OnClosePanel(GameObject go)
    {
        //GUIManager.Instance.RemoveUIView(UIConfig.TavernPanel);
        //if (GUISceneConfig.CURRENT_SCENE == UIConfig.GameCityScenes)
        //{
        GUIManager.Instance.SwapView(UIConfig.ScientificCenterPanel);
    }

    void SetButtonsEnable()
    {
        if (!initButtons)
        {
            //主窗口事件监听
            UIEventListener.Get(transform.Find("MainWin/Left/HeroItem0").gameObject).onClick += OnHeroClick;
            UIEventListener.Get(transform.Find("MainWin/Left/HeroItem1").gameObject).onClick += OnHeroClick;
            UIEventListener.Get(transform.Find("MainWin/Right/HeroItem").gameObject).onClick += OnHeroClick;

            UIEventListener.Get(transform.Find("MainWin/Left/RefreshButton").gameObject).onClick += OnRefreshClick;
            UIEventListener.Get(transform.Find("MainWin/Right/RefreshButton").gameObject).onClick += OnRefreshClick;
            initButtons = true;
        }
    }

    //TODO 消费钻石数可能要读xml表
    void SetConsumeLabels()
    {
        lowHeroConsume.text = UITextConfig.Instance.GetUIText("TavernConsume") + "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().NormalHeroConsume + "[-]" + UITextConfig.Instance.GetUIText("TavernManualRefresh");
        highHeroConsume.text = UITextConfig.Instance.GetUIText("TavernConsume") + "[FFA800]" + XMLManager.baseInfo.GetBaseInfo().HighHeroConsume + "[-]" + UITextConfig.Instance.GetUIText("TavernManualRefresh");
    }

    void ShowRecruitedSymbol(int index, bool show)
    {
        if (index < 0 || index > 2)
            return;

        coinIcons[index].enabled = !show;
        hasRecruited[index].enabled = show;
        if (index == 0 || index == 1)
            lowHeros[index].price.enabled = !show;
        else
            highHero.price.enabled = !show;
    }

    void ShowRecruitedSymbol()
    {
        if (HeroListManager.mHeroList == null || HeroListManager.mHeroList.Count == 0)
            return;
        bool[] own = new bool[3] { false, false, false };

        foreach (HeroCurInfo hci in HeroListManager.mHeroList)
        {
            for (int i = 0; i < 2; i++)
            {
                if (hci.ID == lowHeros[i].heroId)
                {
                    own[i] = true;
                    continue;
                }
            }
            if (hci.ID == highHero.heroId)
                own[2] = true;
        }

        for (int j = 0; j < 3; j++)
        {
            ShowRecruitedSymbol(j, own[j]);
        }
    }

    public void RefreshPanel(int[] heroId, int[] time)
    {
        if (heroId == null)
            return;
        HeroInfo hi;
        switch (refreshType)
        {
            case 0:
                if (heroId.Length != 2 && (time != null && (time.Length != 1)))
                    return;
                for (int i = 0; i < heroId.Length; i++)
                {
                    lowHeros[i].heroId = heroId[i];
                    hi = XMLManager.HeroInfo.GetHeroInfoByNo(heroId[i]);
                    if (hi == null)
                        return;
                    ShowRecruitedSymbol(i, false);
                    lowHeros[i].headImage.spriteName = hi.HeadImage;
                    lowHeros[i].price.text = hi.Price.ToString();
                    lowHeros[i].qualityColor.color = NGUITools.ParseColor(MyColor(hi.Color), 1);
                }
                if (time != null)
                    lowHeroCountDown.StartCount(time[0]);
                break;
            case 1:
                if (heroId.Length != 1 && (time != null && (time.Length != 1)))
                    return;
                highHero.heroId = heroId[0];
                hi = XMLManager.HeroInfo.GetHeroInfoByNo(heroId[0]);
                if (hi == null)
                    return;
                ShowRecruitedSymbol(2, false);
                highHero.headImage.spriteName = hi.HeadImage;
                highHero.price.text = hi.Price.ToString();
                highHero.qualityColor.color = NGUITools.ParseColor(MyColor(hi.Color), 1);
                if(time != null)
                    highHeroCountDown.StartCount(time[0]);
                break;
            case 2:
                if (heroId.Length != 3 && (time != null && (time.Length != 2)))
                    return;
                for (int i = 0; i < heroId.Length - 1; i++)
                {
                    lowHeros[i].heroId = heroId[i];
                    hi = XMLManager.HeroInfo.GetHeroInfoByNo(heroId[i]);
                    if (hi == null)
                        return;
                    //ShowRecruitedSymbol(i, false);
                    lowHeros[i].headImage.spriteName = hi.HeadImage;
                    lowHeros[i].price.text = hi.Price.ToString();
                    lowHeros[i].qualityColor.color = NGUITools.ParseColor(MyColor(hi.Color), 1);
                }
                highHero.heroId = heroId[2];
                hi = XMLManager.HeroInfo.GetHeroInfoByNo(heroId[2]);
                if (hi == null)
                    return;
                //ShowRecruitedSymbol(2, false);
                highHero.headImage.spriteName = hi.HeadImage;
                highHero.price.text = hi.Price.ToString();
                highHero.qualityColor.color = NGUITools.ParseColor(MyColor(hi.Color), 1);
                if (time != null)
                {
                    lowHeroCountDown.StartCount(time[0]);
                    highHeroCountDown.StartCount(time[1]);
                }
                ShowRecruitedSymbol();
                //初次打开界面时才使主界面上的按钮有效
                SetButtonsEnable();
                break;
            default:
                break;
        }
    }

    void SwapToMainWin(GameObject go)
    {
        mainCloseBtn.SetActive(true);

        heroInfoWindow.SetActive(false);
        mainWindow.transform.localPosition = Vector3.zero;
        mainWindow.transform.localScale = Vector3.one * 0.01f;
        TweenScale.Begin(mainWindow, .3f, Vector3.one);
        //mainWindow.SetActive(true);
    }

    /// <summary>
    /// TODO 发送手动刷新请求，应先判断钻石数量是否足够
    /// </summary>
    /// <param name="go"></param>
    void OnRefreshClick(GameObject go)
    {
        if (go.transform.parent.name == "Left")
        {
            if (RoleInfo.goldCost < XMLManager.baseInfo.GetBaseInfo().NormalHeroConsume)
            {
                ShowDialogBox(Global.Text.GetText("Prompt_GoldNotEnough"));
                return;
            }
            refreshType = 0;
            TavernRefreshReq request = new TavernRefreshReq();
            request.setRefreshType(refreshType);
            request.setRefreshFlag(1);
            Utility.SendNetPacket(MSGID_C2S.C2S_TAVERN_REFRESH_REQ, request);
            //RefreshPanel(new int[] { Random.Range(210001, 210090), Random.Range(210001, 210090) }, null);
        }
        else if (go.transform.parent.name == "Right")
        {
            if (RoleInfo.goldCost < XMLManager.baseInfo.GetBaseInfo().HighHeroConsume)
            {
                ShowDialogBox(Global.Text.GetText("Prompt_GoldNotEnough"));
                return;
            }
            refreshType = 1;
            TavernRefreshReq request = new TavernRefreshReq();
            request.setRefreshType(refreshType);
            request.setRefreshFlag(1);
            Utility.SendNetPacket(MSGID_C2S.C2S_TAVERN_REFRESH_REQ, request);
            //RefreshPanel(new int[] { Random.Range(210090, 210100) }, null);
        }
    }

    void AutoRefreshLeft()
    {
        refreshType = 0;
        TavernRefreshReq request = new TavernRefreshReq();
        request.setRefreshType(refreshType);
        request.setRefreshFlag(0);
        Utility.SendNetPacket(MSGID_C2S.C2S_TAVERN_REFRESH_REQ, request);
    }
    void AutoRefreshRight()
    {
        refreshType = 1;
        TavernRefreshReq request = new TavernRefreshReq();
        request.setRefreshType(refreshType);
        request.setRefreshFlag(0);
        Utility.SendNetPacket(MSGID_C2S.C2S_TAVERN_REFRESH_REQ, request);
    }



    /// <summary>
    /// 发送英雄招募请求
    /// </summary>
    /// <param name="go"></param>
    void OnRecruitClick(GameObject go)
    {
        
        //判断英雄位个数，不满足则弹窗
        //判断是否已有该英雄，已有则弹窗
        foreach (HeroCurInfo hci in HeroListManager.mHeroList)
        {
            if (hci.ID == selectedHeroId)
            {
                ShowDialogBox(Global.Text.GetText("Prompt_HeroCantRepeat"));
                SwapToMainWin(null);
                return;
            }
        }
        //判断金币是否足够，不足则弹窗
        HeroRecruitReq request = new HeroRecruitReq();
        request.setHeroId(selectedHeroId);
        Utility.SendNetPacket(MSGID_C2S.C2S_TAVERN_RECRUIT_REQ, request);
    }

    /// <summary>
    /// 保留使用，弹出窗体型渐隐框
    /// </summary>
    /// <param name="content"></param>
    void ShowDialogBox(string content)
    {
        //GUIManager.Instance.GetUIView(UIConfig.FadeDialogBox).GetComponent<FadeDialogBoxControl>().PopupWithStr(content, 2f);
        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(content);
   }

    /// <summary>
    /// 切换到主界面，并将已招募到的英雄的价格处表示成“已招募”
    /// </summary>
    public void DidRecruit()
    {
        int recruitedIndex = -1;
        for (int i = 0; i < lowHeros.Length; i++)
        {
            if (selectedHeroId == lowHeros[i].heroId)
                recruitedIndex = i;
        }
        if (selectedHeroId == highHero.heroId)
            recruitedIndex = 2;
        ShowDialogBox(Global.Text.GetText("Prompt_HeroRecruitOK"));
        ShowRecruitedSymbol(recruitedIndex, true);
        SwapToMainWin(null);
    }

    public int SelectedHeroId
    {
        get
        {
            return this.selectedHeroId;
        }
    }

    void SwapToHeroInfo(int index)
    {
        //mainWindow.SetActive(false);
        mainCloseBtn.SetActive(false);

        mainWindow.transform.localPosition = new Vector3(-2048, 0, 0);
        heroInfoWindow.SetActive(true);
        heroInfoWindow.transform.localScale = Vector3.one * 0.01f;
        TweenScale.Begin(heroInfoWindow, .3f, Vector3.one);
        HeroInfo hi;
        if (index == 0 || index == 1)
        {
            hi = XMLManager.HeroInfo.GetHeroInfoByNo(lowHeros[index].heroId);
            selectedHeroId = lowHeros[index].heroId;
        }
        else if (index == 2)
        {
            hi = XMLManager.HeroInfo.GetHeroInfoByNo(highHero.heroId);
            selectedHeroId = highHero.heroId;
        }
        else
            return;
        heroName.text = heroName2.text = EncodeNameColor(hi.Color, hi.Name);
        Debug.Log(hi.Image);
        heroImage.spriteName = hi.Image;
        attackLabel.text = hi.Attack.ToString();
        defenseLabel.text = hi.Defense.ToString();
        priceLabel.text = hi.Price.ToString();
        introLabel.text = hi.Desc;
        background.color = NGUITools.ParseColor(MyColor(hi.Color), 1);
        if (hi.Properties == null || hi.Properties.Count == 0)
        {
            specialitiesLabel[0].text = UITextConfig.Instance.GetUIText("HeroNull");
            specialitiesLabel[1].text = "";
            specialitiesLabel[2].text = "";
        }
        else
        {
            int count = 0;
            foreach (KeyValuePair<string, string> pair in hi.Properties)
            {
                specialitiesLabel[count].text = pair.Key + "[FFA800]" + pair.Value + "[-]";
                count++;
            }
            for (int i = hi.Properties.Count; i < specialitiesLabel.Length; i++)
            {
                specialitiesLabel[i].text = "";
            }
        }
    }

    void OnHeroClick(GameObject go)
    {
        int index;
        if (go.name == "HeroItem0")
            index = 0;
        else if (go.name == "HeroItem1")
            index = 1;
        else if (go.name == "HeroItem")
            index = 2;
        else
            index = -1;
        SwapToHeroInfo(index);
    }

    private string EncodeNameColor(int colorType, string name)
    {
        return MyColor(colorType) + name + "[-]";
    }

    private string MyColor(int colorType)
    {
        string color;
        switch (colorType)
        {
            case 1:
                color = "[BCB6B6]";
                break;
            case 2:
                color = "[78BB30]";
                break;
            case 3:
                color = "[30A9BB]";
                break;
            case 4:
                color = "[7153BE]";
                break;
            case 5:
                color = "[BB8230]";
                break;
            default:
                color = "[BCB6B6]";
                break;
            //case 1:
            //    color = "[FFFFFF]";
            //    break;
            //case 2:
            //    color = "[80C672]";//"[7FFF2C]";
            //    //color = "[00FF00]";
            //    break;
            //case 3:
            //    color = "[68BCF9]";
            //    //color = "[0000FF]";
            //    break;
            //case 4:
            //    color = "[9B87D5]";
            //    //color = "[FF00FF]";
            //    break;
            //case 5:
            //    color = "[DFC57E]";
            //    //color = "[FFA000]";
            //    break;
            //default:
            //    color = "[FFFFFF]";
            //    break;
        }
        return color;
    }
}
