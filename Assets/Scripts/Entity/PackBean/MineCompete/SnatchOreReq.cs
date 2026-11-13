public class SnatchOreReq : MessageBody{
	private int defendRoleId; //矿主;
	private int attackRoleId; //发起战斗玩家;
	private int area; 
	private int page; 
	private int position; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("defendRoleId");
		ps.add("attackRoleId");
		ps.add("area");
		ps.add("page");
		ps.add("position");
	}

	public int getDefendRoleId(){
		return defendRoleId;
	}

	public void setDefendRoleId(int defendRoleId){
		this.defendRoleId = defendRoleId;
	}

	public int getAttackRoleId(){
		return attackRoleId;
	}

	public void setAttackRoleId(int attackRoleId){
		this.attackRoleId = attackRoleId;
	}

	public int getArea(){
		return area;
	}

	public void setArea(int area){
		this.area = area;
	}

	public int getPage(){
		return page;
	}

	public void setPage(int page){
		this.page = page;
	}

	public int getPosition(){
		return position;
	}

	public void setPosition(int position){
		this.position = position;
	}

}