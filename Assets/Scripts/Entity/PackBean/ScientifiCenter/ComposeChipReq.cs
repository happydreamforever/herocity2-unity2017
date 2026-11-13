// 0xA933
public class ComposeChipReq : MessageBody{
	private int chipId ; 
	private int composeNum; //合成数量 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("chipId");
		ps.add("composeNum");
	}

	public int getChipId (){
		return chipId ;
	}

	public void setChipId (int chipId ){
		this.chipId  = chipId ;
	}

	public int getComposeNum(){
		return composeNum;
	}

	public void setComposeNum(int composeNum){
		this.composeNum = composeNum;
	}

}