public class SkillUpgradeResp : MessageBody
{
    private int skillId; // 新学后的技能ID
    private int skillComplexPatchNum; // 合成材料数量
    private string skills; // id1-num:id2-num 使用":"分隔
    private int upgradeTimes; //注入碎片的次数

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("skillId");
        ps.add("skillStudyPatchNum");
        ps.addString("skills", "flashCode");
        ps.add("upgradeTimes");
    }

    public string getSkills()
    {
        return this.skills;
    }

    public void setSkills(string skills)
    {
        this.skills = skills; 
    }

    public int getSkillId()
    {
        return skillId;
    }

    public void setSkillId(int skillId)
    {
        this.skillId = skillId;
    }

    public int getUpgradeTimes()
    {
        return upgradeTimes;
    }

    public void setUpgradeTimes(int upgradeTimes)
    {
        this.upgradeTimes = upgradeTimes;
    }

    public int getSkillComplexPatchNum()
    {
        return skillComplexPatchNum;
    }

    public void setSkillStudyPatchNum(int skillComplexPatchNum)
    {
        this.skillComplexPatchNum = skillComplexPatchNum;
    }
}