public class EnhanceItemReq : MessageBody{
	private int id; //如果是英雄，就是英雄id， 如果是背包就是0;
	private int index; //(如果是英雄，就是身体部位；如果是背包，就是背包的索引值);
	private int luckNum; //幸运符的数量;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("id");
		ps.add("index");
		ps.add("luckNum");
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

	public int getLuckNum(){
		return luckNum;
	}

	public void setLuckNum(int luckNum){
		this.luckNum = luckNum;
	}

}