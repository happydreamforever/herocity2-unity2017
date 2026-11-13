using UnityEngine;
using System.Collections;

public class AutoArmyReq : MessageBody
{
    private string majorReq;//id:index
    private string defenseReq;//id:index
    private string innerReq;//id:index

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("majorReq", "flashCode");
        ps.addString("defenseReq", "flashCode");
        ps.addString("innerReq", "flashCode");
    }

    public string getMajorReq()
    {
        return this.majorReq;
    }
    public void setMajorReq(string majorReq)
    {
        this.majorReq = majorReq;
    }

    public string getDefenseReq()
    {
        return this.defenseReq;
    }
    public void setDefenseReq(string defenseReq)
    {
        this.defenseReq = defenseReq;
    }

    public string getInnerReq()
    {
        return this.innerReq;
    }
    public void setInnerReq(string innerReq)
    {
        this.innerReq = innerReq;
    }
}
