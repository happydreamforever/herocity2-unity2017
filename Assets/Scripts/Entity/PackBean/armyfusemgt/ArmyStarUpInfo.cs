public class ArmyStarUpInfo : MessageBody
{
    private int armyId; //兵种类型 
    private int star; //星级 
    private int exp; //经验 
    private int nextExp; //升级所需经验 
    private int armyLimit; //带兵数量 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("armyId");
        ps.add("star");
        ps.add("exp");
        ps.add("nextExp");
        ps.add("armyLimit");
    }

    public int getArmyId()
    {
        return armyId;
    }

    public void setArmyId(int armyId)
    {
        this.armyId = armyId;
    }

    public int getStar()
    {
        return star;
    }

    public void setStar(int star)
    {
        this.star = star;
    }

    public int getExp()
    {
        return exp;
    }

    public void setExp(int exp)
    {
        this.exp = exp;
    }

    public int getNextExp()
    {
        return nextExp;
    }

    public void setNextExp(int nextExp)
    {
        this.nextExp = nextExp;
    }

    public int getArmyLimit()
    {
        return armyLimit;
    }

    public void setArmyLimit(int armyLimit)
    {
        this.armyLimit = armyLimit;
    }
}