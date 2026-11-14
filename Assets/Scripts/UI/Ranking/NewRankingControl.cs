using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class NewRankingControl : MonoBehaviour, EventManager.EventProcessInterface
{
    public const int RANK_SHOW_NUM = 10;
    public const float RANK_WIDTH = -93;
    private UILabel roleCapacity;//战斗力
    private UILabel roleName;//玩家姓名
    private UILabel roleRank;//玩家排行
    private UILabel roleUnion;//玩家工会
    private UILabel roleTitle;//玩家爵位
    private UISprite tendency;//玩家是否上升

    private UISprite roleIcon;

    private GameObject checkGameObject;
    private GameObject closeBtn;
    private GameObject rankingBtn;

    private GameObject rankingItem;//排行prefab

    private GameObject titleParent;//爵位排行
    private NewRankingItemControl titleDragControl;//爵位位置记录

    private GameObject gymParent;//竞技排行
    private NewRankingItemControl gymDragControl;//竞技位置记录

    private GameObject titleWorldParent;//爵位世界排行
    private NewRankingItemControl titleWorldDragControl;//爵位世界位置记录

    private GameObject gymWorldParent;//竞技世界排行
    private NewRankingItemControl gymWorldDragControl;//竞技世界位置记录

    private Vector3 parentVec;//界面的初始位置，四个界面都一样。

    private RankingData rankingData;
    private int rankingType = 1;//1是爵位排行 2是爵位自己排行 3是竞技排行 4是竞技自己排行

    private Vector3 panelVec;
    private UILabel myRankBtnLabel;
    private bool isMyRank = false;
    /// <summary>
    /// 是否是查看自己排名，并且更换内容
    /// </summary>
    public bool IsMyRank
    {
        get { return this.isMyRank; }
        set
        {
            this.isMyRank = value;
            if (isMyRank)
            {
                myRankBtnLabel.text = UITextConfig.Instance.GetUIText("RankingRankingWroldTextBtn");
            }
            else
            {
                myRankBtnLabel.text = UITextConfig.Instance.GetUIText("RankingRankingTextBtn");
            }
        }
    }
    void Awake()
    {
        panelVec = transform.Find("randkTitle").localPosition;
        myRankBtnLabel = transform.Find("rankingBtn/Label").GetComponent<UILabel>();
        initRoleLabel();
        initRoleShow();

        rankingData = new RankingData();
        EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }
    /// <summary>
    /// 显示错误信息
    /// </summary>
    /// <param name="errorStr"></param>
    private void showError(string errorStr)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
            GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText(errorStr));
    }
    private void SpringRank(int type, bool isDown, bool isUp)
    {//-202.2292
        switch (type)
        { 
            case 1:
                SpringPanel.Begin(titleParent.transform.parent.gameObject, parentVec, 13f);
                break;
            case 2:
                if (isDown)
                {
                    SpringPanel.Begin(titleWorldParent.transform.parent.gameObject, new Vector3(96.48f, -17f, 0f), 13f);
                }
                else
                {
                    SpringPanel.Begin(titleWorldParent.transform.parent.gameObject, new Vector3(96.48f, -202f, 0f), 13f);
                }
                break;
            case 3:
                SpringPanel.Begin(gymParent.transform.parent.gameObject, parentVec, 13f);
                break;
            case 4:
                if (isDown)
                {
                    SpringPanel.Begin(gymWorldParent.transform.parent.gameObject, new Vector3(96.48f, -17f, 0f), 13f);
                }
                else
                {
                    SpringPanel.Begin(gymWorldParent.transform.parent.gameObject, new Vector3(96.48f, -202f, 0f), 13f);
                }
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// 点击按钮事件
    /// </summary>
    /// <param name="go"></param>
    private void OnBtnClick(GameObject go)
    {
        if (go.name != "closeBtn")
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        }
        switch (go.name)
        {
            case "closeBtn"://关闭界面
                GUIManager.Instance.RemoveUIView(UIConfig.RankingPanel);
                break;
            case "rankbg":
                GUIManager.Instance.SwapView(UIConfig.RankingPanel);
                break;
            case "rankingBtn"://查看我的排行
                //HidePanel();
                switch (rankingType)
                {
                    case 2:
                    case 1:
                        if (IsMyRank)
                        {
                            rankingType = 1;
                            ShowPanel(1, rankingData.TitleInfo);
                            //titleParent.SetActive(true);
                            IsMyRank = false;
                            //SpringRank(1);
                        }
                        else
                        {
                            rankingType = 2;
                            if (rankingData.TitleWorldInfo != null)
                            {
                                ShowPanel(2, rankingData.TitleWorldInfo);
                                //titleWorldParent.SetActive(true);
                                //SpringRank(2);
                            }
                            else
                            {
                                SendMessage(2);
                            }
                            IsMyRank = true;
                        }
                        break;
                    case 4:
                    case 3:
                        if (isMyRank)
                        {
                            //gymParent.SetActive(true);
                            IsMyRank = false;
                            rankingType = 3;
                            //SpringRank(3);
                            ShowPanel(3, rankingData.GymInfo);
                        }
                        else
                        {
                            rankingType = 4;
                            if (rankingData.GymWorldInfo != null)
                            {
                                //gymWorldParent.SetActive(true);
                                //SpringRank(4);
                                ShowPanel(4, rankingData.GymWorldInfo);
                            }
                            else
                            {
                                SendMessage(4);
                            }
                            IsMyRank = true;
                        }
                        break;
                    default:
                        return;
                }
                break;
            default:
                break;
        }
    }
    private void ShowPanel(int type, RankingInfo info)
    {
        HidePanel();
        UpdataLeftView(info);
        if (info == null || info.Count <= 0)
            return;
        if (info.MyRank < 0)
        {
            showError("RankError");
            return;
        }
        switch (type)
        {
            case 1:
                titleParent.SetActive(true);
                StartCoroutine(WaitAndNextFrame(delegate
                {
                    titleDragControl.SetData(info.MyRank, info.MyList, true);
                }));
                //SpringPanel.Begin(titleParent.transform.parent.gameObject, parentVec, 13f);
                break;
            case 2:
                titleWorldParent.SetActive(true);
                StartCoroutine(WaitAndNextFrame(delegate
                {
                    titleWorldDragControl.SetData(info.MyRank, info.MyList, false);
                }));
                //SpringPanel.Begin(titleWorldParent.transform.parent.gameObject, new Vector3(96.48f, -17f, 0f), 13f);
                break;
            case 3:
                gymParent.SetActive(true);
                StartCoroutine(WaitAndNextFrame(delegate
                {
                    gymDragControl.SetData(info.MyRank, info.MyList, true);
                }));
                //SpringPanel.Begin(gymParent.transform.parent.gameObject, parentVec, 13f);
                break;
            case 4:
                gymWorldParent.SetActive(true);
                StartCoroutine(WaitAndNextFrame(delegate
                {
                    gymWorldDragControl.SetData(info.MyRank, info.MyList, false);
                }));
                //SpringPanel.Begin(gymWorldParent.transform.parent.gameObject, new Vector3(96.48f, -17f, 0f), 13f);
                break;
            default:
                break;
        }
        int idx = CheckMyIndex(info);
        if ((type == 2 || type == 4) && idx < 3)
        {
            Vector3 tmp = new Vector3(parentVec.x, parentVec.y + RANK_WIDTH * (idx), parentVec.z);
            switch (type)
            { 
                case 2:
                    SpringPanel.Begin(titleWorldParent.transform.parent.gameObject, tmp, 13f);
                    break;
                case 4:
                    SpringPanel.Begin(gymWorldParent.transform.parent.gameObject, tmp, 13f);
                    break;
                default:
                    break;
            }
        }
        else
        {
            SpringRank(type, (idx < info.MyList.Count - 2), idx < 3);
        }
    }
    private IEnumerator WaitAndNextFrame(Action a)
    {
        yield return new WaitForEndOfFrame();
        a();
    }
    /// <summary>
    /// 服务器传过来申请消息，更新界面信息
    /// </summary>
    /// <param name="type"></param>
    /// <param name="info"></param>
    public void SetRankingData(int type, RankingInfo info)
    {
        if (rankingData == null)
            rankingData = new RankingData();
        int myIndex = CheckMyIndex(info);
        //if ((myIndex == -1) && (type == 2 || type == 4))
        //    return;
        switch (type)
        {
            case 1:
                rankingType = 1;
                rankingData.TitleInfo = info;
                break;
            case 2:
                rankingType = 2;
                rankingData.TitleWorldInfo = info;
                break;
            case 3:
                rankingType = 3;
                rankingData.GymInfo = info;
                break;
            case 4:
                rankingType = 4;
                rankingData.GymWorldInfo = info;
                break;
            default:
                return;
        }
        ShowPanel(type, info);
        //UpdataLeftView(info);//更新左边玩家排名，等等信息
    }
    private int CheckMyIndex(RankingInfo info)
    {
        int idx = -1;
        for (int i = 0; i < info.MyList.Count; i++)
        {
            if (info.MyRank == info.MyList[i].getIndex())
            {
                idx = i;
            }
        }
        return idx;
    }
    /// <summary>
    /// 人物信息发生变化，更新人物信息
    /// </summary>
    /// <param name="evt"></param>
    /// <param name="param"></param>
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.ROLE_RES_CHANGE:
                initRoleShow();
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// 初始化人物姓名，角色头像等信息
    /// </summary>
    private void initRoleShow()
    {
        if (roleCapacity == null)
            initRoleLabel();
        roleName.preserveUserText = true;
        roleName.MarkAsChanged();
        roleName.text = RoleInfo.roleName;
        roleTitle.text = XMLManager.Titles.GetTitleInfo(RoleInfo.title).Name;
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
        roleIcon.transform.localPosition = new Vector3(roleIcon.transform.localPosition.x, roleIcon.transform.localPosition.y, -0.1f);
    }
    /// <summary>
    /// 更新界面左边是否上升，玩家排名等信息
    /// </summary>
    /// <param name="info"></param>
    private void UpdataLeftView(RankingInfo info)
    {
        if (info == null)
            return;
        if (info.MyRank <= 0)
            roleRank.text = UITextConfig.Instance.GetUIText("RankingRankingNotAtRank");
        else
            roleRank.text = info.MyRank.ToString();
        roleCapacity.text = info.MyFight.ToString();
        //roleUnion.text = info.MyLeague.ToString();
        if (info.MyLeague.ToString() == null || info.MyLeague.ToString().Equals(""))
            roleUnion.text = UITextConfig.Instance.GetUIText("HeroNull");
        else
            roleUnion.text = info.MyLeague.ToString();
        if (info.MyTendency == 0)
        {
            tendency.spriteName = "hero_paihangbang_13";
        }
        else if (info.MyTendency == 1)
        {
            tendency.spriteName = "hero_paihangbang_08";
        }
        else
        {
            tendency.spriteName = "hero_paihangbang_10";
        }
        tendency.MakePixelPerfect();
        tendency.transform.localPosition = new Vector3(tendency.transform.localPosition.x, tendency.transform.localPosition.y, -0.6f);
    }
    private void HidePanel()
    {
        titleDragControl.DestoryChild();
        titleWorldDragControl.DestoryChild();
        gymDragControl.DestoryChild();
        gymWorldDragControl.DestoryChild();

        gymParent.SetActive(false);
        titleParent.SetActive(false);
        titleWorldParent.SetActive(false);
        gymWorldParent.SetActive(false);
    }
    /// <summary>
    /// 切换table页
    /// </summary>
    /// <param name="isActive"></param>
    private void StateChange(bool isActive)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        if (checkGameObject == null)
            return;
        IsMyRank = false;
        //HidePanel();
        for (int idx = 0; idx < checkGameObject.transform.childCount; idx++)
        {
            GameObject child = checkGameObject.transform.GetChild(idx).gameObject;
            UICheckbox box = child.GetComponent<UICheckbox>();
            if (box.isChecked)
            {
                switch (child.name)
                {
                    case "jingjibox"://
                        if (rankingType != 3)
                        {
                            HidePanel();
                            rankingType = 3;
                            if (rankingData.GymInfo != null)
                            {
                                //gymParent.SetActive(true);
                                //SpringRank(3);
                                ShowPanel(3, rankingData.GymInfo);
                            }
                            else
                            {
                                SendMessage(3);
                            }
                        }
                        break;
                    case "jueweibox"://爵位排行
                        if (rankingType != 1)
                        {
                            HidePanel();
                            rankingType = 1;
                            if (rankingData.TitleInfo != null)
                            {
                                //titleParent.SetActive(true);
                                //SpringRank(1);
                                ShowPanel(1, rankingData.TitleInfo);
                            }
                            else
                            {
                                SendMessage(1);
                            }
                        }
                        break;
                    default:
                        Debug.LogError("army set up check is not find this type:" + child.name);
                        break;
                }
            }
        }
    }
    /// <summary>
    /// 初始化界面
    /// </summary>
    private void initRoleLabel()
    {
        if (roleCapacity != null)
            return;
        roleCapacity = transform.Find("roleInfo/roleCapacity").GetComponent<UILabel>();
        roleName = transform.Find("roleInfo/roleName").GetComponent<UILabel>();
        roleRank = transform.Find("roleInfo/roleRank").GetComponent<UILabel>();
        roleUnion = transform.Find("roleInfo/roleUnion").GetComponent<UILabel>();
        roleTitle = transform.Find("roleInfo/roleTitle").GetComponent<UILabel>();
        tendency = transform.Find("roleInfo/roleIcon/up").GetComponent<UISprite>();

        roleIcon = transform.Find("roleInfo/roleIcon/icon").GetComponent<UISprite>();

        checkGameObject = transform.Find("Checks").gameObject;
        for (int idx = 0; idx < checkGameObject.transform.childCount; idx++)
        {
            UICheckbox box = checkGameObject.transform.GetChild(idx).gameObject.GetComponent<UICheckbox>();
            box.onStateChange += StateChange;
        }
        closeBtn = transform.Find("closeBtn").gameObject;
        UIEventListener.Get(closeBtn).onClick += OnBtnClick;

        rankingBtn = transform.Find("rankingBtn").gameObject;
        UIEventListener.Get(rankingBtn).onClick += OnBtnClick;


        rankingItem = transform.Find("item").gameObject;
        titleParent = transform.Find("randkTitle/title").gameObject;
        gymParent = transform.Find("randkGym/gym").gameObject;

        titleWorldParent = transform.Find("randkTitle/titleWorld").gameObject;
        gymWorldParent = transform.Find("randkGym/gymWorld").gameObject;

        titleDragControl = titleParent.GetComponent<NewRankingItemControl>();
        titleWorldDragControl = titleWorldParent.GetComponent<NewRankingItemControl>();
        gymDragControl = gymParent.GetComponent<NewRankingItemControl>();
        gymWorldDragControl = gymWorldParent.GetComponent<NewRankingItemControl>();


        parentVec = new Vector3(gymParent.transform.parent.localPosition.x, gymParent.transform.parent.localPosition.y, gymParent.transform.parent.localPosition.z);


        //UIEventListener.Get(transform.FindChild("bgs/rankbg").gameObject).onClick += OnBtnClick;
    }
    /// <summary>
    /// 发送申请排行榜消息
    /// </summary>
    /// <param name="idx"></param>
    private void SendMessage(int idx)
    {
        ToptenzReq req = new ToptenzReq();
        req.setType1(idx);
        Utility.SendNetPacket(MSGID_C2S.C2S_TOP_TENZ_REQ, req);
    }
    /// <summary>
    /// 关闭界面注销事件
    /// </summary>
    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }
}
