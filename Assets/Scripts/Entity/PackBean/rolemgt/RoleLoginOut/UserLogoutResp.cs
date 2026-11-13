/// <summary>
/// 退出登录消息体(响应)
/// </summary>
public class UserLogoutResp : MessageBody {
	private int result;
	private int roleId;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
        ps.add("roleId");
    }

	public int getRoleId() {
		return roleId;
	}

	public void setRoleId(int roleId) {
		this.roleId = roleId;
	}

	public int getResult() {
		return result;
	}

	public void setResult(int result) {
		this.result = result;
	}

}
