public class UnlockedAreaResp : MessageBody{
	private int areaMapId; 
	private int missionMapId; 
	private int progress;
    private string passedMission;
    private int isNewChapter;//默认0 不是新章节 其他值新章节
    private string passedHardMission;//已通关的困难模式关卡

	public override void setSequnce(ProtocolSequence ps){
		ps.add("areaMapId");
		ps.add("missionMapId");
		ps.add("progress");
        ps.addString("passedMission", "flashCode");
        ps.add("isNewChapter");
        ps.addString("passedHardMission", "flashCode");
	}

    public int getIsNewChapter()
    {
        return this.isNewChapter;
    }

    public void setIsNewChapter(int isNewChapter)
    {
        this.isNewChapter = isNewChapter;
    }

    public string getPassedMission()
    {
        return this.passedMission;
    }

    public void setPassedMission(string passedMission)
    {
        this.passedMission = passedMission;
    }

	public int getAreaMapId(){
		return areaMapId;
	}

	public void setAreaMapId(int areaMapId){
		this.areaMapId = areaMapId;
	}

	public int getMissionMapId(){
		return missionMapId;
	}

	public void setMissionMapId(int missionMapId){
		this.missionMapId = missionMapId;
	}

	public int getProgress(){
		return progress;
	}

	public void setProgress(int progress){
		this.progress = progress;
	}

    public string getPassedHardMission()
    {
        return this.passedHardMission;
    }

    public void setPassedHardMission(string passedHardMission)
    {
        this.passedHardMission = passedHardMission;
    }

}