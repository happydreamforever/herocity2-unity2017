using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 在同一个场景里面不做destroy该UI操作，只隐藏，切换场景时destroy
/// </summary>
public class ChatUIControl : MonoBehaviour
{
    private ChatControl _control;//发送接受时间事件
    private GameObject checks;
    private UICheckbox zongheChecks;
    private UICheckbox gonghuiChecks;
    private UICheckbox siliaoChecks;

    private GameObject zongheControlGameOjbect;//综合聊天信息


    public static List<string> zongHeChatList = new List<string>();//综合聊天信息
    public int zongHeChangeSceneNum = 0;//综合聊天信息缓存
    private UIInput zongHeInput;
    private UILabel zongHeLabel;
    private ChatSystemControl zongHeControl;
	// Use this for initialization
	void Awake () {
        _control = ControlManager.GetControl<ChatControl>();
        checks = transform.Find("checks").gameObject;
        zongheChecks = checks.transform.Find("zonghe").GetComponent<UICheckbox>();
        gonghuiChecks = checks.transform.Find("gonghui").GetComponent<UICheckbox>();
        siliaoChecks = checks.transform.Find("siliao").GetComponent<UICheckbox>();

        zongheControlGameOjbect = transform.Find("chatPanel/zonghe").gameObject;
        UIEventListener.Get(transform.Find("closeButton").gameObject).onClick += OnHidePanel;

        for (int idx = 0; idx < checks.transform.childCount; idx++)//监听table切换信息
        {
            UICheckbox box = checks.transform.GetChild(idx).GetComponent<UICheckbox>();
            if (box)
            {
                box.onStateChange += OnStateChange;
            }
        }

        //公共监听
        UIEventListener.Get(transform.Find("buttoms/zonghe/zonghesend").gameObject).onClick += OnSendMessage;
        zongHeInput = transform.Find("buttoms/zonghe/InputPanel/Input").GetComponent<UIInput>();
        zongHeLabel = transform.Find("buttoms/zonghe/InputPanel/Input").GetComponentInChildren<UILabel>();
        zongHeControl = transform.Find("chatPanel/zonghe").GetComponent<ChatSystemControl>();
        transform.Find("buttoms/zonghe/zonghebeibao").GetComponent<UIImageButton>().isEnabled = false;//暂时屏蔽背包按钮

        Transform btnsTransform = transform.Find("btns");
        for (int idx = 0; idx < btnsTransform.childCount; idx++)
        {
            UIEventListener.Get(btnsTransform.GetChild(idx).gameObject).onClick += OnButtonClick;
        }
	}

    private void OnButtonClick(GameObject go)
    {
        switch (go.name)
        {
            case "gmccBtn":
                //GUIManager.Instance.HideView(UIConfig.ChatPanel);
                gameObject.SetActive(false);
                GUIManager.Instance.CloseShieldCollider();
                GUIManager.Instance.GetUIView(UIConfig.GMCCPanel).GetComponent<GMCCControl>().ShowSelectPanel(true);
                break;
            default:
                break;
        }
    }

    public void ShowMessage(ChatType type, string str)
    {
        switch (type)
        {
            case ChatType.World:
                if(zongHeControl != null)
                    zongHeControl.AppendChatInfo(str);
                break;
        }
    }

    private void OnSendMessage(GameObject go)
    {
        if (zongHeLabel.Equals("") || _control == null)
            return;
        _control.SendWorldChat(zongHeLabel.text);
        zongHeInput.text = "";
        zongHeLabel.text = "";
    }

    private void OnHidePanel(GameObject go)
    {
        //GUIManager.Instance.HideView(UIConfig.ChatPanel);
        gameObject.SetActive(false);
        GUIManager.Instance.CloseShieldCollider();
    }
    void OnDisable()
    {
        CutChatList();
    }
    private void CutChatList()//当场景切换时，去掉缓存的list，防止初始化过大
    {
        while (zongHeChatList.Count > zongHeChangeSceneNum)//去掉综合聊天信息
        {
            zongHeChatList.RemoveAt(0);
        }
    }

    /// <summary>
    /// 暂时只有综合聊天信息
    /// </summary>
    /// <param name="isState"></param>
    private void OnStateChange(bool isState)
    {
        //zongheChecks.isChecked = true;
        //gonghuiChecks.isChecked = false;
        //siliaoChecks.isChecked = false;

        zongheControlGameOjbect.SetActive(true);
        //for (int idx = 0; idx < checks.transform.childCount; idx++)
        //{
        //    GameObject child = checks.transform.GetChild(idx).gameObject;
        //    UICheckbox box = child.GetComponent<UICheckbox>();
        //    if (box && box.isChecked)
        //    {
        //        switch (child.name)
        //        {
        //            case "zonghe":
        //                break;
        //            default:
        //                break;
        //        }
        //    }
        //}
    }
}
