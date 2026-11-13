using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BpSingleItemOperReq : MessageBody
{
    private int index;
    private int count;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("index");
        ps.add("count");
    }

    public int getIndex()
    {
        return index;
    }

    public void setIndex(int index)
    {
        this.index = index;
    }

    public int getCount()
    {
        return count;
    }

    public void setCount(int count)
    {
        this.count = count;
    }
}
