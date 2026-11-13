public class UseSkillReq : MessageBody
{
    private int index; // 装备技能栏index
    private int skillId; // 技能池技能Id 如果卸掉技能传0

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("index");
        ps.add("skillId");
    }

    public int getIndex()
    {
        return this.index;
    }

    public void setIndex(int index)
    {
        this.index = index;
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