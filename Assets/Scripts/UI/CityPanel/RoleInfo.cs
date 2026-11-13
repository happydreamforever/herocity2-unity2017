using UnityEngine;
using System.Collections;

public class RoleInfo
{
    public static long crystalCost = 0;
    public static long goldCost = 0;
    public static long rockCost = 0;
    public static long woodCost = 0;
    public static int diamondNum;//钻石数量


    public static int castleStyle;//0-人类、1-精灵、2-野蛮人、3-亡灵
    public static int title;//角色等级
    //public static string portrait;//玩家头像
    public static int vipLevel;//VIP等级
    public static int action;//当前的行动力值
    public static int maxAction;//最大的行动力值
    public static int moveValue;//行动力点数

    public static int fightValue;//战斗勋章点数
    public static int honour;//荣誉值
    public static int honor;//声望值
    public static int charge;//统御力
    public static int heroNum;//可以招募的英雄数量
    public static float moveSpeed;//PVE中英雄的移动速度
    public static string roleName;//玩家名称
    public static int roleId;
    public static int rolePackageSize;
    public static int roleSex;//0--女 1--男
    public static int chatStatus;
    public static long chatTime;
    public static int vendorId;
    public static int loginFlag;
    public static int gateServerId;
    public static int fightServerId;
    public static int trainNum;//当前最大训练位数
    public static int actionCount;//当前可以购买体力的次数
    public static int moveCanBuyCount;//当前可购买的行动值次数
    public static int fightCanBuyCount;//当前可购买的战斗勋章次数
    public static ArrangArmyArmyInfo ArrangArmyInfo;//当前攻击部队的数据

    private static int moveFacadeState = 0;
    private static int fightFacadeState = 0;
    public static int currentMinMap = -1;

    public  static float lastSynchroMF = -1;

    public static long knightLastTimer = 0;

    public static int vipNo = 0;
    public static long vipEndPoint;
    public static long contractCount = 0;
    /// <summary>
    /// 0 - 按钮无响应事件， 1 - 正常购买弹窗， 2 - 闪烁状态，弹出领取弹窗
    /// 设置时不需要判断是否溢出， 即 收到服务器返回时间段奖励时直接设为2
    /// </summary>
    public static int MoveFacadeState
    {
        set
        {
            moveFacadeState = moveValue >= XMLManager.baseInfo.GetBaseInfo().MaxMoveValue ? 0 : value;
        }
        get
        {
            return moveFacadeState;
        }
    }

    /// <summary>
    /// 0 - 按钮无响应事件， 1 - 正常购买弹窗， 2 - 闪烁状态，弹出领取弹窗
    /// 设置时不需要判断是否溢出， 即 收到服务器返回时间段奖励时直接设为2
    /// </summary>
    public static int FightFacadeState
    {
        set
        {
            fightFacadeState = fightValue >= XMLManager.baseInfo.GetBaseInfo().MaxFightValue ? 0 : value;
        }
        get
        {
            return fightFacadeState;
        }
    }

    public static int giftOpenFlag = 0;//0-无效,1-进入游戏后请求，消息返回时判断, 2-请求返回，等待进入主城场景后判断
    public static int giftDay = -1;
    public static int giftGetFlag = -1;

    private static bool resetFog = false;
    public static bool ResetFog
    {
        set
        {
            resetFog = value;
        }
        get
        {
            if (resetFog == true)
            {
                resetFog = false;
                return true;
            }
            return false;
        }
    }
}
