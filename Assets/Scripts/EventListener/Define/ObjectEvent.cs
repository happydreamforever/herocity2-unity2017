using UnityEngine;
using System.Collections;

/// <summary>
/// 对象间消息传递标示定义
/// </summary>
public class ObjectEvent {

    //=====角色相关========
    /// <summary>
    /// 创建新角色
    /// </summary>
    public const string CHARACTER_CREATE_NEW_CHARACTER = "CHARACTER_CREATE_NEW_CHARACTER";
    public const string CHARACHER_SCENE = "CHARACHER_SCENE";//切换场景事件
    public const string SCENE_LOAD_COMP = "SCENE_LOAD_COMP"; //场景加载完成
    public const string ROLE_RES_CHANGE = "RoleResChange";//玩家资源发生变化
    public const string CREATE_ROLE_VERIFY = "CREATE_ROLE_VERIFY";//专为解决第三方平台token有效时间过短的消息，即在创建角色时再发平台登录并返回新的token后再向本地服务器请求创建角色
    public const string LOGIN_VERIFY = "LOGIN_VERIFY";

    //=====PVE副本相关======
    public const string PVE_INTO_WORLD_MAP = "PVE_INTO_WORLD_MAP"; //发送打开PVE世界地图
    public const string PVE_WIPE_BEGIN = "PVE_WIPE_BEGIN"; //点击扫荡
    public const string PVE_INTO_COPY_SCENE = "PVE_INTO_COPY_SECENE"; //进入pve副本场景
    public const string PVE_COPY_SCENE_LOAD_COMP = "PVE_COPY_SCENE_LOAD_COMP"; //进入pve副本场景完成
    public const string PVE_HERO_MOVE_BENGIN = "PVE_HERO_MOVE_BENGIN"; //发送pve中英雄移动事件
    public const string PVE_RETURN_CITY = "PVE_RETURN_CITY";//返回内城 11.20
    public const string SCENE_LOADCOMP_CITY = "SCENE_LOADCOMP_CITY";//11.22主城加载完成

    public const string TAVERN_HERO_COMP = "TAVERN_HERO_COMP";//招募英雄成功
    public const string ARMY_SET_UP_COMP = "ARMY_SET_UP_COMP";//配兵完成
    public const string MOUSE_DOWN_EVENT = "MOUSE_DOWN_EVENT";//鼠标按下事件
    public const string MOUSE_MOVE_EVENT = "MOUSE_MOVE_EVENT";//鼠标移动事件
    public const string MOUSE_UP_EVENT = "MOUSE_UP_EVENT";//鼠标弹起事件
    public const string GET_ONLINE_REWARE_SUCC = "GET_ONLINE_REWARE_SUCC";//领取在线奖励成功

    //=====游戏相关========
    public const string GAME_NETWORK_CONNECT_SUCC = "GAME_NETWORK_CONNECT_SUCC"; //网络连接完成
    public const string GAME_USER_LONGIN_SUCC = "GAME_USER_LONGIN_SUCC"; //用户登录成功
    public const string GAME_NETWORD_CONNECT_ERROR = "GAME_NETWORD_CONNECT_ERROR"; //网络连接失败
    public const string GAME_NETWORK_CONNECT_DISCONNECT = "GAME_NETWORK_CONNECT_DISCONNECT"; //网络连接已断开
    public const string BUG_ARMY_COMPLETE = "BUG_ARMY_COMPLETE";//买兵完成事件
    public const string ARRANG_ARMY_REQ_EVENT = "ARRANG_ARMY_REQ_EVENT";//打开配兵界面消息
    public const string BACKPACK_TREATUREBOX_OPEN = "BACKPACK_TREATUREBOX_OPEN";//打开宝箱
    public const string MOVEPOINT_RESUME = "MOVEPOINT_RESUME";//行动数值回复
    public const string FIGHTPOINT_RESUME = "FIGHTPOINT_RESUME";//战斗勋章回复
    public const string FIGHTPOINT_REAWARD = "FIGHTPOINT_REAWARD";//战斗勋章定时奖励
    public const string GAME_CONTENT_ERROR = "GAME_CONTENT_ERROR";
    public const string GAME_ACCOUNT_REGISTER_SUCC = "GAME_ACCOUNT_REGISTER_SUCC"; //账号注册成功
    public const string GAME_DOWNLOAD_ERROR = "GAME_DOWNLOAD_ERROR";//资源加载失败
    public const string GAME_DID_ENTER_BACKGROUND = "GAME_DID_ENTER_BACKGROUND"; //游戏进入后台(HOME键)
    public const string GAME_DID_BECOME_ACTIVE = "GAME_DID_BECOME_ACTIVE"; //游戏进入前台
    public const string MISSION_COMPLETE = "MISSION_COMPLETE";//
    public const string HERO_LEVELUP = "HERO_LEVELUP";
    public const string KNIGHT_LAST_TIMER_RESOURCES = "KNIGHT_LAST_TIMER_RESOURCES";//提示玩家可收取资源
    public const string NEW_MAGIC_SLECT = "NEW_MAGIC_SLECT";//玩家魔法塔选中魔法
    public const string MONSTER_INVADE = "MONSTER_INVADE";//怪物入侵
    public const string GIFT_TWINKLE = "GIFT_TWINKLE";//有礼包可领取
    public const string VIPCARD_USED = "VIPCARD_USED";
}
