using UnityEngine;
using System.Collections;

public class EventNotifyResp : MessageBody
{
    private int category;	// // 1-新邮件;2-体力值购买次数重置;3-体力值已满
    private string reserve;	// 保留字段
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("category");
        ps.addString("reserve", "flashCode");
    }
    public int getCategory()
    { return this.category; }
    public void setCategory(int category)
    { this.category = category; }

    public string getReserve()
    { return this.reserve; }
    public void setReserve(string reserve)
    { this.reserve = reserve; }
}
