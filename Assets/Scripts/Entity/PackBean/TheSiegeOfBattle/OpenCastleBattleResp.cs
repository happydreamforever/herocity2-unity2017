// 0xA506
public class OpenCastleBattleResp : MessageBody{
	private int result; 
	private string userName; // 玩家名 
	private int castleLevel; // 主城等级 
	private int heroLeve; // 英雄等级 
	private int capacity; // 战斗力 
	private long remainTime; // 下次挑战剩余时间 
	private int dareRoleId; // 角色ID 
	private int dareRoleCastle; //种族类型 
	private int resteDareTime; //剩余挑战次数 
	private string reward; //奖励  金币,木材,石材,水晶 
	private int price; //下次购买价格 
	private int queryPrice; //查询价格 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("result");
		ps.addString("userName","flashCode");
		ps.add("castleLevel");
		ps.add("heroLeve");
		ps.add("capacity");
		ps.add("remainTime");
		ps.add("dareRoleId");
		ps.add("dareRoleCastle");
		ps.add("resteDareTime");
		ps.addString("reward","flashCode");
		ps.add("price");
		ps.add("queryPrice");
	}

	public int getResult(){
		return result;
	}

	public void setResult(int result){
		this.result = result;
	}

	public string getUserName(){
		return userName;
	}

	public void setUserName(string userName){
		this.userName = userName;
	}

	public int getCastleLevel(){
		return castleLevel;
	}

	public void setCastleLevel(int castleLevel){
		this.castleLevel = castleLevel;
	}

	public int getHeroLeve(){
		return heroLeve;
	}

	public void setHeroLeve(int heroLeve){
		this.heroLeve = heroLeve;
	}

	public int getCapacity(){
		return capacity;
	}

	public void setCapacity(int capacity){
		this.capacity = capacity;
	}

	public long getRemainTime(){
		return remainTime;
	}

	public void setRemainTime(long remainTime){
		this.remainTime = remainTime;
	}

	public int getDareRoleId(){
		return dareRoleId;
	}

	public void setDareRoleId(int dareRoleId){
		this.dareRoleId = dareRoleId;
	}

	public int getDareRoleCastle(){
		return dareRoleCastle;
	}

	public void setDareRoleCastle(int dareRoleCastle){
		this.dareRoleCastle = dareRoleCastle;
	}

	public int getResteDareTime(){
		return resteDareTime;
	}

	public void setResteDareTime(int resteDareTime){
		this.resteDareTime = resteDareTime;
	}

	public string getReward(){
		return reward;
	}

	public void setReward(string reward){
		this.reward = reward;
	}

	public int getPrice(){
		return price;
	}

	public void setPrice(int price){
		this.price = price;
	}

	public int getQueryPrice(){
		return queryPrice;
	}

	public void setQueryPrice(int queryPrice){
		this.queryPrice = queryPrice;
	}

}