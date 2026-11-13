using UnityEngine;
using System.Collections;

public class GiveArmyResp : MessageBody
{
    private int no; //

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("no");
    }

    public int getNo()
    {
        return no;
    }

    public void setNo(int no)
    {
        this.no = no;
    }
}
