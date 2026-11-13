

public class ServerTimeReq : MessageBody {

    private long clientTime;


    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("clientTime");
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
