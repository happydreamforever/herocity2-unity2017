// 0xA941
public class VipCardReq : MessageBody{
    private int itemId; 
	private int index; //使用道具所在背包的位置index 

	public override void setSequnce(ProtocolSequence ps){
        //ps.add("itemId");
		ps.add("index");
	}

	public int getItemId (){
		return itemId ;
	}

	public void setItemId (int itemId ){
		this.itemId  = itemId ;
	}

	public int getIndex(){
		return index;
	}

	public void setIndex(int index){
		this.index = index;
	}

}