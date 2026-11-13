using System;

public enum ActorState
{
    /// <summary>
    /// 无效的
    /// </summary>
    invalid,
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
    /// 死亡
    /// </summary>
    die,
    /// <summary>
    /// 准备战斗
    /// </summary>
    prepare_for_fight,
    /// <summary>
    /// 采集
    /// </summary>
    collect
}

