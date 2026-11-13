using UnityEngine;
using System.Collections;

public class MailSendReq : MessageBody
{
    private string receRoleName;	//接收人角色名称
    private string mailContext;		//邮件内容
    private string mailAtt;			//邮件附件
	// Use this for initialization
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.addString("receRoleName", "flashCode");
        ps.addString("mailContext", "flashCode");
        ps.addString("mailAtt", "flashCode");
    }
    public string getReceRoleName()
    { return this.receRoleName; }
    public void setReceRoleName(string receRoleName)
    { this.receRoleName = receRoleName; }

    public string getMailContext()
    { return this.mailContext; }
    public void setMailContext(string mailContext)
    { this.mailContext = mailContext; }

    public string getMailAtt()
    { return this.mailAtt; }
    public void setMailAtt(string mailAtt)
    { this.mailAtt = mailAtt; }
}
