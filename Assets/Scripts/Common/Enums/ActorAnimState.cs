using System;

public enum ActorAnimState
{
    attack = 7,
    attack_run = 8,
    chat = 0x10,
    collection = 0x1b,
    combatidle = 6,
    COUNT = 30,
    dead = 0x3e7,
    /// <summary>
    /// 死亡
    /// </summary>
    die = 11,
    /// <summary>
    /// 喝酒
    /// </summary>
    drink = 0x1c,
    /// <summary>
    /// 吃&喝
    /// </summary>
    eat = 0x19,
    fireworks = 0x1a,
    /// <summary>
    /// 钓鱼结束
    /// </summary>
    fishend = 0x18,
    /// <summary>
    /// 钓鱼中
    /// </summary>
    fishing = 0x17,
    /// <summary>
    /// 钓鱼开始
    /// </summary>
    fishstart = 0x16,
    idle = 0,
    invalid = 0x11,
    jump_end = 4,
    jump_loop = 3,
    jump_start = 2,
    /// <summary>
    /// 失败
    /// </summary>
    lost = 20,
    lost_r = 0x15,
    r_attack = 14,
    r_idle = 12,
    r_run = 13,
    /// <summary>
    /// 雹哮
    /// </summary>
    roar = 0x1d,
    run = 1,
    /// <summary>
    /// 打坐
    /// </summary>
    sit = 5,
    spell = 9,
    walk = 15,
    win = 0x12,
    win_r = 0x13,
    wound = 10
}

