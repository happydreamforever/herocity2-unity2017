// 0xB080
using System.Collections;
using System.Collections.Generic;
public class HeroSkillResponse : MessageBody
{
    private int skillId; //技能ID 
    private int count; //长度 
    private ArrayList list; //伤害信息 
    private int count2; // 召唤才会用到 
    private ArrayList list2; // 召唤方阵信息集合 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("skillId");
        ps.add("count");
        ps.addObjectArray("list", "SkillAttackInfo", "count");
        ps.add("count2");
        ps.addObjectArray("list2", "StartFightRes", "count2");
    }

    public int getSkillId()
    {
        return skillId;
    }

    public void setSkillId(int skillId)
    {
        this.skillId = skillId;
    }

    public int getCount()
    {
        return count;
    }

    public void setCount(int count)
    {
        this.count = count;
    }

    public ArrayList getList()
    {
        return list;
    }

    public void setList(ArrayList list)
    {
        this.list = list;
    }

    public int getCount2()
    {
        return count2;
    }

    public void setCount2(int count2)
    {
        this.count2 = count2;
    }

    public ArrayList getList2()
    {
        return list2;
    }

    public void setList2(ArrayList list)
    {
        this.list2 = list;
    }

}