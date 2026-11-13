public class AssignArmyInfo : MessageBody{
	private int heroId; //英雄ID;
	private int status; //部队状态;
	private string armyInfo; //部队信息;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("heroId");
		ps.add("status");
		ps.addString("armyInfo","flashCode");
	}

	public int getHeroId(){
		return heroId;
	}

	public void setHeroId(int heroId){
		this.heroId = heroId;
	}

	public int getStatus(){
		return status;
	}

	public void setStatus(int status){
		this.status = status;
	}

	public string getArmyInfo(){
		return armyInfo;
	}

	public void setArmyInfo(string armyInfo){
		this.armyInfo = armyInfo;
	}

}