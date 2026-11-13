using UnityEngine;

public class RoleAutoChangeRequest : MessageBody
{
    private int fightId;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("fightId");
    }

    public int getFightId()
    {
        return fightId;
    }

    public void setFightId(int fightId)
    {
        this.fightId = fightId;
    }
}
