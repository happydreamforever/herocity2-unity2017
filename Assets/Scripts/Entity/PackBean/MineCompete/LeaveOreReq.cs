public class LeaveOreReq : MessageBody{
	private int area; 
	private int page; 

	public override void setSequnce(ProtocolSequence ps){
		ps.add("area");
		ps.add("page");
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

}