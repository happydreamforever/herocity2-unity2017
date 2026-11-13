
public class ShiftSeceneResp : MessageBody {
    private int missionId; // 地图id 10001;
    private string eventPointIds; // 10001,10002 逗号分隔;
    private int npcNum; //初始NPC总数
    private int heroId;
    private int x; //坐标x;
    private int y; //坐标y;
    private string recruitBuildIds; //兵营id-flag(10002-1,10003-2) ，1-占领未招兵，2-占领并招兵;
    private string ResourcesBuildIds; //矿点资源 10001,10002;
    private byte isFogFlag; // 0-有迷雾 1-无迷雾

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("missionId");
        ps.addString("eventPointIds", "flashCode");
        ps.add("npcNum");
        ps.add("heroId");
        ps.add("x");
        ps.add("y");
        ps.addString("recruitBuildIds", "flashCode");
        ps.addString("ResourcesBuildIds", "flashCode");
        ps.add("isFogFlag");
    }

    public int getMissionId()
    {
        return missionId;
    }

    public void setMissionId(int missionId)
    {
        this.missionId = missionId;
    }

    public string getEventPointIds()
    {
        return eventPointIds;
    }

    public void setEventPointIds(string eventPointIds)
    {
        this.eventPointIds = eventPointIds;
    }

    public int getNpcNum()
    {
        return npcNum;
    }

    public void setNpcNum(int npcNum)
    {
        this.npcNum = npcNum;
    }

    public int getHeroId()
    {
        return heroId;
    }

    public void setHeroId(int heroId)
    {
        this.heroId = heroId;
    }

    public int getX()
    {
        return x;
    }

    public void setX(int x)
    {
        this.x = x;
    }

    public int getY()
    {
        return y;
    }

    public void setY(int y)
    {
        this.y = y;
    }

    public string getRecruitBuildIds()
    {
        return recruitBuildIds;
    }

    public void setRecruitBuildIds(string recruitBuildIds)
    {
        this.recruitBuildIds = recruitBuildIds;
    }

    public string getResourcesBuildIds()
    {
        return ResourcesBuildIds;
    }

    public void setResourcesBuildIds(string ResourcesBuildIds)
    {
        this.ResourcesBuildIds = ResourcesBuildIds;
    }

    public byte getIsFogFlag()
    {
        return isFogFlag;
    }

    public void setIsFogFlag(byte isFogFlag)
    {
        this.isFogFlag = isFogFlag;
    }
}
