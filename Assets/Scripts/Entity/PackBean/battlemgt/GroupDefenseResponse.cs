using UnityEngine;
public class GroupDefenseResponse : MessageBody
{
    private byte groupId;
    private int defense;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("groupId");
        ps.add("defense");
    }

    public byte getGroupId()
    {
        return groupId;
    }

    public void setGroupId(byte groupId)
    {
        this.groupId = groupId;
    }

    public int getDefense()
    {
        return defense;
    }

    public void setDefense(int defense)
    {
        this.defense = defense;
    }

}