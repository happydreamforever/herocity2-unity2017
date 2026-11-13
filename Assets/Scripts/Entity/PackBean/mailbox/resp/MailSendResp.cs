using UnityEngine;
using System.Collections;

public class MailSendResp : MessageBody
{
    private int result;//读邮件是否成功标志位
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("result");
    }

    public int getResult()
    { return this.result; }
    public void setResult(int result)
    { this.result = result; }
}
