using System.Collections;
using System.Collections.Generic;
public class QueryArmyResp : MessageBody
{
    private int result; //成功 失败;
    private int count; //部队信息长度;
    private ArrayList list; //部队信息;
    private int soulCount; //魂石信息长度;
    private ArrayList soulList; //魂石信息;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
        ps.add("count");
        ps.addObjectArray("list", "ArmyStarUpInfo", "count");
        ps.add("soulCount");
        ps.addObjectArray("soulList", "SoulRockInfo", "soulCount");
    }

    public int getResult()
    {
        return result;
    }

    public void setResult(int result)
    {
        this.result = result;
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

    public int getSoulCount()
    {
        return soulCount;
    }

    public void setSoulCount(int soulCount)
    {
        this.soulCount = soulCount;
    }

    public ArrayList getSoulList()
    {
        return soulList;
    }

    public void setSoulList(ArrayList list)
    {
        this.soulList = list;
    }

}