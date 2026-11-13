public class EnterSceneRequest : MessageBody
{
    private int fightId; // 战斗Id;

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