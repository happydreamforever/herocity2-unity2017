public class ImmediatelyTrainFinishResp : MessageBody{
    private int trainSize;// 训练位大小
	public override void setSequnce(ProtocolSequence ps){
        ps.add("trainSize");
	}

    public int getTrainSize()
    {
        return trainSize;
    }

    public void setTrainSize(int trainSize)
    {
        this.trainSize = trainSize;
    }
}
