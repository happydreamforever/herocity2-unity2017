using System.Collections;
using System.Collections.Generic;
public class ListArmyResp : MessageBody{
	private string heroArmys; //已经布阵信息;
	private int count; 
	private ArrayList armyList; //部队信息;
	private int autoFlag; //自动补兵(0:false;1:true;);

	public override void setSequnce(ProtocolSequence ps){
		ps.addString("heroArmys","flashCode");
		ps.add("count");
        ps.addObjectArray("armyList", "ListArmyInfo", "count");
		ps.add("autoFlag");
	}

	public string getHeroArmys(){
		return heroArmys;
	}

	public void setHeroArmys(string heroArmys){
		this.heroArmys = heroArmys;
	}

	public int getCount(){
		return count;
	}

	public void setCount(int count){
		this.count = count;
	}

	public ArrayList getArmyList(){
		return  armyList;
	}

	public void setArmyList(ArrayList list){
		this.armyList = list;
	}

	public int getAutoFlag(){
		return autoFlag;
	}

	public void setAutoFlag(int autoFlag){
		this.autoFlag = autoFlag;
	}

}