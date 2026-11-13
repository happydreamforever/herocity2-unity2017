using System.ComponentModel;
/// <summary>
/// 消息协议定义(客户端 to 服务器)
/// ##注意##:  命名规范, C2S_协议名_REQ    
/// 另外,请求协议和响应协议命名时,协议名应统一.如：C2S_ROLE_LOGIN_REQ、S2C_ROLE_LOGIN_RESP, 其中ROLE_LOGIN为协议名.
/// </summary>
public enum MSGID_C2S
{
    /// <summary>
    /// 网络心跳协议(请求与响应共用消息)
    /// </summary>
    C2S_SERVER_ACTIVE_REQ = 0xffff,
    /// <summary>
    /// 客户端断线重连(请求)
    /// </summary>
    C2S_RECONNECT_REQ = 0xfffA,
    /// <summary>
    /// 获取服务器时间
    /// </summary>
    C2S_GET_SERVER_TIME_REQ = 0xFF03,
    /// <summary>
    /// 用户验证不登录(请求)
    /// </summary>
    C2S_USER_VERIFY_REQ = 0xA001,
    /// <summary>
    /// 用户登录(请求)
    /// </summary>
    C2S_USER_LOGIN_REQ = 0xA005,
    /// <summary>
    /// 英雄信息列表（请求）
    /// </summary>
    C2S_HERO_INFOLIST_REQ = 0xA019,
    /// <summary>
    /// 创建角色(请求)
    /// </summary>
    C2S_ROLE_CREAGE_REQ = 0xA007,
    /// <summary>
    /// 请求获取包裹信息(请求)
    /// </summary>
    C2S_GET_BACKPACK_REQ = 0xA061,
    /// <summary>
    /// 请求整理包裹(请求)
    /// </summary>
    C2S_SORT_BACKPACK_REQ = 0xA063,
    /// <summary>
    /// 请求扩展包裹(请求)
    /// </summary>
    C2S_EXPEND_BACKPACK_REQ = 0xA065,
    /// <summary>
    /// 请求出售物品(请求)
    /// </summary>
    C2S_SELL_BACKPACK_REQ = 0xA067,
    /// <summary>
    /// 请求使用物品(请求)
    /// </summary>
    C2S_USE_BACKPACK_REQ = 0xA069,
    /// <summary>
    /// 请求打开宝箱(请求)
    /// </summary>
    C2S_OPEN_TREASUREBOX_REQ = 0xA213,
    /// <summary>
    /// 请求打开临时兵种(请求)
    /// </summary>
    C2S_OPEN_TMPARMYITEM_REQ = 0xA131,
    /// <summary>
    /// 请求使用战斗勋章补充道具(请求)
    /// </summary>
    C2S_OPEN_BCITEM_REQ = 0xA237,
    /// <summary>
    /// 请求使用VIP卡道具(请求)
    /// </summary>
    C2S_USE_VIPCARD_REQ = 0xA941,
    /// <summary>
    /// 包裹是否已满()，仅在登录成功后询问一次
    /// </summary>
    C2S_BACKPACK_FULL_REQ = 0xA071,
    /// <summary>
    /// 请求进入战斗(请求)
    /// </summary>
    C2S_FIGHT_INTO_REQ = 0xB001,
    /// <summary>
    /// 战场准备完毕(请求)
    /// </summary>
    C2S_FIGHT_SCENE_READY_REQ = 0xB051,
    /// <summary>
    /// 战场角色移动(请求)
    /// </summary>
    C2S_FIGHT_ROLE_MOVE_REQ = 0xB057,
    /// <summary>
    /// 战场内攻击(请求)
    /// </summary>
    C2S_FIGHT_ATTACK_REQ = 0xB059,
    /// <summary>
    /// 请求退出战斗
    /// </summary>
    C2S_FIGHT_EXIT_REQ = 0xB061,
    /// <summary>
    /// 角色无操作
    /// </summary>
    C2S_FIGHT_NO_OPERATE_REQ = 0xB063,
    /// <summary>
    /// 角色动作播放结束(请求)
    /// </summary>
    C2S_FIGHT_END_ANIMATION_REQ = 0xB065,
    /// <summary>
    /// 角色防御(请求)
    /// </summary>
    C2S_FIGHT_DEFENSE_REQ = 0xB067,
    /// <summary>
    /// 角色战斗类型切换(自动/手动)(请求)
    /// </summary>
    C2SFIGHT_CHANGEFIGHTTYPE_REQ = 0xB069,
    /// <summary>
    /// 角色使用技能攻击(请求）
    /// </summary>
    C2SHERO_ATTACKSKILL_REQ = 0xB071,
    /// <summary>
    /// 角色使用技能攻击(请求）
    /// </summary>
    C2S_FIGHT_QUICKEND_REQ = 0xB077,
    /// <summary>
    /// 角色使用技能攻击(请求）
    /// </summary>
    C2S_FIGHT_HEROMAGICEND_REQ = 0xB081,
    /// <summary>
    /// 角色部队数量(请求)
    /// </summary>
    C2S_EMBATTLE_ARMYLAY_REQ = 0xA101,
    /// <summary>
    /// 布阵完成(请求)
    /// </summary>
    C2S_EMBATTLE_ARMYLAYCOMP_REQ = 0xA103,
    /// <summary>
    /// 买兵请求
    /// </summary>
    C2S_BUY_SOLDIER_REQ = 0xA105,
    /// <summary>
    /// 一键补兵请求
    /// </summary>
    C2S_AUTO_BUY_SOLDIER_REQ = 0xA111,
    /// <summary>
    /// 英雄信息（请求）
    /// </summary>
    C2S_HEROPANEL_GETHEROINFO_REQ = 0xA851,
    /// <summary>
    /// 兵种信息（融合请求）
    /// </summary>
    C2S_ARMYFUSE_GETARMYINFO_REQ = 0xA107,
    /// <summary>
    /// 兵种融合（请求）
    /// </summary>
    C2S_ARMYFUCE_FUSE_REQ = 0xA109,
    /// <summary>
    /// 兵种信息（升星请求）
    /// </summary>
    C2S_ARMYSTARUP_GETHEROINFO_REQ = 0xA113,
    /// <summary>
    /// 兵种升星（请求）
    /// </summary>
    C2S_ARMYSTARUP_REQ = 0xA115,
    /// <summary>
    /// 兵种召唤获取魂石（请求）
    /// </summary>
    C2S_ARMCONSUMESOUL_REQ = 0XA119,
    /// <summary>
    /// 可能召唤的兵种
    /// </summary>
    C2S_SOULCONSUMEARM_REQ=0XA121,
    /// <summary>
    /// 用于召唤的魂石
    /// </summary>
    C2S_CONSUMEARM_REQ=0xA123,
    /// <summary>
    /// 设为出战英雄（请求）
    /// </summary>
    C2S_HERO_SETFIGHT_REQ = 0xA129,
    /// <summary>
    /// 解雇英雄（请求）
    /// </summary>
    C2S_HERO_DISMISSAL_REQ = 0xA853,
    /// <summary>
    /// 英雄穿上装备（请求）
    /// </summary>
    C2S_HERO_PUTON_REQ = 0xA855,
    /// <summary>
    /// 英雄卸下装备（请求）
    /// </summary>
    C2S_HERO_TAKEOFF_REQ = 0xA857,
    /// <summary>
    /// 获取全部技能信息
    /// </summary>
    C2S_ALL_SKILL_REQ = 0xA901,
    /// <summary>
    ///技能升级
    /// </summary>
    C2S_SKILL_LEVELUP_REQ = 0xA903,
    /// <summary>
    /// 装备技能
    /// </summary>
    C2S_SKILL_EQUIP_REQ = 0xA905,
    /// <summary>
    /// 学习技能
    /// </summary>
    C2S_SKILL_STUDY_REQ = 0xA907,
    /// <summary>
    /// 聊天消息(响应)
    /// </summary>
    C2S_CHAT_MESSAGE_REQ = 0xA701,
    /// <summary>
    /// 酒馆英雄刷新（请求）
    /// </summary>
    C2S_TAVERN_REFRESH_REQ = 0xA859,
    /// <summary>
    /// 酒馆英雄招募（请求）
    /// </summary>
    C2S_TAVERN_RECRUIT_REQ = 0xA861,

    /// <summary>
    /// 英雄训练信息（请求）
    /// </summary>
    C2S_HERO_TRAININFO_REQ = 0xA863,
    /// <summary>
    /// 英雄开始训练（请求）
    /// </summary>
    C2S_HERO_STARTTRAIN_REQ = 0xA865,
    /// <summary>
    /// 增加英雄训练位（请求）
    /// </summary>
    C2S_HERO_ADDTRAINNUM_REQ = 0xA867,
    /// <summary>
    /// 立即完成训练（请求）
    /// </summary>
    C2S_HERO_IMMEDIATETRAINFINISH_REQ = 0xA869,
    /// <summary>
    /// 中断训练（请求）
    /// </summary>
    C2S_HERO_INTERRUPTTRAIN_REQ = 0xA871,
    /// <summary>
    /// 英雄传承（请求）
    /// </summary>
    C2S_HERO_INHERIT_REQ = 0xA873,

    /// <summary>
    /// 查询任务列表（请求）
    /// </summary>
    C2S_TASK_LISTINFO_REQ = 0xA951,
    /// <summary>
    /// 单任务操作 - 接取/放弃（请求）
    /// </summary>
    C2S_TASK_ACCEPT_REQ = 0xA953,
    /// <summary>
    /// 单任务操作 - 完成（请求）
    /// </summary>
    C2S_TASK_COMPLETE_REQ = 0xA955,

    /// <summary>
    /// 获取通关进度(请求)
    /// </summary>
    C2S_PVE_QUERY_CURR_PASSMISSION_REQ = 0xA201,
    /// <summary>
    /// 发送PVE扫荡请求
    /// </summary>
    C2S_PVE_CLEAN_MONSTERS_REQ = 0xA203,
    /// <summary>
    /// 发送PVE扫荡状态请求
    /// </summary>
    C2S_PVE_CLEAN_MONSTERS_STATE_REQ = 0xA223,
    /// <summary>
    /// 请求是否能进入PVE副本场景
    /// </summary>
    C2S_PVE_ASK_INTO_LEVEL_REQ = 0xA205,
    /// <summary>
    /// PVE副本中事件触发
    /// </summary>
    C2S_PVE_EVENT_TRIGGER_REQ = 0xA801,
    /// <summary>
    /// PVE副本场景英雄移动结束(行动值扣除)
    /// </summary>
    C2S_PVE_HERO_MOVE_END_REQ = 0xA811,
    /// <summary>
    /// 进入PVE副本场景(获取场景数据)
    /// </summary>
    C2S_PVE_INTO_MISSION_COPY_REQ = 0xA803,
    /// <summary>
    /// 离开PVE副本场景
    /// </summary>
    C2S_PVE_LEAVE_LEVEL_REQ = 0xA809,
    /// <summary>
    /// 建筑事件 - 兵种加入
    /// </summary>
    C2S_PVE_BUILDING_ARMY_JOIN_REQ = 0xA207,
    /// <summary>
    /// 获取竞技场信息(请求)
    /// </summary>
    C2S_QUERY_RANK_REQ = 0xA601,
    /// <summary>
    /// 挑战(请求)
    /// </summary>
    C2S_DARE_REQ = 0xA603,
    /// <summary>
    /// 购买挑战次数（请求）
    /// </summary>
    C2S_BUY_CHALLENGETIMES_REQ=0xA607,
    /// <summary>
    /// 查询剩余购买次数（请求）
    /// </summary>
    C2S_QUERYBUYTIME_REQ = 0xA609,
    /// <summary>
    /// 清除CD时间（请求）
    /// </summary>
    C2S_CLEARCD_REQ=0xA611,
    /// <summary>
    /// 收获资源（请求）
    /// </summary>
    C2S_HARVEST_INFO_REQ = 0xA153,
    /// <summary>
    /// 获得玩玩家收获资源信息（请求）
    /// </summary>
    C2S_TITLE_INFO_REQ = 0xA151,
    /// <summary>
    /// 刷新动态资源的response(请求)
    /// </summary>
    C2S_REFRESH_DYNAMICINFO_REQ = 0xA155,
    /// <summary>
    /// 初始化邮件申请
    /// </summary>
    C2S_MAIL_LIST_REQ = 0xA715,
    /// <summary>
    /// 读邮件申请
    /// </summary>
    C2S_MAIL_READ_REQ = 0xA713,
    /// <summary>
    /// 删除邮件
    /// </summary>
    C2S_MAIL_DELETE_REQ = 0xA717,
    /// <summary>
    /// 接取附件
    /// </summary>
    C2S_MAIL_ATTACHMENT_REQ = 0xA719,
    /// <summary>
    /// 发送邮件
    /// </summary>
    C2S_MAIL_SEND_REQ = 0xA711,
    /// <summary>
    /// 玩家进入内城后刷新信息
    /// </summary>
    C2S_CITY_RESUR_REQ = 0xA011,
    /// <summary>
    /// 排行榜
    /// </summary>
    C2S_TOP_TENZ_REQ = 0xA171,
    /// <summary>
    /// 购买体力
    /// </summary>
    C2S_BUY_ACTION_REQ = 0xA023,
    /// <summary>
    /// 进入试练塔
    /// </summary>
    C2S_INTOTRIALTOWER_REQ=0xA661,
    /// <summary>
    /// 开始挑战
    /// </summary>
    C2S_STARTCHALLENG_REQ = 0xA663,
    /// <summary>
    /// 购买挑战次数
    /// </summary>
    C2S_BUYCHALLENG_REQ = 0xA665,
    /// <summary>
    /// 扫荡试练塔
    /// </summary>
    C2S_CLEANTOWER_REQ = 0xA657,
    /// <summary>
    /// 重置扫荡次数
    /// </summary>
    C2S_RESETTRIALTOWER_REQ = 0xA659,
    /// <summary>
    /// 获取强化石和幸运符(请求)
    /// </summary>
    C2S_ENHANCE_STONELUCK_REQ = 0xA181,
    /// <summary>
    /// 获取背包中装备(请求)
    /// </summary>
    C2S_ENHANCE_BACKPACKEQUIP_REQ = 0xA183,
    /// <summary>
    /// 强化装备(请求)
    /// </summary>
    C2S_ENHANCE_ENHANCEEQUIP_REQ = 0xA185,
    /// <summary>
    /// 购买幸运符(请求)
    /// </summary>
    C2S_ENHANCE_BUYLUCK_REQ = 0xA187,
    /// <summary>
    /// 新手引导请求
    /// </summary>
    C2S_GUIDE_REQ = 0xA221,

    /// <summary>
    /// 查询在线奖励
    /// </summary>
    C2S_ONLINE_REWARD_QUERY_REQ = 0xA209,
    /// <summary>
    /// 领取在线奖励
    /// </summary>
    C2S_GET_ONLINE_REWARD_REQ = 0xA211,
    /// <summary>
    /// GM命令请求
    /// </summary>
    C2S_GMCOMMAND_REQ = 0xA301,
    /// <summary>
    /// 查询每日奖励
    /// </summary>
    C2S_QUERY_DAILY_REWARD_REQ = 0xA303,
    /// <summary>
    /// 领取每日奖励
    /// </summary>
    C2S_GET_DAILY_REWARD_REQ = 0xA305,
    /// <summary>
    /// 查询等级奖励
    /// </summary>
    C2S_QUERY_LEVEL_REWARD_REQ = 0xA311,
    /// <summary>
    /// 领取等级奖励
    /// </summary>
    C2S_GET_LEVEL_REWARD_REQ = 0xA313,
    /// <summary>
    /// 保存兵种配置
    /// </summary>
    C2S_SAVE_ARMY_PLAN_REQ = 0xA127,
    /// <summary>
    /// 查询兵种配置信息
    /// </summary>
    C2S_QUERY_ARMY_PLAN_REQ = 0xA125,

    /// <summary>
    /// 查询战斗勋章&行动力点数（请求）
    /// </summary>
    C2S_QUERY_MFPOINT_REQ = 0xA231,
    /// <summary>
    /// 购买战斗勋章&行动力点数（请求）
    /// </summary>
    C2S_BUY_MFPOINT_REQ = 0xA233,
    /// <summary>
    /// 领取定时赠送战斗勋章（请求）
    /// </summary>
    C2S_GET_FIGHTPOINT_AWARD_REQ = 0xA235,
    /// <summary>
    /// 购买商城物品（请求）
    /// </summary>
    C2S_BUY_MALLITEM_REQ = 0xA241,
    /// <summary>
    /// 获得商城物品限购次数（请求）
    /// </summary>
    C2S_GET_MALLITEM_LIMIT_REQ = 0xA243,
    /// <summary>
    /// IOS_IAP验证充值订单（请求）
    /// </summary>
    C2S_IAP_VERIFY_TRANSACTION_REQ = 0xA271,
    /// <summary>
    /// 购买充值道具生成订单（PP助手等平台需要）（请求）
    /// </summary>
    C2S_SHOP_GENERATE_BILL_REQ = 0xA245,
    /// <summary>
    /// 通知服务器订单交易成功（第三方平台需要）（请求-回调通知）
    /// </summary>
    C2S_BILL_TRANSACT_SUCCESS_REQ = 0xA247,
    /// <summary>
    /// 战争学院列表初始化（请求）
    /// </summary>
    C2S_WARCOLLEGE_QUERY_REQ = 0xA925,
    /// <summary>
    /// 战争学院建筑强化（请求）
    /// </summary>
    C2S_WARCOLLEGE_ENHANCE_REQ = 0xA927,
    /// <summary>
    /// 攻城战挑战（请求）
    /// </summary>
     C2S_SIEGE_START_REQ = 0xA501,
    /// <summary>
    /// 攻城战查询请求
    /// </summary>
    C2S_SIEGE_BATTLE_REQ = 0xA503,
    /// <summary>
    /// 打开攻城界面请求
    /// </summary>
    C2S_SIEGE_OPEN_REQ = 0xA505,
    /// <summary>
    /// 下次购买请求
    /// </summary>
    C2S_CASTLE_BUY_REQ = 0xA553,
    /// <summary>
    /// 怪物入侵查询（请求）
    /// </summary>
    C2S_MONSTER_INVADE_REQ = 0xA217,
    /// <summary>
    /// 碎片列表信息（请求）
    /// </summary>
    C2S_CHIPLIST_REQ = 0xA931,
    /// <summary>
    /// 碎片合成（请求）
    /// </summary>
    C2S_COMPOSECHIP_REQ = 0xA933,
    /// <summary>
    /// 激活码礼包领取（请求）
    /// </summary>
    C2S_CODE_GIFT_REQ = 0xA551,
    /// <summary>
    /// 自推广礼包查询（请求）
    /// </summary>
    C2S_SPREAD_GIFT_QUERY_REQ = 0xA991,
    /// <summary>
    /// 自推广礼包置标志（请求）
    /// </summary>
    C2S_SPREAD_GIFT_SETFLAG_REQ = 0xA993,
    /// <summary>
    /// 自推广礼包领取（请求）
    /// </summary>
    C2S_SPREAD_GIFT_GET_REQ = 0xA995,
    /// <summary>
    /// 单独请求
    /// </summary>
    C2S_ONLY_REQ = 0xA909,
}
