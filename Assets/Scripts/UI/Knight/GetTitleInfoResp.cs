using UnityEngine;
using System.Collections;
using System.Collections.Generic;
/// <summary>
/// 获取爵位信息的响应
/// </summary>
public class GetTitleInfoResp : MessageBody
{
    private string viceName;//副官的名字
    private int viceHeroId;//副官英雄的ID
    private string producePerMin;//每分钟的产量：gold;wood;rock;crystal
    private string produceResource;//可以征收的资源：gold;wood;rock;crystal
    private long lastTime;//资源持续的流逝时间  毫秒
    private int flag;//是否可以征收的标志
    private int restExp;//剩余的荣誉值
    private int forceDiamondCost;//强制征收次数

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("viceName", "flashCode");
        ps.add("viceHeroId");
        ps.addString("producePerMin", "flashCode");
        ps.addString("produceResource", "flashCode");
        ps.add("lastTime");
        ps.add("flag");
        ps.add("restExp");
        ps.add("forceDiamondCost");
    }
    public int getForceDiamondCost()
    {
        return this.forceDiamondCost;
    }
    public void setForceDiamondCost(int forceDiamondCost)
    {
        this.forceDiamondCost = forceDiamondCost;
    }
    public int getRestExp()
    { return this.restExp; }
    public void setRestExp(int restExp)
    { this.restExp = restExp; }

    public string getViceName()
    { return this.viceName; }
    public void setViceName(string viceName)
    { this.viceName = viceName; }

    public int getViceHeroId()
    { return this.viceHeroId; }
    public void setViceHeroId(int viceHeroId)
    { this.viceHeroId = viceHeroId; }

    public string getProducePerMin()
    { return this.producePerMin; }
    public void setProducePerMin(string producePerMin)
    { this.producePerMin = producePerMin; }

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
