// 0xA501
public class CastleBattleReq : MessageBody
{
    private int dareRoleId;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("dareRoleId");
    }

    public int getDareRoleId()
    {
        return dareRoleId;
    }

    public void setDareRoleId(int dareRoleId)
    {
        this.dareRoleId = dareRoleId;
    }

}