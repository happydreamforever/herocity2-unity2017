using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArmySetUpControl : MonoBehaviour, EventManager.EventProcessInterface
{
    public const string HeroDragUnit = "hero_drag_unit_event";
    public const string HeroDragList = "hero_drag_list_event";
    public const string ArmyDragUnit = "army_drag_unit_event";
    public const string ArmyDragList = "army_drag_list_event";

    public const float DragWaitTime = 0.1f;
    public static bool IsDragStart = false;
    public static bool GameObjectIsDrag = false;

    private static ArmySetUpControl control;
    public static ArmySetUpControl Instance
    {
        get
        {
            return control;
        }
    }
    private ArmySetUpUnitControl unitControl;//配兵界面控制
    public ArmySetUpUnitControl UnitControl
    {
        get
        {
            return unitControl;
        }
    }
    private Dictionary<string, ArmySetUpUnitInfo> unitInfo;//配兵界面数据
    public Dictionary<string, ArmySetUpUnitInfo> UnitInfo
    {
        get
        {
            return unitInfo;
        }
        set
        {
            unitInfo = value;
        }
    }


    private ArmySetUpArmyListControl armyListControl;//部队界面控制
    public ArmySetUpArmyListControl ArmyListControl
    {
        get
        {
            return armyListControl;
        }
    }
    private Dictionary<string, ArmySetUpUnitArmyInfo> armyListInfo;//部队界面数据
    public Dictionary<string, ArmySetUpUnitArmyInfo> ArmyListInfo
    {
        get
        {
            return armyListInfo;
        }
        set
        {
            armyListInfo = value;
        }
    }


    private ArmySetUpHeroListControl heroListControl;//英雄界面控制
    public ArmySetUpHeroListControl HeroListControl
    {
        get
        {
            return heroListControl;
        }
    }
    private Dictionary<string, ArmySetUpUnitHeroInfo> heroListInfo;//英雄界面数据
    public Dictionary<string, ArmySetUpUnitHeroInfo> HeroListInfo
    {
        get
        {
            return heroListInfo;
        }
    }


    //private GameObject teamArmyPrefab;
    //private GameObject teamArmyParent;

    private GameObject armyTotalFight;
	// Use this for initialization
	void Awake () {
        GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);

        ArmySetUpControl.IsDragStart = false;
        ArmySetUpControl.GameObjectIsDrag = false;
        control = this;
        armyTotalFight = transform.Find("titalFight/fightNum").gameObject;
        //teamArmyPrefab = transform.FindChild("lianxiePanel/lianxieItem").gameObject;
        //teamArmyParent = transform.FindChild("lianxiePanel/items").gameObject;
        AddEventListener();
        AddControl();
        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_EMBATTLE_ARMYLAY_REQ, null);//发送请求事件
	}

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.TAVERN_HERO_COMP:
                ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_EMBATTLE_ARMYLAY_REQ, null);//发送请求事件
                break;
            default:
                break;
        }
    }

    private void onClosePanel(GameObject go)
    {
        SendMessage();
        closePanel();
    }
    private void SendMessage()
    {
        ArmySetUpControl.IsDragStart = false;
        ArmySetUpControl.GameObjectIsDrag = false;
        if (unitInfo == null || !unitInfo.ContainsKey("zhuliBuDuibox") || !unitInfo.ContainsKey("shouchengbox") || !unitInfo.ContainsKey("neizhengbox"))
            return;
        string majorArmy = unAnalyse(unitInfo["zhuliBuDuibox"]);
        string defenseArmy = unAnalyse(unitInfo["shouchengbox"]);
        string innerArmy = unAnalyse(unitInfo["neizhengbox"]);
        bool boolArmy = transform.Find("autoArmyNum/Checkbox").GetComponent<UICheckbox>().isChecked;
        //如果不拖动也会向服务器请求数据，原因是：因为服务器传过来的英雄数据的第二个NUM不是1而是1000
        if (tempDefenseArmy == defenseArmy && tempInnerArmy == innerArmy && tempMajorArmy == majorArmy && tempAutoFlag == boolArmy)
        {
            tempDefenseArmy = "";
            tempInnerArmy = "";
            tempMajorArmy = "";
            closePanel();
            return;
        }
        EmbattleArmyLayCompReq req = new EmbattleArmyLayCompReq();
        req.setMajorArmy(majorArmy);
        req.setDefenseArmy(defenseArmy);
        req.setInnerArmy(innerArmy);
        int temp = boolArmy ? 1 : 0;
        req.setAutoFlag(temp);
        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_EMBATTLE_ARMYLAYCOMP_REQ, req);//发送请求事件
    }
    private void closePanel()
    {
        GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpPanel);
        GUIManager.Instance.RemoveUIView(UIConfig.CurosrIconPanel);
        if(GUIManager.Instance.GetUIView(UIConfig.ArmySetUpRecruitPanel) != null)
            GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpRecruitPanel);
    }
    private string unAnalyse(ArmySetUpUnitInfo info)
    {
        string temp = "";
        if (info == null)
            return "";
        if (info.HeroInfo != null)
        {
            ArmySetUpUnitHeroInfo hero = info.HeroInfo;
            temp += hero.HeroId + ":1:0;";
        }
        
        if (info.ArmyList != null && info.ArmyList.Count > 0)
        {
            List<ArmySetUpUnitArmyInfo> army = info.ArmyList;
            foreach (ArmySetUpUnitArmyInfo item in army)
            {
                temp += item.ArmyId + ":" + item.ArmyNum + ":" + item.ArmyPos + ";";
            }
        }
        if (temp.Equals(""))
            return "";
        temp = temp.Substring(0, temp.Length - 1);
        return temp;
    }

    public void UpDatePanel()
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            CurosrIconControl control = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
            control.CurosrIconType = "";
        }
        unitControl.UpdateUnit();
        armyListControl.UpdateArmyList();
        heroListControl.UpdateHeroList();

        if (unitInfo != null && unitInfo.ContainsKey(unitControl.CurrentStringType))
        {
            ArmySetUpUnitInfo info = unitInfo[unitControl.CurrentStringType];
            if (info != null && info.ArmyList != null)
            {
                List<ArmySetUpUnitArmyInfo> army = info.ArmyList;
                int totalfight = 0;
                foreach (ArmySetUpUnitArmyInfo item in army)
                {
                    totalfight += item.ArmyNum;
                }
                if (info.HeroInfo != null)
                {
                    totalfight += info.HeroInfo.TotalFight;
                }
                armyTotalFight.GetComponent<UILabel>().text = totalfight.ToString();
            }
        }
        //兵种连写
        //if(unitInfo.ContainsKey(unitControl.CurrentStringType))
        //{
        //    ArmySetUpUnitInfo info = unitInfo[unitControl.CurrentStringType];
        //    List<string> temp = new List<string>();
        //    if (info != null && info.ArmyList != null)
        //    {
        //        List<ArmySetUpUnitArmyInfo> army = info.ArmyList;
        //        foreach (ArmySetUpUnitArmyInfo item in army)
        //        {
        //            ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(int.Parse(item.ArmyId));

        //            string teamWork = armyInfo.TeamworkArmy;
        //            foreach (ArmySetUpUnitArmyInfo item2 in army)
        //            { 
                        
        //            }
        //        }
        //    }
        //}
    }

    private ArmySetUpUnitInfo analyse(string content, int maxCommand)
    {
        //if (content.Equals(""))
        //    return null;
        ArmySetUpUnitInfo info = new ArmySetUpUnitInfo();
        string[] contents = content.Split(';');
        if (contents != null && contents.Length > 0 && !content.Equals(""))
        {
            List<ArmySetUpUnitArmyInfo> list = new List<ArmySetUpUnitArmyInfo>();
            ArmySetUpUnitHeroInfo heroInfo = new ArmySetUpUnitHeroInfo();
            for (int idx = 0; idx < contents.Length; idx++)
            {
                //idx:titalfight:pos
                if (int.Parse(contents[idx].Split(':')[2]) == 0)
                {
                    heroInfo.HeroId = contents[idx].Split(':')[0];
                    heroInfo.TotalFight = int.Parse(contents[idx].Split(':')[1]);
                    //info.HeroInfo = heroInfo;
                    if (!heroInfo.HeroId.Equals("0"))
                    {
                        info.HeroInfo = heroInfo;
                    }
                    else
                    {
                        info.HeroInfo = null;
                    }
                }
                else
                {
                    //idx:num:pos
                    //info.HeroInfo = null;
                    ArmySetUpUnitArmyInfo armyInfo = new ArmySetUpUnitArmyInfo();
                    armyInfo.ArmyId = contents[idx].Split(':')[0];
                    armyInfo.ArmyNum = int.Parse(contents[idx].Split(':')[1]);
                    armyInfo.ArmyPos = int.Parse(contents[idx].Split(':')[2]);
                    list.Add(armyInfo);
                }
            }
            info.ArmyList = list;
            //if (list.Count > 0)
            //{
            //    info.ArmyList = list;
            //}
            //else
            //{
            //   // info.ArmyList = null;
            //}
            info.MaxCommandNum = maxCommand;
        }
        else
        {
            List<ArmySetUpUnitArmyInfo> list = new List<ArmySetUpUnitArmyInfo>();
            ArmySetUpUnitHeroInfo heroInfo = new ArmySetUpUnitHeroInfo();
            info.ArmyList = list;
            info.MaxCommandNum = maxCommand;
        }
        return info;
    }
    private string tempMajorArmy;
    private string tempDefenseArmy;
    private string tempInnerArmy;
    private bool tempAutoFlag;
    public void SetArmySetUpData(string majorArmys, string defenseArmys, string innerArmys, string armys, string heros, int maxChargeArmy, bool autoFlag)
    {
        transform.Find("autoArmyNum/Checkbox").GetComponent<UICheckbox>().isChecked = autoFlag;
        tempMajorArmy = majorArmys;
        tempDefenseArmy = defenseArmys;
        tempInnerArmy = innerArmys;
        tempAutoFlag = autoFlag;
        unitInfo = new Dictionary<string, ArmySetUpUnitInfo>();
        unitInfo.Add("neizhengbox", analyse(innerArmys, maxChargeArmy));
        unitInfo.Add("shouchengbox", analyse(defenseArmys, maxChargeArmy));
        unitInfo.Add("zhuliBuDuibox", analyse(majorArmys, maxChargeArmy));
        
        if (armyListInfo != null && armyListInfo.Count > 0)
        {
            armyListInfo.Clear();
            armyListInfo = null;
        }
        //解析兵种
        armyListInfo = new Dictionary<string, ArmySetUpUnitArmyInfo>();
        string[] armyContents = armys.Split(';');
        if (armyContents != null && armyContents.Length > 0)
        {
            foreach (string army in armyContents)
            {
                if (army.Length < 3)
                    continue;
                ArmySetUpUnitArmyInfo armyInfo = new ArmySetUpUnitArmyInfo();
                armyInfo.ArmyId = army.Split(':')[0];
                armyInfo.ArmyNum = int.Parse(army.Split(':')[1]);
                armyInfo.ArmyType = int.Parse(army.Split(':')[2]);
                armyInfo.ArmyPos = -1;
                armyListInfo.Add(armyInfo.ArmyId, armyInfo);
            }
        }


        if (heroListInfo != null && heroListInfo.Count > 0)
        {
            heroListInfo.Clear();
            heroListInfo = null;
        }
        heroListInfo = new Dictionary<string, ArmySetUpUnitHeroInfo>();
        if (!heros.Equals(""))
        {
            string[] heroContents = heros.Split(';');
            if (heroContents != null && heroContents.Length > 0)
            {
                foreach (string hero in heroContents)
                {
                    ArmySetUpUnitHeroInfo heroInfo = new ArmySetUpUnitHeroInfo();
                    heroInfo.HeroId = hero.Split(':')[0];
                    heroInfo.TotalFight = int.Parse(hero.Split(':')[1]);
                    heroListInfo.Add(heroInfo.HeroId, heroInfo);
                }
            }
        }
        UpDatePanel();
    }
    /// <summary>
    /// 判断是否可把兵种拖到上面去
    /// </summary>
    /// <param name="_armyId"></param>
    /// <returns></returns>
    public bool isDropArmy(string _armyId)
    {
        bool temp = false;
        if (armyListInfo != null && armyListInfo.Count > 0)
        {
            if (armyListInfo.ContainsKey(_armyId))
            {
                if (armyListInfo[_armyId].ArmyType == 1)
                {
                    temp = true;
                }
                else if (armyListInfo[_armyId].ArmyType == 0 && armyListInfo[_armyId].ArmyNum > 0)
                {
                    temp = true;
                }
                else
                {
                    temp = false;
                }
            }
        }
        return temp;
    }
    /// <summary>
    /// 判断是否可买次兵种
    /// </summary>
    /// <param name="_armyId"></param>
    /// <returns></returns>
    public bool isBuyArmy(string _armyId)
    {
        bool temp = false;
        if (armyListInfo != null && armyListInfo.Count > 0)
        {
            if(armyListInfo.ContainsKey(_armyId))
            {
                if (armyListInfo[_armyId].ArmyType == 1)
                {
                    temp = true;
                }
            }
        }
        return temp;
    }

    private void AddControl()
    {
        unitControl = transform.Find("units").gameObject.AddComponent<ArmySetUpUnitControl>();
        armyListControl = transform.Find("armys").gameObject.AddComponent<ArmySetUpArmyListControl>();
        heroListControl = transform.Find("heros").gameObject.AddComponent<ArmySetUpHeroListControl>();
    }

    private void OnAutoArmyNum(GameObject go)
    {
        AutoArmyReq req = new AutoArmyReq();
        string majorArmy = unAnalyse(unitInfo["zhuliBuDuibox"]);
        string defenseArmy = unAnalyse(unitInfo["shouchengbox"]);
        string innerArmy = unAnalyse(unitInfo["neizhengbox"]);
        req.setMajorReq(majorArmy);
        req.setDefenseReq(defenseArmy);
        req.setInnerReq(innerArmy);
        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_AUTO_BUY_SOLDIER_REQ, req);//发送请求事件
    }
    private string unAnalyseAutoArmy(ArmySetUpUnitInfo info)
    {
        string temp = "";
        if (info == null)
            return "";
        if (info.ArmyList != null && info.ArmyList.Count > 0)
        {
            List<ArmySetUpUnitArmyInfo> army = info.ArmyList;
            foreach (ArmySetUpUnitArmyInfo item in army)
            {
                temp += item.ArmyId  + ":" + item.ArmyPos + ";";
            }
        }
        if (temp.Equals(""))
            return "";
        temp = temp.Substring(0, temp.Length - 1);
        return temp;
    }

    private void OnSwapPanel(GameObject go)
    {
        GUIManager.Instance.SwapView(UIConfig.ArmySetUpPanel);
    }

    private void AddEventListener()
    {
        UIEventListener.Get(transform.Find("closeBtn").gameObject).onClick += onClosePanel;
        UIEventListener.Get(transform.Find("autoArmyNum/autoBtn").gameObject).onClick += OnAutoArmyNum;
        UIEventListener.Get(transform.Find("bg").gameObject).onClick += OnSwapPanel;
        transform.Find("autoArmyNum/Checkbox").GetComponent<UICheckbox>().onStateChange += OnCheckBoxStatechange;
        EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }

    private void OnCheckBoxStatechange(bool state)
    {
        SendMessage();
    }
    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }
}
