public class OrePageInfoReq : MessageBody{
	private int area; // 所在区域;
	private int page; // 页数;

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