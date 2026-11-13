public class BattleCostItemUseResp   : MessageBody
{
    private int fightPoint;//战斗点数

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("fightPoint");
    }

    public int getFightPoint()
    {
        return fightPoint;
    }

    public void setFightPoint(int fightPoint)
    {
        this.fightPoint = fightPoint;
    }
}
