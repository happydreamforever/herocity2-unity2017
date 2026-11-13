using UnityEngine;
using System.Collections;
using System.Collections.Generic;
/// <summary>
/// 刷新动态资源的response
/// </summary>
public class RefreshDynamicInfoResp : MessageBody
{
    private string produceResource;//可以征收的资源：gold;wood;rock;crystal
    private long lastTime;//资源持续的流逝时间
    private int flag;//是否可以征收的标志
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("produceResource", "flashCode");
        ps.add("lastTime");
        ps.add("flag");
    }

    public string getProduceResource()
    { return this.produceResource; }
    public void setProduceResource(string produceResource)
    { this.produceResource = produceResource; }

    public long getLastTime()
    { return this.lastTime; }
    public void setLastTime(long lastTime)
    { this.lastTime = lastTime; }

    public int getFlag()
    { return this.flag; }
    public void setFlag(int flag)
    { this.flag = flag; }
}
