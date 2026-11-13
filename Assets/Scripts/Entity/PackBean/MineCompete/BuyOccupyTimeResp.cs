public class BuyOccupyTimeResp : MessageBody{
	private int occupyTimes; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("occupyTimes");
	}

	public int getOccupyTimes(){
		return occupyTimes;
	}

	public void setOccupyTimes(int occupyTimes){
		this.occupyTimes = occupyTimes;
	}

}