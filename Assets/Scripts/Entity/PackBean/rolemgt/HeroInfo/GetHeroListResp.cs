using UnityEngine;
using System.Collections;

public class GetHeroListResp : MessageBody
{
    private int count;
    private ArrayList list;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("count");
        ps.addObjectArray("list", "HeroInfoMsg", "count");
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
