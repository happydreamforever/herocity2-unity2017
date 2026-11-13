using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EmbattleControl : MonoBehaviour {
    private bool isShowAttackBtn = true;
    //public static EmbattleArmyInfo armyInfo = null;
    private EmbattleRecruitControl recruitControl;//最右边界面控制
    public EmbattleRecruitControl RecruitControl
    {
        get 
        {
            return recruitControl;
        }
    }
    private EmbattleFightArmyControl fightArmyControl;//中间防守进攻部队控制
    public EmbattleFightArmyControl FightArmyControl
    {
        get
        {
            return fightArmyControl;
        }
    }
	// Use this for initialization

    private static EmbattleControl mInstance;
    public static EmbattleControl instance
    {
        get
        {
            return mInstance;
        }
    }
    void Start()
    {
        if (mInstance == null)
        {
            mInstance = this;
        }
        recruitControl = gameObject.AddComponent<EmbattleRecruitControl>();
        fightArmyControl = gameObject.AddComponent<EmbattleFightArmyControl>();
        AddEventListenerOfChild(transform.Find("EmbattleBtn").gameObject);
        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_EMBATTLE_ARMYLAY_REQ, null);//发送请求事件
        UIEventListener.Get(transform.Find("EmbattleBgs/EmbattleBG").gameObject).onClick += OnSwapPanel;
	}
    private void OnSwapPanel(GameObject go)
    {
        GUIManager.Instance.SwapView(UIConfig.EmbattlePanel);
    }
    private Dictionary<string, EmbattleArmyInfo> embattleArmyInfo;
    public Dictionary<string, EmbattleArmyInfo> EmbattleArmyInfo
    {
        get
        {
            return embattleArmyInfo;
        }
    }
    public void initDate(int maxNum, Dictionary<string, int> armyId, string[] attackString = null)
    {
        embattleArmyInfo = new Dictionary<string, EmbattleArmyInfo>();
        List<EmbattleArmyInfo> list = new List<EmbattleArmyInfo>();

        foreach (string id in armyId.Keys)
        {
            ArmyInfo info = XMLManager.ArmyInfo.GetArmyById(int.Parse(id));

            EmbattleArmyInfo armyInfo = new EmbattleArmyInfo();
            int recNum = armyId[id];

            armyInfo.ArmyId = id;
            armyInfo.ArmyLeaderNum = info.LeaderNum;
            armyInfo.ArmyName = info.getName();
            armyInfo.ArmySpriteName = info.getFullImage();
            armyInfo.AttackArmyNum = 0;
            armyInfo.RecruitArmyNum = recNum;
            armyInfo.Index = 0;
            armyInfo.MaxArmyNum = recNum;
            embattleArmyInfo.Add(armyInfo.ArmyId, armyInfo);

            list.Add(armyInfo);
        }
        List<EmbattleArmyInfo> list2 = new List<EmbattleArmyInfo>();
        if (!(attackString == null) && !(attackString.Length < 1))
        {
            foreach (string attack in attackString)
            {
                string[] item = attack.Split(':');
                string armyId2 = item[0];
                int armyNum = int.Parse(item[1]);
                int index = (int.Parse(item[2]) - 1);
                int maxNum2 = int.Parse(item[3]);
                if (index >= 0)
                {
                    if (embattleArmyInfo.ContainsKey(armyId2))
                    {
                        embattleArmyInfo[armyId2].Index = index;
                        embattleArmyInfo[armyId2].MaxArmyNum = embattleArmyInfo[armyId2].MaxArmyNum + armyNum;
                        embattleArmyInfo[armyId2].AttackArmyNum = armyNum;
                    }
                    else
                    {
                        ArmyInfo infoArmyh = XMLManager.ArmyInfo.GetArmyById(int.Parse(armyId2));
                        EmbattleArmyInfo info = new EmbattleArmyInfo();
                        info.ArmyId = armyId2;
                        info.ArmyLeaderNum = infoArmyh.LeaderNum;
                        info.ArmyName = infoArmyh.getName();
                        info.ArmySpriteName = infoArmyh.getFullImage();
                        info.AttackArmyNum = armyNum;
                        info.MaxArmyNum = armyNum;
                        info.Index = index;
                        embattleArmyInfo.Add(armyId2, info);
                    }
                }
            }
        }
        InitRecruit(embattleArmyInfo);
        InitFightArmy(maxNum, embattleArmyInfo);
    }

    private void AddEventListenerOfChild(GameObject go)
    { 
        Transform t = go.transform;
        for (int idx = 0; idx < t.childCount; idx++)
        {
            UIEventListener.Get(t.GetChild(idx).gameObject).onClick += OnMouseClick;
        }
    }
    private void OnMouseClick(GameObject go)
    {
        switch (go.name)
        {
            case "AttackBtn"://中间按钮攻击部队
                isShowAttackBtn = true;
                UpdateAttackBtn();
                fightArmyControl.updateAttackArmy();
                break;
            case "ProtectBtn"://中间按钮防守部队
                isShowAttackBtn = false;
                UpdateAttackBtn();
                fightArmyControl.updateProtectArmy();
                break;
            case "ZhaoMuBtn"://左边按钮招募按钮
                break;
            case "PeiBingBtn"://右边界面  一键配兵按钮
                break;
            case "CloseBtn"://点击关闭按钮，发送事件
                //if (!fightArmyControl.GetAttackMessage().Equals(""))
                //{
                //    EmbattleArmyLayCompReq req = new EmbattleArmyLayCompReq();
                //    req.setFightType(1);
                //    req.setStrategyArmys(fightArmyControl.GetAttackMessage());
                //    req.setRoleArmys(recruitControl.GetArmyMessage());
                //    if (!fightArmyControl.GetAttackMessage().Equals("") || !recruitControl.GetArmyMessage().Equals(""))
                //    {
                //        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_EMBATTLE_ARMYLAYCOMP_REQ, req);//发送请求事件
                //    }
                //    Debug.Log(fightArmyControl.GetAttackMessage() + "           &&&&&&&&&&&&&7          " + recruitControl.GetArmyMessage());
                //}
                //if (GUISceneConfig.CURRENT_SCENE == UIConfig.GameCityScenes)
                //{
                //    CityControl cc = FindObjectOfType(typeof(CityControl)) as CityControl;
                //    cc.RemoveSubWin();
                //}
                GUIManager.Instance.RemoveUIView(UIConfig.EmbattlePanel);
                break;
            default:
                break;
        }
    }

    public void UpdateArmyDate()
    {
        foreach (EmbattleArmyInfo em in embattleArmyInfo.Values)
        {
            em.RecruitArmyNum = em.MaxArmyNum - em.AttackArmyNum;
        }
    }
    private void UpdateAttackBtn()
    {
        Transform attackTransform = transform.Find("EmbattleBtn/AttackBtn/Background");
        UISprite attackSprite = attackTransform.gameObject.GetComponent<UISprite>();
        Transform protectTransform = transform.Find("EmbattleBtn/ProtectBtn/Background");
        UISprite protectSprite = protectTransform.gameObject.GetComponent<UISprite>();

        Vector3 attackVec = new Vector3();
        Vector3 protectVec = new Vector3();
        if (isShowAttackBtn)
        {
            attackSprite.spriteName = "gaoliangBtn";
            protectSprite.spriteName = "heiseBtn";
            attackVec = new Vector3(98f, 31f, 1f);
            protectVec = new Vector3(90f, 22f, 1f);
        }
        else
        {
            attackSprite.spriteName = "heiseBtn";
            protectSprite.spriteName = "gaoliangBtn";
            protectVec = new Vector3(98f, 31f, 1f);
            attackVec = new Vector3(90f, 22f, 1f);
        }
        attackTransform.localScale = attackVec;
        protectTransform.localScale = protectVec;
    }
    //初始化中间界面
    public void InitFightArmy(int maxNum, Dictionary<string, EmbattleArmyInfo> embattleArmyInfo)
    {
        ShowLevingCommandNum(maxNum);
        fightArmyControl.Init(maxNum, embattleArmyInfo);
    }

    public void ShowLevingCommandNum(int num)
    {
        transform.Find("GovernmentalArmy/commandLabel").gameObject.GetComponent<UILabel>().text = num.ToString();
    }
    //初始化最右边界面
    public void InitRecruit(Dictionary<string, EmbattleArmyInfo> embattleArmyInfo)
    {
        recruitControl.Init(embattleArmyInfo);
    }
	// Update is called once per frame
	void Update () {
	
	}
}
