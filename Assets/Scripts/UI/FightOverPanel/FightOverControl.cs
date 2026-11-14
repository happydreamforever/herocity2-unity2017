using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class FightOverInfo
{
    public FightOverInfo(string armyId, int lostNum, int armyPos, int limit = 0, int start = 1)
    {
        this.armyId = armyId;
        this.lostNum = lostNum;
        this.armyPos = armyPos;
        this.armylimit = limit;
        this.startNum = start;
    }

    private int startNum;
    public int StartNum
    {
        get { return startNum; }
    }
    private int armylimit;
    public int ArmyLimit
    {
        get { return armylimit; }
    }

    private string armyId;
    public string ArmyId
    {
        get
        {
            return armyId;
        }
    }
    private int lostNum;
    public int LostNum
    {
        get
        {
            return lostNum;
        }
    }

    private int armyPos;
    public int ArmyPos
    {
        get { return armyPos; }
    }
}

public class FightOverRewardItemInfo
{
    private int rewardId;
    public int RewardId
    {
        get { return rewardId; }
        set { rewardId = value; }
    }
    private int rewardNum;
    public int RewardNum
    {
        get { return rewardNum; }
        set { rewardNum = value; }
    }
}
public class FightOverControl : MonoBehaviour {
    private Dictionary<int, GameObject> myArmyDic;
    private Dictionary<int, GameObject> enemyArmyDic;
    private Dictionary<int, GameObject> rewardItemDic;
    private UILabel tips;
	// Use this for initialization
    void Awake()
    {
        myArmyDic = new Dictionary<int, GameObject>();
        enemyArmyDic = new Dictionary<int, GameObject>();
        rewardItemDic = new Dictionary<int, GameObject>();
        myArmyDic.Add(0, transform.Find("myLoseArmy/armyItem/item1").gameObject);
        myArmyDic.Add(1, transform.Find("myLoseArmy/armyItem/item2").gameObject);
        myArmyDic.Add(2, transform.Find("myLoseArmy/armyItem/item3").gameObject);
        myArmyDic.Add(3, transform.Find("myLoseArmy/armyItem/item4").gameObject);
        myArmyDic.Add(4, transform.Find("myLoseArmy/armyItem/item5").gameObject);


        enemyArmyDic.Add(0, transform.Find("enemyLoseArmy/armyItem/item1").gameObject);
        enemyArmyDic.Add(1, transform.Find("enemyLoseArmy/armyItem/item2").gameObject);
        enemyArmyDic.Add(2, transform.Find("enemyLoseArmy/armyItem/item3").gameObject);
        enemyArmyDic.Add(3, transform.Find("enemyLoseArmy/armyItem/item4").gameObject);
        enemyArmyDic.Add(4, transform.Find("enemyLoseArmy/armyItem/item5").gameObject);

        rewardItemDic.Add(0, transform.Find("RewardItems/Item1").gameObject);
        rewardItemDic.Add(1, transform.Find("RewardItems/Item2").gameObject);
        rewardItemDic.Add(2, transform.Find("RewardItems/Item3").gameObject);
        rewardItemDic.Add(3, transform.Find("RewardItems/Item4").gameObject);
        rewardItemDic.Add(4, transform.Find("RewardItems/Item5").gameObject);
        UIEventListener.Get(transform.Find("closeBtn").gameObject).onClick += OnClosePanel;
        foreach (GameObject go in rewardItemDic.Values)
        {
            UIEventListener.Get(go).onClick += onRewardItemClick;
        }
        tips = transform.Find("tips").GetComponent<UILabel>();
        UIEventListener.Get(transform.Find("Sprite1").gameObject).onClick += OnClosePanel;
	}

    private void onRewardItemClick(GameObject go)
    {
        if (go.transform.Find("icon").gameObject.activeSelf)
        {
            BaseItem bi = XMLManager.Item.GetItemBySpriteName(go.transform.Find("icon").GetComponent<UISprite>().spriteName);
            if (GUIManager.Instance.GetUIView(UIConfig.TipPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.TipPanel);
            //GUIManager.Instance.SwapView(UIConfig.TipPanel);
            //UIItemTip.GetFunctionButton(0);
            if (bi.Sort != BaseItem.Category.Equipment)
                UIItemTip.ShowText(bi.GetFullDesc());
            else
            {
                Equipment equip = (Equipment)bi;
                //exchange old suit to skill version,2014.1 one line 
                //EquipSuitInfo esi = XMLManager.EquipSuit.GetSuitById(equip.SetNo);
                EquipSuitInfoSkillVer esi = XMLManager.EquipSuit.GetSuitById(equip.SetNo);
                //end change
                if (esi != null)
                    UIItemTip.ShowTexts(new string[] { bi.GetFullDesc(), esi.GetFullDesc(null), equip.DescThird() });//esi.GetFullDesc(0)
                else
                    UIItemTip.ShowTexts(new string[] { bi.GetFullDesc(), equip.DescThird() });
            }
        }
    }

    private void OnClosePanel(GameObject go)
    {
        if (Application.loadedLevelName.Equals("2_GamePVE"))
        {
            ////快速结束战斗不跳转场景
            //if (fightIsWin)
            //{
            //    ControlManager.GetControl<FightLevelControl>().QuickFightWin();
            //    Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_MFPOINT_REQ, null);
            //    //if (FightLevelControl.currentTargetId != -1)
            //    //{ 
            //    //    //移除怪物
            //    //    EventPointManager.GetInstance.DestroyEventPoint(FightLevelControl.currentTargetId.ToString());
            //    //    PVEProcessFacade.ImproveProgress();//加一个进度
            //    //    Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_MFPOINT_REQ, null);
            //    //}
            //}
            FightLevelControl.currentTargetId = -1;
            GUIManager.Instance.RemoveUIView(UIConfig.BattleOverPanel);
            GUIManager.Instance.GetUIView(UIConfig.DelayTimeTipsPanel).GetComponent<DelayTimeTipsControl>().SetPanel();
            return;
        }
        Debug.Log("BattleState:"+Global.BATTLESTATE);
        if (Global.BATTLESTATE != Global.BattleState.None && Global.BATTLESTATE != Global.BattleState.PveBattle &&
            Global.BATTLESTATE != Global.BattleState.PveAndSiegeBattle)
        {
            ChangerSceneParam sceneParam = new ChangerSceneParam();
            sceneParam.ChangerScene = UIConfig.GameCityScenes;
            sceneParam.AssetList = GlobalUI.GetCityAsset(RoleInfo.castleStyle);
            sceneParam.LoadSceneName = "3_GameCity";
            EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
            if (Global.BATTLESTATE != Global.BattleState.TheSiegeBattle)
            {
                Global.BATTLESTATE = Global.BattleState.None;
            }
        }
        else
        {
            EventManager.PostEvent(ObjectEvent.PVE_INTO_COPY_SCENE, new NextLevelBean() { nextLevelNo = Global.PVE_LEVEL_NO });
            Global.BATTLESTATE = Global.BattleState.None;
        }
    }

    private IEnumerator LostAsset(UILabel ui, int num, float time, int index = 0, int currentNum = 1)
    {
        yield return new WaitForSeconds(time);
        int temp = int.Parse(ui.text);
        if (temp >= num)
        {
            ui.text = num.ToString();
            yield return null;
        }
        else
        {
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
    private bool fightIsWin = false;
    public void SetDate(bool iswin, List<GroupVo2> myLostList, List<GroupVo2> enemyLostList, int heroId, int targetHeroId, List<FightOverRewardItemInfo> rewardItemList = null, int expNum = 0, int reputeNum = 0, int ftype = 0, string resource = "-1")
    {
        if (rewardItemList != null && rewardItemList.Count > 0)//延时显示获得物品
        {
            DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.RewardItem;
            DelayTimeTipsData.rewardItemList = rewardItemList;
        }
        else
        {
            if (Global.BATTLESTATE == Global.BattleState.TheSiegeBattle)
            {
                DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.RewardItem;
                DelayTimeTipsData.rewardItemList = rewardItemList;
            }
        }
        //处理自动补兵所消耗的资源
        GameObject res = transform.Find("AutoArmy").gameObject;
        //resource = "10,5,1,7777755";
        if (resource==null||resource.Equals("-1"))
        {
            res.SetActive(false);
            transform.Find("other/DivideLine6").gameObject.SetActive(false);
        }
        else
        {
            //gold ,wood,rock,crystal 
            string[] tmp = resource.Split(',');
            if (tmp.Length == 4)
            {
                UnityTimer.Start(this, .4f, delegate {
                    StartCoroutine(LostAsset(res.transform.Find("gold").GetComponentInChildren<UILabel>(), int.Parse(tmp[0]), 1f / 30f));
                    StartCoroutine(LostAsset(res.transform.Find("wood").GetComponentInChildren<UILabel>(), int.Parse(tmp[1]), 1f / 30f));
                    StartCoroutine(LostAsset(res.transform.Find("rock").GetComponentInChildren<UILabel>(), int.Parse(tmp[2]), 1f / 30f));
                    StartCoroutine(LostAsset(res.transform.Find("crystal").GetComponentInChildren<UILabel>(), int.Parse(tmp[3]), 1f / 30f));
                });
            }
        }

        if (Global.BATTLESTATE == Global.BattleState.TheSiegeBattle && iswin)
        {
         
            DelayTimeTipsData.ISwin = true;

        }
        if (Global.BATTLESTATE == Global.BattleState.TheSiegeBattle && !iswin)
        {
            DelayTimeTipsData.ISwin = false;
        }
        fightIsWin = iswin;
        transform.Find("jingyanLabel").GetComponent<UILabel>().text = expNum.ToString();
        transform.Find("shengwangLabel").GetComponent<UILabel>().text = reputeNum.ToString();
        Debug.Log("Honor" + reputeNum);
      
        if (Application.loadedLevelName.Equals("2_GamePVE"))
        {
            //快速结束战斗不跳转场景
            if (fightIsWin)
            {
                ControlManager.GetControl<FightLevelControl>().QuickFightWin();
                Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_MFPOINT_REQ, null);
                //if (FightLevelControl.currentTargetId != -1)
                //{ 
                //    //移除怪物
                //    EventPointManager.GetInstance.DestroyEventPoint(FightLevelControl.currentTargetId.ToString());
                //    PVEProcessFacade.ImproveProgress();//加一个进度
                //    Utility.SendNetPacket(MSGID_C2S.C2S_QUERY_MFPOINT_REQ, null);
                //}
            }
            FightLevelControl.currentTargetId = -1;
        }
        foreach (GameObject go in myArmyDic.Values)
        {
            
        }
        foreach (GameObject go in enemyArmyDic.Values)
        {
            
        }
        if (rewardItemList != null)
        {
            //for (int idx = 0; idx < rewardItemList.Count; idx++)
            //{
            //    BaseItem item = XMLManager.Item.GetItemById(rewardItemList[idx].RewardId);
            //    rewardItemDic[idx].transform.FindChild("icon").gameObject.SetActive(true);
            //    rewardItemDic[idx].transform.FindChild("Label").gameObject.SetActive(true);
            //    rewardItemDic[idx].transform.FindChild("iconBg").gameObject.SetActive(true);

            //    rewardItemDic[idx].transform.FindChild("icon").gameObject.GetComponent<UISprite>().spriteName = XMLManager.Item.GetItemById(rewardItemList[idx].RewardId).IconID;
            //    rewardItemDic[idx].transform.FindChild("Label").gameObject.GetComponent<UILabel>().text = rewardItemList[idx].RewardNum.ToString();
            //    rewardItemDic[idx].transform.FindChild("iconBg").GetComponent<UISprite>().spriteName = item.QualityColor;
            //}
        }
        if (myLostList != null)
        {
            int temp = 0;
            for (int idx = 0; idx < myLostList.Count; idx++)
            {
                //StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(myLostList[idx].getGroupId());
                ArmyInfo myinfo = XMLManager.ArmyInfo.GetArmyById(myLostList[idx].getCategory());
                if (myinfo != null)
                {
                    //if (XMLManager.ArmyInfo.GetArmyById(res.getArmyType()) != null && myLostList[idx].getDeadMembers() > 0)
                    if (myLostList[idx].getDeadMembers() > 0)
                    {
                        if (!myArmyDic.ContainsKey(temp))
                            continue;
                        myArmyDic[temp].transform.Find("Label").gameObject.SetActive(true);
                        myArmyDic[temp].transform.Find("touxiang").gameObject.SetActive(true);
                        myArmyDic[temp].transform.Find("Label").GetComponent<UILabel>().text = myLostList[idx].getDeadMembers().ToString();
                        //res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(myLostList[idx].getGroupId());

                        UISprite armyIcon = myArmyDic[temp].transform.Find("touxiang").GetComponent<UISprite>();
                        //armyIcon.spriteName = XMLManager.ArmyInfo.GetArmyById(res.getArmyType()).getFullImage();
                        armyIcon.spriteName = myinfo.getFullImage();
                        UITools.NomalizeSpriteSize(armyIcon, 72, 0);
                        if (myLostList[idx].getDeadMembers() > 0)//如果损失兵力，就标记为损失了兵力
                            ArrangArmyControl.IsDeadArmy = true;
                        temp++;
                    }
                }
            }
        }
        if(enemyLostList != null)
        {
            int tempEmeny = 0;
            for (int idx = 0; idx < enemyLostList.Count; idx++)
            {
                //StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(enemyLostList[idx].getGroupId());
                ArmyInfo ememyinfo = XMLManager.ArmyInfo.GetArmyById(enemyLostList[idx].getCategory());
                if (ememyinfo != null)
                {
                    if (!enemyArmyDic.ContainsKey(tempEmeny))
                        continue;
                    //if (XMLManager.ArmyInfo.GetArmyById(res.getArmyType()) != null && enemyLostList[idx].getDeadMembers() > 0)\
                    if(enemyLostList[idx].getDeadMembers() > 0)
                    {
                        enemyArmyDic[tempEmeny].transform.Find("Label").gameObject.SetActive(true);
                        enemyArmyDic[tempEmeny].transform.Find("touxiang").gameObject.SetActive(true);
                        enemyArmyDic[tempEmeny].transform.Find("Label").GetComponent<UILabel>().text = enemyLostList[idx].getDeadMembers().ToString();
                        //res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(enemyLostList[idx].getGroupId());

                        UISprite armyIcon = enemyArmyDic[tempEmeny].transform.Find("touxiang").GetComponent<UISprite>();
                        //armyIcon.spriteName = XMLManager.ArmyInfo.GetArmyById(res.getArmyType()).getFullImage();
                        armyIcon.spriteName = ememyinfo.getFullImage();
                        UITools.NomalizeSpriteSize(armyIcon, 72, 0);
                        tempEmeny++;
                    }
                }
            }
        }
        AudioManagerControl.Instance.DestoryAudioOfBgm();
        if (!iswin)
        {
            transform.Find("title/shengli").gameObject.SetActive(false);
            transform.Find("title/shibai").gameObject.SetActive(true);
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhandoushibai);
        }
        else
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhandoushengli);
        }
        //设置自己英雄的数据
        Transform heroT = transform.Find("myHero");
        heroT.gameObject.SetActive(false);
        HeroCurInfo curInfo = HeroListManager.GetHeroInfo(heroId);
        if (curInfo != null)
        {
            heroT.gameObject.SetActive(true);
            heroT.GetComponent<UISprite>().spriteName = curInfo.HeadImage;
            heroT.localPosition = new Vector3(heroT.localPosition.x, heroT.localPosition.y, -0.1f);
            //transform.FindChild("myHeroLv").GetComponent<UILabel>().text = "Lv. [ffb100]" + curInfo.Level.ToString() + "[-]";
        }
        Transform enemyHeroT = transform.Find("enemyHero");
        enemyHeroT.gameObject.SetActive(false);

        //HeroCurInfo enemyCurInfo = HeroListManager.GetHeroInfo(targetHeroId);
        HeroInfo enemyInfo = XMLManager.HeroInfo.GetHeroInfoByNo(targetHeroId);
        if (enemyInfo != null)
        {
            enemyHeroT.gameObject.SetActive(true);
            enemyHeroT.GetComponent<UISprite>().spriteName = enemyInfo.HeadImage;
            enemyHeroT.localPosition = new Vector3(enemyHeroT.localPosition.x, enemyHeroT.localPosition.y, -0.1f);
        }
        UISprite myWinSprite = transform.Find("myHeroDis").GetComponent<UISprite>();
        UISprite enemyWinSprite = transform.Find("enemyHeroDis").GetComponent<UISprite>();
        if (iswin)
        {
            myWinSprite.spriteName = "hero_zhanqianjiesunui_02";
            enemyWinSprite.spriteName = "hero_zhanqianjiesunui_05";
        }
        else
        {
            myWinSprite.spriteName = "hero_zhanqianjiesunui_05";
            enemyWinSprite.spriteName = "hero_zhanqianjiesunui_02";
        }
        myWinSprite.transform.localPosition = new Vector3(myWinSprite.transform.localPosition.x, myWinSprite.transform.localPosition.y, -0.3f);
        enemyWinSprite.transform.localPosition = new Vector3(enemyWinSprite.transform.localPosition.x, enemyWinSprite.transform.localPosition.y, -0.3f);
        switch (ftype)
        { 
            case Global.PveFightType://pve战斗
                tips.text = UITextConfig.Instance.GetUIText("FightOverPVETips");
                break;
            case Global.PvpFightType://竞技场战斗
                tips.text = UITextConfig.Instance.GetUIText("FightOverJJCTips");
                break;
            case Global.PveTowerFightType://试练塔战斗
                tips.text = UITextConfig.Instance.GetUIText("FightOverSLTTips");
                break;
            default:
                break;
        }
    }
}
