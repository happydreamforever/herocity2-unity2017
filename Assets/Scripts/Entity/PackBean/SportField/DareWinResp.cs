public class DareWinResp : MessageBody
{
    private int result; //接口结果;
    private int winRoleId; //赢的角色ID;
    private int loseRoleId; //输的角色ID;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
        ps.add("winRoleId");
        ps.add("loseRoleId");
    }

    public int getResult()
    {
        return result;
    }

    public void setResult(int result)
    {
        this.result = result;
    }

    public int getWinRoleId()
    {
        return winRoleId;
    }

    public void setWinRoleId(int winRoleId)
    {
        this.winRoleId = winRoleId;
    }

    public int getLoseRoleId()
    {
        return loseRoleId;
    }

    public void setLoseRoleId(int loseRoleId)
    {
        this.loseRoleId = loseRoleId;
    }
}