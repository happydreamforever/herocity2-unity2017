using UnityEngine;
using System.Collections;

public class QueryUpgradeCostReq : MessageBody 
{
	private int skillId;
    public override void setSequnce(ProtocolSequence ps)
    {
		ps.add("skillId");
	}

	public int getSkillId()
    {
		return skillId;
	}

	public void setSkillId(int skillId) 
    {
		this.skillId = skillId;
	}
}