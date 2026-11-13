public class GetGiftReq : MessageBody{
	private int getGiftDay; // 获取第几天的礼包;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("getGiftDay");
	}

	public int getGetGiftDay(){
		return getGiftDay;
	}

	public void setGetGiftDay(int getGiftDay){
		this.getGiftDay = getGiftDay;
	}

}