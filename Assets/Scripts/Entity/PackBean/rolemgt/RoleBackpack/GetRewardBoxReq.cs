public class GetRewardBoxReq : MessageBody{
	private int boxId; //箱子的所在背包的index;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("boxId");
	}

	public int getBoxId(){
		return boxId;
	}

	public void setBoxId(int boxId){
		this.boxId = boxId;
	}

}