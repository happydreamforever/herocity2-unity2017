public class NewIntoTrialTowerResp : MessageBody
{
    private int customId; // 最大关卡Id;
    private int times; // 挑战次数;
    private int buyTimes; //购买次数

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("customId");
        ps.add("times");
        ps.add("buyTimes");
    }

    public int getCustomId()
    {
        return customId;
    }

    public void setCustomId(int customId)
    {
        this.customId = customId;
    }

    public int getTimes()
    {
        return times;
    }

    public void setTimes(int times)
    {
        this.times = times;
    }

    public int getBuyTimes()
    {
        return buyTimes;
    }

    public void setBuyTimes(int buyTimes)
    {
        this.buyTimes = buyTimes;
    }
}