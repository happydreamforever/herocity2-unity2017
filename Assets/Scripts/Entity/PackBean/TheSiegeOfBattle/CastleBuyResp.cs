// 0xA554
public class CastleBuyResp : MessageBody{
	private int result; 
	private int price; //下次购买价格 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("result");
		ps.add("price");
	}

	public int getResult(){
		return result;
	}

	public void setResult(int result){
		this.result = result;
	}

	public int getPrice(){
		return price;
	}

	public void setPrice(int price){
		this.price = price;
	}

}