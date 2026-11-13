using UnityEngine;
using System.Collections;

public class QueryUpgradeCostResp : MessageBody {
private int costNum;

	 public override void setSequnce(ProtocolSequence ps){
		ps.add("costNum");
	}

	public int getCostNum() {
		return costNum;
	}

	public void setCostNum(int costNum) {
		this.costNum = costNum;
	}
}