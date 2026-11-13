using UnityEngine;
using System.Collections;

public class CleanMonstersStateResp : MessageBody
{
    //private string test;
    private int time; // 剩余挂机时间
    private int missionId;// 扫荡关卡
    private int cleanTimes;// 扫荡次数
    private int command; // 0-查询 1-开始扫荡 2-取消
    public override void setSequnce(ProtocolSequence ps)
    {
        
        ps.add("time");
        ps.add("missionId");
        ps.add("cleanTimes");
        ps.add("command");
        //ps.addString("test", "flashcode");
    }

    //public string getTest()
    //{
    //    return test;
    //}

    //public void setTest(string test)
    //{
    //    this.test = test;
    //}

    public int getTime()
    {
        return time;
    }

    public void setTime(int time)
    {
        this.time = time;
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

    public int getCommand()
    {
        return command;
    }

    public void setCommand(int command)
    {
        this.command = command;
    }
}
