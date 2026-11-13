public class StrengthenReq : MessageBody
{
    private int armyId; //部队编号;
    private string soulIds; //魂石信息;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("armyId");
        ps.addString("soulIds", "flashCode");
    }

    public int getArmyId()
    {
        return armyId;
    }

    public void setArmyId(int armyId)
    {
        this.armyId = armyId;
    }

    public string getSoulIds()
    {
        return soulIds;
    }

    public void setSoulIds(string soulIds)
    {
        this.soulIds = soulIds;
    }

}