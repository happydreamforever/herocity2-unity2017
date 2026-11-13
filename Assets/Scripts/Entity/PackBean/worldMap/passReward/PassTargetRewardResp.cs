using UnityEngine;
using System.Collections;

public class PassTargetRewardResp :  MessageBody{
	private string reward; // itemId:itemNum;itemId:itemNum;
    private int missionId; // 当前missionId

	public override void setSequnce(ProtocolSequence ps){
		ps.addString("reward","flashCode");
        ps.add("missionId");
	}


	public string getReward(){
		return reward;
	}

	public void setReward(string reward){
		this.reward = reward;
	}

    public int getMissionId()
    {
        return missionId;
    }

    public void setMissionId(int missionId)
    {
        this.missionId = missionId;
    }
}
