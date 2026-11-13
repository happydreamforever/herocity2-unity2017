using UnityEngine;
using System.Collections;

/// <summary>
/// 防加速机制的倒计时
/// 增加程序后台时的处理
/// </summary>
public class CountDownEx : CountDown {
    //前一次计时显示秒的时间
    private float preSecondTime;
    private float appPauseTime;
    public UILabel TimeLabel
    {
        get
        {
            if (timeLabel == null)
                timeLabel = GetComponent<UILabel>();
            return timeLabel;
        }
    }
    public void StartCount(int totalSeconds, float startTime, int periodIntervalBeginSecond = 0)
    {
        coroutineInterval = 0.3f;
        this.preSecondTime = startTime;
        myTime = new Time(totalSeconds);
        if (timeLabel != null)
            timeLabel.text = myTime.PrintTime();
        enabled = true;
        tempPeriodIntervalSecond = periodIntervalBeginSecond;
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            appPauseTime = UnityEngine.Time.realtimeSinceStartup;
        }
        else
        {
            myTime.Elapse((int)(UnityEngine.Time.realtimeSinceStartup - appPauseTime));
        }
    }

    protected override IEnumerator RefreshTime()
    {
        if (!countFinish)
        {
            while (enabled)
            {
                yield return new WaitForSeconds(coroutineInterval);
                if (UnityEngine.Time.realtimeSinceStartup - preSecondTime > 1)
                {
                    preSecondTime = UnityEngine.Time.realtimeSinceStartup;
                    if (timeLabel != null)
                        timeLabel.text = myTime.PrintCountDown(out countFinish);
                    else
                        myTime.PrintCountDown(out countFinish);

                    tempPeriodIntervalSecond++;
                    if (tempPeriodIntervalSecond >= periodIntervalSecond)
                    {
                        tempPeriodIntervalSecond = 0;
                        if (periodCycleEvent != null)
                            periodCycleEvent();
                    }
                    if (countFinish)
                    {
                        if (countFinished != null)
                            countFinished();
                        enabled = false;
                    }
                }
            }
        }
    }
}
