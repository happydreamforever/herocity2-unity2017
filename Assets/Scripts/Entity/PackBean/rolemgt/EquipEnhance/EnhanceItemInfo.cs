public class EnhanceItemInfo : MessageBody
{
    private int id; //装备id;
    private int index; //背包的index;
    private int enhanceLevel; //当前的强化等级;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("id");
        ps.add("index");
        ps.add("enhanceLevel");
    }

    public int getId()
    {
        return id;
    }

    public void setId(int id)
    {
        this.id = id;
    }

    public int getIndex()
    {
        return index;
    }

    public void setIndex(int index)
    {
        this.index = index;
    }

    public int getEnhanceLevel()
    {
        return enhanceLevel;
    }

    public void setEnhanceLevel(int enhanceLevel)
    {
        this.enhanceLevel = enhanceLevel;
    }

}