using UnityEngine;
public class GroupAttackRequest : MessageBody
{
    private int fightId;
    private byte groupId;
    private int endX;
    private int endY;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("fightId");
        ps.add("groupId");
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

    public byte getGroupId()
    {
        return groupId;
    }

    public void setGroupId(byte groupId)
    {
        this.groupId = groupId;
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