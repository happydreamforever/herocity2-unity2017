using UnityEngine;
public class RoleAutoChangeResponse : MessageBody
{
    private int fightType;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("fightType");
    }

    public int getFightType()
    {
        return fightType;
    }

    public void setFightType(int fightType)
    {
        this.fightType = fightType;
    }
}