public class SuccessionGiftInfoResp : MessageBody{
	private int getGiftDay; // 当前礼包领取日;
	private int getFlag; // 0-当天礼包未领取 1-当天礼包领取;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("getGiftDay");
		ps.add("getFlag");
	}

	public int getGetGiftDay(){
		return getGiftDay;
	}

	public void setGetGiftDay(int getGiftDay){
		this.getGiftDay = getGiftDay;
	}

	public int getGetFlag(){
		return getFlag;
	}

	public void setGetFlag(int getFlag){
		this.getFlag = getFlag;
	}

}