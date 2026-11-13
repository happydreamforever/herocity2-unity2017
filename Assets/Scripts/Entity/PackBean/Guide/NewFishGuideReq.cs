public class NewFishGuideReq : MessageBody{
	private int step; //当前正在做的新手引导 
	private byte skipFlag; //1-跳过操作 0-正常操作 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("step");
		ps.add("skipFlag");
	}

	public int getStep(){
		return step;
	}

	public void setStep(int step){
		this.step = step;
	}

	public byte getSkipFlag(){
		return skipFlag;
	}

	public void setSkipFlag(byte skipFlag){
		this.skipFlag = skipFlag;
	}

}