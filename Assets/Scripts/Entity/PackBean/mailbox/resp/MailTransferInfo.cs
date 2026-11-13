using UnityEngine;
using System.Collections;

public class MailTransferInfo : MessageBody
{
    private int seqId; // 邮件唯一Id
    private int mailType; // 邮件类型 1-普通邮件 2-系统邮件
    private string sendRoleName;// 发送者角色名称
    private string mailContext; // 邮件内容
    private int mailFlag;// 邮件标志 1-未读 2-已读 3-已领取附件
    private string mailAtt;// 附件 id:num;id:num;
    private string mailReserve;// 保留字段
    private string mailTime; // 邮件创建时间
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("seqId");
        ps.add("mailType");
        ps.addString("sendRoleName", "flashCode");
        ps.addString("mailContext", "flashCode");
        ps.add("mailFlag");
        ps.addString("mailAtt", "flashCode");
        ps.addString("mailReserve", "flashCode");
        ps.add("mailTime");
    }
    public string getMailTime()
    { return this.mailTime; }
    public void setMailTime(string mailTime)
    { this.mailTime = mailTime; }

    public void setMailReserve(string mailReserve)
    { this.mailReserve = mailReserve; }
    public string getMailReserve()
    { return this.mailReserve; }

    public string getMailAtt()
    { return this.mailAtt; }
    public void setMailAtt(string mailAtt)
    { this.mailAtt = mailAtt; }

    public int getMailFlag()
    { return this.mailFlag; }
    public void setMailFlag(int mailFlag)
    { this.mailFlag = mailFlag; }

    public string getMailContext()
    { return this.mailContext; }
    public void setMailContext(string mailContext)
    { this.mailContext = mailContext; }

    public string getSendRoleName()
    { return this.sendRoleName; }
    public void setSendRoleName(string sendRoleName)
    { this.sendRoleName = sendRoleName; }

    public int getSeqId()
    { return this.seqId; }
    public void setSeqId(int seqId)
    { this.seqId = seqId; }

    public int getMailType()
    { return this.mailType; }
    public void setMailType(int mailType)
    { this.mailType = mailType; }
}
