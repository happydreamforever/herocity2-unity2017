public class GroupVo2 : MessageBody
{
    private int roleId; // 角色Id;
    private int groupId; // 方阵Id;
    private int category; // 兵种;
    private int deadMembers; // 剩余数量;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("roleId");
        ps.add("groupId");
        ps.add("category");
        ps.add("deadMembers");
    }

    public int getRoleId()
    {
        return roleId;
    }

    public void setRoleId(int roleId)
    {
        this.roleId = roleId;
    }

    public int getGroupId()
    {
        return groupId;
    }

    public void setGroupId(int groupId)
    {
        this.groupId = groupId;
    }

    public int getCategory()
    {
        return category;
    }

    public void setCategory(int category)
    {
        this.category = category;
    }

    public int getDeadMembers()
    {
        return deadMembers;
    }

    public void setDeadMembers(int deadMembers)
    {
        this.deadMembers = deadMembers;
    }

}