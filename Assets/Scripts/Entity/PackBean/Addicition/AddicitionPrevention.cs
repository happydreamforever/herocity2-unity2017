using UnityEngine;
using System.Collections;

public class AddicitionPrevention : MessageBody{
    private int promptType;//0是防沉迷，1是非防沉迷
    private long cumulativeOnlineTime;//累积在线时间

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("promptType");
        ps.add("cumulativeOnlineTime");
    }
 
    public int getPromptType()
    {
        return promptType;
    }

    public void setPromptType(int promptType)
    {
        this.promptType = promptType;
    }

    public long getCumulativeOnlineTime()
    {
        return cumulativeOnlineTime;
    }
    public void setCumulativeOnlineTime(long cumulativeOnlineTime)
    {
        this.cumulativeOnlineTime = cumulativeOnlineTime;
    }
}
