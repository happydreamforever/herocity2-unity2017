using UnityEngine;
using System.Collections;

public class SpreadGiftSetFlagReq : MessageBody
{
    private int selfSpreadFlag;//0-未满足领取条件，1-可领取，2-已领取
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("selfSpreadFlag");
    }

    public int getSelfSpreadFlag()
    {
        return selfSpreadFlag;
    }

    public void setSelfSpreadFlag(int selfSpreadFlag)
    {
        this.selfSpreadFlag = selfSpreadFlag;
    }
}
