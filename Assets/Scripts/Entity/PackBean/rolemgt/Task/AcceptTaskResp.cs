public class AcceptTaskResp : MessageBody{
	private int result; //返回结果;
    private int flag; // 1--接取任务 2--放弃任务;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("result");
        ps.add("flag");
	}

	public int getResult(){
		return result;
	}

	public void setResult(int result){
		this.result = result;
	}

    public int getFlag()
    {
        return flag;
    }

    public void setFlag(int flag)
    {
        this.flag = flag;
    }
}