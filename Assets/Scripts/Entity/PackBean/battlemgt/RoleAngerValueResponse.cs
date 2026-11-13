using UnityEngine;
public class RoleAngerValueResponse : MessageBody
{
    private int angerValue;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("angerValue");
    }

    public int getAngerValue()
    {
        return angerValue;
    }

    public void setAngerValue(int angerValue)
    {
        this.angerValue = angerValue;
    }

}