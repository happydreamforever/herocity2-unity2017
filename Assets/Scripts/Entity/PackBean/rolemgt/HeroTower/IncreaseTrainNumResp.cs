public class IncreaseTrainNumResp : MessageBody{
    private int maxNum;
	public override void setSequnce(ProtocolSequence ps){
        ps.add("maxNum");
	}

    public int getMaxNum()
    {
        return maxNum;
    }

    public void setMaxNum(int maxNum)
    {
        this.maxNum = maxNum;
    }
}
