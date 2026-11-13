public class CompleteTaskReq : MessageBody{
	private int taskNo; //任务编号;
	private int packageStatus; //背包状态 0--关闭 1--打开;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("taskNo");
		ps.add("packageStatus");
	}

	public int getTaskNo(){
		return taskNo;
	}

	public void setTaskNo(int taskNo){
		this.taskNo = taskNo;
	}

	public int getPackageStatus(){
		return packageStatus;
	}

	public void setPackageStatus(int packageStatus){
		this.packageStatus = packageStatus;
	}

}