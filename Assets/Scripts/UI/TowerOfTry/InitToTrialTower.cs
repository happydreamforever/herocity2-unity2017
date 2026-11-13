using UnityEngine;
using System.Collections;

public class InitToTrialTower : MonoBehaviour
{
    static private InitToTrialTower mInstance;
    static public InitToTrialTower Instance
    {
        set
        {
            mInstance = value;
        }
        get
        {
            return mInstance;
        }
    }

    // Use this for initialization
    void Awake()
    {
        mInstance = this;
    }

    /// <summary>
    /// 发送进入试炼塔请求
    /// </summary>
    public void SendIntoTrialTower()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_INTOTRIALTOWER_REQ, null);
    }

    /// <summary>
    /// 发送购买挑战次数的请求
    /// </summary>
    /// <param name="customType"></param>
    public void SendBuyChallengeNum()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_BUYCHALLENG_REQ, null);
    } 

    /// <summary>
    /// 开始挑战
    /// </summary>
    /// <param name="customType"></param>
    /// <param name="customId"></param>
    public void SendChalleng(int customId)
    {
        NewChallengeReq req = new NewChallengeReq();
        req.setCustomId(customId);
        Utility.SendNetPacket(MSGID_C2S.C2S_STARTCHALLENG_REQ, req);
    }
}
