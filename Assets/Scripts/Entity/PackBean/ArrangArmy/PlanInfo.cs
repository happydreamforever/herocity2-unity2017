public class PlanInfo : MessageBody{
	private int planType; //方案类型;
	private string planInfo; //部队信息;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("planType");
		ps.addString("planInfo","flashCode");
	}

	public int getPlanType(){
		return planType;
	}

	public void setPlanType(int planType){
		this.planType = planType;
	}

	public string getPlanInfo(){
		return planInfo;
	}

	public void setPlanInfo(string planInfo){
		this.planInfo = planInfo;
	}

}