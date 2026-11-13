public class BuyGoodsResp : MessageBody{
	private int no;
	private int count;//当日购买次数

	public override void setSequnce(ProtocolSequence ps){
		ps.add("no");
		ps.add("count");
	}
	public int getNo() {
		return no;
	}
	public void setNo(int no) {
		this.no = no;
	}
	public int getCount() {
		return count;
	}
	public void setCount(int count) {
		this.count = count;
	}

}
