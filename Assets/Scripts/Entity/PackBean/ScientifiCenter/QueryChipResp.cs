// 0xA932
using System.Collections;
using System.Collections.Generic;

public class QueryChipResp : MessageBody
{
    private string chipList; //碎片列表 id-num;id2-num2 

	public override void setSequnce(ProtocolSequence ps)
    {
		ps.addString("chipList","flashCode");
	}

	public string GetChipList()
    {
		return chipList;
	}

	public void SetChipList(string chipList)
    {
		this.chipList = chipList;
	}

}