public class ArmyJoinReq : MessageBody{
	private int missionId; 
	private int eventId; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("missionId");
		ps.add("eventId");
	}

	public int getMissionId(){
		return missionId;
	}

	public void setMissionId(int missionId){
		this.missionId = missionId;
	}

	public int getEventId(){
		return eventId;
	}

	public void setEventId(int eventId){
		this.eventId = eventId;
	}

}