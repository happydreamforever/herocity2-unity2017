using UnityEngine;
using System.Collections;

public class CallArmSucessPanelControl : MonoBehaviour {
    private GameObject mainWin;
    private GameObject flauntWin;
    private UILabel label1;
    private UILabel label2;
    private UIEventListener.VoidDelegate closeDelegate;
	// Use this for initialization
	void Start () {
        mainWin = transform.Find("Main").gameObject;
        flauntWin = transform.Find("Share").gameObject;
        label1 = transform.Find("Main/Label").GetComponent<UILabel>();
        label2 = transform.Find("Share/Label").GetComponent<UILabel>();
        UIEventListener.Get(transform.Find("Main/Background").gameObject).onClick = CloseBtnEvent;
        UIEventListener.Get(transform.Find("Share/Background").gameObject).onClick = CloseBtnEvent;
        UIEventListener.Get(transform.Find("Main/FlauntBtn").gameObject).onClick = (go) => ShowFlauntWin();
        UIEventListener.Get(transform.Find("Share/Buttons/WeChat").gameObject).onClick = OnShareBtnClick;
        UIEventListener.Get(transform.Find("Share/Buttons/FriendCircle").gameObject).onClick = OnShareBtnClick;
        //UIEventListener.Get(transform.Find("Share/Buttons/Sina").gameObject).onClick = OnShareBtnClick;
        //UIEventListener.Get(transform.Find("Share/Buttons/Tencent").gameObject).onClick = OnShareBtnClick;
	}

    private void ShowFlauntWin()
    {
        flauntWin.transform.localPosition = new Vector3(-1280f, 0, 0);
        flauntWin.SetActive(true);
        TweenPosition.Begin(mainWin, 0.8f, new Vector3(1280f, 0, 0));
        TweenPosition.Begin(flauntWin, 0.8f, Vector3.zero);
    }

    void OnShareBtnClick(GameObject go)
    {
        Debug.Log("share " + go.name);
        ScreenCapture.CaptureScreenshot("sreeenshot.png");
        switch (go.name)
        {
            case "WeChat":
                PluginTools.changeShareScene(ShareSceneType.WX_SESSION);
                break;
            case "FriendCircle":
                PluginTools.changeShareScene(ShareSceneType.WX_TIMELINE);
                break;
            //case "Sina":
            //    PluginTools.changeShareScene(ShareSceneType.XINLANGWEIBO);
            //    break;
            //case "Tencent":
            //    PluginTools.changeShareScene(ShareSceneType.TENXUNWEIBO);
            //    break;
            default:
                break;
        }
        PluginTools.sendImageContent(Global.Text.GetText("SharePlatform_Title"), Global.Text.GetText("SharePlatform_Content"), Application.persistentDataPath + "/sreeenshot.png", null);
    }

    void CloseBtnEvent(GameObject go)
    {
        if (closeDelegate != null)
            closeDelegate(null);
        GUIManager.Instance.RemoveUIView(UIConfig.CallArmSucessPanel);
    }

    public void SetContent(string text, UIEventListener.VoidDelegate closeDelegate)
    {
        if(!label1)
            label1 = transform.Find("Main/Label").GetComponent<UILabel>();
        if (!label2)
            label2 = transform.Find("Share/Label").GetComponent<UILabel>();
        label1.text = text;
        label2.text = text;
        this.closeDelegate = closeDelegate;
    }
}
