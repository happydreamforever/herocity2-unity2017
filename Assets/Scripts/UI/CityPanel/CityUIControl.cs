using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CityUIControl : MonoBehaviour, EventManager.EventProcessInterface
{
    public static bool IS_HAS_NEW_MAIL = false;
    public static bool IS_BACKPACK_FULL = false;
    private Dictionary<string, Vector3> mSleekBtnChildVec;
    private bool mSleekBtnsIsHide = false;


    private UILabel roleName;//玩家名字
    private UISpriteAnimation2 mailBoxAnimation2;//邮件闪烁控制
    private UISpriteAnimation2 newMailBoxAnimation2;//新的邮件闪烁控制
    private UISpriteAnimation2 backpackTwinkle;
    //private UISprite roleActionFillAmount;//玩家体力值背景显示
    private UISprite roleIcon;//玩家头像，男和女
    private UILabel diamondNum;//钻石数量
    private UILabel titleLabel;//爵位

    private GameObject vipPrefab;//VIP的克隆体
    private GameObject vipParent;//VIP的父物体

    //资源
    private UILabel crystalLabel;
    private UILabel goldLabel;
    private UILabel rockLabel;
    private UILabel woodLabel;

    private GameObject hengMoveBtns;
    private GameObject shuMoveBtns;
    private GameObject roleInfo;
    private GameObject renwuInfo;

    private GameObject onlineRewardBase;
    private GameObject onlineRewardCompObject;
    private GameObject onlineRewardObstObject;
    private GameObject onlineRewardTimerObject;

    private int onlineIntervalTime = 0; //间隔(秒)
    private int onLineRewardTotalTime = 0; //在线领取倒计时总时间（秒）

    private int openCityLevel = 0;//开放攻城战等级

    private ChatSystemControl miniChatControl;

    private MFPointFacade moveFightPoint;
    private GameObject monsterInvadeBtn;
    private UISpriteAnimation2 vipCardTwinkle;
    private bool vcTimer = false;
    private GameObject giftBtn;
    private bool hasDailyGift = false;
    private bool hasLevelGift = false;
    private GameObject kinghtGameObject;
    // Use this for initialization
    void Awake()
    {
        InitComponent();
    
        AddEventListenerOfChild(transform.Find("ButtomLeftBtns").gameObject);
        AddEventListenerOfChild(transform.Find("ButtomRightBtns/hengmoveBtns").gameObject);
        AddEventListenerOfChild(transform.Find("ButtomRightBtns/shumoveBtns").gameObject);
        UIEventListener.Get(transform.Find("ButtomRightBtns/caidanBtn").gameObject).onClick += OnButtonClick;
        AddEventListenerOfChild(transform.Find("TopLeftBtns/roleInfo/btns").gameObject);
        AddEventListenerOfChild(transform.Find("TopRightBtns").gameObject);
        UIEventListener.Get(transform.Find("TopLeftBtns/roleInfo/roleIcon").gameObject).onClick += OnButtonClick;
        //UIEventListener.Get(transform.Find("PPEntry").gameObject).onDrag = (go, delta) =>
        //{
        //    //if(go.
        //};    
#if UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP
        GameObject ppObject = transform.Find("ButtomRightBtns/shumoveBtns/PPCenterBtn").gameObject;
        ppObject.SetActive(true);
        UIEventListener.Get(ppObject).onClick = (go) => PPHelperLink.showCenterView();
#endif
        UIEventListener.Get(transform.Find("ButtomRightBtns/shumoveBtns").gameObject).onDrag = (go, delta) =>
        {
            //if(go.
        };
        //初始隐藏
        this.onlineRewardBase.SetActive(false);
        //关闭点击事件
        onlineRewardBase.GetComponent<UIImageButton>().isEnabled = false;

        //if (GUISceneConfig.CURRENT_SCENE == UIConfig.GameCityScenes)
        //{

        //}
        //else if (GUISceneConfig.CURRENT_SCENE == UIConfig.GamePVEScenes)
        //{

        //}
        //记录按钮初始位置
        mSleekBtnChildVec = new Dictionary<string, Vector3>();
        Transform t1 = transform.Find("ButtomRightBtns/hengmoveBtns");
        for (int idx = 0; idx < t1.childCount; idx++)
        {
            GameObject child = t1.GetChild(idx).gameObject;
            mSleekBtnChildVec.Add(child.name, child.transform.localPosition);
        }
        //竖像按钮移动屏蔽
        Transform t2 = transform.Find("ButtomRightBtns/shumoveBtns");
        for (int idx = 0; idx < t2.childCount; idx++)
        {
            GameObject child = t2.GetChild(idx).gameObject;
            mSleekBtnChildVec.Add(child.name, child.transform.localPosition);
        }

        roleName.text = ServiceInfo.gameName;
        EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
        EventManager.RegisterEvent(ObjectEvent.GET_ONLINE_REWARE_SUCC, this);
        EventManager.RegisterEvent(ObjectEvent.FIGHTPOINT_RESUME, this);
        EventManager.RegisterEvent(ObjectEvent.MOVEPOINT_RESUME, this);
        EventManager.RegisterEvent(ObjectEvent.KNIGHT_LAST_TIMER_RESOURCES, this);
        EventManager.RegisterEvent(ObjectEvent.MONSTER_INVADE, this);
        EventManager.RegisterEvent(ObjectEvent.VIPCARD_USED, this);
        EventManager.RegisterEvent(ObjectEvent.GIFT_TWINKLE, this);
        UpdateCityOfRole(false);
        UpdateVipCard();
        //当内城场景完成后，请求服务器发送初始化数据事件(是否有未读邮件...)
        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_CITY_RESUR_REQ, null);//发送请求事件
        UpdateMailIcon();
        UpdateBackpackIcon();
        if (Application.loadedLevelName == "2_GamePVE")//如果是PVE场景，就隐藏按钮
        {
            //MoveButtons();
            moveBG.SetActive(false);
            roleInfo.transform.localPosition = new Vector3(-450f, 0f, 0f);
            renwuInfo.transform.localPosition = new Vector3(300f, -125f, 0f);
            moveFightPoint.transform.localPosition = Vector3.left * 300;
            onlineRewardBase.transform.localPosition = new Vector3(-285.8f, onlineRewardBase.transform.localPosition.y, 0f);
            onlineRewardTimerObject.transform.localPosition = new Vector3(-290f, onlineRewardTimerObject.transform.localPosition.y, 0f);
            liaotianBtn.transform.localPosition = new Vector3(-40f, 164.4f, 0f);
            liaotianGo.transform.localPosition = new Vector3(-150f, 85f, 0f);
            //ShowRoleResCost(false);
            Vector3 v = new Vector3(81f, 65f, 0f);
            for (int idx = 0; idx < hengMoveBtns.transform.childCount; idx++)
            {
                GameObject child = hengMoveBtns.transform.GetChild(idx).gameObject;
                child.transform.localPosition = v;
            }
            Vector3 v2 = new Vector3(-65f, -60f, 0f);
            for (int idx = 0; idx < shuMoveBtns.transform.childCount; idx++)
            {
                GameObject child = shuMoveBtns.transform.GetChild(idx).gameObject;
                child.transform.localPosition = v;
            }
            //UIImageButton chucheng = chuChengGameObject.GetComponent<UIImageButton>();
            //chucheng.normalSprite = "hero_mainui_47";
            //chucheng.hoverSprite = "hero_mainui_48";
            //chucheng.pressedSprite = "hero_mainui_48";
            //chuChengGameObject.GetComponentInChildren<UISprite>().spriteName = "hero_mainui_47";
            //chuChengGameObject.GetComponentInChildren<UISprite>().MakePixelPerfect();
            mSleekBtnsIsHide = !mSleekBtnsIsHide;
            transform.Find("TopRightBtns/siegeBtn").gameObject.SetActive(false);
        }
    }

    public void AppendMiniChatMessage(string str)
    {
        if (miniChatControl != null)
            miniChatControl.AppendChatInfo(str);
    }
    public void IsLevelOpenSiege()
    {
        openCityLevel = RoleInfo.title;
        if (openCityLevel >= 7 && Application.loadedLevelName != "2_GamePVE")
        {
            transform.Find("TopRightBtns/siegeBtn").gameObject.SetActive(true);
        }
        else
            transform.Find("TopRightBtns/siegeBtn").gameObject.SetActive(false);
    }

    void Start()
    {
      
       
        onlineIntervalTime = XMLManager.baseInfo.GetBaseInfo().OnLineRewardIntervalTime;
        onLineRewardTotalTime = XMLManager.baseInfo.GetBaseInfo().OnLineRewardTotalTime;
        RequestOnlineRewardToServer();

        UIEventListener.Get(onlineRewardBase.gameObject).onClick += OnGetRewardClick;


        if (GUIManager.Instance.GetUIView(UIConfig.ChatPanel) == null)
            GUIManager.Instance.AddUIView(UIConfig.ChatPanel);
        GUIManager.Instance.HideView(UIConfig.ChatPanel);
    }

    private void EndVipCard()
    {
        System.DateTime dt_1970 = new System.DateTime(1970, 1, 1);
        long tricks_1970 = dt_1970.Ticks;
        System.DateTime localTime = new System.DateTime(RoleInfo.vipEndPoint * 10000 + tricks_1970);
        //Debug.Log(ModelManager.GetModel<ServerTimeModel>().GetServerTime().ToString());
        if (localTime.CompareTo(ModelManager.GetModel<ServerTimeModel>().GetServerTime()) == -1)
        {
            vipCardTwinkle.gameObject.SetActive(false);
            RoleInfo.vipNo = 0;
        }
    }

    //向服务器发送在线奖励请求
    private void RequestOnlineRewardToServer()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_ONLINE_REWARD_QUERY_REQ, null);
    }

    public void UpdateGiftBtn(bool show = true)
    {
        if(!giftBtn)
            giftBtn = transform.Find("TopLeftBtns/roleInfo/gift").gameObject;
        giftBtn.SetActive(show);
    }

    public void UpdateVipCard()
    {
        VipCardInfo vipCard = XMLManager.VipCardInfo.GetVipCardById(RoleInfo.vipNo);
        if (vipCard == null)
        {
            vipCardTwinkle.gameObject.SetActive(false);
        }
        else
        {
            if (!vcTimer)
            {
                vcTimer = true;
                InvokeRepeating("EndVipCard", 0, 10f);
            }
            string icon = vipCard.Icon;
            string[] splitRaw = icon.Split('_');
            if (splitRaw.Length == 3)
            {
                int iconSuffix = 0;
                if (int.TryParse(splitRaw[2], out iconSuffix))
                {
                    icon = vipCard.Icon + ";" + splitRaw[0] + "_" + splitRaw[1] + "_" + (iconSuffix + 1);
                }
            }
            vipCardTwinkle.gameObject.SetActive(true);
            vipCardTwinkle.mPrefix = icon;
            vipCardTwinkle.enabled = true;
        }
    }

    public void UpdateBackpackIcon()
    {
        backpackTwinkle.enabled = IS_BACKPACK_FULL;
    }
    /// <summary>
    /// 有新邮件提示
    /// </summary>
    public void UpdateMailIcon()
    {
        //mailBoxAnimation2.enabled = IS_HAS_NEW_MAIL;
        newMailBoxAnimation2.enabled = IS_HAS_NEW_MAIL;
        //if (IS_HAS_NEW_MAIL)
        //{
        //    //有新邮件
        //    mailBoxAnimation2.enabled = true;
        //}
        //else
        //{
        //    transform.FindChild("ButtomRightBtns/shumoveBtns/youjianBtn/Background").GetComponent<UISpriteAnimation2>().enabled = false;
        //    //没有新邮件
        //}
    }
    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
        EventManager.UnRegisterEvent(ObjectEvent.GET_ONLINE_REWARE_SUCC, this);
        EventManager.UnRegisterEvent(ObjectEvent.FIGHTPOINT_RESUME, this);
        EventManager.UnRegisterEvent(ObjectEvent.MOVEPOINT_RESUME, this);
        EventManager.UnRegisterEvent(ObjectEvent.KNIGHT_LAST_TIMER_RESOURCES, this);
        EventManager.UnRegisterEvent(ObjectEvent.MONSTER_INVADE, this);
        EventManager.UnRegisterEvent(ObjectEvent.VIPCARD_USED, this);
        EventManager.UnRegisterEvent(ObjectEvent.GIFT_TWINKLE, this);
    }
    private void UpdateCityOfRole(bool isTween = true)
    {
        UpdateCityOfRoleResCost(isTween);
        roleName.preserveUserText = true;
        roleName.MarkAsChanged();
        roleName.text = RoleInfo.roleName;//玩家名字

        //体力值
        //if (RoleInfo.maxAction > 0 && RoleInfo.action <= RoleInfo.maxAction)
        //    roleActionFillAmount.fillAmount = (float)((float)RoleInfo.action / (float)RoleInfo.maxAction);//体力值
        //else if (RoleInfo.maxAction < 0 || RoleInfo.action < 0)
        //    roleActionFillAmount.fillAmount = 0f;//体力值
        //else if (RoleInfo.action > RoleInfo.maxAction)
        //    roleActionFillAmount.fillAmount = 1f;//体力值

        transform.Find("TopLeftBtns/roleInfo/action/actionLabel").GetComponent<UILabel>().text = RoleInfo.action.ToString();
        //if (RoleInfo.roleSex == 0)
        //    roleIcon.spriteName = "photo_player_female";
        //else
        //    roleIcon.spriteName = "photo_player_male";
        CreateHeroXMLInfo heroInfo = XMLManager.CreateHero.GetHeroInfo(RoleInfo.castleStyle, RoleInfo.roleSex);
        if (heroInfo != null)
        {
            roleIcon.gameObject.SetActive(true);
            roleIcon.spriteName = heroInfo.HeadImage;
        }
        else
        {
            roleIcon.gameObject.SetActive(false);
        }
        roleIcon.MakePixelPerfect();
        diamondNum.text = RoleInfo.diamondNum.ToString();//钻石数量
  

        if (RoleInfo.title > 0 && !XMLManager.Titles.GetTitleInfo(RoleInfo.title).Name.Equals(""))
        {
            titleLabel.text = XMLManager.Titles.GetTitleInfo(RoleInfo.title).Name;//爵位
            IsLevelOpenSiege();
        }
        UpdateCityOfRoleVipLevel(RoleInfo.vipLevel);
    }

    private void UpdateCityOfRoleVipLevel(int level)//VIP等级
    {
        if (level < 0)
            return;
        float tempPosX = 0f;
        string levelStr = level.ToString();
        string[] levelAry = levelStr.Split();
        GameObject prefab = vipPrefab;
        while (prefab.transform.childCount > 0)
        {
            NGUITools.Destroy(prefab.transform.GetChild(0).gameObject);
        }
        GameObject child = vipParent;
        for (int idx = 0; idx < levelStr.Length; idx++)
        {
            GameObject go = NGUITools.AddChild(prefab, child);
            go.SetActive(true);
            go.GetComponent<UISprite>().spriteName = "hero_mainui_number_" + levelStr[idx];
            go.GetComponent<UISprite>().MakePixelPerfect();
            go.transform.localPosition = new Vector3(tempPosX, 0f, -0.1f);
            tempPosX += go.transform.localScale.x;
        }
        //foreach (string str in levelAry)
        //{
        //    GameObject go = NGUITools.AddChild(prefab, child);
        //    go.SetActive(true);
        //    go.GetComponent<UISprite>().spriteName = "hero_mainui_number_" + str;
        //    go.GetComponent<UISprite>().MakePixelPerfect();
        //    go.transform.localPosition = new Vector3(tempPosX, 0f, -0.1f);
        //    tempPosX += go.transform.localScale.x;
        //}
    }
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.ROLE_RES_CHANGE:
                UpdateCityOfRoleResCost(true);
                UpdateCityOfRole();
                break;
            case ObjectEvent.GET_ONLINE_REWARE_SUCC:
                //关闭点击事件
                onlineRewardBase.GetComponent<UIImageButton>().isEnabled = false;
                TweenColor tc = onlineRewardBase.GetComponent<TweenColor>();
                if (tc != null)
                    tc.enabled = false;
                break;
            case ObjectEvent.FIGHTPOINT_RESUME:
                if (moveFightPoint != null)
                {
                    RoleInfo.FightFacadeState = RoleInfo.FightFacadeState;
                    Debug.Log("ObjectEvent.FIGHTPOINT_RESUME --RoleInfo.FightFacadeState = " + RoleInfo.FightFacadeState);
                    Debug.Log("ObjectEvent.FIGHTPOINT_RESUME --RoleInfo.fightValue = " + RoleInfo.fightValue);
                    moveFightPoint.SetFight(RoleInfo.fightValue, XMLManager.baseInfo.GetBaseInfo().MaxFightValue);
                    if (RoleInfo.FightFacadeState == 2)
                        moveFightPoint.FightTinkle(true);
                    else
                        moveFightPoint.FightTinkle(false);
                }
                break;
            case ObjectEvent.MOVEPOINT_RESUME:
                if (moveFightPoint != null)
                {
                    Debug.Log("ProcessEvent - RoleInfo.moveValue");
                    moveFightPoint.SetMove(RoleInfo.moveValue, XMLManager.baseInfo.GetBaseInfo().MaxMoveValue);
                }
                break;
            case ObjectEvent.FIGHTPOINT_REAWARD:
                if (moveFightPoint != null)
                {
                    RoleInfo.FightFacadeState = RoleInfo.FightFacadeState;
                    if (RoleInfo.FightFacadeState == 2)
                        moveFightPoint.FightTinkle(true);
                    else
                        moveFightPoint.FightTinkle(false);
                }
                break;
            case ObjectEvent.MISSION_COMPLETE:
                //if(renwuInfo)
                //    TweenPosition.Begin(renwuInfo, .2f, new Vector3(-115f, -125f, 0f));
                break;
            case ObjectEvent.KNIGHT_LAST_TIMER_RESOURCES:
                if (RoleInfo.knightLastTimer <= 23 * 60 * 60 * 1000 && Application.loadedLevelName != "2_GamePVE")
                    kinghtGameObject.SetActive(true);
                else
                    kinghtGameObject.SetActive(false);
                break;
            case ObjectEvent.MONSTER_INVADE:
                monsterInvadeBtn.SetActive(true);
                break;
            case ObjectEvent.VIPCARD_USED:
                UpdateVipCard();
                break;
            case ObjectEvent.GIFT_TWINKLE:
                GiftTwinkle tmp = param as GiftTwinkle;
                if (tmp.giftType == 0)
                {
                    hasDailyGift = tmp.hasGiftFlag;
                }
                else
                {
                    hasLevelGift = tmp.hasGiftFlag;
                }
                UpdateGiftBtn(hasDailyGift || hasLevelGift);
                break;
            default:
                break;
        }
    }
    void OnEnable()
    {
        //在内城场景被隐藏掉后，更新资源列表
        UpdateCityOfRoleResCost(true);
        UpdateCityOfRole();
    }
    private void UpdateCityOfRoleResCost(bool isTween)//资源数量
    {
        if (!NGUITools.GetActive(gameObject))
            return;
        if (!isTween)
        {
            SetRoleResCost(RoleInfo.goldCost, RoleInfo.woodCost, RoleInfo.rockCost, RoleInfo.crystalCost);//更新资源数量
            SetCostLabelColor();
        }
        //ShowRoleResCost(true);
        else
        {
            //StartCoroutine(UpDataCostItem(goldLabel, RoleInfo.goldCost));
            //StartCoroutine(UpDataCostItem(woodLabel, RoleInfo.woodCost));
            //StartCoroutine(UpDataCostItem(rockLabel, RoleInfo.rockCost));
            //StartCoroutine(UpDataCostItem(crystalLabel, RoleInfo.crystalCost));
            StartCoroutine(LostAsset(goldLabel, RoleInfo.goldCost, 1f / 30f));
            StartCoroutine(LostAsset(woodLabel, RoleInfo.woodCost, 1f / 30f));
            StartCoroutine(LostAsset(rockLabel, RoleInfo.rockCost, 1f / 30f));
            StartCoroutine(LostAsset(crystalLabel, RoleInfo.crystalCost, 1f / 30f));
        }
    }

    private IEnumerator LostAsset(UILabel ui, long num, float time, int index = 0, int currentNum = 1)
    {
        yield return new WaitForSeconds(time);
        long temp = long.Parse(ui.text);
        if (temp >= num)
        {
            ui.text = num.ToString();
            SetCostLabelColor();
            TweenScale.Begin(ui.gameObject, .1f, new Vector3(16, 16, 1));
            yield return null;
        }
        else
        {
            TweenScale.Begin(ui.gameObject, .1f, new Vector3(20, 20, 1));
            ui.color = new Color(0.05f, 0.83f, 0.01f);
            ui.text = (int.Parse(ui.text) + currentNum).ToString();
            index++;
            if (index >= 10)
            {
                index = 0;
                currentNum = int.Parse((currentNum.ToString() + "1"));
            }
            StartCoroutine(LostAsset(ui, num, time, index, currentNum));
        }
    }

    private void SetCostLabelColor()
    {
        TitlesInfo info = XMLManager.Titles.GetTitleInfo(RoleInfo.title);
        if (info != null)
        { 
            int maxCostNum = info.TitleLimit;
            if (maxCostNum - RoleInfo.goldCost < Global.CityUICostMaxNum)
                goldLabel.color = Color.red;
            else
                goldLabel.color = Color.white;
            if (maxCostNum - RoleInfo.woodCost < Global.CityUICostMaxNum)
                woodLabel.color = Color.red;
            else
                woodLabel.color = Color.white;
            if (maxCostNum - RoleInfo.rockCost < Global.CityUICostMaxNum)
                rockLabel.color = Color.red;
            else
                rockLabel.color = Color.white;
            if (maxCostNum - RoleInfo.crystalCost < Global.CityUICostMaxNum)
                crystalLabel.color = Color.red;
            else
                crystalLabel.color = Color.white;
        }
    }

    private IEnumerator UpDataCostItem(UILabel ui, long cost)
    {
        if (float.Parse(ui.text) >= cost)
        {
            //ui.transform.localScale = new Vector3(16, 16, 1);
            TweenScale.Begin(ui.gameObject, .1f, new Vector3(16, 16, 1));
            ui.text = cost.ToString();
            SetCostLabelColor();
            yield return null;
        }
        else
        {
            TweenScale.Begin(ui.gameObject, .1f, new Vector3(30, 30, 1));
            ui.color = new Color(0.4f, 0.95f, 0.85f);
            //ui.transform.localScale = new Vector3(30, 30, 1);
            yield return new WaitForSeconds(.01f);
            float tmp = cost - float.Parse(ui.text);//计算出差

            ui.text = (float.Parse(ui.text) + Mathf.Pow(10, tmp.ToString().Length - 1)).ToString();
            //ui.Text = (int.Parse(ui.Text) + count).ToString();
            yield return new WaitForSeconds(.01f);
            StartCoroutine(UpDataCostItem(ui, cost));
        }
    }

    public void UpdateButtons(bool mSleekBtnslsHide) 
    {
        this.mSleekBtnsIsHide = mSleekBtnslsHide;
        MoveButtons();
    }
    /// <summary>
    /// 移动buttons的位置
    /// </summary>
    public void MoveButtons()
    {
        //moveSleekBtns(shuMoveBtns, new Vector3(-65f, -60f, 0f));//竖像按钮移动屏蔽
        if (mSleekBtnsIsHide)
        {
            moveBG.SetActive(true);
            if (Application.loadedLevelName == "2_GamePVE")
            {
                TweenPosition.Begin(roleInfo, .2f, new Vector3(0f, 0f, 0f));
                //TweenPosition.Begin(transform.FindChild("TopRightBtns/chuchengBtn").gameObject, .2f, new Vector3(-50f, -48f, 0f));
                //TweenPosition.Begin(renwuInfo, .2f, new Vector3(-115f, -125f, 0f));//-132f
                TweenPosition.Begin(moveFightPoint.gameObject, .2f, Vector3.zero);
                TweenPosition.Begin(onlineRewardBase, .2f, new Vector3(61.36f, onlineRewardBase.transform.localPosition.y, 0f));
                TweenPosition.Begin(onlineRewardTimerObject, .2f, new Vector3(56.26f, onlineRewardTimerObject.transform.localPosition.y, 0f));
                TweenPosition.Begin(liaotianBtn, .2f, new Vector3(25.8f, 164.4f, 0f));
                TweenPosition.Begin(liaotianGo, .2f, new Vector3(135.6f, 85f, 0f));
            }
        }
        else
        {
            if (GUIManager.Instance.GetUIView(UIConfig.GuidePanel) != null)
            {
                //if (NGUITools.GetActive(GUIManager.Instance.GetUIView(UIConfig.GuidePanel).transform.FindChild("bg").gameObject))
                if (GuideStatic.IsGuide() && NGUITools.GetActive(GUIManager.Instance.GetUIView(UIConfig.GuidePanel).transform.Find("bg").gameObject))
                {
                    //return;
                }
            }
            moveBG.SetActive(false);
            if (Application.loadedLevelName == "2_GamePVE")
            {
                TweenPosition.Begin(roleInfo, .2f, new Vector3(-450f, 0f, 0f));
                //TweenPosition.Begin(transform.FindChild("TopRightBtns/chuchengBtn").gameObject, .2f, new Vector3(100f, -48f, 0f));
                //TweenPosition.Begin(renwuInfo, .2f, new Vector3(300f, -125f, 0f));//-132f
                TweenPosition.Begin(moveFightPoint.gameObject, .2f, Vector3.left * 300);
                TweenPosition.Begin(onlineRewardBase, .2f, new Vector3(-285.8f, onlineRewardBase.transform.localPosition.y, 0f));
                TweenPosition.Begin(onlineRewardTimerObject, .2f, new Vector3(-290f, onlineRewardTimerObject.transform.localPosition.y, 0f));

                TweenPosition.Begin(liaotianBtn, .2f, new Vector3(-40f, 164.4f, 0f));
                TweenPosition.Begin(liaotianGo, .2f, new Vector3(-150f, 85f, 0f));
            }
        }
        moveSleekBtns(shuMoveBtns, new Vector3(-65f, -60f, 0f));//竖像按钮移动屏蔽
        moveSleekBtns(hengMoveBtns, new Vector3(81f, 65f, 0f));
        mSleekBtnsIsHide = !mSleekBtnsIsHide;
    }
    private GameObject moveBG;
    private GameObject chuChengGameObject;
    private GameObject liaotianBtn;
    private GameObject liaotianGo;
    private void InitComponent()
    {
        roleName = transform.Find("TopLeftBtns/roleInfo/roleName").GetComponent<UILabel>();
        //mailBoxAnimation2 = transform.FindChild("ButtomRightBtns/shumoveBtns/youjianBtn/Background").GetComponent<UISpriteAnimation2>();
        newMailBoxAnimation2 = transform.Find("ButtomRightBtns/hengmoveBtns/youjianBtn/Background").GetComponent<UISpriteAnimation2>();
        backpackTwinkle = transform.Find("ButtomRightBtns/hengmoveBtns/yingxiongBtn/Background").GetComponent<UISpriteAnimation2>();
        //roleActionFillAmount = transform.FindChild("TopLeftBtns/roleInfo/bg").GetComponent<UISprite>();
        roleIcon = transform.Find("TopLeftBtns/roleInfo/roleIcon").GetComponent<UISprite>();
        diamondNum = transform.Find("TopLeftBtns/roleInfo/diamond/Label").GetComponent<UILabel>();
        titleLabel = transform.Find("TopLeftBtns/roleInfo/honor/Label").GetComponent<UILabel>();

        vipPrefab = transform.Find("TopLeftBtns/roleInfo/vip/vipNum").gameObject;
        vipParent = transform.Find("TopLeftBtns/roleInfo/vip/num").gameObject;

        //在线奖励
        onlineRewardBase = transform.Find("TopLeftBtns/OnlineReward/ActionBtn").gameObject;
        onlineRewardTimerObject = transform.Find("TopLeftBtns/OnlineReward/timeLable").gameObject;
        onlineRewardCompObject = this.onlineRewardBase.transform.Find("completeSprite").gameObject;
        onlineRewardObstObject = this.onlineRewardBase.transform.Find("obstructSprite").gameObject;

        //资源
        crystalLabel = transform.Find("topRes/res/crystalCost").GetComponent<UILabel>();
        goldLabel = transform.Find("topRes/res/goldCost").GetComponent<UILabel>();
        rockLabel = transform.Find("topRes/res/rockCost").GetComponent<UILabel>();
        woodLabel = transform.Find("topRes/res/woodCost").GetComponent<UILabel>();

        hengMoveBtns = transform.Find("ButtomRightBtns/hengmoveBtns").gameObject;
        shuMoveBtns = transform.Find("ButtomRightBtns/shumoveBtns").gameObject;
        roleInfo = transform.Find("TopLeftBtns/roleInfo").gameObject;
        renwuInfo = transform.Find("TopRightBtns/renwuBtn").gameObject;
        moveBG = transform.Find("ButtomRightBtns/hengmoveBtns/bg").gameObject;

        chuChengGameObject = transform.Find("TopRightBtns/chuchengBtn").gameObject;

        liaotianBtn = transform.Find("ButtomLeftBtns/liaotianBtn").gameObject;
        liaotianGo = transform.Find("ButtomLeftBtns/miniChat").gameObject;
        miniChatControl = transform.Find("ButtomLeftBtns/miniChat/chat").GetComponent<ChatSystemControl>();
        moveFightPoint = transform.Find("TopLeftBtns/MoveAndFight").GetComponent<MFPointFacade>();
        kinghtGameObject = transform.Find("TopLeftBtns/PickUpResources").gameObject;
        if (moveFightPoint != null)
        {
            Debug.Log("moveFightPoint != null");
            moveFightPoint.SetFight(RoleInfo.fightValue, XMLManager.baseInfo.GetBaseInfo().MaxFightValue);
            moveFightPoint.SetMove(RoleInfo.moveValue, XMLManager.baseInfo.GetBaseInfo().MaxMoveValue);
        }

        if (Application.loadedLevelName == "2_GamePVE")
        {
            UIImageButton chuchengUI = chuChengGameObject.GetComponent<UIImageButton>();
            chuchengUI.normalSprite = "hero_huicheng_up_11";
            chuchengUI.hoverSprite = "hero_huicheng_up_11";
            chuchengUI.pressedSprite = "hero_huicheng_over_10";
            chuChengGameObject.GetComponentInChildren<UISprite>().spriteName = "hero_huicheng_over_10";
            chuChengGameObject.GetComponentInChildren<UISprite>().MakePixelPerfect();
            chuchengUI.transform.localPosition = new Vector3(-50f, -75f, 0);

            kinghtGameObject.SetActive(false);
        }
        else
        {
            if (RoleInfo.knightLastTimer <= 23 * 60 * 60 * 1000)
                kinghtGameObject.SetActive(true);
            else
                kinghtGameObject.SetActive(false);
        }

        UIEventListener.Get(kinghtGameObject).onClick += OnButtonClick;
        //礼包入口
        giftBtn = transform.Find("TopLeftBtns/roleInfo/gift").gameObject;
        UIEventListener.Get(giftBtn).onClick = (go) => GUIManager.Instance.AddUIView(UIConfig.GiftPanel);
        ///怪物入侵 && VipCard
        monsterInvadeBtn = transform.Find("TopLeftBtns/MonsterInvade").gameObject;
        UIEventListener.Get(monsterInvadeBtn).onClick = (go) =>
        {
            if (Application.loadedLevelName.Equals("3_GameCity"))
            {
                GUIManager.Instance.AddUIView(UIConfig.MonsterInvadePanel);
            }
        };
        if (Application.loadedLevelName == "2_GamePVE")
        {
            monsterInvadeBtn.SetActive(false);
        }
        GameObject vipCard = transform.Find("TopLeftBtns/roleInfo/vipCard").gameObject;
        vipCardTwinkle = vipCard.GetComponent<UISpriteAnimation2>();
        UIEventListener.Get(vipCard).onClick = (go) =>
            {
                GameObject vipInfoPanel = GUIManager.Instance.GetUIView(UIConfig.VipCardInfoPanel);
                if (vipInfoPanel == null)
                {
                    GUIManager.Instance.AddUIView(UIConfig.VipCardInfoPanel);
                    vipInfoPanel = GUIManager.Instance.GetUIView(UIConfig.VipCardInfoPanel);
                    VipCardInfoPanelControl vipInfoControl = vipInfoPanel.GetComponent<VipCardInfoPanelControl>();
                    Debug.Log("RoleInfo.vipEndPoint = " + RoleInfo.vipEndPoint);
                    System.DateTime dt_1970 = new System.DateTime(1970, 1, 1);
                    long tricks_1970 = dt_1970.Ticks;
                    System.DateTime localTime = new System.DateTime(RoleInfo.vipEndPoint * 10000 + tricks_1970);
                    //时区
                    localTime = localTime.AddHours(8);
                    vipInfoControl.SetInfo(RoleInfo.vipNo, localTime);
                }
                else
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.VipCardInfoPanel);
                }

            };
    }

    /// <summary>
    /// 已经过时间
    /// </summary>
    /// <param Name="compSeconds"></param>
    public void ShowOnlineReward(int compSeconds)
    {
        if (onlineRewardBase == null) return;
        if (!onlineRewardBase.activeSelf) onlineRewardBase.SetActive(true);

        if ((onLineRewardTotalTime <= compSeconds)) //完成
        {
            TimerComplete();
            return;
        }

        if (onlineRewardCompObject.activeSelf) onlineRewardCompObject.SetActive(false);
        if (!onlineRewardTimerObject.activeSelf) onlineRewardTimerObject.SetActive(true);

        CountDown timer = onlineRewardTimerObject.GetComponent<CountDown>();
        if (timer == null)
            timer = onlineRewardTimerObject.AddComponent<CountDown>();

        timer.countFinished = new CountDown.CountFinished(TimerComplete);
        timer.periodCycleEvent = new CountDown.PeriodCycleEvent(TimerLoopEvent);
        timer.PeriodIntervalSecond = onlineIntervalTime;
        timer.StartCount(onLineRewardTotalTime - compSeconds, compSeconds % onlineIntervalTime);

        float amount = 0;
        int compAmount = compSeconds / onlineIntervalTime;
        if (compSeconds > 0 && compAmount > 0)
            amount = (compAmount * onlineIntervalTime) / (onLineRewardTotalTime * 1f);

        onlineRewardObstObject.GetComponent<UISprite>().fillAmount = amount;
    }

    private void OnGetRewardClick(GameObject go)
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_GET_ONLINE_REWARD_REQ, null);
    }

    private void TimerComplete()
    {
        if (!onlineRewardCompObject.activeSelf) onlineRewardCompObject.SetActive(true);
        if (onlineRewardTimerObject.activeSelf) onlineRewardTimerObject.SetActive(false);

        onlineRewardObstObject.GetComponent<UISprite>().fillAmount = 1;

        //开户点击事件并闪烁
        onlineRewardBase.GetComponent<UIImageButton>().isEnabled = true;
        TweenColor.Begin(onlineRewardBase, 1f, Color.gray).style = UITweener.Style.Loop;
    }

    private void TimerLoopEvent()
    {
        onlineRewardObstObject.GetComponent<UISprite>().fillAmount += (float)onlineIntervalTime / onLineRewardTotalTime;
    }


    public void SetRoleResCost(long gold, long wood, long rock, long crystal)
    {
        if (transform == null || transform.Find("topRes") == null)
            return;
        crystalLabel.text = crystal.ToString();
        goldLabel.text = gold.ToString();
        rockLabel.text = rock.ToString();
        woodLabel.text = wood.ToString();
    }
    public void ShowRoleResCost(bool isShow)
    {
        GameObject child = transform.Find("topRes/res").gameObject;
        if (isShow)
        {
            TweenPosition.Begin(child, .5f, new Vector3(child.transform.localPosition.x, 0f, 0f));
        }
        else
        {
            TweenPosition.Begin(child, .5f, new Vector3(child.transform.localPosition.x, 50f, 0f));
        }
    }

    private void AddEventListenerOfChild(GameObject go)
    {
        Transform t = go.transform;
        for (int idx = 0; idx < t.childCount; idx++)
        {
            UIEventListener.Get(t.GetChild(idx).gameObject).onClick += OnButtonClick;
        }
    }
    public static void OnRemoveCityControlSubWin()
    {
        CityControl cc = FindObjectOfType(typeof(CityControl)) as CityControl;
        if (cc != null)
            cc.RemoveSubWin();
    }

    private void OnButtonClick(GameObject go)
    {
        if (GuideStatic.IsGuide())
        {
            GameObject guidePanel = GUIManager.Instance.GetUIView(UIConfig.GuidePanel);
            if (guidePanel != null && !NGUITools.GetActive(guidePanel.transform.Find("bg").gameObject))
            {
                return;
            }
        }
        CityControl cc = FindObjectOfType(typeof(CityControl)) as CityControl;
        switch (go.name)
        {
            case "caidanBtn":
            //                CleanMonstersStateReq cmsr = new CleanMonstersStateReq();
            //cmsr.setCommand(0);
            //Utility.SendNetPacket(MSGID_C2S.C2S_PVE_CLEAN_MONSTERS_STATE_REQ, cmsr);
                MoveButtons();
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_caidan);
                break;
            case "chuchengBtn"://切换PVE场景
                //if (GUISceneConfig.CURRENT_SCENE == UIConfig.GameCityScenes)
                if (Application.loadedLevelName == "3_GameCity")
                {
                    //ChangerSceneParam sceneParam = new ChangerSceneParam();
                    //sceneParam.ChangerScene = UIConfig.GamePVEScenes;
                    //sceneParam.AssetList = null;
                    //sceneParam.LoadSceneName = "2_GamePVE";
                    //EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
                    EventManager.PostEvent(ObjectEvent.PVE_INTO_WORLD_MAP, null);//打开PVE世界地图
                    Global.BATTLESTATE = Global.BattleState.None;

                }
                //else if (GUISceneConfig.CURRENT_SCENE == UIConfig.GamePVEScenes)
                else if (Application.loadedLevelName == "2_GamePVE")
                {
                    if(RoleInfo.title <= 1 && PVEProcessFacade.NowProgress < 100)
                    {
                        return;    
                    }
                    //09.27移动时点出城按钮出现“坐标错误”bug解决：先停止角色移动再出城
                    PVEAnimationController.GetInstance().StopAnimPlay();
                    Utility.SendNetPacket(MSGID_C2S.C2S_PVE_LEAVE_LEVEL_REQ, null);
                    //FightLevelModel fightLevelModel = ModelManager.GetModel<FightLevelModel>();
                    //if (fightLevelModel != null)
                    //{
                    //    EventManager.PostEvent(ObjectEvent.PVE_INTO_WORLD_MAP, new MissionTrackParam() { LevelId = fightLevelModel.CurrLocationLevel });
                    //}
                }
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_chucheng);
                break;
            case "siegeBtn":
              // Utility.SendNetPacket(MSGID_C2S.C2S_SIEGE_BATTLE_RESP, null);
                Utility.SendNetPacket(MSGID_C2S.C2S_SIEGE_OPEN_REQ,null);
                break;
            case "buduiBtn":
                //ListArmyReq req = new ListArmyReq();
                //req.setHeroId(210001);
                //Utility.SendNetPacket(MSGID_C2S.C2S_EMBATTLE_ARMYLAY_REQ, req);
                //if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel))
                //{
                //    GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpPanel);
                //}
                //else
                //{
                //    GUIManager.Instance.AddUIView(UIConfig.ArmySetUpPanel);
                //}
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            case "beibaoBtn":
                if (GUIManager.Instance.GetUIView(UIConfig.BackpackPanel))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.BackpackPanel);
                }
                else
                {
                    GUIManager.Instance.AddUIView(UIConfig.BackpackPanel);
                    if (GUIManager.Instance.GetUIView(UIConfig.TipPanel) == null)
                        GUIManager.Instance.AddUIView(UIConfig.TipPanel);
                    //else
                    //    GUIManager.Instance.SwapView(UIConfig.TipPanel);
                }
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            case "yingxiongBtn":
            case "roleIcon":
                //if (GUIManager.Instance.GetUIView(UIConfig.HeroPanel))
                //{
                //    GUIManager.Instance.RemoveUIView(UIConfig.HeroPanel);
                //}
                //else
                //{
                //    GUIManager.Instance.AddUIView(UIConfig.HeroPanel);
                //    if (GUIManager.Instance.GetUIView(UIConfig.TipPanel) == null)
                //        GUIManager.Instance.AddUIView(UIConfig.TipPanel);
                //    //else
                //    //    GUIManager.Instance.SwapView(UIConfig.TipPanel);
                //}
                ////点击英雄图标，也显示背包按钮
                //if (GUIManager.Instance.GetUIView(UIConfig.BackpackPanel))
                //{
                //    GUIManager.Instance.RemoveUIView(UIConfig.BackpackPanel);
                //}
                //else
                //{
                //    GUIManager.Instance.AddUIView(UIConfig.BackpackPanel);
                //    if (GUIManager.Instance.GetUIView(UIConfig.TipPanel) == null)
                //        GUIManager.Instance.AddUIView(UIConfig.TipPanel);
                //    //else
                //    //    GUIManager.Instance.SwapView(UIConfig.TipPanel);
                //}
                ////SendMessageOfHeroPanel.Instance.SendGetHeroReq(11);

                if (GUIManager.Instance.GetUIView(UIConfig.HeroBackpackPanel))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.HeroBackpackPanel);
                }
                else
                {
                    GUIManager.Instance.AddUIView(UIConfig.HeroBackpackPanel);
                    if (GUIManager.Instance.GetUIView(UIConfig.TipPanel) == null)
                        GUIManager.Instance.AddUIView(UIConfig.TipPanel);
                    //else
                    //    GUIManager.Instance.SwapView(UIConfig.TipPanel);
                }
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            case "bingzhongBtn":
                if (GUIManager.Instance.GetUIView(UIConfig.ArmCallOrStarUpPanel))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.ArmCallOrStarUpPanel);
                }
                else
                {
                    GUIManager.Instance.AddUIView(UIConfig.ArmCallOrStarUpPanel);
                }
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            case "renwuBtn":
                if (GUIManager.Instance.GetUIView(UIConfig.MissionPanel))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.MissionPanel);
                }
                else
                {
                    GUIManager.Instance.AddUIView(UIConfig.MissionPanel);
                }
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            case "youjianBtn":
                IS_HAS_NEW_MAIL = false;
                UpdateMailIcon();
                if (GUIManager.Instance.GetUIView(UIConfig.MailBoxPanel) != null)
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.MailBoxPanel);
                    break;
                }
                MailListReq reqArmy = new MailListReq();
                ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_MAIL_LIST_REQ, reqArmy);//发送请求事件
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            case "jiaTiLiBtn"://添加体力
                AddAction();
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                //GUIManager.Instance.AddUIView(UIConfig.GuidePanel);
                //GUIManager.Instance.GetUIView(UIConfig.GuidePanel).GetComponent<GuideControl>().SetData(XMLManager.Guide.GetGuideInfo("210001"));
                break;
               
            case "paihangBtn":
                if (GUIManager.Instance.GetUIView(UIConfig.RankingPanel) != null)
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.RankingPanel);
                    break;
                }
                ToptenzReq reqTT = new ToptenzReq();
                reqTT.setType1(1);
                ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_TOP_TENZ_REQ, reqTT);//发送请求事件   
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            case "ziyuanBtn":
                if (GUIManager.Instance.GetUIView(UIConfig.KnightPanel) == null)
                    GUIManager.Instance.AddUIView(UIConfig.KnightPanel);
                else
                    GUIManager.Instance.RemoveUIView(UIConfig.KnightPanel);
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            case "gonghuiBtn":
                //if (GUIManager.Instance.GetUIView(UIConfig.EquipEnhancePanel))
                //{
                //    GUIManager.Instance.RemoveUIView(UIConfig.EquipEnhancePanel);
                //}
                //else
                //{
                //    GUIManager.Instance.AddUIView(UIConfig.EquipEnhancePanel);
                //}
                break;
            case "shezhiBtn":
                if (GUIManager.Instance.GetUIView(UIConfig.GameSetting))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.GameSetting);
                }
                else
                {
                    GUIManager.Instance.AddUIView(UIConfig.GameSetting);
                }
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            case "liaotianBtn":
                GameObject chat = GUIManager.Instance.GetUIView(UIConfig.ChatPanel);
                if (chat != null)
                {
                    chat.SetActive(true);
                    GUIManager.Instance.OpenShieldCollider();
                }
                AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_liaotiankuang);
                break;
            case "shangchengBtn":
                GUIManager.Instance.AddUIView(UIConfig.ShopPanel);
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            case "PickUpResources":
                GUIManager.Instance.AddUIView(UIConfig.KnightPanel);
                AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
                break;
            default:
                break;
        }
    }

    private void AddAction()
    {
        if (RoleInfo.actionCount <= 0)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("BuyActionContentError"));
            return;
        }
        //如果购买一次所得的总体力值大于最大体力值
        if (RoleInfo.maxAction - RoleInfo.action < XMLManager.baseInfo.GetBaseInfo().BuyAction)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("BuyActionContentErrorTwo"));
            return;
        }

        int count = (RoleInfo.maxAction - RoleInfo.action) / XMLManager.baseInfo.GetBaseInfo().BuyAction;
        if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) != null)
            GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
        string content = UITextConfig.Instance.GetUIText("BuyActionContent");
        int actionNum = 1;
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        DialogBoxControl control = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        content = content.Replace("{time}", (actionNum * XMLManager.baseInfo.GetBaseInfo().BuyAction).ToString());
        content = content.Replace("{action}", (actionNum * XMLManager.baseInfo.GetBaseInfo().GetAction).ToString());
        content = content.Replace("{actionCount}", RoleInfo.actionCount.ToString());
        control.SetDialogBoxTitle(UITextConfig.Instance.GetUIText("BuyActionTitle"));
        control.SetDialogBoxContent(content);
        control.ShowButton(true);
        //control.ShowNumControl(true, RoleInfo.actionCount);
        control.ShowNumControl(true, count);
        control.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, (GameObject goo) =>
        {
            BuyActionReq reqAction = new BuyActionReq();
            reqAction.setBuyTimes(actionNum);
            Utility.SendNetPacket(MSGID_C2S.C2S_BUY_ACTION_REQ, reqAction);
        });
        control.SetNumChangeHandler(delegate(int num)
        {
            actionNum = num;
            string contentNum = UITextConfig.Instance.GetUIText("BuyActionContent");
            contentNum = contentNum.Replace("{time}", (actionNum * XMLManager.baseInfo.GetBaseInfo().BuyAction).ToString());
            contentNum = contentNum.Replace("{action}", (actionNum * XMLManager.baseInfo.GetBaseInfo().GetAction).ToString());
            contentNum = contentNum.Replace("{actionCount}", RoleInfo.actionCount.ToString());
            control.SetDialogBoxContent(contentNum);
        });
    }


    private void moveSleekBtns(GameObject mSleekBtns, Vector3 vec)
    {
        TweenPosition tp = mSleekBtns.GetComponent<TweenPosition>();
        if (tp == null)
        { tp = mSleekBtns.AddComponent<TweenPosition>(); }
        tp.from = mSleekBtns.transform.localPosition;
        if (mSleekBtnsIsHide)
        {
            if (Application.loadedLevelName != "2_GamePVE")//如果是PVE场景，就隐藏按钮
            { 
                ShowRoleResCost(true);
            }
            
            for (int idx = 0; idx < mSleekBtns.transform.childCount; idx++)
            {
                GameObject child = mSleekBtns.transform.GetChild(idx).gameObject;
                TweenPosition.Begin(child, .2f, mSleekBtnChildVec[child.name]);
            }
        }
        else
        {
            if (Application.loadedLevelName != "2_GamePVE")//如果是PVE场景，就隐藏按钮
            {
                ShowRoleResCost(false);
            }
            for (int idx = 0; idx < mSleekBtns.transform.childCount; idx++)
            {
                GameObject child = mSleekBtns.transform.GetChild(idx).gameObject;
                TweenPosition.Begin(child, .2f, vec);
            }
        }
    }

    /// <summary>
    /// 是否隐藏当前界面
    /// </summary>
    /// <param Name="isHide"></param>
    public void BoolHideThisUI(bool isHide)
    {
        this.gameObject.SetActive(isHide);
    }
}

public class GiftTwinkle : EventManager.EventParamInterface
{
    public int giftType = 0;
    public bool hasGiftFlag = false;
}
