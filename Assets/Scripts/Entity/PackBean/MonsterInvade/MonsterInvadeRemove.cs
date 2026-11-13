using UnityEngine;
using System.Collections;

public class MonsterInvadeRemove : MessageBody
{
    private int bossId;
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("bossId");
    }

    public int getBossId()
    {
        return bossId;
    }

    public void setBossId(int bossId)
    {
        this.bossId = bossId;
    }
}
