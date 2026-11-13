using UnityEngine;
using System.Collections;

public class MailListResp : MessageBody
{
    private int count;
    private ArrayList list;
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("count");
        ps.addObjectArray("list", "MailTransferInfo", "count");
    }

    public int getCount()
    { return this.count; }
    public void setCount(int count)
    { this.count = count; }

    public ArrayList getList()
    { return this.list; }
    public void setList(ArrayList list)
    { this.list = list; }
}
