using System;

public enum CommandType
{
    /// <summary>
    /// 无效
    /// </summary>
    invaid,
    /// <summary>
    /// 待机
    /// </summary>
    idle,
    /// <summary>
    /// 移动
    /// </summary>
    move,
    /// <summary>
    /// 战斗
    /// </summary>
    fight,
    /// <summary>
    /// 询问战斗
    /// </summary>
    ask_fight,
    /// <summary>
    /// 自动战斗退出
    /// </summary>
    auto_fightback,
    /// <summary>
    /// 死亡
    /// </summary>
    die,
    /// <summary>
    /// 复活
    /// </summary>
    relive,
    /// <summary>
    /// npc对话
    /// </summary>
    talk_npc,
    /// <summary>
    /// 动作
    /// </summary>
    animal,
    /// <summary>
    /// 询问奖励
    /// </summary>
    ask_reward_box,
    /// <summary>
    /// 毁坏奖励盒
    /// </summary>
    damage_reward_box,
    /// <summary>
    /// 战斗掉落
    /// </summary>
    battle_drop,
    /// <summary>
    /// 询问采集
    /// </summary>
    ask_collect
}

