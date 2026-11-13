// 0xA942
public class VipCardResp : MessageBody{
	private int itemId; //vip卡itemId 
	private int index; //使用道具所在背包的位置index 
	private int count; //剩余道具的数量 
    private long vipEndPoint;//VIP到期时间

	public override void setSequnce(ProtocolSequence ps){
		ps.add("itemId");
		ps.add("index");
		ps.add("count");
        ps.add("vipEndPoint");
	}

    public long getVipEndPoint()
    {
        return vipEndPoint;
    }
    public void setVipEndPoint(long vipEndPoint)
    {
        this.vipEndPoint = vipEndPoint;
    }

	public int getItemId(){
		return itemId;
	}

	public void setItemId(int itemId){
		this.itemId = itemId;
	}

	public int getIndex(){
		return index;
	}

	public void setIndex(int index){
		this.index = index;
	}

	public int getCount(){
		return count;
	}

	public void setCount(int count){
		this.count = count;
	}

}