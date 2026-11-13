public class StrengthenResp : MessageBody
{
    private int result; //成功失败;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
    }

    public int getResult()
    {
        return result;
    }

    public void setResult(int result)
    {
        this.result = result;
    }

}