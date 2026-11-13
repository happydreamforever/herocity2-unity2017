using UnityEngine;
using System;
using System.Collections;

public class ServerTimeModel : ModelBase{

    private ArrayList m_DeltaArray = new ArrayList(5);
    private float m_fTickTime;
    private long m_lLocalTimeAdjust;
    private long m_lNetWorkDeltaTicks;
    private long m_lServerTicks;
    private int m_nGetServerTimeCountRemain;
    private static readonly DateTime time197011 = new DateTime(1970, 1, 1);

    public override void PostInit()
    {
        this.clear();
    }

    public void clear()
    {
        this.m_lLocalTimeAdjust = 0L;
        this.m_lServerTicks = 0L;
        this.m_lNetWorkDeltaTicks = 0L;
        this.m_nGetServerTimeCountRemain = 5;
        this.m_DeltaArray.Clear();
        this.m_fTickTime = -1f;
    }

    public DateTime GetServerTime()
    {
        return new DateTime(this.GetServerTimeTicks());
    }

    public DateTime GetServerTimeChina()
    {
        return this.GetServerTime().AddHours(8.0);
    }

    public long GetServerTimeTicks()
    {
        return (((DateTime.UtcNow.Ticks - this.m_lLocalTimeAdjust) + this.m_lServerTicks) + this.m_lNetWorkDeltaTicks);
    }

    public long GetServerTimeTicks1970()
    {
        return (this.GetServerTimeTicks() - time197011.Ticks);
    }

    public void HandleGetServerTimeResp(ServerTimeResp msg)
    {
        this.SetServerTimeMills(msg.getServerTime());
        long num = (DateTime.UtcNow.Ticks - msg.getClientTime()) / 2L;
        this.m_DeltaArray.Add(num);
        this.m_nGetServerTimeCountRemain--;
        if (this.m_nGetServerTimeCountRemain <= 0)
        {
            this.m_DeltaArray.Sort();
            long num2 = (long) this.m_DeltaArray[this.m_DeltaArray.Count / 2];
            long num3 = 0L;
            int num4 = 0;
            for (int i = 0; i < this.m_DeltaArray.Count; i++)
            {
                long num6 = (long) this.m_DeltaArray[i];
                if ((num6 - num2) < (1.5 * num2))
                {
                    num3 += num6;
                    num4++;
                }
            }
            this.m_lNetWorkDeltaTicks = num3 / ((long) num4);
            this.m_fTickTime = -1f;
        }
        else
        {
            this.m_fTickTime = 5f;
        }
    }

    public void SetServerTimeMills(long time)
    {
        if (this.m_lServerTicks == 0)
        {
            this.m_lLocalTimeAdjust = DateTime.UtcNow.Ticks;
            this.m_lServerTicks = (time * 10000L) + time197011.Ticks;
        }
    }

    public void SendGetServerTime()
    {
        ServerTimeReq req = new ServerTimeReq();
        req.setClientTime(System.DateTime.UtcNow.Ticks);
        Utility.SendNetPacket(MSGID_C2S.C2S_GET_SERVER_TIME_REQ, req);
    }

    public void Update()
    {
        if (this.m_fTickTime >= 0f)
        {
            this.m_fTickTime -= Time.deltaTime;
            if (this.m_fTickTime <= 0f)
            {
                this.SendGetServerTime();
            }
        }
    }

    public long NetWorkDeltaMills
    {
        get
        {
            return (this.m_lNetWorkDeltaTicks / 10000L);
        }
    }
}
