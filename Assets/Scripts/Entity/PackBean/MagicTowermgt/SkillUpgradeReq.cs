public class SkillUpgradeReq : MessageBody
{
    private int skillId;
    private int upgradeType; // 0 - 一键注入 1 - 注入碎片

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("skillId");
        ps.add("upgradeType");
    }

    public int getSkillId()
    {
        return skillId;
    }

    public void setSkillId(int skillId)
    {
        this.skillId = skillId;
    }

    public int getUpgradeType() 
    {
        return upgradeType;
    }

    public void setUpgradeType(int upgradeType) 
    {
        this.upgradeType = upgradeType;
    }
}