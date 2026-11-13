public class QueryBuyTimeResp : MessageBody
{
    private int result;
    private int restTime; //剩余挑战次数 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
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

    public int getRestTime()
    {
        return restTime;
    }

    public void setRestTime(int restTime)
    {
        this.restTime = restTime;
    }

}