public class StartFightReq : MessageBody{
	private int targetId; // 目标Id(战斗目标-NPC战斗为战斗号) 
	private int heroId; // 英雄Id 
	private int fighttype; // 战斗类型 参照GameValue类中的战斗类型 
	private int startType; //0-普通战斗 1-快速战斗 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("targetId");
		ps.add("heroId");
		ps.add("fighttype");
		ps.add("startType");
	}

	public int getTargetId(){
		return targetId;
	}

	public void setTargetId(int targetId){
		this.targetId = targetId;
	}

	public int getHeroId(){
		return heroId;
	}

	public void setHeroId(int heroId){
		this.heroId = heroId;
	}

	public int getFightType(){
		return fighttype;
	}

	public void setFightType(int fighttype){
		this.fighttype = fighttype;
	}

	public int getStartType(){
		return startType;
	}

	public void setStartType(int startType){
		this.startType = startType;
	}

}