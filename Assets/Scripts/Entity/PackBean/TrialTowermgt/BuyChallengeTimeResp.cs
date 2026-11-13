public class BuyChallengeTimeResp : MessageBody
{
    private int challengeTime; // 可挑战次数;
    private int hasBuyTime; // 已购买挑战次数;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("challengeTime");
        ps.add("hasBuyTime");
    }

    public int getChallengeTime()
    {
        return challengeTime;
    }

    public void setChallengeTime(int challengeTime)
    {
        this.challengeTime = challengeTime;
    }

    public int getHasBuyTime()
    {
        return hasBuyTime;
    }

    public void setHasBuyTime(int hasBuyTime)
    {
        this.hasBuyTime = hasBuyTime;
    }

}