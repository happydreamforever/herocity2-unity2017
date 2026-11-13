using UnityEngine;
using System.Collections;

public class BuyMFPointReq : MessageBody
{

    private int flag;// 1-fightAction 2-moveAction

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("flag");
    }

    public int getFlag()
    {
        return flag;
    }

    public void setFlag(int flag)
    {
        this.flag = flag;
    }
}
