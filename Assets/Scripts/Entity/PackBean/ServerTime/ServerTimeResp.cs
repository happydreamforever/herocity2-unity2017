
public class ServerTimeResp : MessageBody {

    private int result;
    private long serverTime;
    private long clientTime;



    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
        ps.add("serverTime");
        ps.add("clientTime");
    }

    public void setResult(int result)
    {
        this.result = result;
    }

    public int getResult()
    {
        return this.result;
    }

    public void setServerTime(long serverTime)
    {
        this.serverTime = serverTime;
    }

    public long getServerTime()
    {
        return this.serverTime;
    }

    public void setClientTime(long clientTime)
    {
        this.clientTime = clientTime;
    }

    public long getClientTime()
    {
        return this.clientTime;
    }
}
