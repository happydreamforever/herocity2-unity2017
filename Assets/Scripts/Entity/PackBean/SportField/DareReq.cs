public class DareReq : MessageBody
{
    private int roleId; //被挑战者ID;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("roleId");
    }

    public int getRoleId()
    {
        return roleId;
    }

    public void setRoleId(int roleId)
    {
        this.roleId = roleId;
    }

}