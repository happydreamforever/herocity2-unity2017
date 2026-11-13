public class ResolveSkillReq : MessageBody
{
    private string skillIds; // id1:id2 使用":"分隔
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("skillIds", "flashCode");
    }

    public string getSkillIds()
    {
        return skillIds;
    }

    public void setSkillIds(string skillIds)
    {
        this.skillIds = skillIds;
    }
}
