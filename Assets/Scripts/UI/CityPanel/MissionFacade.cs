using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MissionFacade : MonoBehaviour {

    public UILabel label;
    public Collider finding;

    private static MissionFacade mInstance;
    private int index;
	// Use this for initialization
	void Start () {
        if (!label)
            label = transform.Find("Label").GetComponent<UILabel>();
        if (!finding)
            finding = transform.Find("Label").GetComponent<Collider>();
        SetFacade();
        UIEventListener.Get(finding.gameObject).onClick += OnPathFinding;
	}

    void Awake()
    {
        mInstance = this;
    }
    void OnDestroy()
    {
        mInstance = null;
    }

    public static MissionFacade GetInstance()
    {
        if (mInstance == null)
            mInstance = FindObjectOfType(typeof(MissionFacade)) as MissionFacade;
        return mInstance;
    }

    private void OnPathFinding(GameObject go)
    {
        int mapId = MissionListManager.Missions[index].BaseInfo.TargetSceneId;
        MissionTrackParam param = new MissionTrackParam();
        param.LevelId = mapId;
        EventManager.PostEvent(ObjectEvent.PVE_INTO_WORLD_MAP, param);
        //最终调用外部接口来跳转到关卡选择界面的指定关卡口
    }

    /// <summary>
    /// 改变任务图标外观显示和点击事件所指向的任务
    /// </summary>
    public void SetFacade()
    {
        if (MissionListManager.Missions.Count == 0)
            return;
        //取到已完成的， 主>支>活>の， 等级由小到大中的第一个，显示到主界面上
        List<Mission> tmpMission = new List<Mission>(MissionListManager.Missions);
        tmpMission.Sort(Mission.FacadeSort);
        index = MissionListManager.FindMissionIndex(tmpMission[0].BaseInfo.Id);
        label.text = tmpMission[0].TitleColorStr() + tmpMission[0].BaseInfo.Name + "[-]";
        EnglishUILayout.FitSingleLine(label, 185f, 16f);
        finding.enabled = false;
        //先屏蔽掉，如上
        //BoxCollider collider = finding as BoxCollider;
        //collider.size = new Vector3(label.relativeSize.x, label.relativeSize.y, 0);

        MissionFinishPrompt(tmpMission[0]);
        tmpMission = null;

        
        //旧需求： 找到列表里首个主线任务并显示
        //for (int i = 0; i < MissionListManager.Missions.Count; i++)
        //{
        //    if (MissionListManager.Missions[i].BaseInfo.Line == 1)
        //    {
        //        index = i;
        //        label.text = MissionListManager.Missions[i].TitleColorStr() + MissionListManager.Missions[i].BaseInfo.Name + "[-]";
        //        BoxCollider collider = finding as BoxCollider;
        //        collider.size = new Vector3(label.relativeSize.x, label.relativeSize.y, 0);
        //        break;
        //    }
        //}
    }

    public static void MissionDidChanged(Mission mission)
    {
        MissionFacade mf = GetInstance();
        if (mf)
        {
            mf.SetFacade();
        }
    }

    /// <summary>
    /// 显示闪动特效，提示玩家提交任务
    /// </summary>
    /// <param name="mission">传入任务实体，判断是否需要闪动</param>
    private void MissionFinishPrompt(Mission mission)
    {
        if (mission.NowState == Mission.State.CompleteEnsure)
        {
            transform.GetComponentInChildren<UISpriteAnimation2>().enabled = true;
            //transform.localPosition = new Vector3(-115f, -125f, 0f);
            ////EventManager.PostEvent(ObjectEvent.MISSION_COMPLETE, null);
        }
        else
        {
            transform.GetComponentInChildren<UISpriteAnimation2>().enabled = false;
        }
    }
}
