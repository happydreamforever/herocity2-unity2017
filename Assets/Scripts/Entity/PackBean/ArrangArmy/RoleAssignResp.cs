using System.Collections;
using System.Collections.Generic;
public class RoleAssignResp : MessageBody{
	private int result; 
	private int count; 
	private ArrayList list; //所有配置部队信息;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("result");
		ps.add("count");
		ps.addObjectArray("list","AssignArmyInfo","count");
	}

	public int getResult(){
		return result;
	}

	public void setResult(int result){
		this.result = result;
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