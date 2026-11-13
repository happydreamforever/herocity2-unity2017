using UnityEngine;
using System.Collections;

public class MonsterInvadeBody : MessageBody
{
    private int no;
    private string coordinate; // x,y

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("no");
        ps.addString("coordinate", "flashCode");
    }
    public int getNo()
    {
        return no;
    }

    public void setNo(int no)
    {
        this.no = no;
    }

    public string getCoordinate()
    {
        return coordinate;
    }

    public void setCoordinate(string coordinate)
    {
        this.coordinate = coordinate;
    }
}
