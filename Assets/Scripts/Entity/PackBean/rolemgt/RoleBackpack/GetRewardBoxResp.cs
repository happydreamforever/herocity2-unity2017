public class GetRewardBoxResp : MessageBody{
	private string items; //itemId:num;itemId:num;

	public override void setSequnce(ProtocolSequence ps){
		ps.addString("items","flashCode");
	}

	public string getItems(){
		return items;
	}

	public void setItems(string items){
		this.items = items;
	}

}