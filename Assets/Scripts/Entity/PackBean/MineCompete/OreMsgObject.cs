using UnityEngine;
using System.Collections;

public class OreMsgObject : MessageBody
{
    private int roleId;
    private string roleName;
    private int position;
    private int page;
    private int area;
    private long surplusTime;
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("roleId");
        ps.addString("roleName", "flashCode");
        ps.add("position");
        ps.add("page");
        ps.add("area");
        ps.add("surplusTime");
    }

    public int getRoleId()
    {
        return roleId;
    }

    public void setRoleId(int roleId)
    {
        this.roleId = roleId;
    }

    public int getPage()
    {
        return page;
    }

    public void setPage(int page)
    {
        this.page = page;
    }

    public int getArea()
    {
        return area;
    }

    public void setArea(int area)
    {
        this.area = area;
    }

    public long getSurplusTime()
    {
        return surplusTime;
    }

    public void setSurplusTime(long surplusTime)
    {
        this.surplusTime = surplusTime;
    }

    public string getRoleName()
    {
        return roleName;
    }

    public void setRoleName(string roleName)
    {
        this.roleName = roleName;
    }

    public int getPosition()
    {
        return position;
    }

    public void setPosition(int position)
    {
        this.position = position;
    }
}
