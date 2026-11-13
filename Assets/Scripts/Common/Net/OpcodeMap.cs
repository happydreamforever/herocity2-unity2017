﻿using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;


public static class OpcodeMap
{
    private static Dictionary<int, NetPackBinaryCallback> binMap;
    private static Dictionary<int, NetPackJsonCallback> jsonMap; //处理Json格式(暂时没用)
    private static Dictionary<MSGID_S2C, string> opcode2act;

    static OpcodeMap()
    {
        Dictionary<MSGID_S2C, string> dictionary = new Dictionary<MSGID_S2C, string>();
        dictionary.Add(MSGID_S2C.S2C_USER_LOGIN_RESP, "SceneControl.OnUserLoginResp");
        dictionary.Add(MSGID_S2C.S2C_RESULT_RESP, "SceneControl.OnGlobalErrResp");
        dictionary.Add(MSGID_S2C.S2C_USER_LOGINOUT_RESP, "SceneControl.OnUserLoginoutResp");
        dictionary.Add(MSGID_S2C.S2C_USER_VERIFY_RESP, "SceneControl.OnUserVerifyResp");
        dictionary.Add(MSGID_S2C.S2C_FIGHT_INTO_RESP, "ReceiveMessageOfFight.OnStartFightMessage");
        dictionary.Add(MSGID_S2C.S2C_FIGHT_START_TIMER_RESP, "ReceiveMessageOfFight.OnTimerDownMessage");
        dictionary.Add(MSGID_S2C.S2C_FIGHT_ALLOW_MOVE_RESP, "ReceiveMessageOfFight.OnGroupTurnMessage");
        dictionary.Add(MSGID_S2C.S2C_FIGHT_ROLE_MOVE_RESP, "ReceiveMessageOfFight.OnGroupMoveMessage");
        dictionary.Add(MSGID_S2C.S2C_FIGHT_ATTACK_RESP, "ReceiveMessageOfFight.OnGroupAttackMessage");
        dictionary.Add(MSGID_S2C.S2C_FIGHT_DEFENSE_RESP, "ReceiveMessageOfFight.OnGroupDefense");
        dictionary.Add(MSGID_S2C.S2C_FIGHT_CHANGEFIGHTTYPE_RESP, "ReceiveMessageOfFight.OnRoleAutoChange");
        dictionary.Add(MSGID_S2C.S2C_ROLE_ATTACKSKILL_RESP, "ReceiveMessageOfFight.OnRoleSkillAttack");
        dictionary.Add(MSGID_S2C.S2C_ROLE_ANGERVALUE_RESP, "ReceiveMessageOfFight.OnRoleAngerValue");
        dictionary.Add(MSGID_S2C.S2C_FIGHT_ROUND, "ReceiveMessageOfFight.OnFightRound");
        dictionary.Add(MSGID_S2C.S2C_HERO_USESKILL_RESP, "ReceiveMessageOfFight.OnHeroUseSkill");
        dictionary.Add(MSGID_S2C.S2C_HERO_REBUFF_RESP, "ReceiveMessageOfFight.OnRemoveBuff");
        dictionary.Add(MSGID_S2C.S2C_FIGHT_OVER_RESP, "ReceiveMessageOfFight.OnEndFightMessage");
        dictionary.Add(MSGID_S2C.S2C_GET_BACKPACK_RESP, "BackpackEventManager.GetBackpackInfo");
        dictionary.Add(MSGID_S2C.S2C_SORT_BACKPACK_RESP, "BackpackEventManager.GetBackpackInfo");
        dictionary.Add(MSGID_S2C.S2C_EXPEND_BACKPACK_RESP, "BackpackEventManager.BackpackExpend");
        dictionary.Add(MSGID_S2C.S2C_USE_BACKPACK_RESP, "BackpackEventManager.BackpackSingleItemOper");
        dictionary.Add(MSGID_S2C.S2C_SELL_BACKPACK_RESP, "BackpackEventManager.BackpackSingleItemOper");
        dictionary.Add(MSGID_S2C.S2C_OPEN_TREASUREBOX_RESP, "BackpackEventManager.OpenTreasureBoxResp");
        dictionary.Add(MSGID_S2C.S2C_OPEN_TMPARMYITEM_RESP, "BackpackEventManager.GiveArmyUseResp");
        dictionary.Add(MSGID_S2C.S2C_OPEN_BCITEM_RESP, "BackpackEventManager.BattleMedalUseResp");
        dictionary.Add(MSGID_S2C.S2C_USE_VIPCARD_RESP, "BackpackEventManager.OnVipCardUsed");
        dictionary.Add(MSGID_S2C.S2C_EMBATTLE_ARMYLAY_RESP, "ReceiveMessageOfEmbattle.OnEmbattleInit");
        dictionary.Add(MSGID_S2C.S2C_EMBATTLE_ARMYLAYCOMP_RESP, "ReceiveMessageOfEmbattle.OnEmbattleComplete");
        dictionary.Add(MSGID_S2C.S2C_BUY_SOLDIER_RESP, "ReceiveMessageOfEmbattle.OnBuySoldierComplete");
        //dictionary.Add(MSGID_S2C.S2C_PVE_INTO_MISSION_COPY_RESP, "SceneControl.OnChangeScene");
        dictionary.Add(MSGID_S2C.S2C_HERO_REFRESHINFO_RESP, "ReceiveMessageOfHeroPanel.OnRefreshHeroInfo");
        dictionary.Add(MSGID_S2C.S2C_HERO_INFOLIST_RESP, "ReceiveMessageOfHeroPanel.OnGetHeroListResponse");
        dictionary.Add(MSGID_S2C.S2C_HERO_DISMISSAL_RESP, "ReceiveMessageOfHeroPanel.OnFireSuccess");
        dictionary.Add(MSGID_S2C.S2C_HERO_SETFIGHT_RESP, "ReceiveMessageOfHeroPanel.OnSetToFightResp");
        dictionary.Add(MSGID_S2C.S2C_HERO_PUTON_RESP, "BackpackEventManager.EquipItem");
        dictionary.Add(MSGID_S2C.S2C_HERO_TAKEOFF_RESP, "BackpackEventManager.UnequipItem");

        dictionary.Add(MSGID_S2C.S2C_TAVERN_REFRESH_RESP, "ReceiveMessageOfTavern.OnRefreshResp");
        dictionary.Add(MSGID_S2C.S2C_TAVERN_RECRUIT_RESP, "ReceiveMessageOfTavern.OnRecruitResp");
        //英雄塔
        dictionary.Add(MSGID_S2C.S2C_HERO_TRAININFO_RESP, "ReceiveMessageOfHeroTower.HeroTrainInfoResp");
        dictionary.Add(MSGID_S2C.S2C_HERO_STARTTRAIN_RESP, "ReceiveMessageOfHeroTower.HeroStartTrainResp");
        dictionary.Add(MSGID_S2C.S2C_HERO_ADDTRAINNUM_RESP, "ReceiveMessageOfHeroTower.AddTrainNumResp");
        dictionary.Add(MSGID_S2C.S2C_HERO_IMMEDIATETRAINFINISH_RESP, "ReceiveMessageOfHeroTower.ImmediateFinishTrainResp");
        dictionary.Add(MSGID_S2C.S2C_HERO_INTERRUPTTRAIN_RESP, "ReceiveMessageOfHeroTower.InterruptTrainResp");
        dictionary.Add(MSGID_S2C.S2C_HERO_INHERIT_RESP, "ReceiveMessageOfHeroTower.HeroInheritResp");
        //dictionary.Add(MSGID_S2C.S2C_PVE_EVENT_ACTION_RESP, "SceneControl.OnEventExecute");
        //兵种召唤，升星
        dictionary.Add(MSGID_S2C.S2C_CANCONSUMESOUL_RESP, "ReceiveMessageOfArmyFuse.OnGetSoulOfCall");
        dictionary.Add(MSGID_S2C.S2C_CANCONSUMEARM_RESP, "ReceiveMessageOfArmyFuse.OnGetCanCallArm");
        dictionary.Add(MSGID_S2C.S2C_CONSUMEOFARM_RESP, "ReceiveMessageOfArmyFuse.OnGetYetCallArm");
        dictionary.Add(MSGID_S2C.S2C_ARMYFUSE_GETARMYINFO_RESP, "ReceiveMessageOfArmyFuse.OnGetArmyFuseInfo");
        dictionary.Add(MSGID_S2C.S2C_ARMYFUCE_FUSE_RESP, "ReceiveMessageOfArmyFuse.OnGetArmyCompound");
        dictionary.Add(MSGID_S2C.S2C_ARMYSTARUP_GETARMYINFO_RESP, "ReceiveMessageOfArmyFuse.OnGetArmyStarUpInfo");
        dictionary.Add(MSGID_S2C.S2C_ARMYSTARUP_RESP, "ReceiveMessageOfArmyFuse.OnGetArmyStarUpResult");
        dictionary.Add(MSGID_S2C.S2C_ARMYLUCK_RESP, "ReceiveMessageOfArmyFuse.GetLockArmy");

        //科研中心
        dictionary.Add(MSGID_S2C.S2C_CHIPLIST_RESP, "ReceiveMessageOfScientifiCenter.OnReceiveMessageChipList");
        dictionary.Add(MSGID_S2C.S2C_COMPOSECHIP_RESP, "ReceiveMessageOfScientifiCenter.OnReceiveMessageComposeChip");

        //魔法塔
        dictionary.Add(MSGID_S2C.S2C_ALL_SKILL_RESP, "ReceiveMessageOfMagicTower.OnReceiveAllSkillInfo");
        dictionary.Add(MSGID_S2C.S2C_SKILL_LEVELUP_RESP, "ReceiveMessageOfMagicTower.OnReceiveSkillLevelUp");
        dictionary.Add(MSGID_S2C.S2C_SKILL_EQUIP_RESP, "ReceiveMessageOfMagicTower.OnReceiveEquipSkill");
        dictionary.Add(MSGID_S2C.S2C_SKILL_STUDY_RESP, "ReceiveMessageOfMagicTower.OnReceiveStudySkill");
        dictionary.Add(MSGID_S2C.S2C_ONLY_RESP, "ReceiveMessageOfMagicTower.OnlyCount");
        dictionary.Add(MSGID_S2C.S2C_CHAT_MESSAGE_RESP, "ChatControl.OnReceiveChatMsg");


        dictionary.Add(MSGID_S2C.S2C_TASK_LISTINFO_RESP, "ReceiveMessageOfMission.GetTaskListResp");
        dictionary.Add(MSGID_S2C.S2C_TASK_ACCEPT_RESP, "ReceiveMessageOfMission.OnAcceptTaskResp");
        dictionary.Add(MSGID_S2C.S2C_TASK_COMPLETE_RESP, "ReceiveMessageOfMission.OnCompleteTaskResp");
        dictionary.Add(MSGID_S2C.S2C_TASK_REFRESH_RESP, "ReceiveMessageOfMission.TaskUpdate");

        dictionary.Add(MSGID_S2C.S2C_PVE_QUERY_CURR_PASSMISSION_RESP, "FightLevelControl.OnQueryPassMission");
        dictionary.Add(MSGID_S2C.S2C_PVE_CLEAN_MONSTERS_RESP, "FightLevelControl.OnClearMonsters");
        dictionary.Add(MSGID_S2C.S2C_PVE_CLEAN_MONSTERS_STATE_RESP, "FightLevelControl.OnClearMonstersStateResp");
        dictionary.Add(MSGID_S2C.S2C_PVE_ASK_INTO_LEVEL_RESP, "FightLevelControl.OnAskIntoLevel");
        dictionary.Add(MSGID_S2C.S2C_PVE_INTO_MISSION_COPY_RESP, "FightLevelControl.OnLevelDataDemand");
        dictionary.Add(MSGID_S2C.S2C_PVE_EVENT_ACTION_RESP, "FightLevelControl.OnEventExecute");
        dictionary.Add(MSGID_S2C.S2C_PVE_PASS_REWARD_RESP, "FightLevelControl.OnExplorePassRewardExecute");
        dictionary.Add(MSGID_S2C.S2C_PVE_PASS_TARGET_RESP, "FightLevelControl.OnPassTargetRewardResp");
        dictionary.Add(MSGID_S2C.S2C_PVE_LEAVE_LEVEL_RESP, "FightLevelControl.OnLeavePveScene");
        dictionary.Add(MSGID_S2C.S2C_PVE_HERO_MOVE_END_RESP, "FightLevelControl.OnHeroMove");
        dictionary.Add(MSGID_S2C.S2C_PVE_BUILDING_ARMY_JOIN_RESP, "FightLevelControl.OnArmyJionResp");
        dictionary.Add(MSGID_S2C.S2C_PVE_AUTOPVETALK_RESP, "FightLevelControl.OnPVETalkMsg");
        //游戏通信
        dictionary.Add(MSGID_S2C.S2C_SERVER_ACTIVE_RESP, "GameSystemControl.OnServerActive");
        dictionary.Add(MSGID_S2C.S2C_RECONNECT_RESP, "GameSystemControl.OnTryConnect");
        dictionary.Add(MSGID_S2C.S2C_GET_SERVER_TIME_RESP, "ServerTimeControl.OnHandleGetServerTime");

        dictionary.Add(MSGID_S2C.S2C_ROLE_FRESH_RESP, "SceneControl.OnRoleReFreshResp");
        //竞技场
        dictionary.Add(MSGID_S2C.S2C_QUERY_RANK_RESP, "ReceiveMessageOfSportField.OnGetSportFieldInfo");
        dictionary.Add(MSGID_S2C.S2C_DARE_RESP, "ReceiveMessageOfSportField.OnDare");
        dictionary.Add(MSGID_S2C.S2C_DAREWIN_RESP, "ReceiveMessageOfSportField.OnDareWin");
        dictionary.Add(MSGID_S2C.S2C_BUYTIME_RESP, "ReceiveMessageOfSportField.OnBuyChallengeNumResp");
        dictionary.Add(MSGID_S2C.S2C_QUERYBUYTIME_RESP, "ReceiveMessageOfSportField.OnQueryBuyTimeResp");
        dictionary.Add(MSGID_S2C.S2C_CLEARCD_RESP, "ReceiveMessageOfSportField.OnClearCdResp");

        //资源收取
        dictionary.Add(MSGID_S2C.S2C_HARVEST_INFO_RESP, "UISocketControl.OnRoleFreshResp");
        dictionary.Add(MSGID_S2C.S2C_TITLE_INFO_RESP, "UISocketControl.OnTitleInfoResp");
        dictionary.Add(MSGID_S2C.S2C_REFRESH_DYNAMICINFO_RESP, "UISocketControl.OnRefreshDynamicinfoResp");
        dictionary.Add(MSGID_S2C.S2C_ROLE_UPGRADE_RESP, "UISocketControl.OnRoleUpGradeResp");

        //邮件
        dictionary.Add(MSGID_S2C.S2C_MAIL_LIST_RESP, "UISocketControl.OnMailListResp");
        dictionary.Add(MSGID_S2C.S2C_MAIL_READ_RESP, "UISocketControl.OnMailReadResp");
        dictionary.Add(MSGID_S2C.S2C_MAIL_DELETE_RESP, "UISocketControl.OnMailDeleteResp");
        dictionary.Add(MSGID_S2C.S2C_MAIL_ATTACHMENT_RESP, "UISocketControl.OnMailAttachmentResp");
        dictionary.Add(MSGID_S2C.S2C_MAIL_SEND_RESP, "UISocketControl.OnSendMailResp");
        dictionary.Add(MSGID_S2C.S2C_MAIL_NEW_RESP, "UISocketControl.OnMailNewResp");
        dictionary.Add(MSGID_S2C.S2C_MAIL_NOTIFY_RESP, "UISocketControl.OnMailNotifyResp");
        dictionary.Add(MSGID_S2C.S2C_BACKPACK_FULL_RESP, "UISocketControl.BackpackFullAutoPush");
        //排行榜
        dictionary.Add(MSGID_S2C.S2C_TOP_TENZ_RESP, "UISocketControl.OnTopTenzResp");
        //体力值满后 提示
        dictionary.Add(MSGID_S2C.S2C_BUY_ACTION_RESP, "UISocketControl.OnActionFullResp");

        //战斗勋章&行动力
        dictionary.Add(MSGID_S2C.S2C_QUERY_MFPOINT_RESP, "UISocketControl.QueryMFPointResp");
        dictionary.Add(MSGID_S2C.S2C_BUY_MFPOINT_RESP, "UISocketControl.BuyMFPointResp");
        dictionary.Add(MSGID_S2C.S2C_GET_FIGHTPOINT_AWARD_RESP, "UISocketControl.GetFightPointAwardResp");
        //试练塔
        dictionary.Add(MSGID_S2C.S2C_INTOTRIALTOWER_RESP, "ReceiveMessageOfTrialTower.OnIntoTrialTower");
        dictionary.Add(MSGID_S2C.S2C_STARTCHALLENG_RESP, "ReceiveMessageOfTrialTower.OnStartCellage");
        dictionary.Add(MSGID_S2C.S2C_BUYCHllENGETIME_RESP, "ReceiveMessageOfTrialTower.OnBuyChallengeNum");
        //强化装备
        dictionary.Add(MSGID_S2C.S2C_ENHANCE_BACKPACKEQUIP_RESP, "ReceiveMessageOfEquipEnhance.BackpackEquipmentResp");
        dictionary.Add(MSGID_S2C.S2C_ENHANCE_STONELUCK_RESP, "ReceiveMessageOfEquipEnhance.GetStoneAndCharmResp");
        dictionary.Add(MSGID_S2C.S2C_ENHANCE_BUYLUCK_RESP, "ReceiveMessageOfEquipEnhance.GetStoneAndCharmResp");
        dictionary.Add(MSGID_S2C.S2C_ENHANCE_ENHANCEEQUIP_RESP, "ReceiveMessageOfEquipEnhance.EnhanceResp");
        //新手引导
        dictionary.Add(MSGID_S2C.S2C_GUIDE_RESP, "UISocketControl.OnGuideResp");
        dictionary.Add(MSGID_S2C.S2C_CREATE_ROLE_ERROR, "UISocketControl.OnCreateRoleError");

        //在线奖励
        dictionary.Add(MSGID_S2C.S2C_ONLINE_REWARD_QUERY_RESP, "OnlineRewardControl.OnOnlineRewardQuery");
        dictionary.Add(MSGID_S2C.S2C_GET_ONLINE_REWARD_RESP, "OnlineRewardControl.OnGetOnlineReward");
        //GM命令
        dictionary.Add(MSGID_S2C.S2C_GMCOMMAND_RESP, "UISocketControl.OnGMCommandResp");
        //兵种配置
        dictionary.Add(MSGID_S2C.S2C_SAVE_ARMY_PLAN_RESP, "ReceiveMessageOfEmbattle.OnSaveArmyPlan");
        dictionary.Add(MSGID_S2C.S2C_QUERY_ARMY_PLAN_RESP, "ReceiveMessageOfEmbattle.OnQueryArmyPlan");
        //礼包—连续登陆， 等级，兑换
        dictionary.Add(MSGID_S2C.S2C_QUERY_DAILY_REWARD_RESP, "ReceiveMessageOfGift.OnDailyGiftInfoResp");
        dictionary.Add(MSGID_S2C.S2C_GET_DAILY_REWARD_RESP, "ReceiveMessageOfGift.OnGetGiftResp");
        dictionary.Add(MSGID_S2C.S2C_QUERY_LEVEL_REWARD_RESP, "ReceiveMessageOfGift.OnLevelGiftInfoResp");
        dictionary.Add(MSGID_S2C.S2C_GET_LEVEL_REWARD_RESP, "ReceiveMessageOfGift.OnGetLevelGiftResp");
        dictionary.Add(MSGID_S2C.S2C_CODE_GIFT_RESP, "ReceiveMessageOfGift.OnCodeGiftGetResp");
        dictionary.Add(MSGID_S2C.S2C_SPREAD_GIFT_QUERY_RESP, "ReceiveMessageOfGift.OnQuerySpreadResp");
        dictionary.Add(MSGID_S2C.S2C_SPREAD_GIFT_SETFLAG_RESP, "ReceiveMessageOfGift.OnSpreadSetFlagResp");
        dictionary.Add(MSGID_S2C.S2C_SPREAD_GIFT_GET_RESP, "ReceiveMessageOfGift.OnSpreadGiftGotResp");
        
        //商城
        dictionary.Add(MSGID_S2C.S2C_GET_MALLITEM_LIMIT_RESP, "ReceiveMessageOfShop.OnGetItemListResp");
        dictionary.Add(MSGID_S2C.S2C_BUY_MALLITEM_RESP, "ReceiveMessageOfShop.OnBuyGoodsResp");
        dictionary.Add(MSGID_S2C.S2C_SHOP_GENERATE_BILL_RESP, "ReceiveMessageOfShop.OnGenerateBillResp");
        dictionary.Add(MSGID_S2C.S2C_BILL_TRANSACT_SUCCESS_RESP, "ReceiveMessageOfShop.OnNotifyTransactSuccessResp");
        dictionary.Add(MSGID_S2C.S2C_IAP_VERIFY_TRANSACTION_RESP, "ReceiveMessageOfShop.VerifyTransactionResp");
        //战争学院
        dictionary.Add(MSGID_S2C.S2C_WARCOLLEGE_QUERY_RESP, "ReceiveMessageOfWarCollege.OnQueryResp");
        dictionary.Add(MSGID_S2C.S2C_WARCOLLEGE_ENHANCE_RESP, "ReceiveMessageOfWarCollege.OnEnhanceResp");
        //攻城战
        dictionary.Add(MSGID_S2C.S2C_SIEGE_START_RESP, "ReceiveMessageOfTheSiege.OnReceiveSiegeResult");
        dictionary.Add(MSGID_S2C.S2C_SIEGE_BATTLE_RESP, "ReceiveMessageOfTheSiege.OnQueryCastleMessage");//由于504和506得到的查询结果都一样所以共用一个方法OnQueryCastleMessage();
        dictionary.Add(MSGID_S2C.S2C_BATTLE_RESP, "ReceiveMessageOfTheSiege.OnQueryCastleMessage");
        dictionary.Add(MSGID_S2C.S2C_CASTLE_BUY_RESP, "ReceiveMessageOfTheSiege.OnReceiveCastleBuyResult");
        //防沉迷
        dictionary.Add(MSGID_S2C.S2C_ADDICITION_PREVENTION, "ReceiveMessageOfAddicitionPrevention.IsAddicitionPreventionResp");
        //怪物入侵
        dictionary.Add(MSGID_S2C.S2C_MONSTER_INVADE_RESP, "ReceiveMessageOfMonsterInvade.OnInfosResp");
        dictionary.Add(MSGID_S2C.S2C_MONSTER_INVADE_REMOVE_RESP, "ReceiveMessageOfMonsterInvade.OnInfoRemoveMsg");

        opcode2act = dictionary;
        jsonMap = new Dictionary<int, NetPackJsonCallback>();
        binMap = new Dictionary<int, NetPackBinaryCallback>();

       
    }

    public static void AddCallback(MSGID_S2C opcode, NetPackBinaryCallback callback)
    {
        binMap.Add((int)opcode, callback);
    }

    public static void AddCallback(MSGID_S2C opcode, NetPackJsonCallback callback)
    {
        jsonMap.Add((int)opcode, callback);
    }

    public static bool DispatchMessage(int opcode, Hashtable data)
    {
        NetPackJsonCallback callback = null;
        if (jsonMap.TryGetValue(opcode, out callback))
        {
            callback(data);
            return true;
        }
        return false;
    }

    public static bool DispatchMessage(int opcode, MessageBody data)
    {
        NetPackBinaryCallback callback = null;
        if (binMap.TryGetValue(opcode, out callback))
        {
            callback(data);
            return true;
        }
        return false;
    }

    public static void OptimizeOpcodeMap()
    {
        foreach (KeyValuePair<MSGID_S2C, string> pair in opcode2act)
        {
            int key = (int)pair.Key;
            string str = pair.Value;
            char[] separator = new char[] { '.' };
            string[] strArray = str.Split(separator);
            object controlByStr = ControlManager.GetControlByStr(strArray[0]);
      
            if (controlByStr == null)
            {
                Debug.LogError("OptimizeOpcodeMap, lost: " + strArray[0]);
            }
            else
            {
                MethodInfo method = controlByStr.GetType().GetMethod(strArray[1], BindingFlags.Public | BindingFlags.Instance);
                if (method == null)
                {
                    Debug.LogError("OptimizeOpcodeMap, lost: " + str);
                    continue;
                }
                Delegate delegate2 = Delegate.CreateDelegate(typeof(NetPackBinaryCallback), controlByStr, method, true);
                binMap.Add(key, (NetPackBinaryCallback)delegate2);
            }
        }
        Debugging.Log("OptimizeOpcodeMap Completed.");
    }

    public delegate void NetPackBinaryCallback(MessageBody reader);

    public delegate void NetPackJsonCallback(Hashtable data);
}
