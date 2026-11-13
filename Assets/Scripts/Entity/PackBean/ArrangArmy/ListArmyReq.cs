public class ListArmyReq : MessageBody{
	private int heroId; //英雄ID;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("heroId");
	}

	public int getHeroId(){
		return heroId;
	}

	public void setHeroId(int heroId){
		this.heroId = heroId;
	}

}