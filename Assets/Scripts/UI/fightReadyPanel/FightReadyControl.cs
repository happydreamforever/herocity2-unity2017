using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class FightReadyControl : MonoBehaviour, EventManager.EventProcessInterface
{
    private Dictionary<int, GameObject> myArmyDic;
    private Dictionary<int, GameObject> enemyArmyDic;
    private HeroCurInfo myHeroInfo;

    private GameObject quickBtn;


	// Use this for initialization
    void Awake()
    {
        transform.Find("buzhenBtn/Label").localPosition = new Vector3(transform.Find("buzhenBtn/Label").localPosition.x, transform.Find("buzhenBtn/Label").localPosition.y, -0.1f);
        transform.Find("enterFight/Label").localPosition = new Vector3(transform.Find("enterFight/Label").localPosition.x, transform.Find("enterFight/Label").localPosition.y, -0.1f);
        myArmyDic = new Dictionary<int, GameObject>();
        myArmyDic.Add(0, transform.Find("myItem/Army/item1").gameObject);
        myArmyDic.Add(1, transform.Find("myItem/Army/item2").gameObject);
        myArmyDic.Add(2, transform.Find("myItem/Army/item3").gameObject);
        myArmyDic.Add(3, transform.Find("myItem/Army/item4").gameObject);
        myArmyDic.Add(4, transform.Find("myItem/Army/item5").gameObject);

        enemyArmyDic = new Dictionary<int, GameObject>();
        enemyArmyDic.Add(0, transform.Find("enemyItem/Army/item1").gameObject);
        enemyArmyDic.Add(1, transform.Find("enemyItem/Army/item2").gameObject);
        enemyArmyDic.Add(2, transform.Find("enemyItem/Army/item3").gameObject);
        enemyArmyDic.Add(3, transform.Find("enemyItem/Army/item4").gameObject);
        enemyArmyDic.Add(4, transform.Find("enemyItem/Army/item5").gameObject);
        UIEventListener.Get(transform.Find("buzhenBtn").gameObject).onClick += OnButtonClick;
        UIEventListener.Get(transform.Find("enterFight").gameObject).onClick += OnButtonClick;
        UIEventListener.Get(transform.Find("closeBtn").gameObject).onClick += OnButtonClick;

        EventManager.RegisterEvent(ObjectEvent.ARMY_SET_UP_COMP, this);
        transform.Find("Sprite").GetComponent<UITexture>().shader = Shader.Find("Unlit/Transparent Colored");

        quickBtn = transform.Find("quickEndFight").gameObject;
        FightLevelModel levelModel = ModelManager.GetModel<FightLevelModel>();


        //if (levelModel.CurrLocationLevel < RoleInfo.currentMinMap)
        //    quickBtn.SetActive(true);
        //else
        //    quickBtn.SetActive(false);

        UIEventListener.Get(quickBtn).onClick += OnButtonClick;
        AudioManagerControl.Instance.DestoryAudioOfBgm();
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhanqianjiemian);
	}
    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.ARMY_SET_UP_COMP, this);
    }
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.ARMY_SET_UP_COMP:
                List<FightOverInfo> myArmyList = new List<FightOverInfo>(); //我方列表
                if (myHeroInfo != null)
                {
                    if (HeroListManager.ArmyInfo.ContainsKey(myHeroInfo.ID))
                    { 
                        AssignArmyInfo armyInfo = HeroListManager.ArmyInfo[myHeroInfo.ID];
                        string armyStr = armyInfo.getArmyInfo();
                        string[] armys = armyStr.Split(';');
                        if (armys != null && armys.Length > 0)
                        {
                            for (int idx = 0; idx < armys.Length; idx++)
                            {
                                string[] armyItem = armys[idx].Split(':');
                                if (armyItem.Length == 5)
                                {
                                    FightOverInfo fi = new FightOverInfo(armyItem[1], int.Parse(armyItem[3]), int.Parse(armyItem[0]), int.Parse(armyItem[2]), int.Parse(armyItem[4]));
                                    myArmyList.Add(fi);
                                }
                            }
                        }
                    }
                }
                //配兵事件改变，修改己方兵种
                //List<FightOverInfo> myArmyList = new List<FightOverInfo>(); //我方列表
                //string majorArmy = HeroListManager.majorArmy;
                //if (majorArmy != null && !majorArmy.Equals(""))
                //{
                //    string[] contents = majorArmy.Split(';');
                //    for (int idx = 0; idx < contents.Length; idx++)
                //    {
                //        if (contents[idx].Length < 1)
                //            continue;
                //        if (int.Parse(contents[idx].Split(':')[2]) == 0)
                //        {
                //            //英雄
                //            Transform heroT = transform.FindChild("myItem/HeroTouxiang/Sprite");
                //            Transform lvT = transform.FindChild("myItem/HeroTouxiang/Label");
                //            heroT.gameObject.SetActive(false);
                //            lvT.gameObject.SetActive(false);
                //            int heroId = int.Parse(contents[idx].Split(':')[0]);
                //            HeroCurInfo info = HeroListManager.GetHeroInfo(heroId);
                //            if (info != null)
                //            {
                //                heroT.gameObject.SetActive(true);
                //                lvT.gameObject.SetActive(true);
                //                heroT.GetComponent<UISprite>().spriteName = info.HeadImage;
                //                heroT.GetComponent<UISprite>().MakePixelPerfect();
                //                heroT.localPosition = new Vector3(heroT.localPosition.x, heroT.localPosition.y, -0.1f);
                //                lvT.GetComponent<UILabel>().text = "Lv." + " [ffb100]" + info.Level + "[-]";
                //            }
                //        }
                //        else
                //        {
                //            FightOverInfo armyInfo = new FightOverInfo(contents[idx].Split(':')[0], int.Parse(contents[idx].Split(':')[1]), int.Parse(contents[idx].Split(':')[2]));
                //            myArmyList.Add(armyInfo);
                //        }
                //    }
                //}
                for (int idy = 0; idy < myArmyDic.Count; idy++)
                {
                    Transform myArmyTrans = myArmyDic[idy].transform;
                    myArmyTrans.Find("Label").gameObject.SetActive(false);
                    myArmyTrans.Find("Sprite").gameObject.SetActive(false);
                    myArmyTrans.Find("startnum").gameObject.SetActive(false);
                }
                for (int idx = 0; idx < myArmyList.Count; idx++)
                {
                    if (XMLManager.ArmyInfo.GetArmyById(int.Parse(myArmyList[idx].ArmyId)) != null)
                    {
                        Transform myArmyTrans = myArmyDic[myArmyList[idx].ArmyPos - 1].transform;
                        myArmyTrans.Find("Label").gameObject.SetActive(true);
                        myArmyTrans.Find("Sprite").gameObject.SetActive(true);
                        myArmyTrans.Find("Label").GetComponent<UILabel>().text = myArmyList[idx].LostNum.ToString();
                        UISprite armyIcon = myArmyTrans.Find("Sprite").GetComponent<UISprite>();
                        armyIcon.spriteName = XMLManager.ArmyInfo.GetArmyById(int.Parse(myArmyList[idx].ArmyId)).getFullImage();
                        UITools.NomalizeSpriteSize(armyIcon, 72, 0);


                        UISprite armyStar = myArmyTrans.Find("startnum").GetComponent<UISprite>();
                        int startNum = myArmyList[idx].StartNum;
                        if (startNum > 0)
                        {
                            armyStar.spriteName = "hero_xing_0" + (startNum - 1).ToString();
                            armyStar.gameObject.SetActive(true);
                        }
                        else
                        {
                            armyStar.gameObject.SetActive(false);
                        }
                        if ((float)myArmyList[idx].LostNum / (float)myArmyList[idx].ArmyLimit < .3f)
                        {
                            myArmyTrans.Find("Label").GetComponent<UILabel>().color = Color.red;
                        }
                        else
                        {
                            myArmyTrans.Find("Label").GetComponent<UILabel>().color = new Color(1f, 0.76f, 0f);
                        }
                        //myArmyDic[idx].transform.FindChild("Sprite").GetComponent<UISprite>().MakePixelPerfect();
                        //myArmyTrans.FindChild("Sprite").localScale = new Vector3(65f, 67f, 0f);
                        //myArmyTrans.FindChild("Sprite").GetComponent<UISprite>().MakePixelPerfect();
                    }
                }
                break;
            default:
                break;
        }
    }
    public void SetDate(List<FightOverInfo> myArmyList, List<FightOverInfo> enemyArmyList, MonsterHeroInfo enemyHeroInfo, byte fastFight)
    {
        if (fastFight == 1)
            quickBtn.SetActive(true);
        else
            quickBtn.SetActive(false);
        for (int idx = 0; idx < myArmyList.Count; idx++)
        {
            if (XMLManager.ArmyInfo.GetArmyById(int.Parse(myArmyList[idx].ArmyId)) != null)
            {
                ArmyInfo myArmyInfo = XMLManager.ArmyInfo.GetArmyById(int.Parse(myArmyList[idx].ArmyId));


                Transform myArmyTrans = myArmyDic[myArmyList[idx].ArmyPos - 1].transform;
                myArmyTrans.Find("Label").gameObject.SetActive(true);
                myArmyTrans.Find("Sprite").gameObject.SetActive(true);
                myArmyTrans.Find("Label").GetComponent<UILabel>().text = myArmyList[idx].LostNum.ToString();
                UISprite armyIcon = myArmyTrans.Find("Sprite").GetComponent<UISprite>();
                armyIcon.spriteName = myArmyInfo.getFullImage();
                if ((float)myArmyList[idx].LostNum / (float)myArmyList[idx].ArmyLimit < .3f)
                {
                    myArmyTrans.Find("Label").GetComponent<UILabel>().color = Color.red;
                }
                else
                {
                    myArmyTrans.Find("Label").GetComponent<UILabel>().color = new Color(1f, 0.76f, 0f);
                }
                UITools.NomalizeSpriteSize(armyIcon, 72, 0);
                UISprite armyStar = myArmyTrans.Find("startnum").GetComponent<UISprite>();
                int myStarNum = myArmyList[idx].StartNum;
                if (myStarNum > 0)
                {
                    armyStar.spriteName = "hero_xing_0" + (myStarNum - 1).ToString();
                    armyStar.gameObject.SetActive(true);
                }
                else
                {
                    armyStar.gameObject.SetActive(false);
                }
                //myArmyDic[idx].transform.FindChild("Sprite").GetComponent<UISprite>().MakePixelPerfect();
                //myArmyTrans.FindChild("Sprite").localScale = new Vector3(65f, 67f, 0f);
               // myArmyTrans.FindChild("Sprite").GetComponent<UISprite>().MakePixelPerfect();
                //Transform t = myArmyTrans.FindChild("Sprite");
                //t.localPosition = new Vector3(t.localPosition.x, t.localPosition.y, -0.1f);
            }
        }
        for (int idx = 0; idx < enemyArmyList.Count; idx++)
        {
            if(XMLManager.ArmyInfo.GetArmyById(enemyArmyList[idx].ArmyId) != null)
            //if (XMLManager.Monster.getMonsterInfo(enemyArmyList[idx].ArmyId) != null)
            {
                enemyArmyDic[idx].transform.Find("Sprite").gameObject.SetActive(true);
                enemyArmyDic[idx].transform.Find("Label").gameObject.SetActive(true);
                enemyArmyDic[idx].transform.Find("Label").GetComponent<UILabel>().text = enemyArmyList[idx].LostNum.ToString();
                enemyArmyDic[idx].transform.Find("Sprite").GetComponent<UISprite>().spriteName = XMLManager.ArmyInfo.GetArmyById(enemyArmyList[idx].ArmyId).getFullImage();
                UISprite armyIcon = enemyArmyDic[idx].transform.Find("Sprite").GetComponent<UISprite>();
                armyIcon.spriteName = XMLManager.ArmyInfo.GetArmyById(enemyArmyList[idx].ArmyId).getFullImage();
                UITools.NomalizeSpriteSize(armyIcon, 72, 0);

                UISprite enemyStar = enemyArmyDic[idx].transform.Find("startnum").GetComponent<UISprite>();
                int enemystartNum = enemyArmyList[idx].StartNum;
                if (enemystartNum > 0)
                {
                    enemyStar.spriteName = "hero_xing_0" + (enemystartNum - 1).ToString();
                    enemyStar.gameObject.SetActive(true);
                }
                else
                {
                    enemyStar.gameObject.SetActive(false);
                }
            }
        }
        //string majorArmy = HeroListManager.majorArmy;

        //设置自己英雄的数据
        Transform heroT = transform.Find("myItem/HeroTouxiang/Sprite");
        Transform lvT = transform.Find("myItem/HeroTouxiang/Label");
        heroT.gameObject.SetActive(false);
        lvT.gameObject.SetActive(false);
        foreach (HeroCurInfo heroInfo in HeroListManager.mHeroList)
        {
            if (heroInfo.Status == 1)
            {
                heroT.gameObject.SetActive(true);
                lvT.gameObject.SetActive(true);
                heroT.GetComponent<UISprite>().spriteName = heroInfo.HeadImage;
                heroT.GetComponent<UISprite>().MakePixelPerfect();
                heroT.localPosition = new Vector3(0, 0, -0.1f);
                lvT.GetComponent<UILabel>().text = "LV." + heroInfo.Level;
                myHeroInfo = heroInfo;
                break;
            }
        }
        //设置敌人的英雄
        Transform enemyHeroTransform = transform.Find("enemyItem/HeroTouxiang/Sprite");
        Transform enemyHeroLv = transform.Find("enemyItem/HeroTouxiang/Label");
        enemyHeroTransform.gameObject.SetActive(false);
        enemyHeroLv.gameObject.SetActive(false);
        if (enemyHeroInfo != null)
        {
            enemyHeroTransform.gameObject.SetActive(true);
            enemyHeroLv.gameObject.SetActive(true);
            enemyHeroTransform.GetComponent<UISprite>().spriteName = enemyHeroInfo.HeadImage;
            enemyHeroTransform.GetComponent<UISprite>().MakePixelPerfect();
            enemyHeroTransform.localPosition = new Vector3(0f, 0f, -0.1f);

            enemyHeroLv.GetComponent<UILabel>().text = "LV." + enemyHeroInfo.Level.ToString();
        }
        //if (majorArmy != null && !majorArmy.Equals(""))
        //{
        //    string[] contents = majorArmy.Split(';');
        //    for (int idx = 0; idx < contents.Length; idx++)
        //    {
        //        if (contents[idx].Length < 1)
        //            continue;
        //        if (int.Parse(contents[idx].Split(':')[2]) == 0)
        //        {
        //            //英雄
        //            int heroId = int.Parse(contents[idx].Split(':')[0]);
        //            HeroCurInfo info = HeroListManager.GetHeroInfo(heroId);
        //            if (info != null)
        //            {
        //                heroT.gameObject.SetActive(true);
        //                lvT.gameObject.SetActive(true);
        //                heroT.GetComponent<UISprite>().spriteName = info.HeadImage;
        //                heroT.GetComponent<UISprite>().MakePixelPerfect();
        //                heroT.localPosition = new Vector3(0, 0, -0.1f);
        //                lvT.GetComponent<UILabel>().text = "LV:" + info.Level;
        //            }
        //            break;
        //        }
        //    }
        //}
    }

    private void OnButtonClick(GameObject go)
    {
        switch (go.name)
        {
            case "buzhenBtn"://布阵
                //GUIManager.Instance.AddUIView(UIConfig.EmbattlePanel);
                //if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel) != null)
                //    GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpPanel);
                //GUIManager.Instance.AddUIView(UIConfig.ArmySetUpPanel);
                int fightHeroId = -1;
                for(int i = 0; i < HeroListManager.mHeroList.Count; i++)
                {
                    if (HeroListManager.mHeroList[i].Status == 1)
                    {
                        fightHeroId = i;
                        break;
                    }
                }
                if (fightHeroId == -1)
                    return;

                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                HeroCurInfo heroInfo = HeroListManager.mHeroList[fightHeroId];
                ArrangArmyReqParam req = new ArrangArmyReqParam();
                req.HeroId = heroInfo.ID;
                EventManager.SendEvent(ObjectEvent.ARRANG_ARMY_REQ_EVENT, req);
                //打开配兵面板并初始化
                //        if (GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel) != null)
                //            GUIManager.Instance.RemoveUIView(UIConfig.ArmySetUpPanel);
                //        GUIManager.Instance.AddUIView(UIConfig.ArmySetUpPanel);
                //        GUIManager.Instance.GetUIView(UIConfig.ArmySetUpPanel).GetComponent<ArrangArmyControl>().SetHeroInfo(heroInfo.ID, heroInfo.ColoredName, heroInfo.Level, heroInfo.HeadImage, heroInfo.ArmyLimit, heroInfo.Command);
        
                //ListArmyReq req = new ListArmyReq();
                //req.setHeroId(heroInfo.ID);
                //Utility.SendNetPacket(MSGID_C2S.C2S_EMBATTLE_ARMYLAY_REQ, req);
                break;
            case "enterFight":
                //进入战斗，发送切换场景事件
                SendStartFightMessage(Global.TargetId, 210001, 1);
                if (Global.BATTLESTATE != Global.BattleState.PveAndSiegeBattle)
                    Global.BATTLESTATE = Global.BattleState.PveBattle;
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_jinruzhandou);
                GUIManager.Instance.RemoveUIView(UIConfig.FightReadyPanel);
                break;
            case "closeBtn":
                GUIManager.Instance.RemoveUIView(UIConfig.FightReadyPanel);
                AudioManagerControl.Instance.PlayAudio(AudioType.Field);
                break;
            case "quickEndFight":
                //新增快速战斗
                StartFightReq req1 = new StartFightReq();
                req1.setTargetId(Global.TargetId);
                req1.setHeroId(210001);
                req1.setFightType(1);
                req1.setStartType(1);
                Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_INTO_REQ, req1);
                GUIManager.Instance.RemoveUIView(UIConfig.FightReadyPanel);
                break;
            default:
                break;
        }
    }

    private void SendStartFightMessage(int targetId, int heroId, int fightType)
    {
        StartFightReq req = new StartFightReq();
        req.setTargetId(targetId);
        req.setHeroId(210001);
        req.setFightType(1);

        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_INTO_REQ, req);
    }
    //private void StartFight()
    //{
    //    Global.bIsSportFieldBattle = false;
    //    ChangerSceneParam sceneParam = new ChangerSceneParam();
    //    sceneParam.ChangerScene = UIConfig.GameRunScenes;
    //    sceneParam.AssetList = null;
    //    sceneParam.LoadSceneName = "1_GameRun";                              //这句话就是切换的场景
    //    EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
    //}
	
}
