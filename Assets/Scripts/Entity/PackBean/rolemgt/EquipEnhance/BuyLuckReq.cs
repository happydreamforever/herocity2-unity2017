public class BuyLuckReq : MessageBody{
	private int luckId; //幸运符的id;
	private int num; //幸运符的数量;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("luckId");
		ps.add("num");
	}

	public int getLuckId(){
		return luckId;
	}

	public void setLuckId(int luckId){
		this.luckId = luckId;
	}

	public int getNum(){
		return num;
	}

	public void setNum(int num){
		this.num = num;
	}

}