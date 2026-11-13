using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ReceiveMessageOfMission :  ControlBase, EventManager.EventProcessInterface {

    public ReceiveMessageOfMission()
        : base()
    {
        
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        
    }

    /// <summary>
    /// 获取任务列表
    /// </summary>
    /// <param name="messageBody"></param>
    public void GetTaskListResp(MessageBody messageBody)
    {
        GetTaskListResp resp = messageBody as GetTaskListResp;
        //假设等级数值
        int level = RoleInfo.title;
        if (resp != null)
        {
            List<Mission> list = new List<Mission>();
            Mission m = null;
            foreach (TaskInfo task in resp.getList())
            {
                MissionInfo mi = XMLManager.Mission.GetTaskById(task.getTaskNo());
                if (mi == null)
                    continue;
                switch (task.getStatus())
                {
                    case 0:
                        if (level >= mi.MinDegree)
                            m = new Mission(task.getTaskNo(), Mission.State.NotAccept, 0);
                        else
                        {
                            //设计变更：服务器会将所有没有前置的任务也一同发送过来，故客户端需要对这些任务进行判断，并不显示在任务面板上
                            if (XMLManager.Mission.GetTaskById(mi.PrevId) == null)
                                m = null;
                            else
                                m = new Mission(task.getTaskNo(), Mission.State.Substandard, 0);//原始就只需要这一句， 下面也无需对m是否null判断
                        }
                        break;
                    case 1:
                        m = new Mission(task.getTaskNo(), Mission.State.Incomplete, task.getTargetNum());
                        break;
                    case 2:
                        m = new Mission(task.getTaskNo(), Mission.State.CompleteEnsure, task.getTargetNum());
                        break;
                    default:
                        continue;
                }
                if(m != null)
                    list.Add(m);
            }
            MissionListManager.InitMissionList(list);
        }
    }
    /// <summary>
    ///任务刷新
    /// </summary>
    /// <param name="messageBody"></param>
    public void TaskUpdate(MessageBody messageBody)
    {
        Debug.Log("TaskUpdate");
        RefreshTaskResp response = messageBody as RefreshTaskResp;
        if (response != null)
        {
            foreach (TaskInfo task in response.getList())
            {
                Debug.Log("task.getTaskNo() = " + task.getTaskNo() + "; task.getTargetNum() = " + task.getTargetNum() + "; task.getStatus() = " + task.getStatus());
                int index = MissionListManager.FindMissionIndex(task.getTaskNo());
                if (index != -1)
                {
                    MissionListManager.Missions[index].ChangeProgressTo(task.getTargetNum());
                }
                else
                {
                    Debug.Log("TaskUpdate, index == -1, not found the mission in cache");
                    Mission m = null;
                    MissionInfo mi = XMLManager.Mission.GetTaskById(task.getTaskNo());
                    if (mi == null)
                        continue;
                    switch (task.getStatus())
                    {
                        case 0:
                            if (RoleInfo.title >= mi.MinDegree)
                                m = new Mission(task.getTaskNo(), Mission.State.NotAccept, 0);
                            else
                            {
                                m = new Mission(task.getTaskNo(), Mission.State.Substandard, 0);//原始就只需要这一句， 下面也无需对m是否null判断
                            }
                            break;
                        case 1:
                            m = new Mission(task.getTaskNo(), Mission.State.Incomplete, task.getTargetNum());
                            break;
                        case 2:
                            m = new Mission(task.getTaskNo(), Mission.State.CompleteEnsure, task.getTargetNum());
                            break;
                        default:
                            continue;
                    }
                    MissionListManager.AddMission(m);
                    MissionListManager mlm = MissionListManager.GetInstance();
                    if (mlm != null)
                        mlm.RefreshAll();
                }
            }
        }
    }

    /// <summary>
    /// 接受/放弃 任务响应
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnAcceptTaskResp(MessageBody messageBody)
    {
        AcceptTaskResp response = messageBody as AcceptTaskResp;
        if (response != null && response.getResult() == 1)
        {
            //1-接受 2-放弃
            if (response.getFlag() == 1)
                MissionListManager.Missions[MissionListManager.indexDelay].SwitchState(Mission.State.Incomplete);
            else
                MissionListManager.Missions[MissionListManager.indexDelay].SwitchState(Mission.State.NotAccept);//.GiveupProgress();//
        }
        
    }
    /// <summary>
    /// 完成任务获取奖励响应
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnCompleteTaskResp(MessageBody messageBody)
    {
        CompleteTaskResp response = messageBody as CompleteTaskResp;
        if (response != null && response.getResult() == 1)
        {
            int missionIndex = MissionListManager.FindMissionIndex(response.getMissionId());
            Debug.Log("response.getMissionId() = " + response.getMissionId() + ", missionIndex = " + missionIndex);
            if (missionIndex != -1)
                MissionListManager.CompleteMission(missionIndex);
            //MissionListManager.CompleteMission(MissionListManager.FindMissionIndex(MissionListManager.reqMissionIds.Dequeue()));//MissionListManager.indexDelay);//12.17
        }
        MissionListManager mlm = MissionListManager.GetInstance();
        if (mlm != null)
            mlm.RefreshAll();
        Debug.Log("OnCompleteTaskResp");
        //11.19
        DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.MissionComplete;
        GameObject viewObject = GUIManager.Instance.GetUIView(UIConfig.DelayTimeTipsPanel);
        if (viewObject)
        {
            viewObject.GetComponent<DelayTimeTipsControl>().SetPanel();
        }
    }
}
