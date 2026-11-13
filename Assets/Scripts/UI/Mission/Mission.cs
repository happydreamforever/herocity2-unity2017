using UnityEngine;
using System.Collections;
using System.Text;
using System.Collections.Generic;

public class Mission 
{
    public enum State
    {
        Substandard = 0,//未满足等级要求
        NotAccept = 1,//未接取
        Incomplete = 2,//未完成
        CompleteEnsure = 3,//完成待确认
        Complete = 4 //完成
    }

    public delegate void MissionStateDidChange(Mission mission);

    private MissionInfo missionInfo;
    private State currentState;
    private State previousState;
    private MissionProgress progress;
    public MissionStateDidChange stateDidChange;

    public Mission(int id, State state, int currentProgress)
    {
        this.missionInfo = XMLManager.Mission.GetTaskById(id);
        this.currentState = state;
        if (state == State.Incomplete || state == State.CompleteEnsure)
        {
            //MissionInfo.Type -- 1.表示杀怪2.表示收集道具3.特殊4.通关战场  --<特殊>暂时未考虑
            switch (missionInfo.Type)
            {
                case 1:
                case 2:
                    if (currentProgress > missionInfo.TargetNum)
                        currentProgress = missionInfo.TargetNum;
                    progress = new MissionProgress(missionInfo.TargetNum, currentProgress);
                    break;
                case 3:
                case 4:
                    progress = new MissionProgress(1, currentProgress);
                    break;
                default:
                    break;
            }
        }
        else
        {
            progress = null;
        }
    }

    public MissionInfo BaseInfo
    {
        get
        {
            return this.missionInfo;
        }
    }

    public State NowState
    {
        get
        {
            return this.currentState;
        }
    }

    public void SwitchState(State targetState)
    {
        previousState = currentState;
        switch (targetState)
        {
            case State.Substandard:
                return;
            case State.NotAccept:
                Giveup();
                break;
            case State.Incomplete:
            case State.CompleteEnsure:
            case State.Complete:
                if ((int)targetState - (int)currentState == 1)
                {
                    currentState = targetState;
                    if (progress == null) progress = new MissionProgress(this.BaseInfo.TargetNum);
                }
                break;
            default:
                break;
        }
        if ((previousState != currentState) && stateDidChange != null)
            stateDidChange(this);

    }

    public void GiveupProgress()
    {
        if (currentState == State.Incomplete || currentState == State.CompleteEnsure)
        {
            previousState = currentState;
            currentState = State.Incomplete;
            this.progress = new MissionProgress(this.BaseInfo.TargetNum);
            if ((previousState != currentState) && stateDidChange != null)
                stateDidChange(this);
        }
    }

    public void ImproveProgress(int degree)
    {
        if (progress != null)
            progress.Improve(degree);
        if (progress.IsFinished)
            SwitchState(State.CompleteEnsure);
    }

    public void ChangeProgressTo(int to)
    {
        if (progress != null)
            progress.To(to);
        else
            progress = new MissionProgress(this.BaseInfo.TargetNum);
        if (progress.IsFinished)
            SwitchState(State.CompleteEnsure);
    }

    public string ProgressDesc()
    {
        if (this.progress == null)
            return "";
        StringBuilder sb = new StringBuilder();
        sb.Append(ProgressColorStr());
        //MissionInfo.Type -- 1.表示杀怪2.表示收集道具3.特殊4.通关战场  --<特殊>暂时未考虑
        switch (this.BaseInfo.Type)
        {
            case 1:
                //MonsterInfo mi = XMLManager.Monster.getMonsterInfo(this.BaseInfo.TargetId.ToString());
                //if (mi != null)
                //    sb.Append(mi.Name);
                ArmyInfo ai = XMLManager.ArmyInfo.GetArmyById(this.BaseInfo.TargetId);
                if (ai != null)
                    sb.Append(ai.getName());
                break;
            case 2:
                //。根据id号段 还要分装备和道具道具。。。。
                BaseItem item = XMLManager.Item.GetItemById(this.BaseInfo.TargetId);
                //Equipment em = XMLManager.Equip.GetItemById(this.BaseInfo.TargetId);
                if (item != null)
                    sb.Append(item.Name);
                break;
            case 4:
                MissionMapXMLInfo mm = XMLManager.MissionMap.GetMissionMapInfo(this.BaseInfo.TargetId);
                if (mm != null)
                    sb.Append(mm.Name);
                break;
            default:
                break;
        }
        sb.Append(":");
        //sb.Append("(");
        sb.Append(this.progress.ToString());
        //sb.Append(")[-]");
        
        return sb.ToString();
    }

    private string ProgressColorStr()
    {
        string color = null;
        switch (NowState)
        {
            case State.Substandard:
            case State.NotAccept:
                color = "[969696]";
                break;
            case State.Incomplete:
                color = "[FF0000]";
                break;
            case State.CompleteEnsure:
                color = "[00FF00]";
                break;
            case State.Complete:
            default:
                color = "[FFFFFF]";
                break;
        }
        return color;
    }

    public string TitleColorStr()
    {
        string color = null;
        switch (NowState)
        {
            case State.Substandard:
                color = "[FF0000]";
                break;
            case State.NotAccept:
                color = "[FFFFFF]";
                break;
            case State.Incomplete:
                color = "[FFFF00]";
                break;
            case State.CompleteEnsure:
                color = "[00FF00]";
                break;
            case State.Complete:
            default:
                color = "[FFFFFF]";
                break;
        }
        return color;
    }

    void Giveup()
    {
        if (currentState == State.Incomplete || currentState == State.CompleteEnsure)
        {
            currentState = State.NotAccept;
            progress = null;
        }
    }

    /// <summary>
    /// 处理任务对象内部字段变化，而如奖励发放、刷出新任务、消去已领取奖励得任务等操作 需要 任务管理类MissionListManager 去执行
    /// </summary>
    void Complete()
    {

    }
    /// <summary>
    /// 排序规则为先按任务线分:主线>支线>活动，再按任务状态分：完成>进行中>未接取>不满足条件，最后按接受等级 从小到大
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static int DemandSort(Mission a, Mission b)
    {
        if (a == null || b == null)
        {
            return 0;
        }
        int ia = a.BaseInfo.Line * 1000;
        int ib = b.BaseInfo.Line * 1000;
        if (ia == ib)
        {
            ia += ((int)State.Complete - (int)a.NowState) * 100;
            ib += ((int)State.Complete - (int)b.NowState) * 100;
            if (ia == ib)
            {
                ia += a.BaseInfo.MinDegree;
                ib += b.BaseInfo.MinDegree;
            }
        }

        if (ia < ib)
            return -1;
        else if (ia > ib)
            return 1;
        else
            return 0;
    }

    public static int FacadeSort(Mission a, Mission b)
    {
        if (a == null || b == null)
        {
            return 0;
        }
        int ia = ((int)State.Complete - (int)a.NowState) * 1000;
        int ib = ((int)State.Complete - (int)b.NowState) * 1000;
        if (ia == ib)
        {
            ia += a.BaseInfo.Line * 100;
            ib += b.BaseInfo.Line * 100;
            if (ia == ib)
            {
                ia += a.BaseInfo.MinDegree;
                ib += b.BaseInfo.MinDegree;
            }
        }

        if (ia < ib)
            return -1;
        else if (ia > ib)
            return 1;
        else
            return 0;
    }
}
