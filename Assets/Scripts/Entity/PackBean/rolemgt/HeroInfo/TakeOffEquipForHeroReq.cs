
public class TakeOffEquipForHeroReq : MessageBody
{
    private int heroId;
    private int bodyIndex; // 1-武器, 2-头盔, 3-衣服, 4-项链, 5-护腕, 6-戒指
    private int EquipId;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("heroId");
        ps.add("bodyIndex");
        ps.add("EquipId");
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

    public int getEquipId()
    {
        return EquipId;
    }

    public void setEquipId(int EquipId)
    {
        this.EquipId = EquipId;
    }

}