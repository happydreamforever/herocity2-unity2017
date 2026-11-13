public class ShowSkillResp : MessageBody
{
    private string useSkills; // id1:id2 用":"分隔
    private string skills; // id1-upgradeTimes:id2-upgradeTimes 使用":"分隔   //升级百分比
    private int skillStudyPatchNum; //技能学习碎片数量
    private int skillComplexPatchNum;//技能合成碎片数量

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("useSkills", "flashCode");
        ps.addString("skills", "flashCode");
        ps.add("skillStudyPatchNum");
        ps.add("skillComplexPatchNum");
    }

    public int getSkillComplexPatchNum()
    {
        return this.skillComplexPatchNum;
    }

    public void setSkillComplexPatchNum(int skillComplexPatchNum)
    {
        this.skillComplexPatchNum = skillComplexPatchNum;
    }

    public int getSkillStudyPatchNum()
    {
        return this.skillStudyPatchNum;
    }

    public void setSkillStudyPatchNum(int skillStudyPatchNum)
    {
        this.skillStudyPatchNum = skillStudyPatchNum;
    }

    public string getUseSkills()
    {
        return useSkills;
    }

    public void setUseSkills(string useSkills)
    {
        this.useSkills = useSkills;
    }

    public string getSkills()
    {
        return this.skills;
    }

    public void setSkills(string skills)
    {
        this.skills = skills;
    }
}