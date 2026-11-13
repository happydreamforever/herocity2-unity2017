public class GetBuyTimesResp : MessageBody {
	private string count; // no:count;
    public override void setSequnce(ProtocolSequence ps)
    {
		ps.addString("count", "flashCode");
	}

	public string getCount() {
		return count;
	}

	public void setCount(string count) {
		this.count = count;
	}

}
