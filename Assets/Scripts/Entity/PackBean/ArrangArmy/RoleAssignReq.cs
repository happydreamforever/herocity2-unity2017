public class RoleAssignReq : MessageBody{
	private int heroId; //英雄编号;
	private string armyInfo; // index:no:num;;
	private int autoFlag; //自动补兵标志;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("heroId");
		ps.addString("armyInfo","flashCode");
		ps.add("autoFlag");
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

	public int getAutoFlag(){
		return autoFlag;
	}

	public void setAutoFlag(int autoFlag){
		this.autoFlag = autoFlag;
	}

}