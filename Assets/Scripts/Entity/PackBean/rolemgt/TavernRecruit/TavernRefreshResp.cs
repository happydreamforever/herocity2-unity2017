using UnityEngine;
using System.Collections;

public class TavernRefreshResp : MessageBody
{
    private string herosId;
    private long time0;
    private long time1;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("herosId", "flashCode");
        ps.add("time0");
        ps.add("time1");
    }

    public string getHerosId()
    {
        return herosId;
    }

    public void setHerosId(string herosId)
    {
        this.herosId = herosId;
    }

    public long getTime0()
    {
        return time0;
    }

    public void setTime0(long time0)
    {
        this.time0 = time0;
    }

    public long getTime1()
    {
        return time1;
    }

    public void setTime1(long time1)
    {
        this.time1 = time1;
    }
}
