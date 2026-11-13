public class GetAllSoulRockResp : MessageBody
{
    private string soulRocks; // soulRockId:num;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("soulRocks", "flashCode");
    }

    public string getSoulRocks()
    {
        return soulRocks;
    }

    public void setSoulRocks(string soulRocks)
    {
        this.soulRocks = soulRocks;
    }

}