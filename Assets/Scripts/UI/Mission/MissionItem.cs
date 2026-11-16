using UnityEngine;
using System.Collections;

public class MissionItem : MonoBehaviour {

    public UILabel title;
    public UISprite stateIcon;
    public UIImageButton giveupBtn;

    public int index = -1;

    bool canGiveup = true;

    bool mUsingDelegates = false;

    void Start()
    {

        if (title == null)
            title = transform.Find("TitleLabel").GetComponent<UILabel>();
        if (stateIcon == null)
            stateIcon = transform.Find("StateIcon").GetComponent<UISprite>();
        if (giveupBtn == null)
            giveupBtn = transform.Find("GiveupBtn").GetComponent<UIImageButton>();

        UICheckbox chk = GetComponent<UICheckbox>();

        if (chk != null)
        {
            mUsingDelegates = true;
            chk.onStateChange += OnActivateDelegate;
        }
    }

    void OnActivateDelegate(bool isActive)
    {
        if (isActive)
        {
            //选中处理，调用 MissionListManager 的 显示任务详情 函数
            MissionListManager mlm = MissionListManager.GetInstance();
            if (mlm != null)
            {
                mlm.ShowDesc(this.index);
            }
        }
    }

    /// <summary>
    /// Legacy functionality -- keeping it for backwards compatibility.
    /// </summary>

    void OnActivate(bool isActive) { if (!mUsingDelegates) OnActivateDelegate(isActive); }

    public void SelectThis()
    {
        GetComponent<UICheckbox>().isChecked = true;
    }

    public void SetContent(Mission mission)
    {
        if (mission == null)
            return;
        this.title.text = UITextConfig.Instance.GetUIText("TaskLineTag" + mission.BaseInfo.Line) + " " + mission.BaseInfo.Name;
        EnglishUILayout.FitBox(this.title, 195f, 38f, 16f);
        SetStateIcon(mission);
        //this.stateIcon.spriteName = "State" + mission.NowState.ToString();
        this.canGiveup = mission.BaseInfo.CanGiveUp;
        if (this.canGiveup && (mission.NowState == Mission.State.Incomplete || mission.NowState == Mission.State.CompleteEnsure) && mission.BaseInfo.Line != 1)
        {
            giveupBtn.gameObject.SetActive(true);
            UIEventListener.Get(giveupBtn.gameObject).onClick = null;
            UIEventListener.Get(giveupBtn.gameObject).onClick += OnGiveupClick;
        }
        else
            giveupBtn.gameObject.SetActive(false);
    }

    public void IndexStep(bool add)
    {
        if (add)
            index++;
        else
            index--;
    }

    public void SetStateIcon(Mission mission)
    {
        string spriteName = null;
        switch (mission.NowState)
        {
            case Mission.State.Substandard:
                spriteName = "hero_renwu_01";
                break;
            case Mission.State.NotAccept:
                spriteName = "hero_renwu_04";
                break;
            case Mission.State.Incomplete:
                spriteName = "hero_renwu_02";
                break;
            case Mission.State.CompleteEnsure:
                spriteName = "hero_renwu_03";
                break;
            case Mission.State.Complete:
            default:
                spriteName = "";
                break;
        }
        this.stateIcon.spriteName = spriteName;//"State" + mission.NowState.ToString();
        this.stateIcon.MakePixelPerfect();
    }

    private void OnGiveupClick(GameObject go)
    {
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        string content = Global.Text.GetText("Question_EnsureGiveupTask");
        dbc.SetDialogBoxContent(content);
        dbc.ShowButton(true);
        dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnGiveupEnSure);
    }

    private void OnGiveupEnSure(GameObject go)
    {
        Debug.Log("SetButtonEventDelegate -- OnGiveupEnSure");
        //将该item的index传给MissionListManager处理放弃任务的方法，统一由manager处理
        MissionListManager.GiveupMission(this.index);
    }
}
