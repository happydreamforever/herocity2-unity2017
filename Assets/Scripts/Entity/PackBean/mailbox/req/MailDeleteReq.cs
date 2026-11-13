using UnityEngine;
using System.Collections;

public class MailDeleteReq : MessageBody
{
    private string seqId;	// 删除邮件Id集合 以逗号(,)分割
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("seqId");
    }

    public string getSeqId()
    { return this.seqId; }
    public void setSeqId(string seqId)
    { this.seqId = seqId; }
}
