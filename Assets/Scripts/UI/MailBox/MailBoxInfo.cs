using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MailBoxInfo{
    private int seqId; // 邮件唯一Id
    private int mailType; // 邮件类型 1-普通邮件 2-系统邮件
    private string sendRoleName;// 发送者角色名称
    private string mailContext; // 邮件内容
    private int mailFlag;// 邮件标志 1-未读 ; 2-已读; 3-已领取附件; 4-已读未领取附件
    private string mailAtt;// 附件
    private string mailReserve;// 保留字段
    private string mailTime; // 邮件创建时间
    public string MailTime
    {
        get { return this.mailTime; }
        set { this.mailTime = value; }
    }
    public string MailReserve
    {
        get { return this.mailReserve; }
        set { this.mailReserve = value; }
    }
    public string MailAtt
    {
        get { return this.mailAtt; }
        set { this.mailAtt = value; }
    }
    public int MailFlag
    {
        get { return this.mailFlag; }
        set { this.mailFlag = value; }
    }
    public string MailContext
    {
        get { return this.mailContext; }
        set { this.mailContext = value; }
    }
    public string SendRoleName
    {
        get { return this.sendRoleName; }
        set { this.sendRoleName = value; }
    }
    public int SeqId
    {
        get { return this.seqId; }
        set { this.seqId = value; }
    }

    public int MailType
    {
        get { return this.mailType; }
        set { this.mailType = value; }
    }
}
