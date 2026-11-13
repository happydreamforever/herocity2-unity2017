public class DareResp : MessageBody
{
    private int result; //1 成功 其他失败;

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