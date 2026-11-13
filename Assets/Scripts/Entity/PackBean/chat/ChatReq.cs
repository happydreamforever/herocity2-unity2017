
/// <summary>
/// 聊天请求Request
/// </summary>
public class ChatReq : MessageBody {

	private int msgType;
	private int sendRoleId;
	private string sendRoleName;
	private int recRoleId;
	private string recRoleName;
	private string msgContent;
	private string vendorId = "-1";

	public override void setSequnce(ProtocolSequence ps) {
		ps.add("msgType");
		ps.add("sendRoleId");
		ps.addString("sendRoleName", "flashCode");
		ps.add("recRoleId");
		ps.addString("recRoleName", "flashCode");
		ps.addString("msgContent", "flashCode");
		ps.addString("vendorId", "flashCode");
	}

	public int getMsgType() {
		return msgType;
	}

	public void setMsgType(int msgType) {
		this.msgType = msgType;
	}

	public int getSendRoleId() {
		return sendRoleId;
	}

	public void setSendRoleId(int sendRoleId) {
		this.sendRoleId = sendRoleId;
	}

	public string getSendRoleName() {
		return sendRoleName;
	}

	public void setSendRoleName(string sendRoleName) {
		this.sendRoleName = sendRoleName;
	}

	public int getRecRoleId() {
		return recRoleId;
	}

	public void setRecRoleId(int recRoleId) {
		this.recRoleId = recRoleId;
	}

	public string getRecRoleName() {
		return recRoleName;
	}

	public void setRecRoleName(string recRoleName) {
		this.recRoleName = recRoleName;
	}

	public string getMsgContent() {
		return msgContent;
	}

	public void setMsgContent(string msgContent) {
		this.msgContent = msgContent;
	}

	public string getVendorId() {
		return vendorId;
	}

	public void setVendorId(string vendorId) {
		this.vendorId = vendorId;
	}
}
