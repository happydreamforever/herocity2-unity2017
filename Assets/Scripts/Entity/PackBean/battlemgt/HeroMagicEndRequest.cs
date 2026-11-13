// 0XB081
public class HeroMagicEndRequest : MessageBody
{
    private int fightId; //战斗ID 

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