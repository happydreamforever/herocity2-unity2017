public class FightCountResponse : MessageBody
{
    private int round; //回合;
    private string buffer; //buffer类伤害技能;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("round");
        ps.addString("buffer", "flashCode");
    }

    public int getRound()
    {
        return round;
    }

    public void setRound(int round)
    {
        this.round = round;
    }

    public string getBuffer()
    {
        return buffer;
    }

    public void setBuffer(string buffer)
    {
        this.buffer = buffer;
    }

}