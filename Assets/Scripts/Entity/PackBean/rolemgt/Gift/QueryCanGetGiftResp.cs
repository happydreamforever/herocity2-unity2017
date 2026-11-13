// 0xA311
public class QueryCanGetGiftResp : MessageBody{
	private string got; //已领取 
	private string can; //可领取 
	private string unreach; //不可领取 

	public override void setSequnce(ProtocolSequence ps){
		ps.addString("got","flashCode");
		ps.addString("can","flashCode");
		ps.addString("unreach","flashCode");
	}

	public string getGot(){
		return got;
	}

	public void setGot(string got){
		this.got = got;
	}

	public string getCan(){
		return can;
	}

	public void setCan (string can){
		this.can  = can;
	}

	public string getUnreach(){
		return unreach;
	}

	public void setUnreach(string unreach){
		this.unreach = unreach;
	}

}