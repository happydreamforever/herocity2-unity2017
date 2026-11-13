public class BuyTimeReq : MessageBody
{
    private byte times; //购买次数 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("times");
    }

    public byte getTimes()
    {
        return times;
    }

    public void setTimes(byte times)
    {
        this.times = times;
    }

}