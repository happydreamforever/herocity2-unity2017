using UnityEngine;
using System.Collections;

public class WriteMailControl : MonoBehaviour {
    private GameObject SendMailBtn;
    private UILabel mailAddress;
    private UILabel MailContent;
    
    private GameObject closeBtn;
    private GameObject bg;
    private GameObject addFriendBtn;
	// Use this for initialization
	void Awake () {
        SendMailBtn = transform.Find("SendMailBtn").gameObject;
        UIEventListener.Get(SendMailBtn).onClick += OnBtnClick;

        mailAddress = transform.Find("mailAddress/Label").GetComponent<UILabel>();
        addFriendBtn = transform.Find("AddFrindBtn").gameObject;
        MailContent = transform.Find("MailContent/Label").GetComponent<UILabel>();
        
        closeBtn = transform.Find("closeBtn").gameObject;
        UIEventListener.Get(closeBtn).onClick += OnBtnClick;

        bg = transform.Find("bg").gameObject;
        UIEventListener.Get(bg).onClick += OnBtnClick;
        addFriendBtn.GetComponent<UIImageButton>().isEnabled = false;//屏蔽添加好友按钮
	}
    public void SetAddress(string address)
    {
        if (!address.Equals(""))
        {
            mailAddress.preserveUserText = true;
            mailAddress.MarkAsChanged();
            mailAddress.text = address;
        }
    }

    private void OnBtnClick(GameObject go)
    {
        switch (go.name)
        {
            case "SendMailBtn":
                if (!mailAddress.text.Equals("") && !MailContent.text.Equals(""))
                {
                    //send massage
                    MailSendReq req = new MailSendReq();
                    //req.setMailAtt("311001:1;312001:1");
                    req.setMailAtt("");
                    req.setReceRoleName(mailAddress.text);
                    req.setMailContext(MailContent.text);
                    ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_MAIL_SEND_REQ, req);//发送请求事件
                    GUIManager.Instance.RemoveUIView(UIConfig.WriteMailPanel);
                    AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_fayoujian);                 
                }
                else
                {
                    if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                        GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
                    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("MailBoxWriteMailSendMailError"));
                }
                break;
            case "closeBtn":
                GUIManager.Instance.RemoveUIView(UIConfig.WriteMailPanel);
                break;
            case "bg":
                GUIManager.Instance.SwapView(UIConfig.WriteMailPanel);
                break;
            default:
                break;
        }
    }
}
