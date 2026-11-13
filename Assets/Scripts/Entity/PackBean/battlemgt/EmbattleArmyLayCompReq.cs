using UnityEngine;
using System.Collections;

public class EmbattleArmyLayCompReq : MessageBody
{
    private string majorArmy;//主力部队(id:num:index)
    private string defenseArmy;//守城部队(id:num:index)
    private string innerArmy;//内政部队(id:num:index)
    private int autoFlag;//自动补兵标志
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("majorArmy", "flashCode");
        ps.addString("defenseArmy", "flashCode");
        ps.addString("innerArmy", "flashCode");
        ps.add("autoFlag");
    }
    public int getAutoFlag()
    {
        return this.autoFlag;
    }
    public void setAutoFlag(int autoFlag)
    {
        this.autoFlag = autoFlag;
    }
    public string getMajorArmy()
    {
        return majorArmy;
    }
    public void setMajorArmy(string majorArmy)
    {
        this.majorArmy = majorArmy;
    }

    public string getDefenseArmy()
    {
        return defenseArmy;
    }
    public void setDefenseArmy(string defenseArmy)
    {
        this.defenseArmy = defenseArmy;
    }

    public string getInnerArmy()
    {
        return innerArmy;
    }
    public void setInnerArmy(string innerArmy)
    {
        this.innerArmy = innerArmy;
    }
}
