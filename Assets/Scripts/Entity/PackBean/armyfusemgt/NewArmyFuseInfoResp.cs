public class NewArmyFuseInfoResp : MessageBody
{
    private string canCompoundArmyId; //可以合成的兵种 id,id;
    private string compoundedArmyId; //已经合成的兵种 id,id;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("canCompoundArmyId", "flashCode");
        ps.addString("compoundedArmyId", "flashCode");
    }

    public string getCanCompoundArmyId()
    {
        return canCompoundArmyId;
    }

    public void setCanCompoundArmyId(string canCompoundArmyId)
    {
        this.canCompoundArmyId = canCompoundArmyId;
    }

    public string getCompoundedArmyId()
    {
        return compoundedArmyId;
    }

    public void setCompoundedArmyId(string compoundedArmyId)
    {
        this.compoundedArmyId = compoundedArmyId;
    }

}