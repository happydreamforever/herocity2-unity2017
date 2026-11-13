// 0xC002
public class QueryEnhanceResp : MessageBody{
	private string queryResult; //查询结果  格式：3100;3101; 

	public override void setSequnce(ProtocolSequence ps){
		ps.addString("queryResult","flashCode");
	}

	public string getQueryResult(){
		return queryResult;
	}

	public void setQueryResult(string queryResult){
		this.queryResult = queryResult;
	}

}