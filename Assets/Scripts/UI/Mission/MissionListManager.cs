using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MissionListManager : MonoBehaviour {

    private static MissionListManager mInstance;

    public GameObject missionPrefab;

    public GameObject allMissionCompleted;

    //missions 和missionItems一一对应，更详细地说，missionItems是在每次打开窗口时根据missions动态地生成表现，而missions理论上只需要在登录时获取一次，之后只是对该list的添加或删除或修改
    private static List<Mission> missions = new List<Mission>();
    //private static bool isInit = false;

    public static int indexDelay = -1;
    /// <summary>
    /// 由于可能出现频繁点击请求（提交任务），服务端返回顺序和延迟导致indexDelay的指向异常（囤积完成任务，点完成出现新的待提交完成任务，再返回原完成响应，频繁时会少删除完成项），故作队列使之能保存多个等待响应的请求
    /// </summary>
    public static Queue<int> reqMissionIds = new Queue<int>();

    private List<MissionItem> missionItems = new List<MissionItem>();

    private int selectedIndex = 0;

    public MissionDesc mDesc;

    public static List<Mission> Missions
    {
        get
        {
            return MissionListManager.missions;
        }
    }
    /// <summary>
    /// 使missions 列表只能被赋值一次，之后只能对元素进行操作
    /// </summary>
    /// <param name="list"></param>
    public static void InitMissionList(List<Mission> list)
    {
        if(list == null)// || list.Count == 0)
            return;
        //if (!isInit)
        //{
        missions.Clear();
        missions.AddRange(list);
        foreach (Mission m in missions)
        {
            m.stateDidChange += MissionListManager.MissionDidChanged;
            m.stateDidChange += MissionFacade.MissionDidChanged;
        }
        //    isInit = true;
        //}
    }

    public static MissionListManager GetInstance()
    {
        if (mInstance == null)
            mInstance = FindObjectOfType(typeof(MissionListManager)) as MissionListManager;
        return mInstance;
    }

    void Awake()
    {
        mInstance = this;
    }

    void OnDestroy() { mInstance = null; }

    // Use this for initialization
	void Start () {
        if (missionPrefab == null)
            missionPrefab = transform.parent.Find("MissionItemPrefab").gameObject;
        if (mDesc == null)
            mDesc = FindObjectOfType(typeof(MissionDesc)) as MissionDesc;//transform.parent.FindChild("MissionDesc").GetComponent<MissionDesc>();
        if (allMissionCompleted == null)
            allMissionCompleted = transform.parent.Find("AllCompleted").gameObject;
        //Test-------------
        //XMLManager.Create();
        //List<Mission> mlist = new List<Mission>();
        //Mission mi = new Mission(510001, Mission.State.CompleteEnsure, 20);
        //mlist.Add(mi);
        //InitMissionList(mlist);
        //-----------------
        missions.Sort(Mission.DemandSort);
        RefreshAll();
	}

    public int SelectedIndex
    {
        get
        {
            return this.selectedIndex;
        }
    }

    public void ShowDesc(int index)
    {
        if (index >= 0 && index < missions.Count)
        {
            selectedIndex = index;
            mDesc.SetDesc(missions[index]);
        }
    }

    public void RefreshAll()
    {
        if (missions.Count == 0)
        {
            allMissionCompleted.SetActive(true);
            return;
        }
        allMissionCompleted.SetActive(false);
        //以下代码是为了建立显示用的列表条目实体，考虑到复用性故先找到已存在的条目实体，并通过active 设false和 实例化新的 来匹配需要个数，这样的好处是不用过多的新建和销毁实例
        MissionItem[] mItems = GetComponentsInChildren<MissionItem>(true);
        missionItems.Clear();
        if (mItems.Length >= missions.Count)
        {
            for (int i = 0; i < missions.Count; ++i)
            {
                missionItems.Add(mItems[i]);
                mItems[i].gameObject.SetActive(true);
            }
            for (int j = missions.Count; j < mItems.Length; ++j)
            {
                mItems[j].gameObject.SetActive(false);
            }
        }
        else
        {
            if (mItems != null && mItems.Length >= 1)
                missionItems.AddRange(mItems);
            int forEnd = (mItems != null) ? missions.Count - mItems.Length : missions.Count;
            Debug.Log("forEnd = " + forEnd);
            for (int i = 0; i < forEnd; ++i)
            {
                GameObject go = NGUITools.AddChild(gameObject, missionPrefab);
                go.SetActive(true);
                missionItems.Add(go.GetComponent<MissionItem>());
            }
        }

        //设置各个任务条目的显示
        for (int i = 0; i < missions.Count; ++i)
        {
            missionItems[i].SetContent(missions[i]);
            missionItems[i].index = i;
            missionItems[i].name = "Task" + i.ToString().PadLeft(3, '0');
        }
        UIGrid grid = GetComponent<UIGrid>();
        if (grid)
            grid.Reposition();
        //变动：适应于 -- 追加 10.26
        if ((missions.Count > 0) && (missions.Count == selectedIndex))
        {
            missionItems[selectedIndex - 1].SelectThis();
        }
        Debug.Log("ShowDesc(selectedIndex); : selectedIndex = " + selectedIndex);
        ShowDesc(selectedIndex);
    }

    public static void AddMission(Mission mission)
    {
        if (!missions.Contains(mission))
        {
            missions.Add(mission);
            mission.stateDidChange += MissionListManager.MissionDidChanged;
            mission.stateDidChange += MissionFacade.MissionDidChanged;
        }
    }

    public static void GiveupMission(int index)
    {
        Debug.Log("MissionListManager - GiveupMission");
        AcceptTaskReq request = new AcceptTaskReq();
        request.setTaskNo(missions[index].BaseInfo.Id);
        request.setFlag(2);
        Utility.SendNetPacket(MSGID_C2S.C2S_TASK_ACCEPT_REQ, request);
        indexDelay = index;
    }

    public static void CompleteMission(int index)
    {
        missions[index].SwitchState(Mission.State.Complete);
        //int nextId = missions[index].BaseInfo.NextId;
        //missions.RemoveAt(index);
        //int level = 10;
        //MissionInfo mi = XMLManager.Mission.GetTaskById(nextId);
        //if (mi != null)
        //{
        //    Mission m = null;
        //    //接取任务需要等级 小于等于 人物等级， 则自动接取，任务状态为 进行中， 否则任务状态为 不满足条件
        //    if (mi.MinDegree <= level)
        //        m = new Mission(nextId, Mission.State.Incomplete, 0);
        //    else
        //        m = new Mission(nextId, Mission.State.Substandard, 0);

        //    missions.Insert(index, m);
        //}
        ////因为更新了任务对象list，如果任务面板打开中，则刷新该对象对应的条目
        //MissionListManager mlm = MissionListManager.GetInstance();
        //if (mlm != null)
        //{

        //}
    }

    public static void Update4LevelUp(int prevLevel, int curLevel)
    {
        foreach (Mission mission in missions)
        {
            if (mission.BaseInfo.MinDegree < curLevel && mission.NowState == Mission.State.Substandard)
                mission.SwitchState(Mission.State.NotAccept);
        }
        List<MissionInfo> missionInfos = XMLManager.Mission.GetAcceptableTask(prevLevel, curLevel);
        if (missionInfos.Count == 0)
            return;
        foreach (MissionInfo mi in missionInfos)
        {
            if (FindMissionIndex(mi.Id) == -1)
                missions.Add(new Mission(mi.Id, Mission.State.Incomplete, 0));
        }
    }

    private static void MissionDidChanged(Mission mission)
    {
        //if (MissionListManager.GetInstance() != null)
        //    return;
        Debug.Log("MissionListManager - MissionDidChanged");
        int index = missions.IndexOf(mission);
        if (index != -1)
        {
            MissionListManager mlm = MissionListManager.GetInstance();
            if (mission.NowState == Mission.State.Complete)
            {
                int nextTaskId = mission.BaseInfo.NextId;
                missions.Remove(mission);
                MissionInfo mi = XMLManager.Mission.GetTaskById(nextTaskId);
                if (mi != null)
                {
                    //假设数值，后期从角色信息中获取真实
                    int level = RoleInfo.title ;
                    Mission m = null;
                    if (FindMissionIndex(nextTaskId) == -1)
                    {
                        if (mi.MinDegree <= level)
                            m = new Mission(nextTaskId, Mission.State.Incomplete, 0);
                        else
                            m = new Mission(nextTaskId, Mission.State.Substandard, 0);

                        missions.Insert(index, m);
                        m.stateDidChange += MissionListManager.MissionDidChanged;
                        m.stateDidChange += MissionFacade.MissionDidChanged;
                        //}
                        if (mlm)
                        {
                            mlm.missionItems[index].SetContent(m);
                            if (index == mlm.selectedIndex)
                            {
                                mlm.mDesc.SetDesc(m);
                            }
                        }
                    }//---之前上面那个判断在外层
                        //10.23 新增 处理 服务器 先 增加 新任务，后 删除 完成任务 的情况
                    else
                    {
                        if (mlm)
                        {
                            mlm.missionItems[index].gameObject.SetActive(false);
                            mlm.missionItems.RemoveAt(index);
                            if (mlm.missionItems.Count > index)
                            {
                                for (int i = index + 1; i < mlm.missionItems.Count; i++)
                                {
                                    mlm.missionItems[i].IndexStep(false);
                                }
                            }
                            //重排所有任务项
                            UIGrid grid = mlm.GetComponent<UIGrid>();
                            if (grid)
                                grid.Reposition();
                            Debug.Log("Date : 10.23 ---- index = " + index + ", mlm.selectedIndex = " + mlm.selectedIndex);
                            if (index == mlm.selectedIndex)
                            {
                                if (missions.Count > index)
                                    mlm.mDesc.SetDesc(missions[index]);
                                else if (missions.Count != 0)
                                    mlm.mDesc.SetDesc(missions[index - 1]);
                                else
                                    Debug.Log("No mission left!");//应将desc置空，暂时不用
                            }
                        }
                    }
                    //end add 10.23
                }
                else
                {
                    missions.Remove(mission);

                    if (mlm)
                    {
                        mlm.missionItems[index].gameObject.SetActive(false);
                        mlm.missionItems.RemoveAt(index);
                        if (mlm.missionItems.Count > index)
                        {
                            for (int i = index + 1; i < mlm.missionItems.Count; i++)
                            {
                                mlm.missionItems[i].IndexStep(false);
                            }
                        }
                        //重排所有任务项
                        UIGrid grid = mlm.GetComponent<UIGrid>();
                        if (grid)
                            grid.Reposition();

                        if (index == mlm.selectedIndex)
                        {
                            if (missions.Count > index)
                                mlm.mDesc.SetDesc(missions[index]);
                            else if (missions.Count != 0)
                                mlm.mDesc.SetDesc(missions[index - 1]);
                            else
                                Debug.Log("No mission left!");//应将desc置空，暂时不用
                        }
                    }
                }
                //显示任务描述任务：若移除完成项不是最后一项，则显示同一index下的新项，否则就显示前一项
                //if (missions.Count > index)
                //    mDesc.SetDesc(missions[index]);
                //else if (missions.Count != 0)
                //    mDesc.SetDesc(missions[index - 1]);
                //else
                    //Debug.Log("No mission left!");//应将desc置空，暂时不用
            }
            else
            {
                if (mlm)
                {
                    //mlm.missionItems[index].SetStateIcon(mission);
                    Debug.Log("mlm.missionItems[index].SetContent(mission)");
                    mlm.missionItems[index].SetContent(mission);
                    if (index == mlm.selectedIndex)
                    {
                        mlm.mDesc.SetDesc(mission);
                    }
                }
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns>返回找到的id为id的任务在missions list中的索引位置, 未找到则返回-1</returns>
    public static int FindMissionIndex(int id)
    {
        for (int i = 0; i < missions.Count; ++i)
        {
            if (missions[i].BaseInfo.Id == id)
                return i;
        }
        return -1;
    }

    /// <summary>
    /// 以下三个函数为按钮事件，设计成只能被持有按钮触发的MissionDesc调用
    /// </summary>
    /// <param name="md"></param>
    public void AcceptTaskReq(MissionDesc md)
    {
        if (md == mDesc)
        {
            int missionId = missions[selectedIndex].BaseInfo.Id;
            AcceptTaskReq request = new AcceptTaskReq();
            request.setTaskNo(missionId);
            request.setFlag(1);
            Utility.SendNetPacket(MSGID_C2S.C2S_TASK_ACCEPT_REQ, request);
            indexDelay = selectedIndex;
            
        }
    }

    public void PathFinding(MissionDesc md)
    {
        if (md == mDesc)
        {
            //估计要调用某外部函数 orz
            //预先提供地图id
            Debug.Log("PathFinding - selectedIndex = " + selectedIndex);
            int mapId = missions[selectedIndex].BaseInfo.TargetSceneId;
            MissionTrackParam param = new MissionTrackParam();
            param.LevelId = mapId;
            //10.28 在PVE场景中必须发送离开请求服务器才更新它那边的玩家所在区域
            if (Application.loadedLevelName.Equals("2_GamePVE"))
                Utility.SendNetPacket(MSGID_C2S.C2S_PVE_LEAVE_LEVEL_REQ, null);
            //END ADD
            EventManager.PostEvent(ObjectEvent.PVE_INTO_WORLD_MAP, param);
        }
    }

    public void CompleteTaskReq(MissionDesc md)
    {
        if (md == mDesc)
        {
            int missionId = missions[selectedIndex].BaseInfo.Id;
            CompleteTaskReq request = new CompleteTaskReq();
            request.setTaskNo(missionId);
            int packageStatus = (GUIManager.Instance.GetUIView(UIConfig.BackpackPanel) != null) ? 1 : 0;
            request.setPackageStatus(packageStatus);
            Utility.SendNetPacket(MSGID_C2S.C2S_TASK_COMPLETE_REQ, request);
            reqMissionIds.Enqueue(missionId);
            indexDelay = selectedIndex;
        }
    }
}
