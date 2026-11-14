using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;
/// <summary>
/// 作用：是用作延时或者单一性功能的UI控制
/// 比如，人物等级升级，NPC对话，开场CG
/// </summary>
public class DelayTimeTipsControl : MonoBehaviour {

	// Use this for initialization
    private GameObject knight;
    private GameObject heroLevelUp;
    private GameObject mission;
    private GameObject rewardItem;
	void Awake () 
    {
        knight = transform.Find("KnightUp").gameObject;
        heroLevelUp = transform.Find("HeroLevelUp").gameObject;
        mission = transform.Find("MissionComplete").gameObject;
        rewardItem = transform.Find("GetItems").gameObject;
        UnityTimer.Start(this, 0.5f, () => SetPanel());
        
	}

    private void OnGameObjectClick(GameObject go)
    {
        knight.transform.localPosition = Vector3.zero;
        switch (go.name)
        {
            case "KnightUpBg":
                
                break;
        }
    }
    /// <summary>
    /// 设置人物等级升级效果图
    /// </summary>
    public void SetPanel()
    {
        //if (NGUITools.GetActive(GUIManager.Instance.GetUIView(UIConfig.GuidePanel).transform.FindChild("bg").gameObject))
        //if(GuideStatic.IsGuide())
        //{
        //    while (DelayTimeTipsData.DelayTimeTipsType != DelayTimeTipsData.DelayTimeType.NULL)
        //    {
        //        DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.NULL;
        //    }
        //    return;
        //}
        Debug.Log(DelayTimeTipsData.DelayTimeTipsType + "###################");
        transform.localPosition = new Vector3(0, 0, -20f);
        //GUIManager.Instance.RemoveUIView(UIConfig.MissionPanel);
        if (DelayTimeTipsData.DelayTimeTipsType != DelayTimeTipsData.DelayTimeType.NULL)
            GUIManager.Instance.RemoveAllActivePanel();
        //for (int idx = 0; idx < transform.childCount; idx++)
        //    transform.GetChild(idx).gameObject.SetActive(false);
        //GUIManager.Instance.RemoveUIView(UIConfig.MissionPanel);
        switch (DelayTimeTipsData.DelayTimeTipsType)
        { 
            case DelayTimeTipsData.DelayTimeType.Kinght:
                if (NGUITools.GetActive(knight))
                    return;
                if (Application.loadedLevelName == "2_GamePVE" || Application.loadedLevelName == "3_GameCity")
                {
                    AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhuchengshengji);
                    knight.SetActive(true);
                    knight.transform.Find("Label").GetComponent<UILabel>().text = UITextConfig.Instance.GetUIText("KinghtUpText").Replace("{KinghtUp}", XMLManager.Titles.GetTitleInfo(DelayTimeTipsData.KinghtUpLevel).Name);
                    knight.transform.Find("roleInfo/Label").GetComponent<UILabel>().preserveUserText = true;
                    knight.transform.Find("roleInfo/Label").GetComponent<UILabel>().MarkAsChanged();
                    knight.transform.Find("roleInfo/Label").GetComponent<UILabel>().text = RoleInfo.roleName;
                    //if (RoleInfo.roleSex == 0)
                    //    knight.transform.FindChild("roleInfo/roleIcon").GetComponent<UISprite>().spriteName = "photo_player_female";
                    //else
                    //    knight.transform.FindChild("roleInfo/roleIcon").GetComponent<UISprite>().spriteName = "photo_player_male";
                    UISprite myHeroIcon = knight.transform.Find("roleInfo/roleIcon").GetComponent<UISprite>();
                    CreateHeroXMLInfo heroInfo = XMLManager.CreateHero.GetHeroInfo(RoleInfo.castleStyle, RoleInfo.roleSex);
                    if (heroInfo != null)
                    {
                        myHeroIcon.gameObject.SetActive(true);
                        myHeroIcon.spriteName = heroInfo.HeadImage;
                    }
                    else
                    {
                        myHeroIcon.gameObject.SetActive(false);
                    }
                    knight.transform.Find("roleInfo/roleIcon").localPosition = new Vector3(0f, 0f, -0.1f);

                    knight.transform.Find("KnightUpContent/previousKinght").GetComponent<UILabel>().text = XMLManager.Titles.GetTitleInfo(DelayTimeTipsData.KinghtUpLevel - 1).Name;
                    knight.transform.Find("KnightUpContent/nextKinght").GetComponent<UILabel>().text = XMLManager.Titles.GetTitleInfo(DelayTimeTipsData.KinghtUpLevel).Name;


                    StartCoroutine(StartLoadAndCreateTexture());
                    TitlesInfo titleInfo = XMLManager.Titles.GetTitleInfo(DelayTimeTipsData.KinghtUpLevel);
                    if (titleInfo != null)
                    {
                        List<string> list = new List<string>();
                        list.Add(UITextConfig.Instance.GetUIText("KnightTipsTopLabel") + titleInfo.TitleLimit.ToString());
                        string describe = titleInfo.TypeDescribe1;
                        if (!describe.Equals(""))
                        {
                            string[] describes = describe.Split(';');
                            foreach (string str in describes)
                            {
                                list.Add(str);
                            }
                        }
                        if(list.Count > 0)
                            StartCoroutine(CreateDescribes(list));
                    }
                }
                break;

            case DelayTimeTipsData.DelayTimeType.HeroLevelUp:
                if ((Application.loadedLevelName == "2_GamePVE" || Application.loadedLevelName == "3_GameCity") && heroLevelUp.activeSelf == false)
                {
                    AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_yingxiongshengji);
                    heroLevelUp.SetActive(true);
                    if (!heroLevelUp.GetComponent<UISpriteAnimation>())
                    {
                        UISpriteAnimation spriteAnime = heroLevelUp.AddComponent<UISpriteAnimation>();
                        spriteAnime.loop = false;
                        spriteAnime.framesPerSecond = 8;
                    }
                    else
                        heroLevelUp.GetComponent<UISpriteAnimation>().Reset();
                    DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.NULL;
                    UnityTimer.Start(this, 1.5f, () => { 
                        heroLevelUp.SetActive(false);
                        SetPanel();
                    });
                }
                break;
            case DelayTimeTipsData.DelayTimeType.MissionComplete:
                if ((Application.loadedLevelName == "2_GamePVE" || Application.loadedLevelName == "3_GameCity") && mission.activeSelf == false)
                {
                    AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_huodejiangli);
                    mission.SetActive(true);
                    if (!mission.GetComponent<UISpriteAnimation>())
                    {
                        UISpriteAnimation spriteAnime = mission.AddComponent<UISpriteAnimation>();
                        spriteAnime.loop = false;
                        spriteAnime.framesPerSecond = 8;
                    }
                    else
                        mission.GetComponent<UISpriteAnimation>().Reset();
                    DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.NULL;
                    UnityTimer.Start(this, 1.5f, () => { 
                        mission.SetActive(false);
                        SetPanel();
                    });
                }
                break;
            case DelayTimeTipsData.DelayTimeType.RewardItem:

                if (DelayTimeTipsData.rewardItemList != null && DelayTimeTipsData.rewardItemList.Count > 0 )

                {
                  
                    int idx = 0;
                    rewardItem.SetActive(true);
                    AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_huodejiangli);
                    rewardItem.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
                    TweenScale.Begin(rewardItem, .3f, new Vector3(1f, 1f, 1f));
                    TweenAlpha tw = TweenAlpha.Begin<TweenAlpha>(rewardItem, .3f);
                    tw.from = 0f;
                    tw.to = 1f;
                    GameObject bg = rewardItem.transform.Find("bg").gameObject;
                    UISprite icon = rewardItem.transform.Find("item/icon").GetComponent<UISprite>();
                    UILabel label = rewardItem.transform.Find("item/Label").GetComponent<UILabel>();
                    UISprite iconBg = rewardItem.transform.Find("item/iconBg").GetComponent<UISprite>();
                    BaseItem item = XMLManager.Item.GetItemById(DelayTimeTipsData.rewardItemList[idx].RewardId);
                    if (item != null)
                    {
                        icon.spriteName = item.IconID;
                        iconBg.spriteName = item.QualityColor;
                        iconBg.transform.localPosition = new Vector3(0, 33, -0.4f);
                        icon.transform.localPosition = new Vector3(0, 33, -0.4f);
                        if (DelayTimeTipsData.rewardItemList[idx].RewardNum >= 1)
                        {
                            label.gameObject.SetActive(true);
                            label.text = DelayTimeTipsData.rewardItemList[idx].RewardNum.ToString();
                            Debug.Log("xxxxxxxxxxxxxxxxx" + DelayTimeTipsData.rewardItemList[idx].RewardNum);

                        }
                        else
                        {
                            label.gameObject.SetActive(false);
                        }
                        Debug.Log(">>>>>>>>>>>>>>>>>>>>>>>>>>>" + DelayTimeTipsData.rewardItemList[idx].RewardNum.ToString());
                            OnShowRewardTips();
                    }
                    idx++;
                    //道具tips
                    UIEventListener.Get(rewardItem.transform.Find("item").gameObject).onClick = delegate
                    {
                        //GUIManager.Instance.SwapView(UIConfig.TipPanel);
                        GameObject tips = GUIManager.Instance.GetUIView(UIConfig.TipPanel);
                        //tips.transform.localPosition = new Vector3(0, 0, GlobalUI.GetUIMaxDepth() + UIConfig.KnightDepeth);

                        BaseItem bi = item;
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

                        tips.transform.localPosition = new Vector3(0, 0, transform.localPosition.z - 2f);
                    };
                    //切换到下一个道具
                    UIEventListener.Get(bg).onClick = delegate
                    {
                        if (idx >= DelayTimeTipsData.rewardItemList.Count)
                        {
                            DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.NULL;
                            rewardItem.SetActive(false);
                            SetPanel();
                        }
                        else
                        {
                            item = XMLManager.Item.GetItemById(DelayTimeTipsData.rewardItemList[idx].RewardId);
                            if (item != null)
                            {
                                icon.spriteName = item.IconID;
                                icon.transform.localPosition = new Vector3(0, 33, -0.4f);
                                iconBg.transform.localPosition = new Vector3(0, 33, -0.4f);
                                //label.text = DelayTimeTipsData.rewardItemList[idx].RewardNum.ToString();
                                if (DelayTimeTipsData.rewardItemList[idx].RewardNum > 1)
                                {
                                    label.gameObject.SetActive(true);
                                    label.text = DelayTimeTipsData.rewardItemList[idx].RewardNum.ToString();
                                }
                                else
                                {
                                    label.gameObject.SetActive(false);
                                }
                           
                                    OnShowRewardTips();
                                
                            }
                            idx++;
                        }
                    };
                }
                // else
                //{
               
                //    if (Global.BATTLESTATE == Global.BattleState.TheSiegeBattle)
                //    {                    
                //       int honor = int.Parse(XMLManager.baseInfo.GetBaseInfo().FailHonorNum.ToString());
                //       rewardItem.SetActive(true);
                //       AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_huodejiangli);

                //       rewardItem.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
                //       TweenScale.Begin(rewardItem, .3f, new Vector3(1f, 1f, 1f));
                //       TweenAlpha tw = TweenAlpha.Begin<TweenAlpha>(rewardItem, .3f);
                //       tw.from = 0f;
                //       tw.to = 1f;

                //       GameObject bg = rewardItem.transform.FindChild("bg").gameObject;
                //       UISprite icon = rewardItem.transform.FindChild("item/icon").GetComponent<UISprite>();
                //       UILabel label = rewardItem.transform.FindChild("item/Label").GetComponent<UILabel>();
                //       UISprite iconBg = rewardItem.transform.FindChild("item/iconBg").GetComponent<UISprite>();
                //       Debug.Log(">>>>>>>>>>" + honor);
                //       if (honor != 0)
                //       {
                //           rewardItem.transform.FindChild("item/icon").GetComponent<UISprite>().spriteName = "icon_shengwang";
                //           rewardItem.transform.FindChild("tips").GetComponent<UILabel>().text = UITextConfig.Instance.GetUIText("TheSiegeBattleFileTips");
                //           iconBg.transform.localPosition = new Vector3(0, 33, -0.4f);
                //           icon.transform.localPosition = new Vector3(0, 33, -0.4f);
                //           label.gameObject.SetActive(true);
                //           label.text = honor.ToString();
                //           label.gameObject.SetActive(true);
                //           Global.BATTLESTATE = Global.BattleState.None;
                //           UIEventListener.Get(bg).onClick = delegate
                //           {
                //               DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.NULL;
                //               rewardItem.SetActive(false);
                //               SetPanel();
                //           };
                //       }
                //    }
                //}
                break;
            case DelayTimeTipsData.DelayTimeType.AchieveTarget:
                AchieveTargetPanelControl uiPanelControl = GUIManager.Instance.AddAndGetUIView(UIConfig.AchieveTargetPanel).GetComponent<AchieveTargetPanelControl>();
                if (uiPanelControl != null)
                {
                    uiPanelControl.SetData(DelayTimeTipsData.missionId, ControlManager.GetControl<FightLevelControl>().TransformDropStr(DelayTimeTipsData.rewards));
                    uiPanelControl.CloseDelegate = () =>
                    {
                        DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.NULL;
                        SetPanel();
                    };
                }
                break;
            case DelayTimeTipsData.DelayTimeType.ExplorePass:
                PassRewardPanelControl epPanelControl = GUIManager.Instance.AddAndGetUIView(UIConfig.PassRewardPanel).GetComponent<PassRewardPanelControl>();
                if (epPanelControl != null)
                {
                    epPanelControl.SetData(DelayTimeTipsData.flagE, ControlManager.GetControl<FightLevelControl>().TransformDropStr(DelayTimeTipsData.rewardsE));
                    epPanelControl.CloseDelegate = () =>
                    {
                        DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.NULL;
                        SetPanel();
                    };
                }
                break;
            case DelayTimeTipsData.DelayTimeType.ArmyBuildingTip:
                OccupyArmyBuildingPanelControl  occupyArmyPanel = GUIManager.Instance.AddAndGetUIView(UIConfig.OccupyArmyBuildingPanel).GetComponent<OccupyArmyBuildingPanelControl>();
                if (occupyArmyPanel != null)
                {
                    occupyArmyPanel.SetData(DelayTimeTipsData.missionIdA, DelayTimeTipsData.goodsOfArmy, DelayTimeTipsData.stateA);
                    occupyArmyPanel.CloseDelegate = () =>
                    {
                        DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.NULL;
                        SetPanel();
                    };
                }
                break;
            case DelayTimeTipsData.DelayTimeType.ResourceBuildingTip:
                OccupyGoldBuildingPanelControl occupyResourcePanel = GUIManager.Instance.AddAndGetUIView(UIConfig.OccupyGoldBuildingPanel).GetComponent<OccupyGoldBuildingPanelControl>();
                if (occupyResourcePanel != null)
                {
                    occupyResourcePanel.SetData(DelayTimeTipsData.goodsOfResource, DelayTimeTipsData.stateR);
                    occupyResourcePanel.CloseDelegate = () =>
                    {
                        DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.NULL;
                        SetPanel();
                    };
                }
                break;
            case DelayTimeTipsData.DelayTimeType.NULL:
                    GuideStatic.StartGuide();
                break;
            default:
                break;
        }
    }


    private void OnShowRewardTips()
    {
        UILabel ui = rewardItem.transform.Find("tips").GetComponent<UILabel>();
        //if (Application.loadedLevelName == "3_GameCity")
        //{
        //    ui.text = UITextConfig.Instance.GetUIText("SportGetRewardTips1");
        //    return;
        //}
        if (Global.BATTLESTATE == Global.BattleState.SportBattle)
        {
            ui.text = UITextConfig.Instance.GetUIText("SportGetRewardTips1");
        }
        else if (Global.BATTLESTATE == Global.BattleState.TheSiegeBattle && DelayTimeTipsData.ISwin == true)
        {
            ui.text = UITextConfig.Instance.GetUIText("TheSiegeBattleWinTips");
        }
        else if (Global.BATTLESTATE == Global.BattleState.TheSiegeBattle && DelayTimeTipsData.ISwin == false)
        {
            ui.text = UITextConfig.Instance.GetUIText("TheSiegeBattleFileTips");
        }
        else if (Global.BATTLESTATE == Global.BattleState.TrialBattle)
        {
            ui.text = UITextConfig.Instance.GetUIText("SportGetRewardTips2");
        }
        else
        {
            int length = XMLManager.FightOverTextLoad.GetFightTextLength();
            if (ui && length > 0)
            {
                int random = Random.Range(0, length);
                ui.text = XMLManager.FightOverTextLoad.GetFightInfo(random);
            }
        }
    }

    private IEnumerator StartLoadAndCreateTexture()
    {
        UITexture bg = knight.transform.Find("bg6").GetComponent<UITexture>();
        UITexture city = knight.transform.Find("city").GetComponent<UITexture>();
        bg.shader = Shader.Find("Unlit/Transparent Colored");
        city.shader = Shader.Find("Unlit/Transparent Colored");
        WWW wwwBG = new WWW(ResourceManager.GetParamFullPathAtMD5("Texture", "hero_zhuchengshengji_diguang_00")); 
        yield return wwwBG;
        if (wwwBG.error != null || wwwBG == null || wwwBG.assetBundle == null)
        {
            bg.gameObject.SetActive(false);
            wwwBG.assetBundle.Unload(true);
            wwwBG.Dispose();
            Resources.UnloadUnusedAssets();
            SetPanel();
        }
        else
        {
            Texture bgTure = wwwBG.assetBundle.MainAsset() as Texture;
            bg.mainTexture = bgTure;
            bg.gameObject.SetActive(true);
            bg.transform.localScale = new Vector3(401, 198, 0);
            string str = "";
            switch (RoleInfo.castleStyle)
            {
                case 0:
                    str = ResourceManager.GetParamFullPathAtMD5("Texture", "hero_zhuchengshengji_renlei_03");
                    break;
                case 1:
                    str = ResourceManager.GetParamFullPathAtMD5("Texture", "hero_zhuchengshengji_jingling_02");
                    break;
                case 2:
                    str = ResourceManager.GetParamFullPathAtMD5("Texture", "hero_zhuchengshengji_yaman_05");
                    break;
                case 3:
                    str = ResourceManager.GetParamFullPathAtMD5("Texture", "hero_zhuchengshengji_wangling_04");
                    break;
                default:
                    break;
            }
            if (!str.Equals(""))
            {
                WWW wwwCity = new WWW(str);
                yield return wwwCity;
                if (wwwCity.error != null)
                {
                    bg.gameObject.SetActive(false);
                    wwwBG.assetBundle.Unload(true);
                    wwwBG.Dispose();
                    Resources.UnloadUnusedAssets();
                    SetPanel();
                }
                else
                {
                    Texture cityTure = wwwCity.assetBundle.MainAsset() as Texture;
                    city.mainTexture = cityTure;
                    city.gameObject.SetActive(true);
                    city.transform.localScale = new Vector3(cityTure.width, cityTure.height, 0);
                    UIEventListener.Get(knight.transform.Find("KnightUpBg").gameObject).onClick = null;
                    UIEventListener.Get(knight.transform.Find("KnightUpBg").gameObject).onClick += delegate
                    {
                        knight.SetActive(false);
                        DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.NULL;
                        city.mainTexture = null;
                        wwwCity.assetBundle.Unload(true);
                        wwwCity.Dispose();
                        city.gameObject.SetActive(false);

                        bg.mainTexture = null;
                        bg.gameObject.SetActive(false);
                        wwwBG.assetBundle.Unload(true);
                        wwwBG.Dispose();
                        Resources.UnloadUnusedAssets();
                        SetPanel();
                    };
                }
            }
            else
            {
                knight.SetActive(false);
                bg.mainTexture = null;
                bg.gameObject.SetActive(false);
                wwwBG.assetBundle.Unload(true);
                wwwBG.Dispose();
                Resources.UnloadUnusedAssets();
                SetPanel();
            }
        }
    }

    private IEnumerator CreateDescribes(List<string> list)
    {
        GameObject parentGameObject = knight.transform.Find("describe").gameObject;
        GameObject itemGameObject = knight.transform.Find("item").gameObject;
        int temp = 0;
        while (parentGameObject.transform.childCount > 0)
            NGUITools.Destroy(parentGameObject.transform.GetChild(0).gameObject);
        if (list.Count > 4)
        {
            temp = -1;
            knight.transform.Find("KnightUpContent").localPosition = new Vector3(0f, 30f, 0f);
        }
        else
        {
            temp = 0;
            knight.transform.Find("KnightUpContent").localPosition = new Vector3(0f, 0f, 0f);
        }
        foreach (string item in list)
        {
            GameObject go = NGUITools.AddChild(parentGameObject, itemGameObject);
            UILabel ui = go.transform.Find("Label").GetComponent<UILabel>();
            ui.text = item;
            go.SetActive(true);
            go.transform.Find("bg").localPosition = new Vector3(ui.relativeSize.x * ui.transform.localScale.x / 2 + 20f, 0, -0.1f);
            go.transform.localPosition = new Vector3(0, temp * 40 * -1, 0);
            TweenAlpha.Begin(go, 10, 1);
            temp++;
            yield return new WaitForSeconds(.5f);
        }
    }

    private IEnumerator AddFrameEffect(string name)
    {
        WWW atlasStream = new WWW(ResourceManager.GetParamFullPathAtMD5("Effect", name));
        yield return atlasStream;
        GameObject atlasObject = atlasStream.assetBundle.MainAsset() as GameObject;
        atlasStream.assetBundle.Unload(false);//拿到资源本体后立即释放到ab的内存镜像
        if (!transform.Find("FrameEffect"))
        {
            GameObject frameEffect = NGUITools.AddChild(gameObject, new GameObject("FrameEffect"));
            frameEffect.AddComponent<UISprite>();
            frameEffect.AddComponent<UISpriteAnimation>();
        }
        UISprite effectSprite = transform.Find("FrameEffect").GetComponent<UISprite>();
        effectSprite.atlas = atlasObject.GetComponent<UIAtlas>();
        transform.Find("FrameEffect").GetComponent<UISpriteAnimation>().Reset();
    }
}
