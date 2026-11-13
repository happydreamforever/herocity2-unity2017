public class ArmyCompoundResp : MessageBody
{
    private string armyIds;                   // 数据结构为 id-0;id-1;id-2 ==== 0-表示可融合,1-表示不可融合;
    private string isCompletedArmyId;         //已经融合的兵种（可分配）以;分隔;
    private string soulRockNum;               //魂石数量 id:num; 以分号分隔;
    private int armyId;                       //请求的合成兵种Id;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("armyIds", "flashCode");
        ps.addString("isCompletedArmyId", "flashCode");
        ps.addString("soulRockNum", "flashCode");
        ps.add("armyId");
    }

    public string getArmyIds()
    {
        return armyIds;
    }

    public void setArmyIds(string armyIds)
    {
        this.armyIds = armyIds;
    }

    public string getIsCompletedArmyId()
    {
        return isCompletedArmyId;
    }

    public void setIsCompletedArmyId(string isCompletedArmyId)
    {
        this.isCompletedArmyId = isCompletedArmyId;
    }

    public string getSoulRockNum()
    {
        return soulRockNum;
    }

    public void setSoulRockNum(string soulRockNum)
    {
        this.soulRockNum = soulRockNum;
    }

    public int getArmyId()
    {
        return armyId;
    }

    public void setArmyId(int armyId)
    {
        this.armyId = armyId;
    }
}