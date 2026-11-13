// 0xA502
public class CastleBattleDareResp : MessageBody
{
    private int result; //1 鎸戞垬鎴愬姛 -1瀵规柟娌℃湁閰嶇疆閮ㄩ槦涔嬮棿鑾疯儨 
    private string resource; //鑾疯儨鑾峰緱鐨勮祫婧?

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
        ps.addString("resource", "flashCode");
    }

    public int getResult()
    {
        return result;
    }

    public void setResult(int result)
    {
        this.result = result;
    }

    public string getResource()
    {
        return resource;
    }

    public void setResource(string resource)
    {
        this.resource = resource;
    }

}