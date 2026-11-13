// 0xB082
using System.Collections;
using System.Collections.Generic;

public class HeroSkillClearRespone : MessageBody
{
    private int countId; // 回合数 
    private int skillId; // 技能ID 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("countId");
        ps.add("skillId");
    }

    public int getCountId()
    {
        return countId;
    }

    public void setCountId(int countId)
    {
        this.countId = countId;
    }

    public int getSkillId()
    {
        return skillId;
    }

    public void setSkillId(int skillId)
    {
        this.skillId = skillId;
    }

}