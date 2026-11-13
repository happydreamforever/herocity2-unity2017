public class PveTalkResp : MessageBody{
	private int pveTalk; //剧情编号 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("pveTalk");
	}

	public int getPveTalk(){
		return pveTalk;
	}

	public void setPveTalk(int pveTalk){
		this.pveTalk = pveTalk;
	}
}