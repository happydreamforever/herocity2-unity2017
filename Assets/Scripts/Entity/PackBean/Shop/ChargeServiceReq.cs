public class ChargeServiceReq : MessageBody
{
    private int itemId;//商城Id 非物品Id
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("itemId");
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
