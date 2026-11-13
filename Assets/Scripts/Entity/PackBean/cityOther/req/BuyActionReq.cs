using UnityEngine;
using System.Collections;

public class BuyActionReq : MessageBody
{
    private int buyTimes;//购买的次数
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("buyTimes");
    }
    public int getBuyTimes()
    { return this.buyTimes; }
    public void setBuyTimes(int buyTimes)
    { this.buyTimes = buyTimes; }
}
