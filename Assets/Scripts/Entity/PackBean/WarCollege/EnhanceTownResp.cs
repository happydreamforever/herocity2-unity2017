// 0xC004
public class EnhanceTownResp : MessageBody{
	private int no; //强化后no

	public override void setSequnce(ProtocolSequence ps){
		ps.add("no");
	}

	public int getNo(){
		return no;
	}

	public void setNo(int no){
		this.no = no;
	}

}