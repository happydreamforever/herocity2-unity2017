using System.Collections;
using System.Collections.Generic;
public class OrePageInfoResp : MessageBody{
	private int count; 
	private ArrayList list; 
	private int pageSize; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("count");
		ps.addObjectArray("list","OreMsgObject","count");
		ps.add("pageSize");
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

	public int getPageSize(){
		return pageSize;
	}

	public void setPageSize(int pageSize){
		this.pageSize = pageSize;
	}

}