using UnityEngine;
using System.Collections;

public class MailAttachmentGetReq : MessageBody
{
    private int seqId;
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("seqId");
    }
    public int getSeqId()
    { return this.seqId; }
    public void setSeqId(int seqId)
    { this.seqId = seqId; }
}
