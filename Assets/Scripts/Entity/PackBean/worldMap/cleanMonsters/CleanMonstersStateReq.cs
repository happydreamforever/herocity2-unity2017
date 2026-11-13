using UnityEngine;
using System.Collections;

public class CleanMonstersStateReq : MessageBody
{
    private int command; // 0-查询 1-开始扫荡 2-取消
    private int missionId;
    private int cleanTimes;//扫荡次数
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("command");
        ps.add("missionId");
        ps.add("cleanTimes");
    }

    public int getCommand()
    {
        return command;
    }

    public void setCommand(int command)
    {
        this.command = command;
    }

    public int getMissionId()
    {
        return missionId;
    }

    public void setMissionId(int missionId)
    {
        this.missionId = missionId;
    }

    public int getCleanTimes()
    {
        return cleanTimes;
    }

    public void setCleanTimes(int cleanTimes)
    {
        this.cleanTimes = cleanTimes;
    }
}
