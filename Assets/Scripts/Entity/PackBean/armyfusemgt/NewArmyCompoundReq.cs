public class NewArmyCompoundReq : MessageBody
{
    private int soulRockId;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("soulRockId");
    }

    public int getSoulRockId()
    {
        return soulRockId;
    }

    public void setSoulRockId(int soulRockId)
    {
        this.soulRockId = soulRockId;
    }

}