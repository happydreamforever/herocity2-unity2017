public class ResolveSkillResp : MessageBody
{
    private int skillComplexPatchNum; // 升级碎片数量
    private string skills; // index:index 用":"分隔

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("skillComplexPatchNum");
        ps.addString("skills", "flashCode");
    }

    public string getSkills()
    {
        return this.skills;
    }

    public void setSkills(string skills)
    {
        this.skills = skills;
    }

    public int getSkillComplexPatchNum()
    {
        return skillComplexPatchNum;
    }

    public void setSkillComplexPatchNum(int skillComplexPatchNum)
    {
        this.skillComplexPatchNum = skillComplexPatchNum;
    }
}
