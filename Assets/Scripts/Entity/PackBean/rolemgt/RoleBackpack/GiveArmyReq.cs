public class GiveArmyReq : MessageBody
{
    private int index; //临时兵道具所在背包的index;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("index");
    }

    public int getIndex()
    {
        return index;
    }

    public void setIndex(int index)
    {
        this.index = index;
    }
}
