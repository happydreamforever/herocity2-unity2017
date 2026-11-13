public class RoleVerifyReq:MessageBody
{
	
	private int IP;
	private string account;
	private string md5Pass;
	private int verifyType;
	private string extendPass;
	private string validate;
	private int clientType;
	private string Reserved;

	public  RoleVerifyReq()
	{
		
	}
	
	public override void setSequnce(ProtocolSequence ps) 
	{
		ps.add("IP");
		ps.addString("account", "flashCode");
		ps.addString("md5Pass", "flashCode");
		ps.add("verifyType");
		ps.addString("extendPass", "flashCode");
		ps.addString("validate", "flashCode");		
		ps.add("clientType");		
		ps.addString("Reserved", "flashCode");
	}
		
 
	public int getIP() {
		return IP;
	}
	public void setIP(int ip) {
		this.IP = ip;
	}

	public string getAccount() {
		return account;
	}

	public void setAccount(string account) {
		this.account = account;
	}

	public string getMd5Pass() {
		return md5Pass;
	}

	public void setMd5Pass(string md5Pass) {
		this.md5Pass = md5Pass;
	}

	public int getVerifyType() {
		return verifyType;
	}

	public void setVerifyType(int verifyType) {
		this.verifyType = verifyType;
	}

	public string getExtendPass() {
		return extendPass;
	}

	public void setExtendPass(string extendPass) {
		this.extendPass = extendPass;
	}

	public string getValidate() {
		return validate;
	}

	public void setValidate(string validate) {
		this.validate = validate;
	}

	public int getClientType() {
		return clientType;
	}

	public void setClientType(int clientType) {
		this.clientType = clientType;
	}

	public string getReserved() {
		return Reserved;
	}

	public void setReserved(string reserved) {
		Reserved = reserved;
	}
	
	
	
	
}