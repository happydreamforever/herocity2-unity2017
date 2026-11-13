using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class EmbattleArmyLayResponse : MessageBody
{
    private string majorArmys;//主力部队信息
    private string defenseArmys;//守城部队信息
    private string innerArmys;//内政部队信息
    private string armys;//未配置的部队信息
    private string heros;//未配置的英雄信息
    private int maxChargeArmy;//最大统御士兵数量
    private int autoFlag;//自动补兵标志
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("majorArmys", "flashCode");
        ps.addString("defenseArmys", "flashCode");
        ps.addString("innerArmys", "flashCode");
        ps.addString("armys", "flashCode");
        ps.addString("heros", "flashCode");
        ps.add("maxChargeArmy");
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
    public void setMajorArmys(string majorArmys)
    {
        this.majorArmys = majorArmys;
    }
    public string getMajorArmys()
    {
        return this.majorArmys;
    }
    public void setDefenseArmys(string defenseArmys)
    {
        this.defenseArmys = defenseArmys;
    }
    public string getDefenseArmys()
    {
        return this.defenseArmys;
    }
    public void setInnerArmys(string innerArmys)
    {
        this.innerArmys = innerArmys;
    }
    public string getInnerArmys()
    {
        return this.innerArmys;
    }

    public void setArmys(string armys)
    {
        this.armys = armys;
    }
    public string getArmys()
    {
        return this.armys;
    }
    public void setHeros(string heros)
    {
        this.heros = heros;
    }
    public string getHeros()
    {
        return this.heros;
    }
    public void setMaxChargeArmy(int maxChargeArmy)
    {
        this.maxChargeArmy = maxChargeArmy;
    }
    public int getMaxChargeArmy()
    {
        return this.maxChargeArmy;
    }
}
