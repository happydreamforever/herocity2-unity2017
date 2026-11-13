public class RoleTitleInfo : MessageBody{
	private int index; //排名 
	private string name; //玩家名字 
	private string league; //所属公会 
	private int title; //爵位 
	private int fightValue; //战斗力 
	private int sex; // 
	private int race; //种族 
	private int tendency; //0：持平；1:上升；2：下降； 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("index");
		ps.addString("name","flashCode");
		ps.addString("league","flashCode");
		ps.add("title");
		ps.add("fightValue");
		ps.add("sex");
		ps.add("race");
		ps.add("tendency");
	}

	public int getIndex(){
		return index;
	}

	public void setIndex(int index){
		this.index = index;
	}

	public string getName(){
		return name;
	}

	public void setName(string name){
		this.name = name;
	}

	public string getLeague(){
		return league;
	}

	public void setLeague(string league){
		this.league = league;
	}

	public int getTitle(){
		return title;
	}

	public void setTitle(int title){
		this.title = title;
	}

	public int getFightValue(){
		return fightValue;
	}

	public void setFightValue(int fightValue){
		this.fightValue = fightValue;
	}

	public int getSex(){
		return sex;
	}

	public void setSex(int sex){
		this.sex = sex;
	}

	public int getRace(){
		return race;
	}

	public void setRace(int race){
		this.race = race;
	}

	public int getTendency(){
		return tendency;
	}

	public void setTendency(int tendency){
		this.tendency = tendency;
	}

}