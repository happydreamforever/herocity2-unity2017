using UnityEngine;
using System.Collections;

public class ActiveuseNameControl : MonoBehaviour {
    private UIInput uiInput;
	// Use this for initialization
	void Start () {
        uiInput = transform.Find("Input").GetComponent<UIInput>();
        GameObject btns = transform.Find("btns").gameObject;
        for (int idx = 0; idx < btns.transform.childCount; idx++)
        {
            UIEventListener.Get(btns.transform.GetChild(idx).gameObject).onClick += OnButtonClick;
        }
	}

    private void OnButtonClick(GameObject go)
    {
        if (go == null)
            return;
        switch (go.name)
        { 
            case "activeBtn"://激活功能
                string actkey = uiInput.text;
                if (actkey.Length > 16 || actkey.Length == 0)
                {
                    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("ActiveUseNumTips6"));
                    return;    
                }
                PluginTools.AccountActive(ServiceInfo.account, actkey);
                break;
            case "closeBtn":
                break;
            case "getActiveNumBtn"://获得激活码，跳转网页
                Application.OpenURL(XMLManager.WebAdressLoad.GetURLByID("2"));
                break;
            default:
                break;
        }

        closePanel();
    }

    private void closePanel()
    {
        GameObject loginPanel = GUIManager.Instance.GetUIView(UIConfig.LoginPanelAssetId);
        GameObject serverOptionPanel = GUIManager.Instance.GetUIView(UIConfig.ServerOptionPanel);
        if (loginPanel != null && serverOptionPanel != null)
        {
            loginPanel.SetActive(true);
            serverOptionPanel.SetActive(true);
            serverOptionPanel.transform.Find("ServerOne").gameObject.SetActive(true);
            serverOptionPanel.transform.Find("ServerTwo").gameObject.SetActive(false);
            GUIManager.Instance.RemoveUIView(UIConfig.ActiveUseNamePanel);
        }
    }
}
