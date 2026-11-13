public class GMCmdReq : MessageBody{
	private string cmd; 

	public override void setSequnce(ProtocolSequence ps){
		ps.addString("cmd","flashCode");
	}

	public string getCmd(){
		return cmd;
	}

	public void setCmd(string cmd){
		this.cmd = cmd;
	}

}