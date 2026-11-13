public class FastAssignReq : MessageBody{
	private int heroId; //英雄ID;
	private string armyInfo; //部队信息;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("heroId");
		ps.addString("armyInfo","flashCode");
	}

	public int getHeroId(){
		return heroId;
	}

	public void setHeroId(int heroId){
		this.heroId = heroId;
	}

	public string getArmyInfo(){
		return armyInfo;
	}

	public void setArmyInfo(string armyInfo){
		this.armyInfo = armyInfo;
	}

}