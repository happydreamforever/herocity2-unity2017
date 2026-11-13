
public class CreateRoleResp : MessageBody {
	private int result;
	private string loginFlag;
	private int roleId;

    public override void setSequnce(ProtocolSequence ps)
    {
		ps.add("result");
		ps.addString("loginFlag", "flashCode");
		ps.add("roleId");
	}

	public int getResult() {
		return result;
	}

	public void setResult(int result) {
		this.result = result;
	}

    public string getLoginFlag()
    {
		return loginFlag;
	}

    public void setLoginFlag(string loginFlag)
    {
		this.loginFlag = loginFlag;
	}

	public int getRoleId() {
		return roleId;
	}

	public void setRoleId(int roleId) {
		this.roleId = roleId;
	}

	
}
