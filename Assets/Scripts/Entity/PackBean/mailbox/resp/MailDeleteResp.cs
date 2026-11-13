using UnityEngine;
using System.Collections;

public class MailDeleteResp : MessageBody
{
    private int result;
    private string seqIds;
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
        ps.addString("seqIds", "flashCode");
    }

    public int getResult()
    { return this.result; }
    public void setResult(int result)
    { this.result = result; }

    public string getSeqIds()
    { return this.seqIds; }
    public void setSeqIds(string seqIds)
    { this.seqIds = seqIds; }
}
