public class BuyTimeResp : MessageBody
{
    private int result;
    private int times; // 购买次数 
    private int restTime; //剩余挑战次数 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
        ps.add("times");
        ps.add("restTime");
    }

    public int getResult()
    {
        return result;
    }

    public void setResult(int result)
    {
        this.result = result;
    }

    public int getTimes()
    {
        return times;
    }

    public void setTimes(int times)
    {
        this.times = times;
    }

    public int getRestTime()
    {
        return restTime;
    }

    public void setRestTime(int restTime)
    {
        this.restTime = restTime;
    }

}