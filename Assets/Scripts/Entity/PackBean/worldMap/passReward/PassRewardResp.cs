public class PassRewardResp : MessageBody{
	private int flag; // 0第一次以后的次数1:第一次;
	private int missionId; 
	private string reward; // itemId:itemNum;itemId:itemNum;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("flag");
		ps.add("missionId");
		ps.addString("reward","flashCode");
	}

	public int getFlag(){
		return flag;
	}

	public void setFlag(int flag){
		this.flag = flag;
	}

	public int getMissionId(){
		return missionId;
	}

	public void setMissionId(int missionId){
		this.missionId = missionId;
	}

	public string getReward(){
		return reward;
	}

	public void setReward(string reward){
		this.reward = reward;
	}

}