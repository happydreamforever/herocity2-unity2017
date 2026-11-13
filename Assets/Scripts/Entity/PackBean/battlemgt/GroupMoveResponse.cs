// 0xB058
public class GroupMoveResponse : MessageBody
{
    private byte groupId; // 绉诲姩鏂归樀 
    private int startX; // 鏂归樀寮€濮嬬Щ鍔ㄧ珯绔媂鐐?
    private int startY; // 鏂归樀寮€濮嬬Щ鍔ㄧ珯绔媃鐐?
    private int endX; // 鏂归樀绉诲姩缁撴潫绔欑珛X鐐?
    private int endY; // 鏂归樀绉诲姩缁撴潫绔欑珛Y鐐?
    private string path; //x,y;x,y; 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("groupId");
        ps.add("startX");
        ps.add("startY");
        ps.add("endX");
        ps.add("endY");
        ps.addString("path", "flashCode");
    }

    public byte getGroupId()
    {
        return groupId;
    }

    public void setGroupId(byte groupId)
    {
        this.groupId = groupId;
    }

    public int getStartX()
    {
        return startX;
    }

    public void setStartX(int startX)
    {
        this.startX = startX;
    }

    public int getStartY()
    {
        return startY;
    }

    public void setStartY(int startY)
    {
        this.startY = startY;
    }

    public int getEndX()
    {
        return endX;
    }

    public void setEndX(int endX)
    {
        this.endX = endX;
    }

    public int getEndY()
    {
        return endY;
    }

    public void setEndY(int endY)
    {
        this.endY = endY;
    }

    public string getPath()
    {
        return path;
    }

    public void setPath(string path)
    {
        this.path = path;
    }

}