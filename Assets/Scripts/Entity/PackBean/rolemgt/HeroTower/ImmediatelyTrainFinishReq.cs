public class ImmediatelyTrainFinishReq : MessageBody{
    private int heroId;
    private int altar;
	public override void setSequnce(ProtocolSequence ps){
        ps.add("heroId");
        ps.add("altar");
	}

    public int getAltar()
    {
        return altar;
    }

    public void setAltar(int altar)
    {
        this.altar = altar;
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
