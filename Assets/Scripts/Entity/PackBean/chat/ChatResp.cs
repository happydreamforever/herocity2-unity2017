
/// <summary>
/// 聊天响应Response
/// </summary>
public class ChatResp : MessageBody {

	private int result;
	private int msgType;
	private int sendRoleId;
	private string sendRoleName;
	private int recRoleId;
	private string recRoleName;
	private string msgContent;
	private long sendTime;

	public override void setSequnce(ProtocolSequence ps) {
		ps.add("result");
		ps.add("msgType");
		ps.add("sendRoleId");
		ps.addString("sendRoleName", "flashCode");
		ps.add("recRoleId");
		ps.addString("recRoleName", "flashCode");
		ps.addString("msgContent", "flashCode");
		ps.add("sendTime");
	}

	public int getResult() {
		return result;
	}

	public void setResult(int result) {
		this.result = result;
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

	public long getSendTime() {
		return sendTime;
	}

	public void setSendTime(long sendTime) {
		this.sendTime = sendTime;
	}

}
