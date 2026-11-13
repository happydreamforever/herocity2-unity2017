public class AcceptTaskReq : MessageBody{
	private int taskNo; // 任务编号;
	private int flag; // 1--接取任务 2--放弃任务;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("taskNo");
		ps.add("flag");
	}

	public int getTaskNo(){
		return taskNo;
	}

	public void setTaskNo(int taskNo){
		this.taskNo = taskNo;
	}

	public int getFlag(){
		return flag;
	}

	public void setFlag(int flag){
		this.flag = flag;
	}

}