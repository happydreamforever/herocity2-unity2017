using System.Collections;
using System.Collections.Generic;
public class QueryRankResp : MessageBody
{
    private int result; //成功 失败 
    private long lastGymTime; //上次挑战时间 
    private int gymTimes; //挑战次数 
    private long awardTime; //奖励发放剩余时间 
    private int cdCost; //消除CD消耗钻石 
    private int count; //长度 
    private ArrayList list; //竞技场排名信息 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
        ps.add("lastGymTime");
        ps.add("gymTimes");
        ps.add("awardTime");
        ps.add("cdCost");
        ps.add("count");
        ps.addObjectArray("list", "RoleRankInfo", "count");
    }

    public int getResult()
    {
        return result;
    }

    public void setResult(int result)
    {
        this.result = result;
    }

    public long getLastGymTime()
    {
        return lastGymTime;
    }

    public void setLastGymTime(long lastGymTime)
    {
        this.lastGymTime = lastGymTime;
    }

    public int getGymTimes()
    {
        return gymTimes;
    }

    public void setGymTimes(int gymTimes)
    {
        this.gymTimes = gymTimes;
    }

    public long getAwardTime()
    {
        return awardTime;
    }

    public void setAwardTime(long awardTime)
    {
        this.awardTime = awardTime;
    }

    public int getCdCost()
    {
        return cdCost;
    }

    public void setCdCost(int cdCost)
    {
        this.cdCost = cdCost;
    }

    public int getCount()
    {
        return count;
    }

    public void setCount(int count)
    {
        this.count = count;
    }

    public ArrayList getList()
    {
        return list;
    }

    public void setList(ArrayList list)
    {
        this.list = list;
    }

}