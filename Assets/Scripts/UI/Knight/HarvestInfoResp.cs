using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class HarvestInfoResp : MessageBody
{
    /// <summary>
    /// 收获资源返回
    /// </summary>
    private long gold;
    private long wood;
    private long rock;
    private long crystal;
    private long restTime;//剩下的涨资源的时间
    private int diamond;//砖石
    private int isForce;//是否是强制征收
    private string materails;//gold;wood;rock;crystal
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("gold");
        ps.add("wood");
        ps.add("rock");
        ps.add("crystal");
        ps.add("restTime");
        ps.add("diamond");
        ps.add("isForce");
        ps.addString("materails", "flashCode");
    }
    public int getIsForce()
    { return this.isForce; }
    public void setIsForce(int isForce)
    { this.isForce = isForce; }
    public int getDiamond()
    { return this.diamond; }
    public void setDiamond(int diamond)
    { this.diamond = diamond; }
    public string getMaterails()
    { return this.materails; }
    public void setMaterails(string materails)
    { this.materails = materails; }

    public long getGold()
    { return this.gold; }
    public void setGold(long gold)
    { this.gold = gold; }

    public long getWood()
    { return this.wood; }
    public void setWood(long wood)
    { this.wood = wood; }

    public long getRock()
    { return this.rock; }
    public void setRock(long rock)
    { this.rock = rock; }

    public long getCrystal()
    { return this.crystal; }
    public void setCrystal(long crystal)
    { this.crystal = crystal; }

    public long getRestTime()
    { return this.restTime; }
    public void setRestTime(long restTime)
    { this.restTime = restTime; }
}
