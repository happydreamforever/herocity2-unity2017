public class RoleSkillAttackResponse : MessageBody
{
    private int skillId; // 鎶€鑳絀d;
    private string destGroupId; // 鍙楀嚮鏂归樀:鍓╀綑HP:鍓╀綑浜烘暟 1:5:10,2:3:12;
    private int angerValue; // 鎬掓皵鍊?
    private string actionList; //琛屽姩鍒楄〃;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("skillId");
        ps.addString("destGroupId", "flashCode");
        ps.add("angerValue");
        ps.addString("actionList", "flashCode");
    }

    public int getSkillId()
    {
        return skillId;
    }

    public void setSkillId(int skillId)
    {
        this.skillId = skillId;
    }

    public string getDestGroupId()
    {
        return destGroupId;
    }

    public void setDestGroupId(string destGroupId)
    {
        this.destGroupId = destGroupId;
    }

    public int getAngerValue()
    {
        return angerValue;
    }

    public void setAngerValue(int angerValue)
    {
        this.angerValue = angerValue;
    }

    public string getActionList()
    {
        return actionList;
    }

    public void setActionList(string actionList)
    {
        this.actionList = actionList;
    }

}