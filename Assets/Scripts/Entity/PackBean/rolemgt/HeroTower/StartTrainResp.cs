public class StartTrainResp : MessageBody{
    private int heroId;
    private long startTime;
    private int altar; // 1-低级，2-中级，3-高级
    private int trainSize;// 有多少英雄在训练

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("heroId");
        ps.add("startTime");
        ps.add("altar");
        ps.add("trainSize");
    }

    public void setHeroId(int heroId)
    {
        this.heroId = heroId;
    }

    public int getHeroId()
    {
        return heroId;
    }

    public long getStartTime()
    {
        return startTime;
    }

    public void setStartTime(long startTime)
    {
        this.startTime = startTime;
    }

    public int getAltar()
    {
        return altar;
    }

    public void setAltar(int altar)
    {
        this.altar = altar;
    }

    public int getTrainSize()
    {
        return trainSize;
    }

    public void setTrainSize(int trainSize)
    {
        this.trainSize = trainSize;
    }
}

