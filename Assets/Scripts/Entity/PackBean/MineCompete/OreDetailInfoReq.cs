public class OreDetailInfoReq : MessageBody{
	private int area; 
	private int page; 
	private int position; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("area");
		ps.add("page");
		ps.add("position");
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