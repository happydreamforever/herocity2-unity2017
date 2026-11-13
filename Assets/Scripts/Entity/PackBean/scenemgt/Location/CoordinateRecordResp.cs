public class CoordinateRecordResp : MessageBody{
	private int result; 
	private int action; //所消耗行动值;
	private int x; 
	private int y; 

	public override void setSequnce(ProtocolSequence ps){
        ps.add("result");
		ps.add("action");
		ps.add("x");
		ps.add("y");
	}

	public int getResult(){
        return result;
	}

    public void setResult(int result)
    {
        this.result = result;
	}

	public int getAction(){
		return action;
	}

	public void setAction(int action){
		this.action = action;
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