
public class ShiftSeceneReq : MessageBody {

    private int missionId;//地图id

	public override void setSequnce(ProtocolSequence ps) {
        ps.add("missionId");
	}

    public int getMissionId()
    {
        return missionId;
    }

    public void setMissionId(int missionId)
    {
        this.missionId = missionId;
    }

}
