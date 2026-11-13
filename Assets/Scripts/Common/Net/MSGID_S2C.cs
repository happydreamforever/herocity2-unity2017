using System.ComponentModel;
/// <summary>
/// 消息协议定义(服务器 to 客户端)
/// ##注意##: 命名规范, S2C_协议名_RESP    
/// 另外,请求协议和响应协议命名时,协议名应统一.如：C2S_ROLE_LOGIN_REQ、S2C_ROLE_LOGIN_RESP, 其中ROLE_LOGIN为协议名.
/// </summary>
public enum MSGID_S2C
{
    /// <summary>
    /// 网络心跳协议(请求与响应共用消息)
    /// </summary>
    S2C_SERVER_ACTIVE_RESP = 0xffff,
    /// <summary>
    /// 客户端断线重连(响应)
    /// </summary>
    S2C_RECONNECT_RESP = 0xfffB,
    /// <summary>
    /// 获取服务器时间
    /// </summary>
    S2C_GET_SERVER_TIME_RESP = 0xFF04,
    /// <summary>
    /// 全局错误信息返回
    /// </summary>
    S2C_RESULT_RESP = 0xFF08,
    /// <summary>
    /// 用户验证不登录(响应)
    /// </summary>
    S2C_USER_VERIFY_RESP = 0xA002,
    /// <summary>
    /// 创建人物错误
    /// </summary>
    S2C_CREATE_ROLE_ERROR = 0xA004,
    /// <summary>
    /// 用户登录(响应)
    /// </summary>
    S2C_USER_LOGIN_RESP = 0xA006,
    /// <summary>
    /// 用户退出(响应)
    /// </summary>
    S2C_USER_LOGINOUT_RESP = 0xA010,
    /// <summary>
    /// 英雄信息列表（响应）
    /// </summary>
    S2C_HERO_INFOLIST_RESP = 0xA020,
    /// <summary>
    /// 请求包裹信息(响应)
    /// </summary>
    S2C_GET_BACKPACK_RESP = 0xA062,
    /// <summary>
    /// 整理包裹(响应)
    /// </summary>
    S2C_SORT_BACKPACK_RESP = 0xA064,
    /// <summary>
    /// 扩展包裹(响应)
    /// </summary>
    S2C_EXPEND_BACKPACK_RESP = 0xA066,
    /// <summary>
    /// 出售物品(响应)
    /// </summary>
    S2C_SELL_BACKPACK_RESP = 0xA068,
    /// <summary>
    /// 使用物品(响应)
    /// </summary>
    S2C_USE_BACKPACK_RESP = 0xA070,
    /// <summary>
    /// 请求打开宝箱(响应)
    /// </summary>
    S2C_OPEN_TREASUREBOX_RESP = 0xA214,
    /// <summary>
    /// 请求打开临时兵种(响应)
    /// </summary>
    S2C_OPEN_TMPARMYITEM_RESP = 0xA132,
    /// <summary>
    /// 使用战斗勋章补充道具(响应)
    /// </summary>
    S2C_OPEN_BCITEM_RESP = 0xA238,
    /// <summary>
    /// 请求使用VIP卡道具(响应)
    /// </summary>
    S2C_USE_VIPCARD_RESP = 0xA942,
    /// <summary>
    /// 包裹已满(主动推送)
    /// </summary>
    S2C_BACKPACK_FULL_RESP = 0xA072,
    /// <summary>
    /// 请求进入战斗(响应)
    /// </summary>
    S2C_FIGHT_INTO_RESP = 0xB002,
    /// <summary>
    /// 开始倒计时(响应)
    /// </summary>
    S2C_FIGHT_START_TIMER_RESP = 0xB054,
    /// <summary>
    /// 当前移动部队(响应)
    /// </summary>
    S2C_FIGHT_ALLOW_MOVE_RESP = 0xB056,
    /// <summary>
    /// 战场角色移动(响应)
    /// </summary>
    S2C_FIGHT_ROLE_MOVE_RESP = 0xB058,
    /// <summary>
    /// 战场内攻击(响应)
    /// </summary>
    S2C_FIGHT_ATTACK_RESP = 0xB060,
    /// <summary>
    /// 角色防御（响应）
    /// </summary>
    S2C_FIGHT_DEFENSE_RESP = 0xB068,
    /// <summary>
    /// 角色战斗类型切换(自动/手动)(响应)
    /// </summary>
    S2C_FIGHT_CHANGEFIGHTTYPE_RESP = 0xB070,
    /// <summary>
    /// 角色使用技能攻击（响应）
    /// </summary>
    S2C_ROLE_ATTACKSKILL_RESP = 0xB072,
    /// <summary>
    /// 角色怒气值刷新（响应）
    /// </summary>
    S2C_ROLE_ANGERVALUE_RESP = 0xB074,
    /// <summary>
    /// 战斗回合响应
    /// </summary>
    S2C_FIGHT_ROUND = 0XB076,
    /// <summary>
    /// 英雄使用技能（响应）
    /// </summary>
    S2C_HERO_USESKILL_RESP = 0xB080,
    /// <summary>
    /// 消除Buff（响应）
    /// </summary>
    S2C_HERO_REBUFF_RESP = 0xB082,
    /// <summary>
    /// 战斗结束(响应)
    /// </summary>
    S2C_FIGHT_OVER_RESP = 0xB004,
    /// <summary>
    /// 向场景添加对象
    /// </summary>
    S2C_SCENE_OBJ_APPEAR = 0xFFFFF0,
    /// <summary>
    /// 从场景中移除对象
    /// </summary>
    S2C_SCENE_OBJ_DISAPPEAR = 0xFFFFF1,
    /// <summary>
    /// 场景中对象移动
    /// </summary>
    S2C_SCENE_START_MOVE_TO_DEST = 0xFFFF2,
    /// <summary>
    /// 部队数量
    /// </summary>
    S2C_EMBATTLE_ARMYLAY_RESP = 0xA102,
    /// <summary>
    /// 配兵完成
    /// </summary>
    S2C_EMBATTLE_ARMYLAYCOMP_RESP = 0xA104,
    /// <summary>
    /// 买兵完成
    /// </summary>
    S2C_BUY_SOLDIER_RESP = 0xA106,
    /// 兵种信息（融合响应）
    /// </summary>
    S2C_ARMYFUSE_GETARMYINFO_RESP = 0xA108,
    /// <summary>
    /// 兵种融合（响应）
    /// </summary>
    S2C_ARMYFUCE_FUSE_RESP = 0xA110,
    /// <summary>
    /// 兵种信息（升星响应）
    /// </summary>
    S2C_ARMYSTARUP_GETARMYINFO_RESP = 0xA114,
    /// <summary>
    /// 兵种升星
    /// </summary>
    S2C_ARMYSTARUP_RESP = 0xA116,
    /// <summary>
    /// 解锁兵种
    /// </summary>
    S2C_ARMYLUCK_RESP = 0xA118,
    /// <summary>
    /// 获取魂石列表
    /// </summary>
    S2C_CANCONSUMESOUL_RESP = 0xA120,
    /// <summary>
    /// 获取可召唤的兵种
    /// </summary>
    S2C_CANCONSUMEARM_RESP = 0xA122,
    /// <summary>
    /// 已召唤的兵种
    /// </summary>
    S2C_CONSUMEOFARM_RESP = 0xA124,
    /// <summary>
    /// 设为出战英雄（响应）
    /// </summary>
    S2C_HERO_SETFIGHT_RESP = 0xA130,
    /// <summary>
    /// 刷新英雄信息（主动推送响应）
    /// </summary>
    S2C_HERO_REFRESHINFO_RESP = 0xA852,
    /// <summary>
    /// 解雇英雄（响应）
    /// </summary>
    S2C_HERO_DISMISSAL_RESP = 0xA854,
    /// <summary>
    /// 英雄穿上装备（响应）
    /// </summary>
    S2C_HERO_PUTON_RESP = 0xA856,
    /// <summary>
    /// 英雄卸下装备（响应）
    /// </summary>
    S2C_HERO_TAKEOFF_RESP = 0xA858,
    /// <summary>
    /// 获取全部技能信息
    /// </summary>
    S2C_ALL_SKILL_RESP = 0xA902,
    /// <summary>
    ///技能升级
    /// </summary>
    S2C_SKILL_LEVELUP_RESP = 0xA904,
    /// <summary>
    /// 装备技能
    /// </summary>
    S2C_SKILL_EQUIP_RESP = 0xA906,
    /// <summary>
    /// 学习技能
    /// </summary>
    S2C_SKILL_STUDY_RESP = 0xA908,
    /// <summary>
    /// 聊天消息(响应)
    /// </summary>
    S2C_CHAT_MESSAGE_RESP = 0xA704,
    /// <summary>
    /// 酒馆英雄刷新（响应）
    /// </summary>
    S2C_TAVERN_REFRESH_RESP = 0xA860,
    /// <summary>
    /// 酒馆英雄招募（响应）
    /// </summary>
    S2C_TAVERN_RECRUIT_RESP = 0xA862,

    /// <summary>
    /// 英雄训练信息（响应）
    /// </summary>
    S2C_HERO_TRAININFO_RESP = 0xA864,
    /// <summary>
    /// 英雄开始训练（响应）
    /// </summary>
    S2C_HERO_STARTTRAIN_RESP = 0xA866,
    /// <summary>
    /// 增加英雄训练位（响应）
    /// </summary>
    S2C_HERO_ADDTRAINNUM_RESP = 0xA868,
    /// <summary>
    /// 立即完成训练（响应）
    /// </summary>
    S2C_HERO_IMMEDIATETRAINFINISH_RESP = 0xA870,
    /// <summary>
    /// 中断训练（响应）
    /// </summary>
    S2C_HERO_INTERRUPTTRAIN_RESP = 0xA872,
    /// <summary>
    /// 英雄传承（响应）
    /// </summary>
    S2C_HERO_INHERIT_RESP = 0xA874,

    /// <summary>
    /// 查询任务列表（响应）
    /// </summary>
    S2C_TASK_LISTINFO_RESP = 0xA952,
    /// <summary>
    /// 单任务操作 - 接取/放弃（响应）
    /// </summary>
    S2C_TASK_ACCEPT_RESP = 0xA954,
    /// <summary>
    /// 单任务操作 - 完成（响应）
    /// </summary>
    S2C_TASK_COMPLETE_RESP = 0xA956,
    /// <summary>
    /// 任务进度刷新 -（主动响应）
    /// </summary>
    S2C_TASK_REFRESH_RESP = 0xA958,

    /// <summary>
    /// PVE模块_获取通关进度
    /// </summary>
    S2C_PVE_QUERY_CURR_PASSMISSION_RESP = 0xA202,
    /// <summary>
    /// 发送扫荡请求
    /// </summary>
    S2C_PVE_CLEAN_MONSTERS_RESP = 0xA204,
    /// <summary>
    /// PVE扫荡状态（响应）
    /// </summary>
    S2C_PVE_CLEAN_MONSTERS_STATE_RESP = 0xA224,
    /// <summary>
    /// 请求是否能进入PVE副本场景
    /// </summary>
    S2C_PVE_ASK_INTO_LEVEL_RESP = 0xA206,
    /// <summary>
    /// 建筑事件 - 兵种加入
    /// </summary>
    S2C_PVE_BUILDING_ARMY_JOIN_RESP = 0xA208,
    /// <summary>
    /// 切换PVE副本场景
    /// </summary>
    S2C_PVE_INTO_MISSION_COPY_RESP = 0xA804,
    /// <summary>
    /// PVE副本场景事件处理
    /// </summary>
    S2C_PVE_EVENT_ACTION_RESP = 0xA802,
    /// <summary>
    /// PVE副本场景英雄移动结束(行动值扣除)
    /// </summary>
    S2C_PVE_HERO_MOVE_END_RESP = 0xA812,
    /// <summary>
    /// PVE副本探索完成通关奖励
    /// </summary>
    S2C_PVE_PASS_REWARD_RESP = 0xA806,
    /// <summary>
    /// PVE副本目标达成通关奖励
    /// </summary>
    S2C_PVE_PASS_TARGET_RESP = 0xA216,
    /// <summary>
    /// 离开PVE副本场景
    /// </summary>
    S2C_PVE_LEAVE_LEVEL_RESP = 0xA810,
    // <summary>
    /// 刷新资源
    /// </summary>
    S2C_ROLE_FRESH_RESP = 0xA022,
    /// <summary>
    /// 获取竞技场信息（响应）
    /// </summary>
    S2C_QUERY_RANK_RESP = 0xA602,
    /// <summary>
    /// 挑战是否成功（响应）
    /// </summary>
    S2C_DARE_RESP = 0xA604,
    /// <summary>
    /// 挑战是否赢（响应）
    /// </summary>
    S2C_DAREWIN_RESP = 0xA606,
    /// <summary>
    /// 购买挑战次数（响应）
    /// </summary>
    S2C_BUYTIME_RESP = 0xA608,
    /// <summary>
    /// 查询剩余挑战次数（响应）
    /// </summary>
    S2C_QUERYBUYTIME_RESP = 0xA610,
    /// <summary>
    /// 清除CD(响应)
    /// </summary>
    S2C_CLEARCD_RESP = 0xA612,
    /// <summary>
    /// 收获资源（响应）
    /// </summary>
    S2C_HARVEST_INFO_RESP = 0xA154,
    /// <summary>
    /// 获得玩家收获资源(响应)
    /// </summary>
    S2C_TITLE_INFO_RESP = 0xA152,
    /// <summary>
    /// 刷新动态资源的response(响应)
    /// </summary>
    S2C_REFRESH_DYNAMICINFO_RESP = 0xA156,
    /// <summary>
    /// 爵位升级的返回
    /// </summary>
    S2C_ROLE_UPGRADE_RESP = 0xA158,
    /// <summary>
    /// 读取邮件(响应)
    /// </summary>
    S2C_MAIL_LIST_RESP = 0xA716,
    /// <summary>
    /// 读邮件
    /// </summary>
    S2C_MAIL_READ_RESP = 0xA714,
    /// <summary>
    /// 删除邮件
    /// </summary>
    S2C_MAIL_DELETE_RESP = 0xA718,
    /// <summary>
    /// 接取附件
    /// </summary>
    S2C_MAIL_ATTACHMENT_RESP = 0xA720,
    /// <summary>
    /// 发送邮件
    /// </summary>
    S2C_MAIL_SEND_RESP = 0xA712,
    /// <summary>
    /// 新邮件
    /// </summary>
    S2C_MAIL_NEW_RESP = 0xA722,
    /// <summary>
    /// 系统通知有新邮件
    /// </summary>
    S2C_MAIL_NOTIFY_RESP = 0xA032,
    /// <summary>
    /// 排行榜
    /// </summary>
    S2C_TOP_TENZ_RESP = 0xA172,
    /// <summary>
    /// 购买体力返回
    /// </summary>
    S2C_BUY_ACTION_RESP = 0xA024,
    /// <summary>
    /// 进入试练塔
    /// </summary>
    S2C_INTOTRIALTOWER_RESP = 0xA662,
    /// <summary>
    /// 开始挑战
    /// </summary>
    S2C_STARTCHALLENG_RESP = 0xA664,
    /// <summary>
    /// 购买挑战次数
    /// </summary>
    S2C_BUYCHllENGETIME_RESP = 0xA666,
    /// <summary>
    /// 扫荡试练塔
    /// </summary>
    S2C_CLEANTOWER_RESP = 0xA658,
    /// <summary>
    /// 重置扫荡次数
    /// </summary>
    S2C_RESETTRIALTOWER_RESP = 0xA660,

    /// <summary>
    /// 获取强化石和幸运符(响应)
    /// </summary>
    S2C_ENHANCE_STONELUCK_RESP = 0xA182,
    /// <summary>
    /// 获取背包中装备(响应)
    /// </summary>
    S2C_ENHANCE_BACKPACKEQUIP_RESP = 0xA184,
    /// <summary>
    /// 强化装备(响应)
    /// </summary>
    S2C_ENHANCE_ENHANCEEQUIP_RESP = 0xA186,
    /// <summary>
    /// 购买幸运符(响应)
    /// </summary>
    S2C_ENHANCE_BUYLUCK_RESP = 0xA188,
    /// <summary>
    /// 新手引导响应
    /// </summary>
    S2C_GUIDE_RESP = 0xA222,
    /// <summary>
    /// 查询在线奖励(请求)
    /// </summary>
    S2C_ONLINE_REWARD_QUERY_RESP = 0xA210,
    /// <summary>
    /// 领取在线奖励(响应)
    /// </summary>
    S2C_GET_ONLINE_REWARD_RESP = 0xA212,
    /// <summary>
    /// GM命令(响应)
    /// </summary>
    S2C_GMCOMMAND_RESP = 0xA302,
    /// <summary>
    /// 查询每日奖励(响应)
    /// </summary>
    S2C_QUERY_DAILY_REWARD_RESP = 0xA304,
    /// <summary>
    /// 领取每日奖励(响应)
    /// </summary>
    S2C_GET_DAILY_REWARD_RESP = 0xA306,
    /// <summary>
    /// 查询等级奖励(响应)
    /// </summary>
    S2C_QUERY_LEVEL_REWARD_RESP = 0xA312,
    /// <summary>
    /// 领取等级奖励(响应)
    /// </summary>
    S2C_GET_LEVEL_REWARD_RESP = 0xA314,
    /// <summary>
    /// 保存兵种配置响应
    /// </summary>
    S2C_SAVE_ARMY_PLAN_RESP = 0xA128,
    /// <summary>
    /// 查询兵种配置信息响应
    /// </summary>
    S2C_QUERY_ARMY_PLAN_RESP = 0xA126,
    /// <summary>
    /// 查询战斗勋章&行动力点数（响应）
    /// </summary>
    S2C_QUERY_MFPOINT_RESP = 0xA232,
    /// <summary>
    /// 购买战斗勋章&行动力点数（响应）
    /// </summary>
    S2C_BUY_MFPOINT_RESP = 0xA234,
    /// <summary>
    /// 领取定时赠送战斗勋章（响应）
    /// </summary>
    S2C_GET_FIGHTPOINT_AWARD_RESP = 0xA236,
    /// <summary>
    /// 购买商城物品（响应）
    /// </summary>
    S2C_BUY_MALLITEM_RESP = 0xA242,
    /// <summary>
    /// 获得商城物品限购次数（响应）
    /// </summary>
    S2C_GET_MALLITEM_LIMIT_RESP = 0xA244,
    /// <summary>
    /// 自动触发的PVE对话（响应）
    /// </summary>
    S2C_PVE_AUTOPVETALK_RESP = 0xA800,
    /// <summary>
    /// IOS_IAP验证充值订单（响应）
    /// </summary>
    S2C_IAP_VERIFY_TRANSACTION_RESP = 0xA272,
    /// <summary>
    /// 购买充值道具生成订单（PP助手等平台需要）（响应）
    /// </summary>
    S2C_SHOP_GENERATE_BILL_RESP = 0xA246,
    /// <summary>
    /// 通知服务器订单交易成功返回，返回（第三方平台需要）（响应）
    /// </summary>
    S2C_BILL_TRANSACT_SUCCESS_RESP = 0xA248,
    /// <summary>
    /// 战争学院列表初始化（响应）
    /// </summary>
    S2C_WARCOLLEGE_QUERY_RESP = 0xA926,
    /// <summary>
    /// 战争学院建筑强化（响应）
    /// </summary>
    S2C_WARCOLLEGE_ENHANCE_RESP = 0xA928,
    /// <summary>
    /// 攻城战挑战（响应）
    /// </summary>
    S2C_SIEGE_START_RESP=0xA502,
    /// <summary>
    /// 攻城战查询（响应）
    /// </summary>
   S2C_SIEGE_BATTLE_RESP = 0xA504,

   /// <summary>
   /// 攻城战查询（响应）
   /// </summary>
    S2C_BATTLE_RESP = 0xA506,
    /// <summary>
    /// <summary>
    /// 碎片列表信息（响应）
    /// </summary>
    S2C_CHIPLIST_RESP = 0xA932,
    /// <summary>
    /// 碎片合成成功（响应）
    /// </summary>
    S2C_COMPOSECHIP_RESP = 0xA934, 
    /// 防沉迷
    /// </summary>
    S2C_ADDICITION_PREVENTION = 0xA016,
    /// <summary>
    /// 怪物入侵查询（响应）
    /// </summary>
    S2C_MONSTER_INVADE_RESP = 0xA218,
    /// <summary>
    /// 怪物入侵移除（自推送）
    /// </summary>
    S2C_MONSTER_INVADE_REMOVE_RESP = 0xA220,
    /// <summary>
    ///激活码礼包领取（响应）
    /// </summary>
    S2C_CODE_GIFT_RESP = 0xA552,
    /// <summary>
    /// 自推广礼包查询（响应）
    /// </summary>
    S2C_SPREAD_GIFT_QUERY_RESP = 0xA992,
    /// <summary>
    /// 自推广礼包置标志（响应）
    /// </summary>
    S2C_SPREAD_GIFT_SETFLAG_RESP = 0xA994,
    /// <summary>
    /// 自推广礼包领取（响应）
    /// </summary>
    S2C_SPREAD_GIFT_GET_RESP = 0xA996,
    /// <summary>
    /// 下次购买响应
    /// </summary>
   S2C_CASTLE_BUY_RESP = 0xA554,
   /// <summary>
   /// 单独响应
   /// </summary>
   S2C_ONLY_RESP = 0xA910,
}
