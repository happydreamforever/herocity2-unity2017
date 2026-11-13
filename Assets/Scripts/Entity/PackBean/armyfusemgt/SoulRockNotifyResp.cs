public class  SoulRockNotifyResp : MessageBody
{
    private string soulRockIds; // id,id;
    private string armyIds; // id,id;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("soulRockIds", "flashCode");
        ps.addString("armyIds", "flashCode");
    }

    public string getSoulRockIds()
    {
        return soulRockIds;
    }

    public void setSoulRockIds(string soulRockIds)
    {
        this.soulRockIds = soulRockIds;
    }

    public string getArmyIds()
    {
        return armyIds;
    }

    public void setArmyIds(string armyIds)
    {
        this.armyIds = armyIds;
    }

}