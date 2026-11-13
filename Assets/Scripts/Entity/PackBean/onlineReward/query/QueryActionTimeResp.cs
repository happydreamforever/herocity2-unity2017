public class QueryActionTimeResp : MessageBody{
	private int walkedTime; // 已经过的时间;
	private int baseTime; // 基础时间;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("walkedTime");
		ps.add("baseTime");
	}

	public int getWalkedTime(){
		return walkedTime;
	}

	public void setWalkedTime(int walkedTime){
		this.walkedTime = walkedTime;
	}

	public int getBaseTime(){
		return baseTime;
	}

	public void setBaseTime(int baseTime){
		this.baseTime = baseTime;
	}

}