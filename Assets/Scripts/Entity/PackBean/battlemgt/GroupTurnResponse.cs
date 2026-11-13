using UnityEngine;
public class GroupTurnResponse : MessageBody
{
    private byte groupId;
    private int fightId;
    private int roleId;
    private int x;
    private int y;
    private string units;
    private string attackUnits;
    private string actionList;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("groupId");
        ps.add("fightId");
        ps.add("roleId");
        ps.add("x");
        ps.add("y");
        ps.addString("units", "flashCode");
        ps.addString("attackUnits", "flashCode");
        ps.addString("actionList", "flashCode");
    }

    public byte getGroupId()
    {
        return groupId;
    }

    public void setGroupId(byte groupId)
    {
        this.groupId = groupId;
    }

    public int getFightId()
    {
        return fightId;
    }

    public void setFightId(int fightId)
    {
        this.fightId = fightId;
    }

    public int getRoleId()
    {
        return roleId;
    }

    public void setRoleId(int roleId)
    {
        this.roleId = roleId;
    }

    public int getX()
    {
        return x;
    }

    public void setX(int x)
    {
        this.x = x;
    }

    public int getY()
    {
        return y;
    }

    public void setY(int y)
    {
        this.y = y;
    }

    public string getUnits()
    {
        return units;
    }

    public void setUnits(string units)
    {
        this.units = units;
    }

    public string getAttackUnits()
    {
        return attackUnits;
    }

    public void setAttackUnits(string attackUnits)
    {
        this.attackUnits = attackUnits;
    }

    public string getActionList()
    {
        return actionList;
    }

    public void setActionList(string actionList)
    {
        this.actionList = actionList;
    }
}