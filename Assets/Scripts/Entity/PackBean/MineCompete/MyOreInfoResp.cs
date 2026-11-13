public class MyOreInfoResp : MessageBody{
	private int area; 
	private int page; 
	private int position; 
	private long occupyTime; // 占矿时间;
	private int occupyTimes; // 占矿次数;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("area");
		ps.add("page");
		ps.add("position");
		ps.add("occupyTime");
		ps.add("occupyTimes");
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

	public long getOccupyTime(){
		return occupyTime;
	}

	public void setOccupyTime(long occupyTime){
		this.occupyTime = occupyTime;
	}

	public int getOccupyTimes(){
		return occupyTimes;
	}

	public void setOccupyTimes(int occupyTimes){
		this.occupyTimes = occupyTimes;
	}

}