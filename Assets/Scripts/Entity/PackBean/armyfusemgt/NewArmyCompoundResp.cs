public class NewArmyCompoundResp : MessageBody
{
    private int armyId;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("armyId");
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