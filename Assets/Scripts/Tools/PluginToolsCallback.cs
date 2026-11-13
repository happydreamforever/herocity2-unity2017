using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class PluginToolsCallback : MonoBehaviour {
    private static string currentIP = "";

    private static PluginToolsCallback mInstance;
    public static PluginToolsCallback Instance
    {
        get
        {
            if (mInstance == null)
            {
                mInstance = UnityEngine.Object.FindObjectOfType(typeof(PluginToolsCallback)) as PluginToolsCallback;
            }
            if (mInstance == null)
            {
                GameObject pluginToolObejct = new GameObject("PluginToolsCallback");
                UnityEngine.Object.DontDestroyOnLoad(pluginToolObejct);
                mInstance = pluginToolObejct.AddComponent<PluginToolsCallback>();
            }
            return mInstance;
        }
    }
    //初始化
    public void Init()
    {
        PluginTools.Init(this.name);
#if !PLATFORM_UC
        string wxAppId = ServiceInfo.wxAppId;
        if (string.IsNullOrEmpty(wxAppId))
            wxAppId = "wx72f60aaec9f2723c";
        PluginTools.registWebChat(wxAppId);
#endif
        //PluginTools.registTenXunWeiBo("801476176", "840e94900bd9c43f181f30403da62adc");
        //PluginTools.registXinLangWeiBo("3551445323");
        PluginTools.setAppStoreURL("");
    }
    //// Use this for initialization
    //void Start () {
	
    //}
    void OnDestroy()
    {
        mInstance = null;
    }

    #region SDK callBack method
    //==================sdk返回回调处理==================

    public void OnUCGameSdkCallback(string jsonstr)
    {
        PluginTools.curInfoMes = "OnUCGameSdkCallback" + jsonstr;
    }

    /// <summary>
    /// 个性化注册(结果回调)
    /// </summary>
    /// <param name="jsonstr"></param>
    public void commonRegisterFinished(string jsonstr)
    {
        PluginTools.curInfoMes = "mobileregisterFinished" + jsonstr;
        RegisterResult result = getResultInfo(jsonstr);
        if (null == result)
            return;

        switch (result.msgCode)
        {
            case 1: //成功
                GameObject registerPanel = GUIManager.Instance.GetUIView(UIConfig.AccoutRegisterPanel);
                if (registerPanel == null)
                    return;
                AccoutRegisterPanelControl arpc = registerPanel.GetComponent<AccoutRegisterPanelControl>();
                arpc.MobileRegPanel.SetActive(false);
                arpc.NormalRegPanel.SetActive(false);
                arpc.RegSuccPanel.SetActive(true);
                Debug.Log(result.msgCode + "|" + result.message);
                break;

            default: //失败
                GUIManager.Instance.ShowDialogBox(result.message);
                Debug.Log(result.msgCode + "|" + result.message);
                break;
        }
    }

    /// <summary>
    /// 手机号码注册(结果回调)
    /// </summary>
    /// <param name="jsonstr"></param>
    public void mobileregisterFinished(string jsonstr)
    {
        PluginTools.curInfoMes = "mobileregisterFinished" + jsonstr;
        RegisterResult result = getResultInfo(jsonstr);
        if (null == result)
            return;

        switch (result.msgCode)
        {
            case 1: //成功
                GameObject registerPanel = GUIManager.Instance.GetUIView(UIConfig.AccoutRegisterPanel);
                if (registerPanel == null)
                    return;
                AccoutRegisterPanelControl arpc = registerPanel.GetComponent<AccoutRegisterPanelControl>();
                arpc.MobileRegPanel.SetActive(false);
                arpc.NormalRegPanel.SetActive(false);
                arpc.RegSuccPanel.SetActive(true);
                Debug.Log(result.msgCode + "|" + result.message);
                break;

            default: //失败
                GUIManager.Instance.ShowDialogBox(result.message);
                Debug.Log(result.msgCode + "|" + result.message);
                break;
        }
    }

    /// <summary>
    /// 发送验证码(结果回调)
    /// </summary>
    /// <param name="jsonstr"></param>
    public void sendSMSFinished(string jsonstr)
    {
        PluginTools.curInfoMes = "sendSMSFinished" + jsonstr;
        RegisterResult result = getResultInfo(jsonstr);
        if (null == result)
            return;

        switch (result.msgCode)
        {
            case 1: //成功
                Debug.Log(result.msgCode + "|" + result.message);
                break;

            default: //失败
                GUIManager.Instance.ShowDialogBox(result.message);
                Debug.Log(result.msgCode + "|" + result.message);
                break;
        }
    }


    /// <summary>
    /// 苹果注册推送成功
    /// </summary>
    /// <param name="str"></param>
    public void registerPushServerFinished(string str)
    {
        Debugging.Log("registerPushServerFinished | str : " + str);
        RegisterResult result = getResultInfo(str);
        Debugging.Log("registerPushServerFinished | msgCode : " + result.msgCode + " | message : " + result.message);
    }

    /// <summary>
    /// 微信消息发送结果
    /// </summary>
    /// <param name="str"></param>
    public void wxSendFinished(string str)
    {
        Debugging.Log("wxSendFinished | str : " + str);
        RegisterResult result = getResultInfo(str);
        Debugging.Log("wxSendFinished | msgCode : " + result.msgCode + " | message : " + result.message);
		if(PluginTools.WxSenderHandler != null)
        	PluginTools.WxSenderHandler(result);
        //wxSenderHandler(result);
    }

    public void OnWXGameSdkCallback(string data)
    {
        if (data.Equals("0"))
        {
            if (PluginTools.WxSenderHandler != null)
                PluginTools.WxSenderHandler(new RegisterResult { msgCode = 0 });
        }
    }

    /// <summary>
    /// 选择相片回调地址
    /// </summary>
    /// <param name="str"></param>
    public void chooseImageFinished(string str)
    {
        Debugging.Log("chooseImageFinished | str : " + str);
        RegisterResult result = getResultInfo(str);
		if(PluginTools.ChooseImageHandler != null)
        	PluginTools.ChooseImageHandler(result.message);
        //chooseImageHandler(result.message);
    }
    public void chooseImageFinishedAndroid(string str)
    {
        Debugging.Log("chooseImageFinished | str : " + str);
		if(PluginTools.ChooseImageHandler != null)		
        	PluginTools.ChooseImageHandler(str);
        //chooseImageHandler(str);
    }

    /// <summary>
    /// 提示文字回调
    /// </summary>
    /// <param name="msg"></param>
    public void AlertCallback(string msg)
    {
        Debugging.Log("AlertCallback msg:" + msg);
        RegisterResult result = getResultInfo(msg);
        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate("snailPlugin api resp, code:" + result.msgCode + "msg:" + result.message);
        //Alert.Show("snailPlugin api resp, code:" + result.msgCode + "msg:" + result.message);
    }

    /// <summary>
    /// 打印文字回调
    /// </summary>
    /// <param name="msg"></param>
    private void PrintCallback(string msg)
    {
        Debugging.Log("PrintCallback msg:" + msg);
        RegisterResult result = getResultInfo(msg);
        Debugging.Log("snailPlugin api resp, code:" + result.msgCode + "msg:" + result.message);
    }

    /// <summary>
    /// 接收返回的错误信息
    /// </summary>
    /// <param name="errorMsg"></param>
    public void registerError(string errorMsg)
    {
        GUIManager.Instance.ShowDialogBox(errorMsg);
    }

    #endregion

    /// <summary>
    /// 提取回调参数
    /// </summary>
    /// <param name="notify"></param>
    /// <returns></returns>
    private RegisterResult getResultInfo(string notify)
    {
        if (!string.IsNullOrEmpty(notify))
        {
            Dictionary<string, string> dic = new Dictionary<string, string>();
            string[] args = null;
            if (Application.platform == RuntimePlatform.IPhonePlayer)
            {
                args = notify.Split(new char[] { '&' });
                for (int i = 0; i < args.Length; i++)
                {
                    string[] param = args[i].Split('=');
                    if (param.Length > 1)
                        dic.Add(param[0], param[1]);
                }
                if (dic != null)
                {
                    string msgcode, message;
                    if ((dic.TryGetValue("msgCode", out msgcode) || dic.TryGetValue("msgcode", out msgcode)) && dic.TryGetValue("message", out message))
                    {
                        if (!string.IsNullOrEmpty(msgcode) && !string.IsNullOrEmpty(message))
                        {
                            return new RegisterResult() { msgCode = Convert.ToInt32(msgcode), message = message };
                        }
                    }
                }
            }
            else if (Application.platform == RuntimePlatform.Android)
            {
                JsonData data = JsonMapper.ToObject(notify);
                string message = data["message"].ToString();
                string msgcode = data["msgcode"].ToString();
                if (message != "" && msgcode != "")
                {
                    return new RegisterResult() { msgCode = Convert.ToInt32(msgcode), message = message };
                }
            }
        }

        return null;
    }
}

public class RegisterResult
{
    public int msgCode;
    public string message;

    public bool IsSuccessful()
    {
        return msgCode == 0;
    }
}
