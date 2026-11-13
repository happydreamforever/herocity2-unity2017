using UnityEngine;
using System.Collections;

public class GMCCControl : MonoBehaviour {
    public static string GMCCList = null;//#EXTE#regardRes#1#游戏问题;BUG提交;充值问题;投诉#好评;中评;差评
    private bool isChatActive = false;//判断是否正在聊天
    public bool IsChatActive
    {
        get { return isChatActive; }
        set { isChatActive = value; }
    }
    private GameObject selectGameObject;
    private GameObject talkGameObject;
    private GameObject appriseGameObject;
    private int currentChatType = -1;//1-游戏问题聊天2-投诉聊天3-充值问题聊天4-BUG提交聊天
    private ChatSystemControl chatControl;
    private UIInput uiInput;
    private ChatControl _control;//发送接受时间事件
	// Use this for initialization
	void Awake () {
        selectGameObject = transform.Find("select").gameObject;
        talkGameObject = transform.Find("talk").gameObject;
        appriseGameObject = transform.Find("appraise").gameObject;

        Transform selectBtnsTransform = transform.Find("select/btns");
        for (int idx = 0; idx < selectBtnsTransform.childCount; idx++)
        {
            UIEventListener.Get(selectBtnsTransform.GetChild(idx).gameObject).onClick += OnSelectPanelBtnClick;
        }

        Transform talkBtnsTransform = transform.Find("talk/btns");
        for (int idx = 0; idx < talkBtnsTransform.childCount; idx++)
        {
            UIEventListener.Get(talkBtnsTransform.GetChild(idx).gameObject).onClick += OnTalkPanelBtnClick;
        }

        UIEventListener.Get(appriseGameObject.transform.Find("closeAppraiseBtn").gameObject).onClick += OnAppriseGameObjectClick;
        UIEventListener.Get(appriseGameObject.transform.Find("sendAppraiseBtn").gameObject).onClick += OnAppriseGameObjectClick;
        chatControl = transform.Find("talk/chat").GetComponent<ChatSystemControl>();
        uiInput = transform.Find("talk/Input").GetComponent<UIInput>();
        _control = ControlManager.GetControl<ChatControl>();
        selectGameObject.SetActive(false);
        talkGameObject.SetActive(false);
        appriseGameObject.SetActive(false);
        RefreshButtonName();
	}
    /// <summary>
    /// 开始评价
    /// </summary>
    public void StartApprise()
    {
        selectGameObject.SetActive(false);
        talkGameObject.SetActive(false);
        appriseGameObject.SetActive(true);
        chatControl.RemoveChatInfo();
        closeChatPanel();
    }

    private void OnAppriseGameObjectClick(GameObject go)
    {
        switch (go.name)
        {
            case "closeAppraiseBtn":
                break;
            case "sendAppraiseBtn":
                string str = GMCCList;//#EXTE#regardRes#1#游戏问题;BUG提交;充值问题;投诉#好评;中评;差评
                if (str != null)
                {
                    UIInput ui = appriseGameObject.transform.Find("content/Input").GetComponent<UIInput>();
                    GameObject Options = appriseGameObject.transform.Find("appraiseChecks/Options").gameObject;
                    UICheckbox goodCheck = Options.transform.Find("CheckboxGood").GetComponent<UICheckbox>();
                    UICheckbox mediumCheck = Options.transform.Find("CheckboxMedium").GetComponent<UICheckbox>();
                    UICheckbox badCheck = Options.transform.Find("CheckboxBad").GetComponent<UICheckbox>();
                    string message = "#EXTE#voteRes#";
                    if (goodCheck.isChecked)
                        message += str.Split('#')[1].Split(';')[0] + "#";
                        //message += UITextConfig.Instance.GetUIText("GMCCAppraiseGood") + "#";
                    else if (mediumCheck.isChecked)
                        message += str.Split('#')[1].Split(';')[1] + "#";
                        //message += UITextConfig.Instance.GetUIText("GMCCAppraiseMedium") + "#";
                    else
                        message += str.Split('#')[1].Split(';')[2] + "#";
                        //message += UITextConfig.Instance.GetUIText("GMCCAppraiseBad") + "#";
                    message += ui.text;
                    ui.text = "";
                    _control.SendGMCCChat(message);
                    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("GMCCAppraiseTip3"));
                }
                break;
            default:
                break;
        }
        appriseGameObject.SetActive(false);
    }

    public void AppendChatInfo(string info)
    {
        chatControl.AppendChatInfo(info);
    }
    private string chatTypeString = "";//GMCC聊天内容
    /// <summary>
    /// 聊天按钮点击事件
    /// </summary>
    /// <param Name="go"></param>
    private void OnTalkPanelBtnClick(GameObject go)
    {
        switch (go.name)
        {
            case "closeBtn":
                //关闭界面就移除聊天信息
                chatControl.RemoveChatInfo();
                //
                IsChatActive = false;
                talkGameObject.SetActive(false);
                //selectGameObject.SetActive(true);
                chatTypeString = "";
                break;
            case "sendBtn":
                if (uiInput.text.Equals(""))
                {
                    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("GMCCLabelErrorNone"));
                    return;
                }
                if (chatControl != null)
                {
                    chatControl.AppendChatInfo("[" + RoleInfo.roleName + "]:" + uiInput.text);
                    _control.SendGMCCChat(uiInput.text);
                    uiInput.text = "";
                }
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_fayoujian);
                //send message
                break;
            default:
                break;
        }
    }

    private void CloseSelectGameObject()
    {
        chatTypeString = "";
        selectGameObject.SetActive(false);
    }

    private void RefreshButtonName()
    {
        if(GMCCList == null)
        {
            CloseSelectGameObject();
            return;
        }
        
        string str = GMCCList;//#EXTE#regardRes#1#游戏问题;BUG提交;充值问题;投诉#好评;中评;差评
        GameObject gmccBtnPar = selectGameObject.transform.Find("btns").gameObject;
        gmccBtnPar.transform.Find("gameErrorBtn/Label").gameObject.GetComponent<UILabel>().LabelText = "";
        gmccBtnPar.transform.Find("complainBtn/Label").gameObject.GetComponent<UILabel>().LabelText = "";
        gmccBtnPar.transform.Find("rechargeableBtn/Label").gameObject.GetComponent<UILabel>().LabelText = "";
        gmccBtnPar.transform.Find("bugBtn/Label").gameObject.GetComponent<UILabel>().LabelText = "";

        gmccBtnPar.transform.Find("gameErrorBtn/Label").gameObject.GetComponent<UILabel>().text = str.Split('#')[0].Split(';')[0];
        gmccBtnPar.transform.Find("complainBtn/Label").gameObject.GetComponent<UILabel>().text = str.Split('#')[0].Split(';')[1];
        gmccBtnPar.transform.Find("rechargeableBtn/Label").gameObject.GetComponent<UILabel>().text = str.Split('#')[0].Split(';')[2];
        gmccBtnPar.transform.Find("bugBtn/Label").gameObject.GetComponent<UILabel>().text = str.Split('#')[0].Split(';')[3];
    }
    /// <summary>
    /// 选择聊天方式界面按钮点击事件
    /// </summary>
    /// <param Name="go"></param>
    private void OnSelectPanelBtnClick(GameObject go)
    {
        if (go.name != "closeBtn")
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_caidan);
        }
        //1-游戏问题聊天2-投诉聊天3-充值问题聊天4-BUG提交聊天
        int chatType = 0;
        string str = GMCCList;//#EXTE#regardRes#1#游戏问题;BUG提交;充值问题;投诉#好评;中评;差评
        if (str == null)
        {
            CloseSelectGameObject();
            return;
        }
        switch (go.name)
        {
            case "gameErrorBtn":
                chatType = 1;
                chatTypeString = str.Split('#')[0].Split(';')[0];
                //chatTypeString = go.transform.FindChild("Label").GetComponent<UILabel>().text;
                break;
            case "complainBtn":
                chatType = 2;
                //chatTypeString = go.transform.FindChild("Label").GetComponent<UILabel>().text;
                chatTypeString = str.Split('#')[0].Split(';')[1];
                break;
            case "rechargeableBtn":
                chatType = 3;
                //chatTypeString = go.transform.FindChild("Label").GetComponent<UILabel>().text;
                chatTypeString = str.Split('#')[0].Split(';')[2];
                break;
            case "bugBtn":
                chatType = 4;
                chatTypeString = str.Split('#')[0].Split(';')[3];
//                chatTypeString = go.transform.FindChild("Label").GetComponent<UILabel>().text;
                break;
            case "closeBtn":
                CloseSelectGameObject();
                //selectGameObject.SetActive(false);
                //chatTypeString = "";
                return;
            default:
                chatTypeString = "";
                break;
        }

        if (chatType != 0)
        {
            ShowSelectPanel(false);
            IsChatActive = true;
            currentChatType = chatType;
            if (!chatTypeString.Equals(""))
                _control.SendGMCCChat("#EXTE#con#" + chatTypeString);//发送聊天方式。
        }
    }

    public void closeChatPanel()
    {
        if(NGUITools.GetActive(GUIManager.Instance.GetUIView(UIConfig.ChatPanel)))
        {
            GUIManager.Instance.CloseShieldCollider();
            GUIManager.Instance.GetUIView(UIConfig.ChatPanel).SetActive(false);
        }
    }
    public void ShowSelectPanel(bool isShow)//显示隐藏界面
    {
        selectGameObject.SetActive(isShow);
        talkGameObject.SetActive(!isShow);
        closeChatPanel();
        RefreshButtonName();
    }
}
