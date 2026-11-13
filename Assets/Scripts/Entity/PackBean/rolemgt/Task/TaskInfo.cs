public class TaskInfo : MessageBody{
    //private int roleId; //角色ID;
	private int taskNo; //任务编号;
	private byte status; //0-未接取 1-已接取 2-已完成;
	private int targetNum; //目标进度;

	public override void setSequnce(ProtocolSequence ps){
        //ps.add("roleId");
		ps.add("taskNo");
		ps.add("status");
		ps.add("targetNum");
	}

    //public int getRoleId(){
    //    return roleId;
    //}

    //public void setRoleId(int roleId){
    //    this.roleId = roleId;
    //}

	public int getTaskNo(){
		return taskNo;
	}

	public void setTaskNo(int taskNo){
		this.taskNo = taskNo;
	}

	public byte getStatus(){
		return status;
	}

	public void setStatus(byte status){
		this.status = status;
	}

	public int getTargetNum(){
		return targetNum;
	}

	public void setTargetNum(int targetNum){
		this.targetNum = targetNum;
	}

}