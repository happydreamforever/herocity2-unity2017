public class CoordinateRecordReq : MessageBody{
	private int x; //x 坐标;
	private int y; //y 坐标;

	public override void setSequnce(ProtocolSequence ps){
		ps.add("x");
		ps.add("y");
	}

	public int getX(){
		return x;
	}

	public void setX(int x){
		this.x = x;
	}

	public int getY(){
		return y;
	}

	public void setY(int y){
		this.y = y;
	}

}