// 0xA551
public class ActiveCodeReq : MessageBody{
	private string activeCode; //激活码 

	public override void setSequnce(ProtocolSequence ps){
		ps.addString("activeCode","flashCode");
	}

	public string getActiveCode(){
		return activeCode;
	}

	public void setActiveCode(string activeCode){
		this.activeCode = activeCode;
	}

}