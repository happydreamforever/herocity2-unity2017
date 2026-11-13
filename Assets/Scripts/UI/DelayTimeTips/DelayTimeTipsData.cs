using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class DelayTimeTipsData{
    public enum DelayTimeType
    { 
        Kinght,//爵位升级
        MissionComplete,//任务完成
        HeroLevelUp,//英雄升级
        RewardItem,//获得物品
        AchieveTarget,//目标通过
        ExplorePass,//探索完成
        ArmyBuildingTip,//拿兵建筑提示
        ResourceBuildingTip,//资源建筑提示
        NULL
    }
    public static DelayTimeType delayTimeTipsType = DelayTimeType.NULL;

    private static Queue<DelayTimeType> queue = new Queue<DelayTimeType>();
    public static DelayTimeType DelayTimeTipsType
    {
        set
        {
            if (value != DelayTimeType.NULL)
                queue.Enqueue(value);
            else
                queue.Dequeue();
        }
        get
        {
            if (queue.Count >= 1)
                return queue.Peek();
            else
                return DelayTimeType.NULL;
        }

    }
    //爵位升级
    public static int KinghtUpLevel = 0;

    //战斗结束获得的物品
    public static List<FightOverRewardItemInfo> rewardItemList;
    //目标通关奖励界面
    public static int missionId;//关卡
    public static string rewards;//奖励字符串
    //探索完成奖励界面
    public static int flagE;//0-已领过奖励 1:首次奖励
    public static string rewardsE;//奖励字符串
    //占领拿兵建筑界面
    public static int missionIdA;//关卡id
    public static MapGoodsInfo goodsOfArmy;//eventId对应的信息
    public static int stateA;//1-已占领，2- 未占领
    //占领资源建筑界面
    public static MapGoodsInfo goodsOfResource;//eventId对应的信息
    public static int stateR;//1-已占领，2- 未占领

    public static bool ISwin;//攻城战是否胜利(此处想只用来显示攻城战胜利或者失败回到主城界面显示文字的判断)
}
