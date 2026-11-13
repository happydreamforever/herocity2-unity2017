public class APPVerifyReq : MessageBody{
	private string jsonDate; // app凭证 
	private string pid; // 产品ID 
	private int price; // 总价 
	private int amount; // 数量 

	public override void setSequnce(ProtocolSequence ps){
		ps.addString("jsonDate","flashCode");
		ps.addString("pid","flashCode");
		ps.add("price");
		ps.add("amount");
	}

	public string getJsonDate(){
		return jsonDate;
	}

	public void setJsonDate(string jsonDate){
		this.jsonDate = jsonDate;
	}

	public string getPid(){
		return pid;
	}

	public void setPid(string pid){
		this.pid = pid;
	}

	public int getPrice(){
		return price;
	}

	public void setPrice(int price){
		this.price = price;
	}

	public int getAmount(){
		return amount;
	}

	public void setAmount(int amount){
		this.amount = amount;
	}

}