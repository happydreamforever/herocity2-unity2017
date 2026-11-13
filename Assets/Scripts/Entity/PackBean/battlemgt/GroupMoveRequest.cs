using UnityEngine;
public class GroupMoveRequest : MessageBody
{
    private int fightId;
    private int endX;
    private int endY;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("fightId");
        ps.add("endX");
        ps.add("endY");
    }

    public int getFightId()
    {
        return fightId;
    }

    public void setFightId(int fightId)
    {
        this.fightId = fightId;
    }

    public int getEndX()
    {
        return endX;
    }

    public void setEndX(int endX)
    {
        this.endX = endX;
    }

    public int getEndY()
    {
        return endY;
    }

    public void setEndY(int endY)
    {
        this.endY = endY;
    }

}