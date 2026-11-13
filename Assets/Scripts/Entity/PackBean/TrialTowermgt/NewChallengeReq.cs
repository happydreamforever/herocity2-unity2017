public class NewChallengeReq : MessageBody
{
    private int customId;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("customId");
    }

    public int getCustomId()
    {
        return customId;
    }

    public void setCustomId(int customId)
    {
        this.customId = customId;
    }

}