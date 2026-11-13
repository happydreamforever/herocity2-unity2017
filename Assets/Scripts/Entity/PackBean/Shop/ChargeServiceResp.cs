public class ChargeServiceResp : MessageBody
{
    private string info;//订单号
    private int itemId;//商品Id

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("info", "flashCode");
        ps.add("itemId");
    }

    public string getInfo()
    {
        return info;
    }

    public void setInfo(string info)
    {
        this.info = info;
    }

    public int getItemId()
    {
        return itemId;
    }

    public void setItemId(int itemId)
    {
        this.itemId = itemId;
    }
}
