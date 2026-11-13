using UnityEngine;
using System.Collections;
using System.Threading;
using System.Collections.Generic;
using Resource;

public class ReceiveMessageOfFight : ControlBase, EventManager.EventProcessInterface
{
    private bool loadingBattle;
    private readonly Queue<System.Action> pendingInitialNotifications = new Queue<System.Action>();

    private void ClearInitialNotifications()
    {
        loadingBattle = false;
        pendingInitialNotifications.Clear();
    }

    private bool DeferInitialNotification(System.Action apply, string notification)
    {
        if (!loadingBattle) return false;
        pendingInitialNotifications.Enqueue(apply);
        Debug.Log("Migration initial battle notification queued: " + notification);
        return true;
    }

    public ReceiveMessageOfFight()
        : base()
    {

    }

    #region override method
    public override void PostInit()
    {
        base.PostInit();
        EventManager.RegisterEvent(ObjectEvent.CHARACHER_SCENE, this);
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        var change = param as ChangerSceneParam;
        if (evt == ObjectEvent.CHARACHER_SCENE && change != null && change.LoadSceneName != "1_GameRun")
            ClearInitialNotifications();
    }

    public override void Update()
    {
        if (!loadingBattle || Application.loadedLevelName != "1_GameRun" ||
            InitToFight.Instance == null || !InitToFight.Instance.bCreateArmy ||
            ReadyToFight.Instance == null || RunToFight.Instance == null ||
            AttackToFight.Instance == null || MagicOfHero.Instance == null ||
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel) == null)
            return;
        loadingBattle = false;
        int count = pendingInitialNotifications.Count;
        while (pendingInitialNotifications.Count != 0)
            pendingInitialNotifications.Dequeue()();
        Debug.Log("Migration initial battle notifications applied count=" + count);
    }
    #endregion

    #region receive server message

    /// <summary>
    /// 处理战斗开始消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnStartFightMessage(MessageBody messageBody)
    {
        StartFightResponse resp = (StartFightResponse)messageBody;
        if (resp.getResult() == 1)
        {
            ClearInitialNotifications();
            loadingBattle = true;
            Global.resp = (StartFightResponse)messageBody;
            List<AssetConfig> assetBundleList = new List<AssetConfig>();

            AssetConfig mapAsset = new AssetConfig();
            mapAsset.AssetId = Global.FIGHT_MAP;
            mapAsset.AssetName = Global.FIGHT_MAP;
            mapAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("MapOfFight", Global.FIGHT_MAP);
            mapAsset.AssetType = "other";
            assetBundleList.Add(mapAsset);

            AssetConfig effectStarFightAsset = new AssetConfig();
            effectStarFightAsset.AssetId = "effect_zdks";
            effectStarFightAsset.AssetName = "effect_zdks";
            effectStarFightAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("Effects", "effect_zdks");
            effectStarFightAsset.AssetType = "other";
            assetBundleList.Add(effectStarFightAsset);

            AssetConfig effectAction = new AssetConfig();
            effectAction.AssetId = "effects_action";
            effectAction.AssetName = "effects_action";
            effectAction.AssetPath = ResourceManager.GetParamFullPathAtMD5("Effects", "effects_action");
            effectAction.AssetType = "other";
            assetBundleList.Add(effectAction);

            AssetConfig effectBlueAsset = new AssetConfig();
            effectBlueAsset.AssetId = "effects_rolehalo_blue";
            effectBlueAsset.AssetName = "effects_rolehalo_blue";
            effectBlueAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("Effects", "effects_rolehalo_blue");
            effectBlueAsset.AssetType = "other";
            assetBundleList.Add(effectBlueAsset);

            AssetConfig effectRedAsset = new AssetConfig();
            effectRedAsset.AssetId = "effects_rolehalo_red";
            effectRedAsset.AssetName = "effects_rolehalo_red";
            effectRedAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("Effects", "effects_rolehalo_red");
            effectRedAsset.AssetType = "other";
            assetBundleList.Add(effectRedAsset);

            if (Global.BATTLESTATE == Global.BattleState.TheSiegeBattle || Global.BATTLESTATE == Global.BattleState.PveAndSiegeBattle)
            {
                WallPointXMLInfo wallPointXmlInfo = XMLManager.WallPoint.GetWallInfoByNo(Global.SiegeRace);

                AssetConfig cityWallAsset = new AssetConfig();
                cityWallAsset.AssetId = wallPointXmlInfo.Name;
                cityWallAsset.AssetName = wallPointXmlInfo.Name;
                cityWallAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("CityWall", wallPointXmlInfo.Name);
                cityWallAsset.AssetType = "other";
                assetBundleList.Add(cityWallAsset);

                AssetConfig catapultAsset = new AssetConfig();
                catapultAsset.AssetId = "catapult";
                catapultAsset.AssetName = "catapult";
                catapultAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("CityWall", "attack");
                catapultAsset.AssetType = "other";
                assetBundleList.Add(catapultAsset);

                AssetConfig effectOfArrow = new AssetConfig();
                effectOfArrow.AssetId = "jiantou";
                effectOfArrow.AssetName = "jiantou";
                effectOfArrow.AssetPath = ResourceManager.GetParamFullPathAtMD5("CityWall", "jiantou");
                effectOfArrow.AssetType = "other";
                assetBundleList.Add(effectOfArrow);

                AssetConfig effectOfBroken = new AssetConfig();
                effectOfBroken.AssetId = "effect_broken";
                effectOfBroken.AssetName = "effect_broken";
                effectOfBroken.AssetPath = ResourceManager.GetParamFullPathAtMD5("CityWall", "effect_broken");
                effectOfBroken.AssetType = "other";
                assetBundleList.Add(effectOfBroken);
            }
            foreach (RoleRes roleRes in resp.getRoleList())
            {
                if (roleRes.getHeroId() != 0)
                {
                    HeroInfo heroInfo = XMLManager.HeroInfo.GetHeroInfoByNo(roleRes.getHeroId());
                    AssetConfig heroAsset = new AssetConfig();
                    heroAsset.AssetId = heroInfo.HeroModel;
                    heroAsset.AssetName = heroInfo.HeroModel;
                    heroAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("Role", heroInfo.HeroModel);
                    heroAsset.AssetType = "other";
                    assetBundleList.Add(heroAsset);
                }


                if (roleRes.getSkillInfos() != "")
                {
                    string[] heroSkillInfo = roleRes.getSkillInfos().Split(',');
                    for (int i = 0; i < heroSkillInfo.Length; i++)
                    {
                        int skillId = int.Parse(heroSkillInfo[i].Split(':')[0]);
                        AssetConfig heroSkillAsset = new AssetConfig();
                        HeroMagicInfo heroMagicinfo = XMLManager.HeroMagic.GetMagicByNo(skillId);
                        if (heroMagicinfo.No == 410030)
                        {
                            ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(229002);
                            AssetConfig armyCallAsset = new AssetConfig();
                            armyCallAsset.AssetId = armyInfo.getModel();
                            armyCallAsset.AssetName = armyInfo.getModel();
                            armyCallAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("Role", armyInfo.getModel());
                            armyCallAsset.AssetType = "other";
                            assetBundleList.Add(armyCallAsset);
                        }
                        string[] effectName = heroMagicinfo.Effect.Split(';');
                        for (int j = 0; j < effectName.Length; j++)
                        {
                            heroSkillAsset.AssetId = effectName[j];
                            heroSkillAsset.AssetName = effectName[j];
                            heroSkillAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("Effects", effectName[j]);
                            heroSkillAsset.AssetType = "other";
                            assetBundleList.Add(heroSkillAsset);
                        }

                    }
                }
            }

            foreach (StartFightRes responseList in resp.getList())
            {
                if (!responseList.getArmyType().ToString().StartsWith("5"))
                {
                    ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(responseList.getArmyType());
                    AssetConfig armyAsset = new AssetConfig();
                    armyAsset.AssetId = armyInfo.getModel();
                    armyAsset.AssetName = armyInfo.getModel();
                    armyAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("Role", armyInfo.getModel());
                    armyAsset.AssetType = "other";
                    assetBundleList.Add(armyAsset);

                    if (armyInfo.getAttackEffect() != "")
                    {
                        AssetConfig attackEffectAsset = new AssetConfig();
                        attackEffectAsset.AssetId = armyInfo.getAttackEffect();
                        attackEffectAsset.AssetName = armyInfo.getAttackEffect();
                        attackEffectAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("Effects", armyInfo.getAttackEffect());
                        attackEffectAsset.AssetType = "other";
                        assetBundleList.Add(attackEffectAsset);
                    }
                    if (armyInfo.AttackedEffect != "")
                    {
                        AssetConfig attackedEffectAsset = new AssetConfig();
                        attackedEffectAsset.AssetId = armyInfo.AttackedEffect;
                        attackedEffectAsset.AssetName = armyInfo.AttackedEffect;
                        attackedEffectAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("Effects", armyInfo.AttackedEffect);
                        attackedEffectAsset.AssetType = "other";
                        assetBundleList.Add(attackedEffectAsset);
                    }

                    ArmySkillInfo armySkillInfo = XMLManager.ArmySkillInfo.GetArmySkillByNo(armyInfo.ArmySkill);

                    if (armySkillInfo != null && armySkillInfo.Effect != "" && armySkillInfo.Effect != "effect_gulong" && armySkillInfo.Effect != "effect_lvlong")
                    {
                        AssetConfig armySkillOne = new AssetConfig();
                        armySkillOne.AssetId = armySkillInfo.Effect;
                        armySkillOne.AssetName = armySkillInfo.Effect;
                        armySkillOne.AssetPath = ResourceManager.GetParamFullPathAtMD5("Effects", armySkillInfo.Effect);
                        armySkillOne.AssetType = "other";
                        assetBundleList.Add(armySkillOne);
                    }

                    ArmySkillInfo armySkillInfoTwo = XMLManager.ArmySkillInfo.GetArmySkillByNo(armyInfo.ArmySkill2);
                    if (armySkillInfoTwo != null && armySkillInfoTwo.Effect != "")
                    {
                        AssetConfig armySkillTwo = new AssetConfig();
                        armySkillTwo.AssetId = armySkillInfoTwo.Effect;
                        armySkillTwo.AssetName = armySkillInfoTwo.Effect;
                        armySkillTwo.AssetPath = ResourceManager.GetParamFullPathAtMD5("Effects", armySkillInfoTwo.Effect);
                        armySkillTwo.AssetType = "other";
                        assetBundleList.Add(armySkillTwo);
                    }
                }

            }
            //光照贴图
            AssetConfig lightmapAsset = new AssetConfig();
            lightmapAsset.AssetId = "";
            lightmapAsset.AssetType = "other";
            lightmapAsset.AssetName = Global.FIGHT_LIGHTMAP;
            lightmapAsset.AssetPath = ResourceManager.GetParamFullPathAtMD5("Lightmap", Global.FIGHT_LIGHTMAP);
            assetBundleList.Add(lightmapAsset);

            StartFight(assetBundleList);
        }
    }

    /// <summary>
    /// 切换到战斗场景
    /// </summary>
    private void StartFight(List<AssetConfig> loadAsset)
    {
        ChangerSceneParam sceneParam = new ChangerSceneParam();
        sceneParam.ChangerScene = UIConfig.GameRunScenes;
        sceneParam.AssetList = loadAsset;
        sceneParam.LoadSceneName = "1_GameRun";                              //这句话就是切换的场景
        EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
    }

    /// <summary>
    /// 处理倒计时开始消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnTimerDownMessage(MessageBody messageBody)
    {
        if (DeferInitialNotification(() => OnTimerDownMessage(messageBody), "OnTimerDownMessage")) return;

    }

    /// <summary>
    /// 处理当前部队移动的消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGroupTurnMessage(MessageBody messageBody)
    {
        if (loadingBattle)
        {
            pendingInitialNotifications.Enqueue(() => ApplyGroupTurnMessage(messageBody));
            Debug.Log("Migration initial battle notification queued: group turn");
            return;
        }
        ApplyGroupTurnMessage(messageBody);
    }

    private void ApplyGroupTurnMessage(MessageBody messageBody)
    {
        Global.mGroupTurnResp = (GroupTurnResponse)messageBody;
        if (Global.mGroupTurnResp.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId && Global.mYetUsedSkill)
        {
            Global.mIsMeAtion = true;
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(true);
        }
        else
        {
            Global.mIsMeAtion = false;
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(false);
        }
        if (!Global.mIsUseSkill && Global.mGroupTurnResp.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
        {
            RunToFight.Instance.CurAtionArmy(Global.mGroupTurnResp);
        }
        GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().ArmyIconMove();
        if (Global.BATTLESTATE == Global.BattleState.SportBattle)
        {
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().ShowCountDown(true);
        }
    }

    /// <summary>
    /// 处理部队移动的消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGroupMoveMessage(MessageBody messageBody)
    {
        if (DeferInitialNotification(() => OnGroupMoveMessage(messageBody), "OnGroupMoveMessage")) return;
        if (Global.BATTLESTATE == Global.BattleState.SportBattle)
        {
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().ShowCountDown(false);
        }
        GroupMoveResponse resp = (GroupMoveResponse)messageBody;
        ReadyToFight.Instance.bCloseAll = true;
        RunToFight.Instance.ArmyMove(resp);
        StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(resp.getGroupId());
        if (res.getRoleId() != ModelManager.GetModel<RoleModelManager>().MainRoleId || AttackToFight.Instance.bIsAuto)
        {
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().SetCurArmyIcon(resp.getGroupId());
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().ArmyIconMove();
        }
        if (GUIManager.Instance.GetUIView(UIConfig.MagicBookPanel))
        {
            GUIManager.Instance.GetUIView(UIConfig.MagicBookPanel).GetComponent<MagicOfBookControl>().ClosePanel();
        }
        if (res.getRoleId() != ModelManager.GetModel<RoleModelManager>().MainRoleId)
        {
            Global.mIsMeAtion = false;
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(false);
        }
        else
        {
            Global.mIsMeAtion = true;
            if (AttackToFight.Instance.bIsAuto)
            {
                GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(false);
            }
            else
            {
                GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(true);
            }
        }
    }

    /// <summary>
    /// 处理部队攻击的消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGroupAttackMessage(MessageBody messageBody)
    {
        if (DeferInitialNotification(() => OnGroupAttackMessage(messageBody), "OnGroupAttackMessage")) return;
        if (Global.BATTLESTATE == Global.BattleState.SportBattle)
        {
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().ShowCountDown(false);
        }
        AttackToFight.Instance.bUseSkill = false;
        Global.mCurAttacked = true;
        GroupAttackResponse resp = (GroupAttackResponse)messageBody;
        ReadyToFight.Instance.bCloseAll = true;
        AttackToFight.Instance.ActionList = resp.getActionList();
        //Debug.Log("被攻击:"+resp.getDestGroupId());
        AttackToFight.Instance.ArmyMoveAndAttack(resp.getGroupId(), resp.getDestGroupId(), resp.getStartX(), resp.getStartY(), resp.getEndX(), resp.getEndY(), resp.getSkillId(), resp.getPath());
        ReadyToFight.Instance.GetSurplus(resp.getDestGroupId());
        StartFightRes res = ReadyToFight.Instance.GetStartFightResInfoByGroupId(resp.getGroupId());
        if (res.getRoleId() != ModelManager.GetModel<RoleModelManager>().MainRoleId || AttackToFight.Instance.bIsAuto)
        {
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().SetCurArmyIcon(resp.getGroupId());
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().ArmyIconMove();
        }
        if (GUIManager.Instance.GetUIView(UIConfig.MagicBookPanel))
        {
            GUIManager.Instance.GetUIView(UIConfig.MagicBookPanel).GetComponent<MagicOfBookControl>().ClosePanel();
        }
    }

    /// <summary>
    /// 处理部队防御消息
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGroupDefense(MessageBody messageBody)
    {
        if (DeferInitialNotification(() => OnGroupDefense(messageBody), "OnGroupDefense")) return;
        // Debug.Log("Receive OnGroupDefense Message");
    }

    /// <summary>
    /// 处理角色战斗类型切换(自动/手动)
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnRoleAutoChange(MessageBody messageBody)
    {
        if (DeferInitialNotification(() => OnRoleAutoChange(messageBody), "OnRoleAutoChange")) return;
        if (AttackToFight.Instance.bIsAuto)
        {
            AttackToFight.Instance.bIsAuto = false;
            if (Global.mIsMeAtion && Global.mYetUsedSkill)
            {
                GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(true);
            }
            else
            {
                GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(false);
            }
        }
        else
        {
            AttackToFight.Instance.bIsAuto = true;
            if (GUIManager.Instance.GetUIView(UIConfig.MagicBookPanel))
            {
                GUIManager.Instance.GetUIView(UIConfig.MagicBookPanel).GetComponent<MagicOfBookControl>().ClosePanel();
            }
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(false);
        }
        GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().SetIsAutoFight(AttackToFight.Instance.bIsAuto);
    }

    /// <summary>
    /// 处理角色使用技能（响应）
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnRoleSkillAttack(MessageBody messageBody)
    {
        if (DeferInitialNotification(() => OnRoleSkillAttack(messageBody), "OnRoleSkillAttack")) return;
        ReadyToFight.Instance.bCloseAll = false;
        RoleSkillAttackResponse resp = (RoleSkillAttackResponse)messageBody;
        AttackToFight.Instance.bUseSkill = true;
        AttackToFight.Instance.PlayAttackedBySkill(resp.getDestGroupId());
        if (resp.getSkillId() > 0)
        {

        }
    }

    /// <summary>
    /// 怒气值刷新
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnRoleAngerValue(MessageBody messageBody)
    {
        if (DeferInitialNotification(() => OnRoleAngerValue(messageBody), "OnRoleAngerValue")) return;
        RoleAngerValueResponse resp = (RoleAngerValueResponse)messageBody;
    }

    /// <summary>
    /// 战斗回合
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnFightRound(MessageBody messageBody)
    {
        if (loadingBattle)
        {
            pendingInitialNotifications.Enqueue(() => ApplyFightRound(messageBody));
            Debug.Log("Migration initial battle notification queued: round");
            return;
        }
        ApplyFightRound(messageBody);
    }

    private void ApplyFightRound(MessageBody messageBody)
    {
        Global.mYetUsedSkill = true;
        FightCountResponse resp = (FightCountResponse)messageBody;
        MagicOfHero.Instance.mRoundCount = resp.getRound();
        if (GUIManager.Instance.GetUIView(UIConfig.BattleRoundPanel) != null)
        {
            GUIManager.Instance.AddUIView(UIConfig.BattleRoundPanel);
            GUIManager.Instance.GetUIView(UIConfig.BattleRoundPanel).GetComponent<BattleRoundPanelControl>().SetCurRound(resp.getRound());
        }
        AttackToFight.Instance.AttackEdAndDead(resp.getBuffer());
        if (!AttackToFight.Instance.bIsAuto && Global.mIsMeAtion)
        {
            GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(true);
        }
    }

    /// <summary>
    /// 英雄使用技能的响应
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnHeroUseSkill(MessageBody messageBody)
    {
        if (DeferInitialNotification(() => OnHeroUseSkill(messageBody), "OnHeroUseSkill")) return;
        HeroSkillResponse resp = (HeroSkillResponse)messageBody;
        List<SkillAttackInfo> skillAttackInfo = new List<SkillAttackInfo>();
        List<StartFightRes> startFightResCallInfo = new List<StartFightRes>();
        foreach (SkillAttackInfo skillAttack in resp.getList())
        {
            skillAttackInfo.Add(skillAttack);
            //Debug.Log("NiShit:" + skillAttack.getGroupId() + "," + skillAttack.getRestHp() + "," + skillAttack.getCutHp() + "," + skillAttack.getCutMember());
        }
        foreach (StartFightRes startFightRes in resp.getList2())
        {
            startFightResCallInfo.Add(startFightRes); 
           // Debug.Log("NiShit2:" + startFightRes.getGroupId() + "," + startFightRes.getInitMembers() + "," + startFightRes.getMoveRange() + "," + startFightRes.getInitHp());
        }
        //Debug.Log("UsedSkillId:" + resp.getSkillId());
        if (resp.getList().Count != 0 || resp.getList2().Count != 0)
        {
            Global.mYetUsedSkill = false;
            Global.mIsUseSkill = false;
        }
        MagicOfHero.Instance.ShowHeroSkill(resp.getSkillId(), skillAttackInfo, startFightResCallInfo);

        GUIManager.Instance.GetUIView(UIConfig.BattlePanel).GetComponent<BattleUIControl>().BoolCanOnClickSkillChoose(false);
    }

    /// <summary>
    /// 消除Buff的响应
    /// </summary>
    public void OnRemoveBuff(MessageBody messageBody)
    {
        if (DeferInitialNotification(() => OnRemoveBuff(messageBody), "OnRemoveBuff")) return;
        HeroSkillClearRespone resp = (HeroSkillClearRespone)messageBody;
        MagicOfHero.Instance.RemoveBuff(resp.getCountId());
    }

    /// <summary>
    /// 战斗结束消息（响应）
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnEndFightMessage(MessageBody messageBody)
    {
        if (DeferInitialNotification(() => OnEndFightMessage(messageBody), "OnEndFightMessage")) return;
        ClearInitialNotifications();
        EndFightResponse resp = (EndFightResponse)messageBody;
        if (Application.loadedLevelName.Equals("2_GamePVE"))//如果在PVE场景里面，就证明是快速结束战斗
        {
            int targetHeroId = XMLManager.FightInfo.GetFightInfo(resp.getFightInfoId()).HeroId;
            GameOver(resp.getWinnerId(), resp.getList(), resp.getHeroId(), targetHeroId, resp.getDropItems(), resp.getHeroExp(), resp.getRepute(), resp.getFtype(), resp.getResource());
            return;
        }
        if (resp.getFtype() == Global.PveFightType || resp.getFtype() == Global.PveTowerFightType)
        {
            int targetHeroId = XMLManager.FightInfo.GetFightInfo(resp.getFightInfoId()).HeroId;
            AttackToFight.Instance.GameOver(resp.getWinnerId(), resp.getList(), resp.getHeroId(), targetHeroId, resp.getDropItems(), resp.getHeroExp(), resp.getRepute(), resp.getFtype(), resp.getResource());
        }
        else if (resp.getFtype() == Global.PvpFightType)
        {
            AttackToFight.Instance.GameOver(resp.getWinnerId(), resp.getList(), resp.getHeroId(), resp.getTargetHeroId(), resp.getDropItems(), resp.getHeroExp(), resp.getRepute(), resp.getFtype(), resp.getResource());
        }
        else if (resp.getFtype() == Global.TheSiegeFightType)
        {
            AttackToFight.Instance.GameOver(resp.getWinnerId(), resp.getList(), resp.getHeroId(), resp.getTargetHeroId(), resp.getDropItems(), resp.getHeroExp(), resp.getRepute(), resp.getFtype(), resp.getResource());
      
        }
       
    }

    /// <summary>
    /// 处理游戏结束的消息
    /// </summary>
    /// <param name="winnerId"></param>
    /// <param name="endList"></param>
    /// <param name="heroId"></param>
    /// <param name="targetHeroId"></param>
    /// <param name="dropItem"></param>
    /// <param name="heroIdExp"></param>
    /// <param name="repute"></param>
    /// <param name="ftype"></param>
    /// <param name="resource"></param>
    public void GameOver(int winnerId, ArrayList endList, int heroId, int targetHeroId, string dropItem, int heroIdExp, int repute, int ftype, string resource)
    {
        List<GroupVo2> myLostList = new List<GroupVo2>();
        List<GroupVo2> otherLostList = new List<GroupVo2>();
        bool isWin;
        if (winnerId == ModelManager.GetModel<RoleModelManager>().MainRoleId)
        {
            isWin = true;
           
        }
        else
        {
            isWin = false;
        }
        foreach (GroupVo2 vo2 in endList)
        {
            if (vo2.getRoleId() == ModelManager.GetModel<RoleModelManager>().MainRoleId)
            {
                myLostList.Add(vo2);
            }
            else
            {
                otherLostList.Add(vo2);
            }

        }
        List<FightOverRewardItemInfo> info = new List<FightOverRewardItemInfo>();

        if (dropItem != "")
        {
            string[] dropItems = dropItem.Split(';');
            if (dropItems != null && dropItems.Length > 0)
            {
                for (int idx = 0; idx < dropItems.Length; idx++)
                {
                    if (dropItems[idx].Length <= 2)
                        continue;
                    FightOverRewardItemInfo item = new FightOverRewardItemInfo();
                    item.RewardId = int.Parse(dropItems[idx].Split(':')[0]);
                    item.RewardNum = int.Parse(dropItems[idx].Split(':')[1]);
                    info.Add(item);
                }
            }
        }
        GUIManager.Instance.AddUIView(UIConfig.BattleOverPanel);
        GUIManager.Instance.GetUIView(UIConfig.BattleOverPanel).GetComponent<FightOverControl>().SetDate(isWin, myLostList, otherLostList, heroId, targetHeroId, info, heroIdExp, repute, ftype, resource);
    }

    #endregion
}
