public class ListArmyInfo : MessageBody
{
    private int armyNo; //部队编号 
    private int armyNum; //部队数量 
    private int armyLimit; //部队可带兵数量 
    private int ownFlag; //是否零时兵种 
    private int star; //星级 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("armyNo");
        ps.add("armyNum");
        ps.add("armyLimit");
        ps.add("ownFlag");
        ps.add("star");
    }

    public int getArmyNo()
    {
        return armyNo;
    }

    public void setArmyNo(int armyNo)
    {
        this.armyNo = armyNo;
    }

    public int getArmyNum()
    {
        return armyNum;
    }

    public void setArmyNum(int armyNum)
    {
        this.armyNum = armyNum;
    }

    public int getArmyLimit()
    {
        return armyLimit;
    }

    public void setArmyLimit(int armyLimit)
    {
        this.armyLimit = armyLimit;
    }

    public int getOwnFlag()
    {
        return ownFlag;
    }

    public void setOwnFlag(int ownFlag)
    {
        this.ownFlag = ownFlag;
    }

    public int getStar()
    {
        return star;
    }

    public void setStar(int star)
    {
        this.star = star;
    }

}