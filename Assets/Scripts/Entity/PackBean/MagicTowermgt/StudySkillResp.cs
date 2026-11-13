public class StudySkillResp : MessageBody
{
    private int skillId; // 新学技能ID
	private int skillStudyPatchNum;
    private int skillComplexPatchNum;   // 合成材料数量

	public override void setSequnce(ProtocolSequence ps)
    {
		ps.add("skillId");
		ps.add("skillStudyPatchNum");
        ps.add("skillComplexPatchNum");
	}

    public int getSkillId() {
		return skillId;
	}

	public void setSkillId(int skillId) {
		this.skillId = skillId;
	}

	public int getSkillStudyPatchNum() {
		return skillStudyPatchNum;
	}

	public void setSkillStudyPatchNum(int skillStudyPatchNum) {
		this.skillStudyPatchNum = skillStudyPatchNum;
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
