using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SendMessageOfFight : MonoBehaviour
{
    static private SendMessageOfFight mInstance;
    static public SendMessageOfFight Instance
    {
        get
        {
            return mInstance;
        }
        set
        {
            mInstance = value;
        }
    }

    // Use this for initialization
    void Awake()
    {
        mInstance = this;
    }

    /// <summary>
    /// 发送开始战斗消息
    /// </summary>
    /// <param name="targetId"></param>
    /// <param name="heroId"></param>
    /// <param name="fightType"></param>
    public void SendStartFightMessage(int targetId,int heroId,int fightType)
    {
        StartFightReq req = new StartFightReq();
        req.setTargetId(targetId);
        req.setHeroId(210001);
        req.setFightType(1);
        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_INTO_REQ, req);
    }

    /// <summary>
    /// 发送角色移动消息
    /// </summary>
    /// <param name="fightId"></param>
    /// <param name="endX"></param>
    /// <param name="endY"></param>
    public void SendGroupMoveMessage(int fightId,int endX,int endY)
    {
        GroupMoveRequest req = new GroupMoveRequest();
        req.setFightId(fightId);
        req.setEndX(endX);
        req.setEndY(endY);
        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_ROLE_MOVE_REQ, req);
    }

    /// <summary>
    /// 发送攻击消息
    /// </summary>
    /// <param name="fightId"></param>
    /// <param name="groupId"></param>
    /// <param name="skillId"></param>
    /// <param name="endX"></param>
    /// <param name="endY"></param>
    public void SendGroupAttackMessage(int fightId,byte groupId,int endX,int endY)
    {
        GroupAttackRequest req = new GroupAttackRequest();
        req.setFightId(fightId);
        req.setGroupId(groupId);
        req.setEndX(endX);
        req.setEndY(endY);
        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_ATTACK_REQ,req);
        Global.mCurAttacked = false;
    }

    /// <summary>
    /// 发送退出战斗的请求 
    /// </summary>
    /// <param name="fightId"></param>
    public void SendGroupRunWayMessage(int fightId)
    {
        GroupRunawayRequest req = new GroupRunawayRequest();
        req.setFightId(fightId);
        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_EXIT_REQ, req);
    }

    /// <summary>
    /// 发送角色无操作请求
    /// </summary>
    /// <param name="fightId"></param>
    public void SendGroupPassMessage(int fightId)
    {
        GroupPassRequest req = new GroupPassRequest();
        req.setFightId(fightId);
        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_NO_OPERATE_REQ, req);
    }

    /// <summary>
    /// 发送动画播放结束的消息
    /// </summary>
    /// <param name="fightId"></param>
    public void SendActionEndMessage(int fightId)
    {
        RoleActionEndRequest request = new RoleActionEndRequest();
        request.setFightId(fightId);
        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_END_ANIMATION_REQ, request);
    }

    /// <summary>
    /// 发送角色防御
    /// </summary>
    /// <param name="fightId"></param>
    public void SendGroupDefenseMessage(int fightId)
    {
        RoleAutoChangeRequest request = new RoleAutoChangeRequest();
        request.setFightId(fightId);
        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_DEFENSE_REQ, request);
    }

    /// <summary>
    /// 发送角色战斗类型切换消息(自动/手动)
    /// </summary>
    /// <param name="fightId"></param>
    public void SendRoleAutoChangeMessage(int fightId)
    {
        RoleAutoChangeRequest request = new RoleAutoChangeRequest();
        request.setFightId(fightId);
        Utility.SendNetPacket(MSGID_C2S.C2SFIGHT_CHANGEFIGHTTYPE_REQ, request);
    }

    /// <summary>
    /// 发送使用技能的请求
    /// </summary>
    /// <param name="fightId"></param>
    public void SendRoleSkillAttackMessage(int fightId,int skillId,int skillX,int skillY)
    {
        RoleSkillAttackRequest request = new RoleSkillAttackRequest();
        request.setFightId(fightId);
        request.setSkillId(skillId);
        request.setX(skillX);
        request.setY(skillY);
        Utility.SendNetPacket(MSGID_C2S.C2SHERO_ATTACKSKILL_REQ, request);
    }

    /// <summary>
    /// 发送场景装备完请求
    /// </summary>
    public void SendFightSceneReady(int fightId)
    {
        EnterSceneRequest req = new EnterSceneRequest();
        req.setFightId(fightId);
        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_SCENE_READY_REQ, req);
    }

    /// <summary>
    /// 发送快速结束战斗请求
    /// </summary>
    /// <param name="fightId"></param>
    public void SendFightQuickEndMessage(int fightId)
    {
        EndFightRequest req = new EndFightRequest();
        req.setFightId(fightId);
        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_QUICKEND_REQ,req);
    }

    /// <summary>
    /// 发送英雄魔法结束的消息
    /// </summary>
    /// <param name="fightId"></param>
    public void SendHeroMagicEndMessage(int fightId)
    {
        HeroMagicEndRequest req = new HeroMagicEndRequest();
        req.setFightId(fightId);
        Utility.SendNetPacket(MSGID_C2S.C2S_FIGHT_HEROMAGICEND_REQ,req);
    }
}
