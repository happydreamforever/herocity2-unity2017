using UnityEngine;
using System.Collections;
using System;
/// <summary>
/// 该类存储了一些基础属性，从base配置表读取，多数情况是服务器使用，但客户端也需要读一部分信息以作通信前判断
/// </summary>
public class BaseInfo
{
    #region 背包相关
    private int originGridNum;//初始格子数
    private int maxGridNum;//最大格子数
    private int perGridNum;//每次开格数
    private int consume1st;//第一次开格消耗钻石
    private int comsumeGrowRatio;//每次钻石消耗递增系数
    private int maxConsume;//最大钻石消耗数
    #endregion

    #region 酒馆招募相关
    private int normalHeroConsume;//普通招募刷新
    private int highHeroConsume;//高级招募刷新
    #endregion

    #region 英雄塔相关
    /// <summary>
    /// 英雄祭坛配置信息
    /// </summary>
    public struct AltarInfo
    {
        public int trainConsume;//训练消耗金币/钻石
        public int quickConsume;//训练立即完成消耗钻石
        public int trainTime;//训练时间
    }

    private AltarInfo lowAltar;//低级祭坛
    private AltarInfo midAltar;//中级祭坛
    private AltarInfo highAltar;//高级祭坛

    private int normalInheritConsume;//普通英雄传承消耗金币
    private int perfectInheritConsume;//完美英雄传承消耗钻石币
    private int addSeatConsume;//增加训练位消耗钻石
    #endregion
    #region 体力值相关
    private int buyAction;//购买体力需要多少资源
    private int getAction;//一次购买多少体力
    private int actionTime;//默认剩余多少次
    private int maxAction; //体力值上限
    private int actionUse;
    private int moveComsumeAction; //移动一个点所需行动值
    private int onlineRewardActionNum; //每小时在线奖励数量（体力值）
    private int onLineRewardTotalTime; //在线领取倒计时总时间（秒）
    private int onLineRewardIntervalTime; //在线领取间隔时间（秒）

    private int mapPath_DotStride; //每点体力值消耗所需步长
    private int mapPath_HeroRadius; //PVE英雄半径
    private int mapPath_TargetRadius; //目标点半径
    private int mapPath_DotRadius; //PVE路径点半径




    #endregion
    #region 矿区相关
    private int mineMaxHoldTime;
    private int mineProtectTime;
    private int mineMaxChance;
    private int mineGiveupTime;
    private int mineBugChancePrice;
    public int[] mineLvLimit = new int[5];
    private int mineLvLimit0;
    private int mineLvLimit1;
    private int mineLvLimit2;
    private int mineLvLimit3;
    private int mineLvLimit4;
    public int MineMaxHoldTime
    {
        get { return this.mineMaxHoldTime; }
        set { this.mineMaxHoldTime = value; }
    }
    public int MineProtectTime
    {
        get { return this.mineProtectTime; }
        set { this.mineProtectTime = value; }
    }
    public int MineMaxChance
    {
        get { return this.mineMaxChance; }
        set { this.mineMaxChance = value; }
    }
    public int MineGiveupTime
    {
        get { return this.mineGiveupTime; }
        set { this.mineGiveupTime = value; }
    }
    public int MineBugChancePrice
    {
        get { return this.mineBugChancePrice; }
        set { this.mineBugChancePrice = value; }
    }
    public int MineLvLimit0
    {
        get { return this.mineLvLimit0; }
        set { this.mineLvLimit0 = value; }
    }
    public int MineLvLimit1
    {
        get { return this.mineLvLimit1; }
        set { this.mineLvLimit1 = value; }
    }
    public int MineLvLimit2
    {
        get { return this.mineLvLimit2; }
        set { this.mineLvLimit2 = value; }
    }
    public int MineLvLimit3
    {
        get { return this.mineLvLimit3; }
        set { this.mineLvLimit3 = value; }
    }
    public int MineLvLimit4
    {
        get { return this.mineLvLimit4; }
        set { this.mineLvLimit4 = value; }
    }
    #endregion

    #region 行动力和战斗勋章相关
    private int consumeFight;
    private int consumeMove;
    private int resumeFight;
    private int resumeMove;
    private int maxMoveValue;
    private int maxFightValue;
    private int specialResumeFight;
    private int specialRFTime0;
    private int specialRFTime1;
    private int specialResumeMove;

    private int canBuyMoveCount;
    private int canBuyFightCount;
    private int buyMoveCostDiamond;
    private int buyFightCostDiamond;
    private int buyMoveGetNum;
    private int buyFightGetNum;
    private int lowBattleMedalResume;
    private int openMagicTowerLevel;
    public int OpenMagicTowerLevel
    {
        get { return this.openMagicTowerLevel; }
        set { this.openMagicTowerLevel = value; }
    }

    public int LowBattleMedalResume
    {
        get { return lowBattleMedalResume; }
        set { lowBattleMedalResume = value; }
    }
    private int midBattleMedalResume;

    public int MidBattleMedalResume
    {
        get { return midBattleMedalResume; }
        set { midBattleMedalResume = value; }
    }
    private int highBattleMedalResume;

    public int HighBattleMedalResume
    {
        get { return highBattleMedalResume; }
        set { highBattleMedalResume = value; }
    }

    public int CanBuyMoveCount
    {
        set
        {
            this.canBuyMoveCount = value;
        }
        get
        {
            return this.canBuyMoveCount;
        }
    }

    public int CanBuyFightCount
    {
        set 
        {
            this.canBuyFightCount = value;
        }
        get
        {
            return this.canBuyFightCount;
        }
    }

    public int ConsumeFight
    {
        set
        {
            this.consumeFight = value;
        }
        get
        {
            return this.consumeFight;
        }
    }

    public int ConsumeMove
    {
        set
        {
            this.consumeMove = value;
        }
        get
        {
            return this.consumeMove;
        }
    }

    public int ResumeFight
    {
        set
        {
            this.resumeFight = value;
        }
        get
        {
            return this.resumeFight;
        }
    }

    public int SpecialResumeFight
    {
        set
        {
            this.specialResumeFight = value;
        }
        get
        {
            return this.specialResumeFight;
        }
    }

    public int SpecialRFTime0
    {
        set
        {
            this.specialRFTime0 = value;
        }
        get
        {
            return this.specialRFTime0;
        }
    }

    public int SpecialRFTime1
    {
        set
        {
            this.specialRFTime1 = value;
        }
        get
        {
            return this.specialRFTime1;
        }
    }

    public int ResumeMove
    {
        set
        {
            this.resumeMove = value;
        }
        get
        {
            return this.resumeMove;
        }
    }

    public int MaxFightValue
    {
        set
        {
            this.maxFightValue = value;
        }
        get
        {
            return this.maxFightValue;
        }
    }

    public int MaxMoveValue
    {
        set
        {
            this.maxMoveValue = value;
        }
        get
        {
            return this.maxMoveValue;
        }
    }

    public int BuyMoveCostDiamond
    {
        set
        {
            this.buyMoveCostDiamond = value;
        }
        get
        {
            return this.buyMoveCostDiamond;
        }
    }

    public int BuyFightCostDiamond
    {
        set
        {
            this.buyFightCostDiamond = value;
        }
        get
        {
            return this.buyFightCostDiamond;
        }
    }

    public int BuyMoveGetNum
    {
        set
        {
            this.buyMoveGetNum = value;
        }
        get
        {
            return this.buyMoveGetNum;
        }
    }

    public int BuyFightGetNum
    {
        set
        {
            this.buyFightGetNum = value;
        }
        get
        {
            return this.buyFightGetNum;
        }
    }

    #endregion
    public int MapPath_DotStride
    {
        get { return mapPath_DotStride; }
        set { mapPath_DotStride = value; }
    }
    public int MapPath_HeroRadius
    {
        get { return mapPath_HeroRadius; }
        set { mapPath_HeroRadius = value; }
    }
    public int MapPath_TargetRadius
    {
        get { return mapPath_TargetRadius; }
        set { mapPath_TargetRadius = value; }
    }
    public int MapPath_DotRadius
    {
        get { return mapPath_DotRadius; }
        set { mapPath_DotRadius = value; }
    }
    public int ActionUse
    {
        get { return this.actionUse; }
        set { this.actionUse = value; }
    }
    public int ActionTime
    {
        get { return this.actionTime; }
        set { this.actionTime = value; }
    }
    public int GetAction
    {
        get { return this.getAction; }
        set { this.getAction = value; }
    }
    public int MaxAction
    {
        get { return maxAction; }
        set { maxAction = value; }
    }
    public int BuyAction
    {
        get { return this.buyAction; }
        set { this.buyAction = value; }
    }
    public int OriginGridNum
    {
        set
        {
            this.originGridNum = value;
        }
        get
        {
            return this.originGridNum;
        }
    }

    public int MaxGridNum
    {
        set
        {
            this.maxGridNum = value;
        }
        get
        {
            return this.maxGridNum;
        }
    }

    public int MoveComsumeAction
    {
        get { return moveComsumeAction; }
        set { moveComsumeAction = value; }
    }

    public int PerGridNum
    {
        set
        {
            this.perGridNum = value;
        }
        get
        {
            return this.perGridNum;
        }
    }

    public int Consume1st
    {
        set
        {
            this.consume1st = value;
        }
        get
        {
            return this.consume1st;
        }
    }

    public int ComsumeGrowRatio
    {
        set
        {
            this.comsumeGrowRatio = value;
        }
        get
        {
            return this.comsumeGrowRatio;
        }
    }

    public int MaxConsume
    {
        set
        {
            this.maxConsume = value;
        }
        get
        {
            return this.maxConsume;
        }
    }

    public int CalculateConsume(int currentGridNum, ref int expendGridNum)
    {
        int consume = 0;
        if (expendGridNum > perGridNum)
            expendGridNum = perGridNum;

        for (int i = 0; i < expendGridNum; i++)
        {
            int tempConsume = consume1st + (currentGridNum - originGridNum) * comsumeGrowRatio;
            if (tempConsume > maxConsume)
                tempConsume = maxConsume;
            consume += tempConsume;
            currentGridNum++;
        }
        return consume;
    }

    public int NormalHeroConsume
    {
        set
        {
            this.normalHeroConsume = value;
        }
        get
        {
            return this.normalHeroConsume;
        }
    }

    public int HighHeroConsume
    {
        set
        {
            this.highHeroConsume = value;
        }
        get
        {
            return this.highHeroConsume;
        }
    }

    public AltarInfo LowAltar
    {
        set
        {
            this.lowAltar = value;
        }
        get
        {
            return this.lowAltar;
        }
    }

    public AltarInfo MidAltar
    {
        set
        {
            this.midAltar = value;
        }
        get
        {
            return this.midAltar;
        }
    }

    public AltarInfo HighAltar
    {
        set
        {
            this.highAltar = value;
        }
        get
        {
            return this.highAltar;
        }
    }

    public int NormalInheritConsume
    {
        set
        {
            this.normalInheritConsume = value;
        }
        get
        {
            return this.normalInheritConsume;
        }
    }

    public int PerfectInheritConsume
    {
        set
        {
            this.perfectInheritConsume = value;
        }
        get
        {
            return this.perfectInheritConsume;
        }
    }

    public int AddSeatConsume
    {
        set
        {
            this.addSeatConsume = value;
        }
        get
        {
            return this.addSeatConsume;
        }
    }

    /// <summary>
    /// 在线奖励行动力数量（体力值）
    /// </summary>
    public int OnlineRewardActionNum
    {
        get { return onlineRewardActionNum; }
        set { onlineRewardActionNum = value; }
    }

    /// <summary>
    /// 在线领取倒计时总时间（秒）
    /// </summary>
    public int OnLineRewardTotalTime
    {
        get { return onLineRewardTotalTime; }

        set
        {
            //分钟转换成秒
          onLineRewardTotalTime = value * 60;
        }
    }

    /// <summary>
    /// 在线领取更新间隔时间（秒）
    /// </summary>
    public int OnLineRewardIntervalTime
    {
        get { return onLineRewardIntervalTime; }

        set 
        {
            //分钟转换成秒
            onLineRewardIntervalTime = value * 60;
        }
    }

    /// <summary>
    /// 初始怒气值
    /// </summary>
    private int onAngerValue;
    public int OnAngerValue
    {
        get
        {
            return onAngerValue;
        }
        set
        {
            onAngerValue = value;
        }
    }

    private int onAddArmNum;
    public int OnAddArmNum
    {
        get
        {
            return onAddArmNum;
        }
        set
        {
            onAddArmNum = value;
        }
    }
    /// <summary>
    /// 临时兵种的ICON名字
    /// </summary>
    private string armySetUpFlagIconName;
    public string ArmySetUpFlagIconName
    {
        get { return armySetUpFlagIconName; }
        set { armySetUpFlagIconName = value; }
    }

    private int sportChallengeNum;
    public int SportChallengeNum
    {
        set
        {
            sportChallengeNum = value;
        }
        get
        {
            return sportChallengeNum;
        }
    }

    private int challengeNum;
    public int ChallengeNum
    {
        set
        {
            challengeNum = value;
        }
        get
        {
            return challengeNum;
        }
    }

    /// <summary>
    /// 立即结束战斗的主城等级显示
    /// </summary>
    private int cityLevelOfGameOver;
    public int CityLevelOfGameOver
    {
        set
        {
            cityLevelOfGameOver = value;
        }
        get
        {
            return cityLevelOfGameOver;
        }
    }

    /// <summary>
    /// 进入试练塔的主城等级限制
    /// </summary>
    private int intoTryTowerOfCityLevel;
    public int IntoTryTowerOfCityLevel
    {
        set
        {
            intoTryTowerOfCityLevel = value;
        }
        get
        {
            return intoTryTowerOfCityLevel;
        }
    }

    /// <summary>
    /// 进入试练塔的主城等级限制
    /// </summary>
    private int intoSportOfCityLevel;
    public int IntoSportOfCityLevel
    {
        set
        {
            intoSportOfCityLevel = value;
        }
        get
        {
            return intoSportOfCityLevel;
        }
    }
    /// <summary>
    /// 强制征收时，消耗多少钻石
    /// </summary>
    private int buyCostHarvest;
    public int BuyCostHarvest
    {
        get { return buyCostHarvest; }
        set { buyCostHarvest = value; }
    }
    private int studyMagicPropNum;//学习技能所需道具数量
    public int StudyMagicPropNum
    {
        get { return this.studyMagicPropNum; }
        set { this.studyMagicPropNum = value; }
    }
    private int studyMagicGoldNum;//学习技能所需金币数量
    public int StudyMagicGoldNum
    {
        get { return this.studyMagicGoldNum; }
        set { this.studyMagicGoldNum = value; }
    }
    private int studyMagicRockNum;//学习技能所需矿石数量
    public int StudyMagicRockNum
    {
        get { return this.studyMagicRockNum; }
        set { this.studyMagicRockNum = value; }
    }
    private int studyMagicWoodNum;//学习技能所需木头数量
    public int StudyMagicWoodNum
    {
        get { return this.studyMagicWoodNum; }
        set { this.studyMagicWoodNum = value; }
    }
    private int studyMagicCrystalNum;//学习技能所需水晶数量
    public int StudyMagicCrystalNum
    {
        get { return this.studyMagicCrystalNum; }
        set { this.studyMagicCrystalNum = value; }
    }
    private int clearMonsterTime;
    /// <summary>
    /// 每次挂机时间（分钟）
    /// </summary>
    public int ClearMonsterTime
    {
        get { return clearMonsterTime; }
        set { clearMonsterTime = value; }
    }



    private int winHonorNum;//玩家获得荣誉值
    public int WinHonorNum
    {
        get { return this.winHonorNum; }
        set { this.winHonorNum = value; }
    
    }
    private int failHonorNum;
    public int FailHonorNum
    {
        get { return this.failHonorNum; }
        set { this.failHonorNum = value; }

    }

    private int sigingNum;//玩家获胜获得契约书
    public int SiginNum
    {
        get { return this.sigingNum; }
        set { this.sigingNum = value; }
    
    }
    private int failsigingNum;
    public int FailSiginNum
    {
        get { return this.failsigingNum; }
        set { this.failsigingNum = value; }

    }
    private int daySiginTime;
    public int DaySiginTime
    {
        get { return this.daySiginTime; }
        set { this.daySiginTime = value; }
    
    }

    //private int openPlayerLevel;//主城开放等级
    //public int OpenPlayerLevel
    //{
    //    get { return this.openPlayerLevel; }
    //    set { this.openPlayerLevel = value; }
    
    //}



}
