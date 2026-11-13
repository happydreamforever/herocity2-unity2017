using UnityEngine;
using System.Collections;

public class BuyMFPointResp : MessageBody
{
    private int flag;// 1-fightAction 2-moveAction
    private int action;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("flag");
        ps.add("action");
    }

    public int getFlag()
    {
        return flag;
    }

    public void setFlag(int flag)
    {
        this.flag = flag;
    }

    public int getAction()
    {
        return action;
    }

    public void setAction(int action)
    {
        this.action = action;
    }
}
