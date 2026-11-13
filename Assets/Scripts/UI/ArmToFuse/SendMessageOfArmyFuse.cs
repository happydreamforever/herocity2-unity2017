using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SendMessageOfArmyFuse : MonoBehaviour
{
    static private SendMessageOfArmyFuse mInstance;
    static public SendMessageOfArmyFuse Instance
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
    /// 兵种召唤获取魂石（请求）
    /// </summary>
    public void SendGetSoulInfo()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_ARMCONSUMESOUL_REQ, null);
    }

    /// <summary>
    /// 兵种召唤获取兵种（请求）
    /// </summary>
    public void SendGetCanShowArm(int soulRockId)
    {
        NewArmyFuseInfoReq req = new NewArmyFuseInfoReq();
        req.setSoulRockId(soulRockId);
        Utility.SendNetPacket(MSGID_C2S.C2S_SOULCONSUMEARM_REQ, req);
    }

    /// <summary>
    /// 发送召唤请求
    /// </summary>
    /// <param name="soulRockId"></param>
    public void SendYetCallArm(int soulRockId)
    {
        NewArmyCompoundReq req = new NewArmyCompoundReq();
        req.setSoulRockId(soulRockId);
        Utility.SendNetPacket(MSGID_C2S.C2S_CONSUMEARM_REQ, req);
    }

    /// <summary>
    /// 获取兵种信息请求（融合）
    /// </summary>
    public void SendArmyFuseInfo()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_ARMYFUSE_GETARMYINFO_REQ, null);
    }

    /// <summary>
    /// 兵种融合（请求）
    /// </summary>
    /// <param name="armyId"></param>
    public void SendArmyFuseReq(int armyId)
    {
        ArmyCompoundReq req = new ArmyCompoundReq();
        req.setArmyId(armyId);
        Utility.SendNetPacket(MSGID_C2S.C2S_ARMYFUCE_FUSE_REQ, req);
    }

    /// <summary>
    /// 获取兵种信息请求（升星）
    /// </summary>
    public void SendArmyStarUpInfo()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_ARMYSTARUP_GETHEROINFO_REQ, null);
    }

    public void SendArmyStarUpReq(int armyId, string soulId)
    {
        StrengthenReq req = new StrengthenReq();
        req.setArmyId(armyId);
        req.setSoulIds(soulId);
        Utility.SendNetPacket(MSGID_C2S.C2S_ARMYSTARUP_REQ, req);
    }
}
