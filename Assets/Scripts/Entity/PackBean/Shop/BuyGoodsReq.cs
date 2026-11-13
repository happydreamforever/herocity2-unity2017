public class BuyGoodsReq : MessageBody{
	private int no;//商城Id 非物品Id
    public override void setSequnce(ProtocolSequence ps)
    {
		ps.add("no");
	}

	public int getNo() {
		return no;
	}

	public void setNo(int no) {
		this.no = no;
	}
	

}
