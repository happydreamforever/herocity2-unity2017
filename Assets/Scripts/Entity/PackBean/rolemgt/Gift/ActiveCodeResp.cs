// 0xA552
public class ActiveCodeResp : MessageBody{
	private int result; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("result");
	}

	public int getResult(){
		return result;
	}

	public void setResult(int result){
		this.result = result;
	}

}