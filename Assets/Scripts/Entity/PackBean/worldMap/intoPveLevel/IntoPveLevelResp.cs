public class IntoPveLevelResp : MessageBody{
	private int missionId; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("missionId");
	}

	public int getMissionId(){
		return missionId;
	}

	public void setMissionId(int missionId){
		this.missionId = missionId;
	}

}