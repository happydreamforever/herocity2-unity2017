
/// <summary>
/// 扫荡响应消息体
/// </summary>
public class CleanMonstersResp : MessageBody{

	private int missionId; //关卡ID;
	private int count; //已扫荡的次数;
	private int actionValue; //行动值;
	private string items; // id:num; ":"分隔Id与数量;
    private string exp;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("missionId");
		ps.add("count");
		ps.add("actionValue");
		ps.addString("items","flashCode");
        ps.addString("exp", "flashCode");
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

	public int getActionValue(){
		return actionValue;
	}

	public void setActionValue(int actionValue){
		this.actionValue = actionValue;
	}

	public string getItems(){
		return items;
	}

	public void setItems(string items){
		this.items = items;
	}

    public string getExp()
    {
        return exp;
    }

    public void setExp(string exp)
    {
        this.exp = exp;
    }
}