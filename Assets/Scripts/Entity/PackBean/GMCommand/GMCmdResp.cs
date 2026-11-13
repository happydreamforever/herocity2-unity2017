public class GMCmdResp : MessageBody{
	private int result; 
	private string cmd; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("result");
		ps.addString("cmd","flashCode");
	}

	public int getResult(){
		return result;
	}

	public void setResult(int result){
		this.result = result;
	}

	public string getCmd(){
		return cmd;
	}

	public void setCmd(string cmd){
		this.cmd = cmd;
	}

}