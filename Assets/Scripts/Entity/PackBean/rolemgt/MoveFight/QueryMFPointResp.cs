using UnityEngine;
using System.Collections;

public class QueryMFPointResp : MessageBody
{
    private string action;//fightAction:moveAction
    private int flag;//1-无， 0-可领取战斗勋章定时奖励，界面改成闪动
    private int fightValueResumeElapseTime;//战斗勋章单次回复逝去时间
    public override void setSequnce(ProtocolSequence ps)
    {
		ps.addString("action", "flashCode");
        ps.add("flag");
        ps.add("fightValueResumeElapseTime");
	}

	public string getAction() {
		return action;
	}

	public void setAction(string action) {
		this.action = action;
	}

    public int getFlag()
    {
        return flag;
    }

    public void setFlag(int flag)
    {
        this.flag = flag;
    }

    public int getFightValueResumeElapseTime()
    {
        return fightValueResumeElapseTime;
    }

    public void setFightValueResumeElapseTime(int fightValueResumeElapseTime)
    {
        this.fightValueResumeElapseTime = fightValueResumeElapseTime;
    }
}
