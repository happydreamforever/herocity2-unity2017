// 0xA312
public class GetTitleGiftReq : MessageBody{
	private int titleGift; // 获取多少级的礼包 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("titleGift");
	}

	public int getTitleGift(){
		return titleGift;
	}

	public void setTitleGift(int titleGift){
		this.titleGift = titleGift;
	}

}