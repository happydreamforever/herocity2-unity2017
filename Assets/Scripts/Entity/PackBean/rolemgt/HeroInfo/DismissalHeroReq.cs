public class DismissalHeroReq : MessageBody
{
    private int heroId;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("heroId");
    }

    public int getHeroId()
    {
        return heroId;
    }

    public void setHeroId(int heroId)
    {
        this.heroId = heroId;
    }

}