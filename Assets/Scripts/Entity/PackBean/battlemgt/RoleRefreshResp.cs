public class RoleRefreshResp : MessageBody{
	private long gold; // 金币;
	private long rock; //矿山;
	private long wood; //木材;
	private long crystal; //水晶;
	private int titles; //爵位;
	private byte vipLevel; //VIP等级;
	private int diamondNum; //钻石数量;
    private int repute;//声望值
    private int action;//体力值
    private long contractCount;//契约
    private int honour;//荣誉值
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("gold");
        ps.add("rock");
        ps.add("wood");
        ps.add("crystal");
        ps.add("titles");
        ps.add("vipLevel");
        ps.add("diamondNum");
        ps.add("repute");
        ps.add("action");
        ps.add("contractCount");
        ps.add("honour");
    }

    public int getHonour()
    {
        return honour;
    }

    public void setHonour(int honour)
    {
        this.honour = honour;
    }

    public long  getContractCount()
    {
        return contractCount;
    }

    public void setContractCount(long contractCount)
    {
        this.contractCount = contractCount;
    }

    public int getAction()
    { return this.action; }
    public void setAction(int action)
    { this.action = action; }

    public int getRepute()
    { return this.repute; }
    public void setRepute(int repute)
    { this.repute = repute; }

	public long getGold(){
		return gold;
	}

	public void setGold(long gold){
		this.gold = gold;
	}

	public long getRock(){
		return rock;
	}

	public void setRock(long rock){
		this.rock = rock;
	}

	public long getWood(){
		return wood;
	}

	public void setWood(long wood){
		this.wood = wood;
	}

	public long getCrystal(){
		return crystal;
	}

	public void setCrystal(long crystal){
		this.crystal = crystal;
	}

	public int getTitles(){
		return titles;
	}

	public void setTitles(int titles){
		this.titles = titles;
	}

	public byte getVipLevel(){
		return vipLevel;
	}

	public void setVipLevel(byte vipLevel){
		this.vipLevel = vipLevel;
	}

	public int getDiamondNum(){
		return diamondNum;
	}

	public void setDiamondNum(int diamondNum){
		this.diamondNum = diamondNum;
	}

}