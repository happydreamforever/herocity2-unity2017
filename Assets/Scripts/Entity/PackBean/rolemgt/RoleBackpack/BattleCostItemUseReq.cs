public class BattleCostItemUseReq : MessageBody
{
    private int index;//背包格子

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("index");
    }

    public int getIndex()
    {
        return index ;
    }

    public void setIndex(int index)
    {
        this.index = index ;
    }
}
