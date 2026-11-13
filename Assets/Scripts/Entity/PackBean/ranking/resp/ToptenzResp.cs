using System.Collections;
using System.Collections.Generic;
public class ToptenzResp : MessageBody{
	private int myRank; //我的排名;
	private int myFight; //我的战斗力;
	private int myTendency; //我的排名 0：持平；1:上升；2：下降；;
	private int rankType; //排名的类型(1:爵位世界排行；2：爵位我的排行 3：竞技场世界排行；4：竞技场我的排名)当0的时候，就默认是1;
    private string myLeague;//所属公会
    //private int count; //list size;
    private int count;
	private ArrayList list; //玩家的爵位信息;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("myRank");
		ps.add("myFight");
		ps.add("myTendency");
		ps.add("rankType");
        ps.addString("myLeague", "flashCode");
		ps.add("count");
		ps.addObjectArray("list"," RoleTitleInfo","count");
	}

    public string getMyLeague(){
        return this.myLeague;
    }

    public void setMyLeague(string myLeague){
        this.myLeague = myLeague;
    }

	public int getMyRank(){
		return myRank;
	}

	public void setMyRank(int myRank){
		this.myRank = myRank;
	}

	public int getMyFight(){
		return myFight;
	}

	public void setMyFight(int myFight){
		this.myFight = myFight;
	}

	public int getMyTendency(){
		return myTendency;
	}

	public void setMyTendency(int myTendency){
		this.myTendency = myTendency;
	}

	public int getRankType(){
		return rankType;
	}

	public void setRankType(int rankType){
		this.rankType = rankType;
	}

	public int getCount(){
		return count;
	}

	public void setCount(int count){
		this.count = count;
	}

	public ArrayList getList(){
		return  list;
	}

	public void setList(ArrayList list){
		this.list = list;
	}

}