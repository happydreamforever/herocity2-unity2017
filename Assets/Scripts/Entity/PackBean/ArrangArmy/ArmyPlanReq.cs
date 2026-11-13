public class ArmyPlanReq : MessageBody{
	private string armyInfo; //部队信息;
	private int planType; //类型;

	public override void setSequnce(ProtocolSequence ps){
		ps.addString("armyInfo","flashCode");
		ps.add("planType");
	}

	public string getArmyInfo(){
		return armyInfo;
	}

	public void setArmyInfo(string armyInfo){
		this.armyInfo = armyInfo;
	}

	public int getPlanType(){
		return planType;
	}

	public void setPlanType(int planType){
		this.planType = planType;
	}

}