using System.Collections;
using System.Collections.Generic;
public class EnhanceItemListResp : MessageBody{
	private int count; 
	private ArrayList list; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("count");
		ps.addObjectArray("list","EnhanceItemInfo","count");
	}

	public int getCount(){
		return count;
	}

	public void setCount(int count){
		this.count = count;
	}

	public ArrayList getList(){
		return  list;
	}

	public void setList(ArrayList list){
		this.list = list;
	}

}