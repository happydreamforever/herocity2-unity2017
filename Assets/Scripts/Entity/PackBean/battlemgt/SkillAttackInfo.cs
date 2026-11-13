// 0xB080
public class SkillAttackInfo : MessageBody
{
    private int groupId; // 方阵ID 
    private int restHp; // 剩余HP 
    private int restNum; // 剩余人数 
    private int cutMember; // 扣除人数 
    private int cutHp; // 扣除血量 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("groupId");
        ps.add("restHp");
        ps.add("restNum");
        ps.add("cutMember");
        ps.add("cutHp");
    }

    public int getGroupId()
    {
        return groupId;
    }

    public void setGroupId(int groupId)
    {
        this.groupId = groupId;
    }

    public int getRestHp()
    {
        return restHp;
    }

    public void setRestHp(int restHp)
    {
        this.restHp = restHp;
    }

    public int getRestNum()
    {
        return restNum;
    }

    public void setRestNum(int restNum)
    {
        this.restNum = restNum;
    }

    public int getCutMember()
    {
        return cutMember;
    }

    public void setCutMember(int cutMember)
    {
        this.cutMember = cutMember;
    }

    public int getCutHp()
    {
        return cutHp;
    }

    public void setCutHp(int cutHp)
    {
        this.cutHp = cutHp;
    }

}