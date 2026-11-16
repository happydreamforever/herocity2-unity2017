using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class MissionDesc : MonoBehaviour {

    public UILabel taskTitle;
    public UILabel taskDesc;
    public UILabel taskRequest;
    public UILabel taskProgress;

    //暂时方案，用一个label显示所有奖励文字，好处是可以实现纵向的居中
    public UILabel taskReward;

    //一共有三种事件：1.接取任务，2.自动寻路 3.完成任务领取奖励 此些处理转交给MissionListManager 统一做
    public GameObject button;
    public UILabel buttonName;
    private UIEventListener eventListener;

	// Use this for initialization
	void Start () {
        if (taskTitle == null)
            taskTitle = transform.Find("TitleLabel").GetComponent<UILabel>();
        if (taskDesc == null)
            taskDesc = transform.Find("ContentPanel/DescLabel").GetComponent<UILabel>();
        if (taskRequest == null)
            taskRequest = transform.Find("RequestLabel").GetComponent<UILabel>();
        if (taskProgress == null)
            taskProgress = transform.Find("ProgressLabel").GetComponent<UILabel>();
        if (taskReward == null)
            taskReward = transform.Find("RewardLabel").GetComponent<UILabel>();
        if (button == null)
            button = transform.Find("Button").gameObject;
        if (buttonName == null)
            buttonName = transform.Find("Button/Label").GetComponent<UILabel>();
        if (button != null)
            eventListener = UIEventListener.Get(button);
        string[] headers = { "DescTitle", "ReqTitle", "RewardTitle" };
        foreach (string header in headers)
        {
            UILabel caption = transform.Find(header + "/Label").GetComponent<UILabel>();
            caption.pivot = UIWidget.Pivot.Left;
            EnglishUILayout.SetX(caption, -146f);
            EnglishUILayout.FitSingleLine(caption, 290f, 16f);
        }
	}
    
    public void SetDesc(Mission mission)
    {
        if (mission == null)
            return;
        //任务描述板块
        //taskTitle.text = mission.BaseInfo.Name;
        taskDesc.text = mission.BaseInfo.Desc;//UITextConfig.Instance.GetUIText("TaskDesc") + "/n" +
        taskProgress.text = mission.ProgressDesc();
        //Vector3 tmpV3 = taskProgress.transform.localPosition;
        //tmpV3.y = taskDesc.transform.localPosition.y - taskDesc.relativeSize.y * taskDesc.transform.localScale.y - taskProgress.relativeSize.y * taskProgress.transform.localScale.y * 0.5f;//taskProgress 的pivot 纵向 认为是 中间 且 仅一行的的情形
        //taskProgress.transform.localPosition = tmpV3;
        string requestStr = mission.BaseInfo.Request;//UITextConfig.Instance.GetUIText("TaskRequest") + 
        if (mission.NowState == Mission.State.Substandard)
            requestStr = requestStr + " [FF0000](" + UITextConfig.Instance.GetUIText("TaskLevelRequest") + XMLManager.Titles.GetTitleInfo(mission.BaseInfo.MinDegree).Name + ")[-]";
        taskRequest.text = requestStr;
        EnglishUILayout.FitBox(taskRequest, 290f, 42f, 16f);
        taskProgress.pivot = UIWidget.Pivot.TopLeft;
        EnglishUILayout.FitBox(taskProgress, 290f, 28f, 16f);
        Vector3 progressPosition = taskProgress.transform.localPosition;
        progressPosition.y = taskRequest.transform.localPosition.y -
            taskRequest.relativeSize.y * taskRequest.transform.localScale.y - 6f;
        taskProgress.transform.localPosition = progressPosition;
        //tmpV3.y -= taskProgress.relativeSize.y * taskProgress.transform.localScale.y * 0.5f;
        //tmpV3.x = taskRequest.transform.localPosition.x;
        //tmpV3.z = taskRequest.transform.localPosition.z;
        //taskRequest.transform.localPosition = tmpV3;

        //任务奖励板块
        StringBuilder sb = new StringBuilder();

        bool isLeft = true;
        int sumNum = 0;
        //if (mission.BaseInfo.RewardProps != null)
        //{
        //    sumNum += mission.BaseInfo.RewardProps.Count;
        //    foreach (KeyValuePair<int, int> pair in mission.BaseInfo.RewardProps)
        //    {
        //        string tmpStr = PropStr(pair.Key) + ":" + pair.Value;
        //        if (isLeft)
        //            tmpStr = tmpStr.PadRight(26);
        //        else
        //            tmpStr += "\n";
        //        sb.Append(tmpStr);
        //        isLeft = !isLeft;
        //    }
        //}
        //TODO 由于奖励道具分在“装备” 和 “道具”两个 xml中，故以后需根据 id字段号区分不同对象
        
        if (mission.BaseInfo.RewardItems != null)
        {
            //sumNum += mission.BaseInfo.RewardItems.Count;
            foreach (KeyValuePair<int, int> pair in mission.BaseInfo.RewardItems)
            {
                sumNum++;
                BaseItem item = XMLManager.Item.GetItemById(pair.Key);
                string tmpStr = item.ColorName  + " : " + pair.Value;

                //if (isLeft)
                if(sumNum % 3 != 0)
                    tmpStr = tmpStr.PadRight(26);
                else
                    tmpStr += "\n";
                sb.Append(tmpStr);
                //isLeft = !isLeft;
            }
        }
        if (isLeft && mission.BaseInfo.RewardItems != null)
            sb.Remove(sb.Length - 1, 1);
        
        Vector3 tmpV3;
        //根据奖励条目个数决定RewardLabel 是Center还是Left 放置
        if (sumNum == 1 || sumNum == 2 )
        {
            taskReward.pivot = UIWidget.Pivot.Center;
            tmpV3 = taskReward.transform.localPosition;
            tmpV3.x = 0;
            taskReward.transform.localPosition = tmpV3;
            taskReward.text = sb.ToString().Trim();//必须要除去后面加的空格，否则居中效果不好
        }
        else
        {
            taskReward.pivot = UIWidget.Pivot.Left;
            tmpV3 = taskReward.transform.localPosition;
            tmpV3.x = -150;
            taskReward.transform.localPosition = tmpV3;
            taskReward.text = sb.ToString();
        }

        //taskReward.text = sb.ToString();
        SetButtonEvent(mission);
    }

    /// <summary>
    /// 将int型转成enum型，再得到string描述，最后用string到xml中查找对应显示文字
    /// </summary>
    /// <param name="propType"></param>
    /// <returns></returns>
    string PropStr(int propType)
    {
        MissionInfo.Props prop = (MissionInfo.Props)propType;
        return UITextConfig.Instance.GetUIText("ItemInfo" + prop.ToString());
    }

    //string Rewards(Mission mission)
    //{
    //    StringBuilder sb = new StringBuilder();
    //    if (mission.BaseInfo.RewardProps != null)
    //    {
    //        foreach (KeyValuePair<int, int> pair in mission.BaseInfo.RewardProps)
    //        {

    //        }
    //    }
    //    return sb.ToString();
    //}

    /// <summary>
    /// 设置复合功能按钮的文字显示和按钮事件
    /// </summary>
    /// <param name="mission"></param>
    void SetButtonEvent(Mission mission)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        eventListener.onClick = null;
        switch (mission.NowState)
        {
            case Mission.State.Substandard:
                button.SetActive(false);
                break;
            case Mission.State.NotAccept:
                button.SetActive(true);
                buttonName.text = UITextConfig.Instance.GetUIText("TaskBtnAccept");
                //注册到 “接取任务”
                eventListener.onClick = AcceptTask;
                break;
            case Mission.State.Incomplete:
                button.SetActive(true);
                //MissionInfo.Type -- 1.表示杀怪2.表示收集道具3.特殊4.通关战场  --<特殊>暂时未考虑，后期估计这边有其他功能需要添加
                if (mission.BaseInfo.Type == 1 || mission.BaseInfo.Type == 2 || mission.BaseInfo.Type == 4)
                {
                    buttonName.text = UITextConfig.Instance.GetUIText("TaskBtnFinding");
                    //注册到 “自动寻路”
                    eventListener.onClick = PathFinding;
                }
                break;
            case Mission.State.CompleteEnsure:
                buttonName.text = UITextConfig.Instance.GetUIText("TaskBtnSubmit");
                button.SetActive(true);
                //注册到 “完成任务领取奖励”
                eventListener.onClick = CompleteTask;
                break;
            case Mission.State.Complete:
                button.SetActive(false);
                break;
            default:
                button.SetActive(false);
                break;
        }
    }

    private void AcceptTask(GameObject go)
    {
        MissionListManager mlm = MissionListManager.GetInstance();
        if (mlm)
            mlm.AcceptTaskReq(this);
    }

    private void PathFinding(GameObject go)
    {
        MissionListManager mlm = MissionListManager.GetInstance();
        if (mlm)
            mlm.PathFinding(this);
    }

    private void CompleteTask(GameObject go)
    {
        MissionListManager mlm = MissionListManager.GetInstance();
        if (mlm)
            mlm.CompleteTaskReq(this);
    }
}
