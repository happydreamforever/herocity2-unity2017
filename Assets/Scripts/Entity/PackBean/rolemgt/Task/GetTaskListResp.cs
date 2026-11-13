using System.Collections;
using System.Collections.Generic;
public class GetTaskListResp : MessageBody
{
	private int result; //查询结果;
	private int count; //长度;
	private ArrayList list; //任务信息;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("result");
		ps.add("count");
		ps.addObjectArray("list","TaskInfo","count");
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