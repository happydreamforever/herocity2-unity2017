public class APPVerifyResp : MessageBody{
	private int result; //成功 失败 
    private string resultMessage;
	public override void setSequnce(ProtocolSequence ps){
		ps.add("result");
        ps.addString("resultMessage", "flashCode");
	}

	public int getResult(){
		return result;
	}

	public void setResult(int result){
		this.result = result;
	}

    public string getResultMessage()
    {
        return resultMessage;
    }

    public void setResultMessage(string resultMessage)
    {
        this.resultMessage = resultMessage;
    }

}