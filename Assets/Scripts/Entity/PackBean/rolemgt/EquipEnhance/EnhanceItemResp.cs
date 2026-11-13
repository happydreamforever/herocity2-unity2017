public class EnhanceItemResp : MessageBody{
    private int flag;
    private int id; //如果是英雄，就是英雄id， 如果是背包就是0;
	private int index; //(如果是英雄，就是身体部位；如果是背包，就是背包的索引值);
	private int enhanceLevel; //强化后的等级;
    private int luckNum;
	public override void setSequnce(ProtocolSequence ps){
        ps.add("flag");
		ps.add("id");
		ps.add("index");
		ps.add("enhanceLevel");
        ps.add("luckNum");

	}

    public int getFlag()
    {
        return flag;
    }

    public void setFlag(int flag)
    {
        this.flag = flag;
    }

	public int getId(){
		return id;
	}

	public void setId(int id){
		this.id = id;
	}

	public int getIndex(){
		return index;
	}

	public void setIndex(int index){
		this.index = index;
	}

	public int getEnhanceLevel(){
		return enhanceLevel;
	}

	public void setEnhanceLevel(int enhanceLevel){
		this.enhanceLevel = enhanceLevel;
	}

    public int getLuckNum()
    {
        return luckNum;
    }

    public void setLuckNum(int luckNum)
    {
        this.luckNum = luckNum;
    }
}