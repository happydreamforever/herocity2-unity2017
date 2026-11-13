public class InheritHeroReq : MessageBody{
    private int superHeroId;//付出经验的英雄
    private int subHeroId;//获得经验的英雄
    private int flag; //0-普通传承，1-完美传承
	public override void setSequnce(ProtocolSequence ps){
        ps.add("superHeroId");
        ps.add("subHeroId");
        ps.add("flag");
	}

    public int getSuperHeroId()
    {
        return superHeroId;
    }

    public void setSuperHeroId(int superHeroId)
    {
        this.superHeroId = superHeroId;
    }

    public int getSubHeroId()
    {
        return subHeroId;
    }

    public void setSubHeroId(int subHeroId)
    {
        this.subHeroId = subHeroId;
    }

    public int getFlag()
    {
        return flag;
    }

    public void setFlag(int flag)
    {
        this.flag = flag;
    }
}
