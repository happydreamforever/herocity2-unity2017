public class PutOnEquipForHeroReq : MessageBody
{
    private int heroId;
    private int bodyIndex; // 1-武器, 2-头盔, 3-衣服, 4-项链, 5-护腕, 6-戒指
    private int packageIndex; // 背包索引

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("heroId");
        ps.add("bodyIndex");
        ps.add("packageIndex");
    }

    public int getHeroId()
    {
        return heroId;
    }

    public void setHeroId(int heroId)
    {
        this.heroId = heroId;
    }

    public int getBodyIndex()
    {
        return bodyIndex;
    }

    public void setBodyIndex(int bodyIndex)
    {
        this.bodyIndex = bodyIndex;
    }

    public int getPackageIndex()
    {
        return packageIndex;
    }

    public void setPackageIndex(int packageIndex)
    {
        this.packageIndex = packageIndex;
    }

}