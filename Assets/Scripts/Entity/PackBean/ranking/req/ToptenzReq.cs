using UnityEngine;
using System.Collections;

public class ToptenzReq : MessageBody
{
    private int type1;//排名的类型(1:爵位世界排行；2：爵位我的排行 3：竞技场世界排行；4：竞技场我的排名)当0的时候，就默认是1
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("type1");
    }
    public int getType1()
    { return this.type1; }
    public void setType1(int type1)
    { this.type1 = type1; }
}
