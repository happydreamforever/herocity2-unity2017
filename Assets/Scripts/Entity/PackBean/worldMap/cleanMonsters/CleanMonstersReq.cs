
/// <summary>
/// 扫荡请求消息体
/// </summary>
public class CleanMonstersReq : MessageBody{
	private int missionId; //关卡ID;
	private int count; //扫荡次数;
    private int actionValue; //所需行动值

	public override void setSequnce(ProtocolSequence ps){
		ps.add("missionId");
		ps.add("count");
        ps.add("actionValue");
	}

	public int getMissionId(){
		return missionId;
	}

	public void setMissionId(int missionId){
		this.missionId = missionId;
	}

	public int getCount(){
		return count;
	}

	public void setCount(int count){
		this.count = count;
	}

    public int getActionValue()
    {
        return actionValue;
    }

    public void setActionValue(int actionValue)
    {
        this.actionValue = actionValue;
    }
}