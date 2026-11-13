// 0xC003
public class EnhanceTownReq : MessageBody{
	private int no ; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("no");
	}

	public int getNo (){
		return no ;
	}

	public void setNo (int no ){
		this.no  = no ;
	}

}