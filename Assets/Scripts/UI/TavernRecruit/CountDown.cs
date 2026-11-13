using UnityEngine;
using System.Collections;
using System.Text;

public class CountDown : MonoBehaviour {
    protected float coroutineInterval = 1f;
    public delegate void CountFinished();
    /// <summary>
    /// 计时结束代理处理事件，如发送刷新请求命令等
    /// </summary>
    public CountFinished countFinished;

    protected int periodIntervalSecond = 1;//间隔多少秒刷新
    protected int tempPeriodIntervalSecond;

    public int PeriodIntervalSecond
    {
        get
        {
            return periodIntervalSecond;
        }
        set
        {
            if (value < 1)
            {
                periodIntervalSecond = 1;
            }
            else
            {
                periodIntervalSecond = value;
            }
        }
    }
    public delegate void PeriodCycleEvent();
    public PeriodCycleEvent periodCycleEvent;//间隔多少秒刷新的事件
    protected bool countFinish = false;
    protected UILabel timeLabel;
    protected Time myTime;

    public struct Time
    {
        private int hour;
        private int minute;
        private int second;
        /// <summary>
        /// 用时分秒初始化时间结构体，分秒超过60将被巡回截取小于60部分
        /// </summary>
        /// <param name="hour">时</param>
        /// <param name="minute">分</param>
        /// <param name="second">秒</param>
        public Time(int hour, int minute, int second)
        {
            this.hour = hour;
            if (minute > 60)
                minute = (int)Mathf.Repeat(minute, 60);
            if (second > 60)
                second = (int)Mathf.Repeat(second, 60);
            this.minute = minute;
            this.second = second;
        }

        /// <summary>
        /// 用总的秒数初始化时间结构体
        /// </summary>
        /// <param name="totalSeconds"></param>
        public Time(int totalSeconds)
        {
            int hour = totalSeconds / 3600;
            int minute = totalSeconds / 60 - hour * 60;
            int second = totalSeconds - hour * 3600 - minute * 60;
            this.hour = hour;
            this.minute = minute;
            this.second = second;
        }

        public static Time operator -(Time time1, Time time2)
        {
            int second = time1.second - time2.second;
            if (second < 0)
            {
                second += 60;
                time1.minute--;
                if (time1.minute < 0)
                {
                    time1.minute += 60;
                    time1.hour--;
                }
            }
            int minute = time1.minute - time2.minute;
            if (minute < 0)
            {
                minute += 60;
                time1.hour--;
            }
            return new Time(time1.hour, minute, second);
        }

        public bool Elapse(int elapseSeconds)
        {
            int leftSeconds = (this.hour * 60 + this.minute) * 60 + this.second - elapseSeconds;
            if (leftSeconds > 0)
            {
                int hour = leftSeconds / 3600;
                int minute = leftSeconds / 60 - hour * 60;
                int second = leftSeconds - hour * 3600 - minute * 60;
                this.hour = hour;
                this.minute = minute;
                this.second = second;
                return true;
            }
            else
            {
                this.hour = 0;
                this.minute = 0;
                this.second = 0;
                return false;
            }

        }
        /// <summary>
        /// 倒计时函数，调用一次对时间结构体本身减interval
        /// </summary>
        /// <param name="interval"></param>
        /// <returns>是否计时结束</returns>
        public bool TimeCountDown(int interval)
        {
            if (interval <= 0)
                return true;
            this.second -= interval;
            if (this.second < 0)
            {
                this.second += 60;
                this.minute -= 1;
                if (this.minute < 0 )
                {
                    this.minute += 60;
                    this.hour -= 1;
                    if (this.hour < 0)
                    {
                        this.second = 0;
                        this.minute = 0;
                        this.hour = 0;
                        return true;
                    }
                }
            }
            if (this.hour == 0 && this.minute == 0 && this.second == 0)
                return true;
            return false;
        }

        public bool TimeCountDown()
        {
            return TimeCountDown(1);
        }
        /// <summary>
        /// 打印时间，格式为: "00:00:00"
        /// </summary>
        /// <returns></returns>
        public string PrintTime()
        {
            StringBuilder sb = new StringBuilder();
            if (this.hour < 10)
                sb.Append(0);
            sb.Append(this.hour);
            sb.Append(":");
            if (this.minute < 10)
                sb.Append(0);
            sb.Append(this.minute);
            sb.Append(":");
            if (this.second < 10)
                sb.Append(0);
            sb.Append(this.second);

            return sb.ToString();
        }

        public string PrintCountDown(out bool finish)
        {
            finish = TimeCountDown();
            return PrintTime();
        }
    }

	// Use this for initialization
	void Start () {
        timeLabel = GetComponent<UILabel>();
	}

    void OnEnable()
    {
        if(timeLabel == null)
            timeLabel = GetComponent<UILabel>();
        if(timeLabel != null)
            timeLabel.text = myTime.PrintTime();
        countFinish = false;
        StartCoroutine(RefreshTime());
    }

    void OnDisable()
    {
        //if (timeLabel != null)
        //    timeLabel.text = "";
    }

    protected virtual IEnumerator RefreshTime()
    {
        if (!countFinish)
        {
            while (enabled)
            {
                yield return new WaitForSeconds(coroutineInterval);
                if(timeLabel != null)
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
                    if(countFinished != null)
                        countFinished();
                    enabled = false;
                }
            }
        }
    }

    /// <summary>
    /// 开始计时
    /// </summary>
    /// <param name="totalSeconds">总时间(秒)</param>
    /// <param name="periodIntervalBeginSecond">开始时间(秒),默认值 0</param>
    public void StartCount(int totalSeconds, int periodIntervalBeginSecond = 0)
    {
        myTime = new Time(totalSeconds);
        if (timeLabel != null)
            timeLabel.text = myTime.PrintTime();
        enabled = true;
        tempPeriodIntervalSecond = periodIntervalBeginSecond;
    }

    public void StartCount(int hour, int minute, int second)
    {
        myTime = new Time(hour, minute, second);
        if (timeLabel != null)
            timeLabel.text = myTime.PrintTime();
        enabled = true;
        tempPeriodIntervalSecond = 0;
    }
}
