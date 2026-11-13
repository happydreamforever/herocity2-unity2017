using UnityEngine;
using System.Collections;

public class MailAttachmentGetResp : MessageBody
{
    private int result;
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
    }

    public int getResult()
    { return this.result; }
    public void setResult(int result)
    { this.result = result; }
}
