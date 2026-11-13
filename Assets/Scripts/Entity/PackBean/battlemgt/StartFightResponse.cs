// 0xB002
using System.Collections;
using System.Collections.Generic;
public class StartFightResponse : MessageBody
{
    private int result; //开始战斗结果1 成功 2失败 
    private int fightId; // 战斗Id 
    private int fightType; // 战斗类型 
    private int flag; // 初次进入战斗或是中途进入标致 0-初次进入 1-中途加入 
    private string actionList; //行动列表 
    private int count;
    private ArrayList list; // 方阵信息集合 
    private int roleCount;
    private ArrayList roleList; //战斗中角色信息 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
        ps.add("fightId");
        ps.add("fightType");
        ps.add("flag");
        ps.addString("actionList", "flashCode");
        ps.add("count");
        ps.addObjectArray("list", "StartFightRes", "count");
        ps.add("roleCount");
        ps.addObjectArray("roleList", "RoleRes", "roleCount");
    }

    public int getResult()
    {
        return result;
    }

    public void setResult(int result)
    {
        this.result = result;
    }

    public int getFightId()
    {
        return fightId;
    }

    public void setFightId(int fightId)
    {
        this.fightId = fightId;
    }

    public int getFightType()
    {
        return fightType;
    }

    public void setFightType(int fightType)
    {
        this.fightType = fightType;
    }

    public int getFlag()
    {
        return flag;
    }

    public void setFlag(int flag)
    {
        this.flag = flag;
    }

    public string getActionList()
    {
        return actionList;
    }

    public void setActionList(string actionList)
    {
        this.actionList = actionList;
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

    public int getRoleCount()
    {
        return roleCount;
    }

    public void setRoleCount(int roleCount)
    {
        this.roleCount = roleCount;
    }

    public ArrayList getRoleList()
    {
        return roleList;
    }

    public void setRoleList(ArrayList list)
    {
        this.roleList = list;
    }

}