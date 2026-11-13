using UnityEngine;
using System.Collections;

public class BackpackExpendReq : MessageBody
{
    private int count;
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("count");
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
