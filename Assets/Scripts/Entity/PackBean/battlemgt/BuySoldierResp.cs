using UnityEngine;
using System.Collections;

public class BuySoldierResp : MessageBody
{
    private int id;//士兵的id
    private int num;//士兵的数量
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("id");
        ps.add("num");
    }

    public int getId()
    {
        return this.id;
    }
    public void setId(int id)
    {
        this.id = id;
    }

    public int getNum()
    {
        return num;
    }
    public void setNum(int num)
    {
        this.num = num;
    }
}
