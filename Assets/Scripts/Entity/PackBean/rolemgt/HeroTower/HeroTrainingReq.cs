public class HeroTrainingReq : MessageBody{
    private int heroId;
	public override void setSequnce(ProtocolSequence ps){
        ps.add("heroId");
	}

    public void setHeroId(int heroId)
    {
        this.heroId = heroId;
    }

    public int getHeroId()
    {
        return heroId;
    }
}
