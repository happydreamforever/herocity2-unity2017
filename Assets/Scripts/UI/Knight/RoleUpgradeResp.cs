using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RoleUpgradeResp : MessageBody
{
    private int title;//爵位等级
    
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("title");
    }
    public int getTitle()
    { return this.title; }
    public void setTitle(int title)
    { this.title = title; }
}
