public class ClearCDResp : MessageBody
{
    private int result;
    private int cdCost; //娑堥櫎CD娑堣€楅捇鐭?

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
        ps.add("cdCost");
    }

    public int getResult()
    {
        return result;
    }

    public void setResult(int result)
    {
        this.result = result;
    }

    public int getCdCost()
    {
        return cdCost;
    }

    public void setCdCost(int cdCost)
    {
        this.cdCost = cdCost;
    }

}