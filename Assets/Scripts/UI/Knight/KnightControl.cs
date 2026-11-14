using UnityEngine;
using System.Collections;
using System;
class KnightResourceInfo
{
    private int gold;
    public int Gold
    {
        get { return gold; }
        set { gold = value; }
    }

    private int wood;
    public int Wood
    {
        get { return wood; }
        set { wood = value; }
    }

    private int rock;
    public int Rock
    {
        get { return rock; }
        set { rock = value; }
    }

    private int crystal;
    public int Crystal
    {
        get { return crystal; }
        set { crystal = value; }
    }
}
public class KnightControl : MonoBehaviour, EventManager.EventProcessInterface
{
    private int forceDiamondCost = 0;
    public static int DelayTime = 60;
    public static int DelayTimeHouse = 24;
    private string roleName;//玩家名称
    private int title;//爵位
    private int honor;//当前声望值
    private int restExp;
    private string viceName;//辅官名字
    private int viceId;//辅官ID
    private int roleSex;//玩家性别
    private KnightResourceInfo producePerMinInfo;
    private KnightResourceInfo produceResourceInfo;
    private long lastTime;
	// Use this for initialization

    private UILabel roleNameLabel;
    private UILabel roleNameLabel2;
    private UISprite roleIcon;
    private UILabel honorLevelLabel;
    private UILabel reputeNumLabel;
    private UISlider roleReputeSlider;
    private UILabel honorValue;
    //辅官
    private UILabel viceNameLabel;
    private UILabel vicePhyleLabel;
    private UISprite viceIcon;
    private GameObject viceHeroIcon;

    //产出速度
    private UILabel producePerMinWoodLabel;
    private UILabel producePerMinGoldLabel;
    private UILabel producePerMinRockLabel;
    private UILabel producePerMinCrystalLabel;
    //停长速度
    private UILabel lastTimeLabel;
    private CountDown lastTimeCountDown;

    //可征收
    private UILabel produceResourceWoodLabel;
    private UILabel produceResourceGoldLabel;
    private UILabel produceResourceRockLabel;
    private UILabel produceResourceCrystalLabel;


    //关闭按钮
    private GameObject kinghtCloseBtn;
    //征收资源按钮
    private GameObject CollectionBtn;

    //爵位特权
    private GameObject honorPowerItem;
    private GameObject honorPowerParent;

    private GameObject kinghtBG;
    //跳转部队使用SetCheckOfArmy方法
	void Awake () {
        initComponent();
        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_TITLE_INFO_REQ, null);//发送请求事件

        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
        EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
        //EventManager.RegisterEvent(ObjectEvent.ARMY_SET_UP_COMP, this);
        updateRoleInfo();
	}

    private void initComponent()
    {
        roleNameLabel = transform.Find("top/labels/playerName").GetComponent<UILabel>();
        roleNameLabel2 = transform.Find("top/icon/roleName").GetComponent<UILabel>();
        roleIcon = transform.Find("top/icon/roleIcon").GetComponent<UISprite>();
        honorLevelLabel = transform.Find("top/labels/honorLevel").GetComponent<UILabel>();
        reputeNumLabel = transform.Find("top/labels/reputeNum").GetComponent<UILabel>();
        roleReputeSlider = transform.Find("top/Progress Bar").GetComponent<UISlider>();
        honorValue = transform.Find("top/labels/honorValue").GetComponent<UILabel>();

        viceNameLabel = transform.Find("right/vice/viceName").GetComponent<UILabel>();
        vicePhyleLabel = transform.Find("right/vice/vicePhyle").GetComponent<UILabel>();
        viceIcon = transform.Find("right/vice/icon/heroIcon").GetComponent<UISprite>();
        viceHeroIcon = transform.Find("right/vice/icon/heroIcon").gameObject;
        //UIEventListener.Get(viceHeroIcon).onClick += OnGameObjectClick;
        UIEventListener.Get(transform.Find("right/vice/icon").gameObject).onClick += OnGameObjectClick;

        producePerMinWoodLabel = transform.Find("right/res/wood/Label").GetComponent<UILabel>();
        producePerMinGoldLabel = transform.Find("right/res/gold/Label").GetComponent<UILabel>();
        producePerMinRockLabel = transform.Find("right/res/rock/Label").GetComponent<UILabel>();
        producePerMinCrystalLabel = transform.Find("right/res/crystal/Label").GetComponent<UILabel>();
        lastTimeLabel = transform.Find("right/res/countDownLabel").GetComponent<UILabel>();
        lastTimeCountDown = transform.Find("right/res/countDownLabel").GetComponent<CountDown>();
        lastTimeCountDown.PeriodIntervalSecond = DelayTime;
        lastTimeCountDown.periodCycleEvent += CountDownCycleEvent;

        produceResourceWoodLabel = transform.Find("right/collection/res/wood/Label").GetComponent<UILabel>();
        produceResourceGoldLabel = transform.Find("right/collection/res/gold/Label").GetComponent<UILabel>();
        produceResourceRockLabel = transform.Find("right/collection/res/rock/Label").GetComponent<UILabel>();
        produceResourceCrystalLabel = transform.Find("right/collection/res/crystal/Label").GetComponent<UILabel>();


        kinghtCloseBtn = transform.Find("kinghtCloseBtn").gameObject;
        UIEventListener.Get(kinghtCloseBtn).onClick += OnGameObjectClick;
        CollectionBtn = transform.Find("right/CollectionBtn").gameObject;
        UIEventListener.Get(CollectionBtn).onClick += OnGameObjectClick;
        UIEventListener.Get(transform.Find("right/BuyCostBtn").gameObject).onClick += OnGameObjectClick;

        honorPowerItem = transform.Find("left/honorPowerPanel/item").gameObject;
        honorPowerParent = transform.Find("left/honorPowerPanel/honorPowerList").gameObject;

        //kinghtBG = transform.FindChild("kinghtBG").gameObject;
        //UIEventListener.Get(kinghtBG).onClick += OnGameObjectClick;
    }

    private void OnGameObjectClick(GameObject go)
    {
        switch (go.name)
        {
            case "kinghtCloseBtn":
                GUIManager.Instance.RemoveUIView(UIConfig.KnightPanel);
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_guanbi);
                break;
            case "CollectionBtn":
                CollectionCost(0);
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhengshou);
                //int titleLimit = XMLManager.Titles.GetTitleInfo(RoleInfo.title).TitleLimit;
                //if (RoleInfo.woodCost + int.Parse(produceResourceWoodLabel.Text) > titleLimit || RoleInfo.rockCost + int.Parse(produceResourceRockLabel.Text) > titleLimit || RoleInfo.goldCost + int.Parse(produceResourceGoldLabel.Text) > titleLimit || RoleInfo.crystalCost + int.Parse(produceResourceCrystalLabel.Text) > titleLimit)
                //{
                //    if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) == null)
                //        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
                //    DialogBoxControl dControl = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                //    dControl.ShowButton(true);
                //    dControl.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, delegate
                //    {
                //        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_HARVEST_INFO_REQ, null);//发送请求事件
                //    });
                //    dControl.SetDialogBoxContent(UITextConfig.Instance.GetUIText("KnightTitleLimitError"));
                //}
                //else
                //{
                //    ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_HARVEST_INFO_REQ, null);//发送请求事件
                //}
                break;
            case "icon":
                GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("FunctionNotOpen"));
                //if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel) != null)
                //    GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpPanel);
                //GUIManager.Instance.AddUIView(UIConfig.ArmySetUpPanel);
                //ArmySetUpControl control = GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArmySetUpControl>();
                //control.UnitControl.SetCheckOfArmy(ArmySetUpUnitControl.CurrentCheckType.NEIZHENG);
                break;
            case "kinghtBG":
                GUIManager.Instance.SwapView(UIConfig.KnightPanel);
                break;
            case "BuyCostBtn"://强制增收按钮
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhengshou);
                CollectionCost(1);
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// 征收资源
    /// </summary>
    /// <param Name="flag">0--正常收取 1--强制收取</param>
    private void CollectionCost(byte flag)
    {
        HarvestInfoReq req = new HarvestInfoReq();
        req.setFlag(flag);
        int titleLimit1 = XMLManager.Titles.GetTitleInfo(RoleInfo.title).TitleLimit;
        if (RoleInfo.woodCost >= titleLimit1 && RoleInfo.rockCost >= titleLimit1 && RoleInfo.goldCost >= titleLimit1 && RoleInfo.crystalCost >= titleLimit1)
        {
            if (flag == 1)//如果是强制征收，并且资源全部达到上限，就不让强制征收。
            {
                GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("KnightErrorTips1"));
                return;
            }
        }
        if (RoleInfo.woodCost + int.Parse(produceResourceWoodLabel.text) > titleLimit1 || RoleInfo.rockCost + int.Parse(produceResourceRockLabel.text) > titleLimit1 || RoleInfo.goldCost + int.Parse(produceResourceGoldLabel.text) > titleLimit1 || RoleInfo.crystalCost + int.Parse(produceResourceCrystalLabel.text) > titleLimit1)
        {
            if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
            DialogBoxControl dControl = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            dControl.ShowButton(true);
            dControl.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, delegate
            {
                ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_HARVEST_INFO_REQ, req);//发送请求事件
            });
            dControl.SetDialogBoxContent(UITextConfig.Instance.GetUIText("KnightTitleLimitError"));
        }
        else
        {
            if(flag == 0)
                ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_HARVEST_INFO_REQ, req);//发送请求事件
            else if (flag == 1)//强制征收，提醒
            {
                if (GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) == null)
                    GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
                DialogBoxControl dControl = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                dControl.ShowButton(true);
                dControl.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, delegate
                {
                    ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_HARVEST_INFO_REQ, req);//发送请求事件
                });//XMLManager.baseInfo.GetBaseInfo().BuyCostHarvest
                //int diamondCost = (int)(Mathf.RoundToInt((Mathf.Pow(forceHarvestCount + 1f, 1.1f)) * 5) * 10);
                string error = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("KnightTipsBuyCostLabelTips1"), forceDiamondCost.ToString(), (producePerMinInfo.Gold * 60 * 24).ToString(), (producePerMinInfo.Wood * 60 * 24).ToString(), (producePerMinInfo.Rock * 60 * 24).ToString(), (producePerMinInfo.Crystal * 60 * 24).ToString());
                dControl.SetDialogBoxContent(error);
            }
        }
    }
    /// <summary>
    /// 倒计时处理事件
    /// </summary>
    private void CountDownCycleEvent()
    {
        string[] timeStr = lastTimeLabel.text.Split(':');//剩余时间
        if (timeStr.Length > 2)
        {
            int time = (DelayTimeHouse * 60 - (int.Parse(timeStr[0]) * 60 + int.Parse(timeStr[1])));//已过时间
            produceResourceWoodLabel.text = (int.Parse(producePerMinWoodLabel.text.Split('/')[0]) / 60 * time).ToString();
            produceResourceGoldLabel.text = (int.Parse(producePerMinGoldLabel.text.Split('/')[0]) / 60 * time).ToString();
            produceResourceRockLabel.text = (int.Parse(producePerMinRockLabel.text.Split('/')[0]) / 60 * time).ToString();
            produceResourceCrystalLabel.text = (int.Parse(producePerMinCrystalLabel.text.Split('/')[0]) / 60 * time).ToString();
            if (int.Parse(produceResourceWoodLabel.text) > 0 || int.Parse(produceResourceGoldLabel.text) > 0 || int.Parse(produceResourceRockLabel.text) > 0 || int.Parse(produceResourceCrystalLabel.text) > 0)
            {
                SetCollectionButton(true);
            }
            else
            {
                SetCollectionButton(false);
            }
        }
        else
        {
            SetCollectionButton(false);
        }
        //不发送刷新资源消息，改为客户端自己计算
        //ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_REFRESH_DYNAMICINFO_REQ, null);//发送请求事件
    }
    private void SetCollectionButton(bool b)
    {
        CollectionBtn.GetComponent<UIImageButton>().isEnabled = b;
    }
    /// <summary>
    /// 刷新界面
    /// </summary>
    private void updatePanel()
    {
        roleNameLabel.preserveUserText = true;
        roleNameLabel.MarkAsChanged();
        roleNameLabel.text = roleName;
        roleNameLabel2.preserveUserText = true;
        roleNameLabel2.MarkAsChanged();
        roleNameLabel2.text = roleName;
        Vector3 iconPosition = roleIcon.transform.localPosition;
        //if (roleSex == 0)
        //    roleIcon.spriteName = "photo_player_female";
        //else
        //    roleIcon.spriteName = "photo_player_male";
        CreateHeroXMLInfo heroInfo = XMLManager.CreateHero.GetHeroInfo(RoleInfo.castleStyle, RoleInfo.roleSex);
        if (heroInfo != null)
        {
            roleIcon.spriteName = heroInfo.HeadImage;
            roleIcon.gameObject.SetActive(true);
        }
        else
        {
            roleIcon.gameObject.SetActive(false);
        }
        roleIcon.MakePixelPerfect();
        roleIcon.transform.localPosition = iconPosition;
        //UITools.MoveGameObjectZ(transform.FindChild("top/icon/roleIcon").gameObject, -0.1f);
        transform.Find("top/icon/roleIcon").localPosition = new Vector3(0f, 0f, -0.1f);
        //TitlesInfo titlesInfo = XMLManager.Titles.GetTitleInfo(title);
        //honorLevelLabel.Text = titlesInfo.Name.Substring(5, titlesInfo.Name.Length - 5);
        honorLevelLabel.text = title.ToString();
        if (honorValue)
            honorValue.text = RoleInfo.honour.ToString();
        string power = XMLManager.Titles.GetTitleInfo(title).TypeDescribe1;
        string[] powerary = power.Split(';');
        //卸载已经存在的gameobje
        for (int idx = 0; idx < honorPowerParent.transform.childCount; idx++)
        { 
            NGUITools.Destroy(honorPowerParent.transform.GetChild(idx).gameObject);
        }
        for (int idx = 0; idx < powerary.Length; idx++)
        {
            GameObject child = NGUITools.AddChild(honorPowerParent, honorPowerItem);
            child.SetActive(true);
            child.GetComponent<UILabel>().enabled = true;
            child.GetComponent<UIDragPanelContents>().enabled = true;
            child.transform.localScale = new Vector3(14f, 14f, 1f);
            child.transform.localPosition = new Vector3(0f, idx * -53f, -0.2f);
            child.GetComponent<UILabel>().text = powerary[idx];
        }
    }
    /// <summary>
    /// 刷新动态资源的response
    /// </summary>
    /// <param Name="produceResource"></param>
    /// <param Name="lastTime"></param>
    /// <param Name="flag"></param>
    public void InitRefreshDynamicInfo(string produceResource, long lastTime)
    {
        Debug.Log("InitRefreshDynamicInfo========");
        produceResourceInfo = parseData(produceResource);
        if (produceResourceInfo != null)
        {
            produceResourceWoodLabel.text = produceResourceInfo.Wood.ToString();
            produceResourceGoldLabel.text = produceResourceInfo.Gold.ToString();
            produceResourceRockLabel.text = produceResourceInfo.Rock.ToString();
            produceResourceCrystalLabel.text = produceResourceInfo.Crystal.ToString();
        }
        this.lastTime = lastTime;
        lastTimeCountDown.StartCount((int)(lastTime / 1000), 60 - (int)(lastTime / 1000) % 60);
        if(produceResourceInfo.Wood > 0 || produceResourceInfo.Gold > 0 || produceResourceInfo.Rock > 0 || produceResourceInfo.Crystal > 0)
            CollectionBtn.GetComponent<UIImageButton>().isEnabled = true;
        else
            CollectionBtn.GetComponent<UIImageButton>().isEnabled = false;
    }
    /// <summary>
    /// 收获资源返回
    /// </summary>
    /// isForce  0--正常收取 1--强制收取
    /// <param Name="gold"></param>
    /// <param Name="wood"></param>
    /// <param Name="rock"></param>
    /// <param Name="crystal"></param>
    /// <param Name="restTime"></param>
    public void InitHarvestInfo(long gold, long wood, long rock, long crystal, long restTime, string materails, int diamond, int isForce)
    {
        if (isForce == 0)
        {
            produceResourceInfo = null;
            produceResourceWoodLabel.text = "0";
            produceResourceGoldLabel.text = "0";
            produceResourceRockLabel.text = "0";
            produceResourceCrystalLabel.text = "0";
            CollectionBtn.GetComponent<UIImageButton>().isEnabled = false;
            this.lastTime = restTime;
            lastTimeCountDown.StartCount((int)(lastTime / 1000), 60 - (int)(lastTime / 1000) % 60);
            if (!materails.Equals(""))
            {
                string[] mater = materails.Split(';');
                if (mater.Length > 3)
                {
                    producePerMinGoldLabel.text = mater[0];
                    producePerMinWoodLabel.text = mater[1];
                    producePerMinRockLabel.text = mater[2];
                    producePerMinCrystalLabel.text = mater[3];
                }
            }
        }
        
        RoleInfo.goldCost = gold;
        RoleInfo.woodCost = wood;
        RoleInfo.rockCost = rock;
        RoleInfo.crystalCost = crystal;
        RoleInfo.diamondNum = diamond;

        EventManager.PostEvent(ObjectEvent.ROLE_RES_CHANGE, null);
    }
    /// <summary>
    /// 初始化界面
    /// </summary>
    /// <param Name="viceName"></param>
    /// <param Name="viceHeroId"></param>
    /// <param Name="producePerMin">每分钟的产量：gold;wood;rock;crystal</param>
    /// <param Name="produceResource">可以征收的资源：gold;wood;rock;crystal</param>
    /// <param Name="lastTime">资源持续的流逝时间</param>
    /// <param Name="flag"></param>
    public void InitTitleInfo(string viceName, int viceHeroId, string producePerMin, string produceResource, long lastTime, int restExp, int forceDiamondCost)
    {
        this.forceDiamondCost = forceDiamondCost;
        this.viceName = viceName;
        this.viceId = viceHeroId;
        producePerMinInfo = parseData(producePerMin);
        producePerMinInfo.Gold /= 100;
        producePerMinInfo.Wood /= 100;
        producePerMinInfo.Rock /= 100;
        producePerMinInfo.Crystal /= 100;
        produceResourceInfo = parseData(produceResource);
        this.lastTime = lastTime;
        this.restExp = restExp;

        if (title + 1 > XMLManager.Titles.GetTitleLength())
            reputeNumLabel.text = honor + "/" + honor;
        else
            reputeNumLabel.text = this.restExp + "/" + XMLManager.Titles.GetTitleInfo(title).TitlesExp;
        //roleReputeSlider.sliderValue = (float)((float)this.restExp / (float)XMLManager.Titles.GetTitleInfo(title).TitlesExp);
        roleReputeSlider.sliderValue = (float)((float)this.restExp / (float)XMLManager.Titles.GetTitleInfo(title).TitlesExp);

        HeroCurInfo heroInfo = HeroListManager.GetHeroInfo(viceHeroId);
        if (heroInfo != null)
        {
            viceNameLabel.text = heroInfo.ColoredName;
            viceIcon.enabled = true;
            viceIcon.spriteName = heroInfo.HeadImage;
            //UITools.MoveGameObjectZ(viceHeroIcon, -0.1f);
        }
        else
        {
            viceIcon.enabled = false;
            viceNameLabel.text = "";
            //UITools.MoveGameObjectZ(viceHeroIcon, 1f);
        }
        if (XMLManager.HeroInfo.GetHeroInfoByNo(viceId) != null)
            vicePhyleLabel.text = XMLManager.HeroInfo.GetHeroInfoByNo(viceId).Race;
        else
            vicePhyleLabel.text = "";

        if (producePerMinInfo != null)
        {
            producePerMinWoodLabel.text = ((int)(producePerMinInfo.Wood * 60)).ToString() + "/" + UITextConfig.Instance.GetUIText("KnightMin");
            producePerMinGoldLabel.text = ((int)(producePerMinInfo.Gold * 60)).ToString() + "/" + UITextConfig.Instance.GetUIText("KnightMin");
            producePerMinRockLabel.text = ((int)(producePerMinInfo.Rock * 60)).ToString() + "/" + UITextConfig.Instance.GetUIText("KnightMin");
            producePerMinCrystalLabel.text = ((int)(producePerMinInfo.Crystal * 60)).ToString() + "/" + UITextConfig.Instance.GetUIText("KnightMin");
        }
        if (produceResourceInfo != null)
        {
            produceResourceWoodLabel.text = produceResourceInfo.Wood.ToString();
            produceResourceGoldLabel.text = produceResourceInfo.Gold.ToString();
            produceResourceRockLabel.text = produceResourceInfo.Rock.ToString();
            produceResourceCrystalLabel.text = produceResourceInfo.Crystal.ToString();
        }
        lastTimeCountDown.StartCount((int)(lastTime / 1000), 60 - (int)(lastTime / 1000) % 60);
        if (producePerMinInfo != null)
        {
            if (produceResourceInfo.Wood > 0 || produceResourceInfo.Gold > 0 || produceResourceInfo.Rock > 0 || produceResourceInfo.Crystal > 0)
            {
                SetCollectionButton(true);
            }
            else
            {
                SetCollectionButton(false);
            }
        }
    }


    private KnightResourceInfo parseData(string str)
    {
        KnightResourceInfo info = new KnightResourceInfo();
        string[] ary = str.Split(';');
        if (ary.Length < 4)
            return null;


        info.Gold = int.Parse(ary[0]);
        info.Wood = int.Parse(ary[1]);
        info.Rock = int.Parse(ary[2]);
        info.Crystal = int.Parse(ary[3]);
        return info;
    }
    /// <summary>
    /// 更新玩家信息并刷新界面
    /// </summary>
    private void updateRoleInfo()
    {
        roleName = RoleInfo.roleName;
        title = RoleInfo.title;
        honor = RoleInfo.honor;
        roleSex = RoleInfo.roleSex;
        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_TITLE_INFO_REQ, null);//发送请求事件
        //声望发生变化
        //reputeNumLabel.Text = this.honor + "/" + XMLManager.Titles.GetTitleInfo(title).TitlesExp;
        updatePanel();
    }

    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
        //EventManager.UnRegisterEvent(ObjectEvent.ARMY_SET_UP_COMP, this);
    }
    
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.ROLE_RES_CHANGE://玩家资源发生变化时
                updateRoleInfo();
                break;
            case ObjectEvent.ARMY_SET_UP_COMP://配兵发生变化时
                ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_TITLE_INFO_REQ, null);//发送请求事件
                break;
            default:
                break;
        }
    }
}
