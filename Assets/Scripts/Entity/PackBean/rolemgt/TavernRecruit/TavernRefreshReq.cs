using UnityEngine;
using System.Collections;

public class TavernRefreshReq : MessageBody
{
    private int refreshType;
    private int refreshFlag;//0 -自动 ，1- 手动

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("refreshType");
        ps.add("refreshFlag");
    }

    public int getRefreshType()
    {
        return refreshType;
    }

    public void setRefreshType(int refreshType)
    {
        this.refreshType = refreshType;
    }

    public int getRefreshFlag()
    {
        return refreshFlag;
    }

    public void setRefreshFlag(int refreshFlag)
    {
        this.refreshFlag = refreshFlag;
    }
}
