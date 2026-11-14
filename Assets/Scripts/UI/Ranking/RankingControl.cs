using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RankingControl : MonoBehaviour, EventManager.EventProcessInterface
{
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
    private GameObject gymParent;//竞技排行
    private GameObject titleWorldParent;//爵位世界排行
    private GameObject gymWorldParent;//竞技世界排行
    private Vector3 parentVec;

    private RankingData rankingData;
    private int rankingType = 1;//1是爵位排行  4是竞技排行

    private Vector3 panelVec;
    private UILabel myRankBtnLabel;
	// Use this for initialization
	void Awake () {
        panelVec = transform.Find("randkTitle").localPosition;
        myRankBtnLabel = transform.Find("rankingBtn/Label").GetComponent<UILabel>();
        initRoleLabel();
        initRoleShow();

        rankingData = new RankingData();
        EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
	}
    private bool isMyRank = false;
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
    private void showError(string errorStr)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
            GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText(errorStr));
    }
    private void OnBtnClick(GameObject go)
    {
        switch (go.name)
        {
            case "closeBtn"://关闭界面
                GUIManager.Instance.RemoveUIView(UIConfig.RankingPanel);
                break;
            case "rankbg":
                GUIManager.Instance.SwapView(UIConfig.RankingPanel);
                break;
            case "rankingBtn"://查看我的排行
                switch (rankingType)
                {
                    case 2:
                    case 1:
                        if (IsMyRank)
                        {
                            rankingType = 1;
                            gymParent.SetActive(false);
                            titleParent.SetActive(true);
                            titleWorldParent.SetActive(false);
                            gymWorldParent.SetActive(false);
                            IsMyRank = false;
                            SpringPanel.Begin(titleParent.transform.parent.gameObject, parentVec, 13f);
                        }
                        else
                        {
                            rankingType = 2;
                            if (rankingData.TitleWorldInfo != null)
                            {
                                upDataView();
                            }
                            else
                            {
                                ToptenzReq reqTT = new ToptenzReq();
                                reqTT.setType1(2);
                                Utility.SendNetPacket(MSGID_C2S.C2S_TOP_TENZ_REQ, reqTT);
                            }
                            IsMyRank = true;
                        }
                        break;
                    case 4:
                    case 3:
                        if (isMyRank)
                        {
                            gymParent.SetActive(true);
                            titleParent.SetActive(false);
                            titleWorldParent.SetActive(false);
                            gymWorldParent.SetActive(false);
                            IsMyRank = false;
                            rankingType = 3;
                            SpringPanel.Begin(gymParent.transform.parent.gameObject, parentVec, 13f);
                        }
                        else
                        {
                            rankingType = 4;
                            if (rankingData.GymWorldInfo != null)
                            {
                                upDataView();
                            }
                            else
                            {
                                ToptenzReq reqTT = new ToptenzReq();
                                reqTT.setType1(4);
                                Utility.SendNetPacket(MSGID_C2S.C2S_TOP_TENZ_REQ, reqTT);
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
    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }
    private void initRoleShow()
    {
        if (roleCapacity == null)
            initRoleLabel();
        roleName.preserveUserText = true;
        roleName.MarkAsChanged();
        roleName.text = RoleInfo.roleName;
        roleTitle.text = XMLManager.Titles.GetTitleInfo(RoleInfo.title).Name;
        if (RoleInfo.roleSex == 0)
            roleIcon.spriteName = "photo_player_female";
        else
            roleIcon.spriteName = "photo_player_male";
    }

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
        parentVec = new Vector3(gymParent.transform.parent.localPosition.x, gymParent.transform.parent.localPosition.y, gymParent.transform.parent.localPosition.z);


        UIEventListener.Get(transform.Find("bgs/rankbg").gameObject).onClick += OnBtnClick;
    }

   
   
    public void SetRankingData(int type, RankingInfo info)
    {
        if (rankingData == null)
            rankingData = new RankingData();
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
        upDataView();
    }
    private void upDataView()
    {
        if (rankingData == null)
            return;
        int minRanking = 1;
        RankingInfo info = null;
        GameObject parent = null;
        gymParent.SetActive(false);
        titleParent.SetActive(false);
        titleWorldParent.SetActive(false);
        gymWorldParent.SetActive(false);
        switch (rankingType)
        { 
            case 1:
                IsMyRank = false;
                info = rankingData.TitleInfo;
                //更新人物信息
                if (info.MyRank <= 0)
                    roleRank.text = UITextConfig.Instance.GetUIText("RankingRankingNotAtRank");
                else
                    roleRank.text = info.MyRank.ToString();
                roleCapacity.text = info.MyFight.ToString();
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
                if (titleParent.transform.childCount > 0)
                {
                    titleParent.SetActive(true);
                    SpringPanel.Begin(titleParent.transform.parent.gameObject, parentVec, 13f);
                    return;
                }
                parent = titleParent;
                break;
            case 2:
                info = rankingData.TitleWorldInfo;
                parent = titleWorldParent;
                minRanking = info.MyRank;
                if (titleWorldParent.transform.childCount > 0)
                {
                    titleWorldParent.SetActive(true);
                    if (info.MyRank > 0)
                        SpringPanel.Begin(parent.transform.parent.gameObject, calculatePos(info.MyRankIndex, info.MyList.Count), 13f);
                    else
                        showError("RankError");
                    return;
                }
                break;
            case 3:
                IsMyRank = false;
                info = rankingData.GymInfo;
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
                //更新人物信息
                if (info.MyRank <= 0)
                    roleRank.text = UITextConfig.Instance.GetUIText("RankingRankingNotAtRank");
                else
                    roleRank.text = info.MyRank.ToString();
                roleCapacity.text = info.MyFight.ToString();
                roleUnion.text = info.MyLeague.ToString();
                if (gymParent.transform.childCount > 0)
                {
                    gymParent.SetActive(true);
                    SpringPanel.Begin(gymParent.transform.parent.gameObject, parentVec, 13f);
                    return;
                }
                parent = gymParent;
                break;
            case 4:
                info = rankingData.GymWorldInfo;
                parent = gymWorldParent;
                minRanking = info.MyRank;
                if (gymWorldParent.transform.childCount > 0)
                {
                    gymWorldParent.SetActive(true);
                    if(info.MyRank > 0)
                        SpringPanel.Begin(parent.transform.parent.gameObject, calculatePos(info.MyRankIndex, info.MyList.Count), 13f);
                    else
                        showError("RankError");
                    return;
                }
                break;
            default:
                return;
        }

        if (info == null || parent == null || rankingItem == null)
            return;
        parent.SetActive(true);
        //parent.transform.parent.localPosition = parentVec;
        //SpringPanel.Begin(parent.transform.gameObject, parentVec, 13f);
        int tempY = 0;
        UIDraggablePanel dragg = parent.GetComponent<UIDraggablePanel>();
        foreach (RoleTitleInfo title in info.MyList)
        {
            if (minRanking > title.getIndex())
                minRanking = title.getIndex();//获得最小的排行
            GameObject child = NGUITools.AddChild(parent, rankingItem);
            child.SetActive(true);
            child.GetComponent<UIDragPanelContents>().draggablePanel = dragg;
            Transform childT = child.transform;
            childT.localPosition = new Vector3(0, tempY * -93, -0.1f);
            if (title.getSex() == 0)
                childT.Find("icon/roleIcon").GetComponent<UISprite>().spriteName = "photo_player_female";
            else
                childT.Find("icon/roleIcon").GetComponent<UISprite>().spriteName = "photo_player_male";

            childT.Find("labels/roleCapacity").GetComponent<UILabel>().text = title.getFightValue().ToString();
            childT.Find("labels/roleName").GetComponent<UILabel>().preserveUserText = true;
            childT.Find("labels/roleName").GetComponent<UILabel>().MarkAsChanged();
            childT.Find("labels/roleName").GetComponent<UILabel>().text = title.getName();
            if(XMLManager.Titles.GetTitleInfo(title.getTitle()) != null)
                childT.Find("labels/roleTitle").GetComponent<UILabel>().text = XMLManager.Titles.GetTitleInfo(title.getTitle()).Name;
            childT.Find("labels/roleUnion").GetComponent<UILabel>().text = title.getLeague();

            UISprite us = childT.Find("icon/up").GetComponent<UISprite>();
            if (title.getTendency() == 0)
            {
                us.spriteName = "hero_paihangbang_13";
            }
            else if (title.getTendency() == 1)
            {
                us.spriteName = "hero_paihangbang_08";
            }
            else
            {
                us.spriteName = "hero_paihangbang_10";
            }
            us.MakePixelPerfect();
            UISprite usBG = childT.Find("bg/Sprite").GetComponent<UISprite>();
            switch (title.getIndex())
            { 
                case 1:
                    usBG.spriteName = "hero_paihangbang_07";
                    break;
                case 2:
                    usBG.spriteName = "hero_paihangbang_01";
                    break;
                case 3:
                    usBG.spriteName = "hero_paihangbang_03";
                    break;
                default:
                    usBG.spriteName = "hero_paihangbang_05";
                    break;
            }
            if (info != null && info.MyRank == title.getIndex())
            { 
                //如果是玩家自己，则修改字体颜色
                childT.Find("labels/roleCapacity").GetComponent<UILabel>().color = Color.green;
                childT.Find("labels/roleName").GetComponent<UILabel>().color = Color.green;
                childT.Find("labels/roleTitle").GetComponent<UILabel>().color = Color.green;
                childT.Find("labels/roleUnion").GetComponent<UILabel>().color = Color.green;
                childT.Find("bg/lightbg").gameObject.SetActive(true);
            }
            
            if (title.getIndex() > 0)
            {
                GameObject numPrefab = childT.Find("place/numItem").gameObject;
                numPrefab.SetActive(false);
                GameObject numParent = childT.Find("place/num").gameObject;
                while (numParent.transform.childCount > 0)
                {
                    NGUITools.Destroy(numParent.transform.GetChild(0));
                }
                string num = title.getIndex().ToString();
                for (int idx = 0; idx < num.Length; idx++)
                {
                    char s = num[idx];
                    GameObject numChild = NGUITools.AddChild(numParent, numPrefab);
                    numChild.SetActive(true);
                    numChild.transform.localScale = new Vector3(26f, 30f, 0f);
                    numChild.transform.localPosition = new Vector3(13f * idx, 0f, 0f);
                    numChild.GetComponent<UISprite>().spriteName = "hero_shuxingui_number" + s;
                }
                Transform t = numParent.transform;
                if(num.Length > 1)
                {
                    t.localPosition = new Vector3(t.localPosition.x - 13 * ((num.Length - 1f) / 2f), t.localPosition.y, t.localPosition.z); 
                }
            }
            tempY++;
        }

        if (rankingType == 2 || rankingType == 4)
        {
            if(info.MyRank > 0)
                SpringPanel.Begin(parent.transform.parent.gameObject, calculatePos(info.MyRank - minRanking, info.MyList.Count), 13f);
            else
                showError("RankError");
            info.MyRankIndex = info.MyRank - minRanking;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="idx"></param>
    /// <returns></returns>
    private Vector3 calculatePos(int idx, int maxCount)
    {
        Vector3 pos = panelVec;
        //if (idx > 3 && idx < rankingData.TitleInfo.Count - 3)
        //{
        //    pos.y += (idx - 3) * 93;
        //}
        //else if (idx >= rankingData.TitleInfo.Count - 3)
        //{
        //    pos.y += (rankingData.TitleInfo.Count - 5) * 93;
        //}
        if (idx > 2 && idx < maxCount - 2)
        {
            pos.y += (idx - 2) * 93;
        }
        else if (idx >= maxCount - 3)
        {
            pos.y += (maxCount - 5) * 93;
        }
        //if (idx <= 0)//if((idx - 1) <= 0)
            //pos.y = (maxCount - 2) * 93;
        return pos;
    }
    private void StateChange(bool isActive)
    {
        if (checkGameObject == null)
            return;
        IsMyRank = false;
        //titleParent.SetActive(false);
        //titleWorldParent.SetActive(false);
        //gymParent.SetActive(false);
        //gymWorldParent.SetActive(false);
        for (int idx = 0; idx < checkGameObject.transform.childCount; idx++)
        {
            GameObject child = checkGameObject.transform.GetChild(idx).gameObject;
            UICheckbox box = child.GetComponent<UICheckbox>();
            if (box.isChecked)
            {
                switch (child.name)
                {
                    case "jingjibox"://竞技排行
                        if (rankingType != 3)
                        {
                            rankingType = 3;
                            if (rankingData.GymInfo != null)
                            {
                                upDataView();
                            }
                            else
                            {
                                titleParent.SetActive(false);
                                titleWorldParent.SetActive(false);
                                gymParent.SetActive(false);
                                gymWorldParent.SetActive(false);
                                ToptenzReq reqTT = new ToptenzReq();
                                reqTT.setType1(3);
                                Utility.SendNetPacket(MSGID_C2S.C2S_TOP_TENZ_REQ, reqTT);
                            }
                        }
                        break;
                    case "jueweibox"://爵位排行
                        if (rankingType != 1)
                        {
                            rankingType = 1;
                            if (rankingData.TitleInfo != null)
                            {
                                upDataView();
                            }
                            else
                            {
                                titleParent.SetActive(false);
                                titleWorldParent.SetActive(false);
                                gymParent.SetActive(false);
                                gymWorldParent.SetActive(false);
                                ToptenzReq reqTT = new ToptenzReq();
                                reqTT.setType1(1);
                                Utility.SendNetPacket(MSGID_C2S.C2S_TOP_TENZ_REQ, reqTT);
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
}
