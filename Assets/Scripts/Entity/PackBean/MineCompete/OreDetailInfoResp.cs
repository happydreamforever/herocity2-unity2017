public class OreDetailInfoResp : MessageBody{
	private string name; 
	private int fightValue; 
	private long occupyTime; 
	private int isProtect; // 是否是保护 0-不保护1-保护;
	private long abandonTime; //放弃时间;
    private int ownerId;
	public override void setSequnce(ProtocolSequence ps){
		ps.addString("name","flashCode");
		ps.add("fightValue");
		ps.add("occupyTime");
		ps.add("isProtect");
		ps.add("abandonTime");
        ps.add("ownerId");
	}

	public string getName(){
		return name;
	}

	public void setName(string name){
		this.name = name;
	}

    public int getOwnerId()
    {
        return ownerId;
    }

    public void setOwnerId(int ownerId)
    {
        this.ownerId = ownerId;
    }

	public int getFightValue(){
		return fightValue;
	}

	public void setFightValue(int fightValue){
		this.fightValue = fightValue;
	}

	public long getOccupyTime(){
		return occupyTime;
	}

	public void setOccupyTime(long occupyTime){
		this.occupyTime = occupyTime;
	}

	public int getIsProtect(){
		return isProtect;
	}

	public void setIsProtect(int isProtect){
		this.isProtect = isProtect;
	}

	public long getAbandonTime(){
		return abandonTime;
	}

	public void setAbandonTime(long abandonTime){
		this.abandonTime = abandonTime;
	}

}