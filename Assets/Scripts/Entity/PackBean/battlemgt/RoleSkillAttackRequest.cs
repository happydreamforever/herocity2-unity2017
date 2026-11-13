// 0xB071
public class RoleSkillAttackRequest : MessageBody
{
    private int fightId; // 战斗Id 
    private int skillId; //技能ID 
    private int x; //X坐标 
    private int y; //Y坐标 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("fightId");
        ps.add("skillId");
        ps.add("x");
        ps.add("y");
    }

    public int getFightId()
    {
        return fightId;
    }

    public void setFightId(int fightId)
    {
        this.fightId = fightId;
    }

    public int getSkillId()
    {
        return skillId;
    }

    public void setSkillId(int skillId)
    {
        this.skillId = skillId;
    }

    public int getX()
    {
        return x;
    }

    public void setX(int x)
    {
        this.x = x;
    }

    public int getY()
    {
        return y;
    }

    public void setY(int y)
    {
        this.y = y;
    }

}