
public class RoleVerifyResp : MessageBody
{


	private int result;
	private string account;
	private int serverId;
    private string validate;


	public int getResult() {
		return result;
	}

	public void setResult(int result) {
		this.result = result;
	}

	public string getAccount() {
		return account;
	}

	public void setAccount(string account) {
		this.account = account;
	}
	
	public int getServerId() {
		return serverId;
	}

	public void setServerId(int serverId) {
		this.serverId = serverId;
	}

    public string getValidate()
    {
        return validate;
    }

    public void setValidate(string validate)
    {
        this.validate = validate;
    }

	public override void setSequnce(ProtocolSequence ps) {
	 
		ps.add("result");
		ps.addString("account", "flashCode");
		ps.add("serverId");
        ps.addString("validate", "flashCode");
	}

}
