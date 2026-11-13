public class CompleteTaskResp : MessageBody{
	private int result; //请求结果;
    private int missionId;
	public override void setSequnce(ProtocolSequence ps){
		ps.add("result");
        ps.add("missionId");
	}

	public int getResult(){
		return result;
	}

	public void setResult(int result){
		this.result = result;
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