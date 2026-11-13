using UnityEngine;
using System.Collections;

public class SendMessageOfMagicTower : MonoBehaviour
{
    static private SendMessageOfMagicTower mInstance;
    static public SendMessageOfMagicTower Instance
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
    /// 发送获取技能请求
    /// </summary>
    public void SendMessageOfGetAllSkill()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_ALL_SKILL_REQ, null);
    }

    /// <summary>
    /// 发送技能升级请求
    /// </summary>
    /// <param name="skillID"></param>
    public void SendMessageOfSkillLevelUp(int skillID)
    {
        SkillUpgradeReq req = new SkillUpgradeReq();
        req.setSkillId(skillID);
        Utility.SendNetPacket(MSGID_C2S.C2S_SKILL_LEVELUP_REQ, req);
    }

    public void SendMessageOfUseSkill(int skillID)
    {
        UseSkillReq req = new UseSkillReq();
        req.setSkillId(skillID);
        Utility.SendNetPacket(MSGID_C2S.C2S_SKILL_EQUIP_REQ, req);
    }
}
