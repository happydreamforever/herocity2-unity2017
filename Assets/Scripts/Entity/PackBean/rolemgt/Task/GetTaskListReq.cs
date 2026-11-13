using UnityEngine;
using System.Collections;

public class CompelteTaskReq : MessageBody {

    private int id;
    private byte isPackageOpen; //0 - 未打开， 1 - 打开 需刷新背包

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("id");
        ps.add("isPackageOpen");
    }

    public int getId()
    {
        return id;
    }

    public void setId(int id)
    {
        this.id = id;
    }

    public int getIsPackageOpen()
    {
        return isPackageOpen;
    }

    public void setIsPackageOpen(byte isOpen)
    {
        this.isPackageOpen = isOpen;
    }
}
