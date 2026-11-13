public class SoulRockInfo : MessageBody
{
    private int no; //魂石编号;
    private int num; //数量;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("no");
        ps.add("num");
    }

    public int getNo()
    {
        return no;
    }

    public void setNo(int no)
    {
        this.no = no;
    }

    public int getNum()
    {
        return num;
    }

    public void setNum(int num)
    {
        this.num = num;
    }

}