using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Text.RegularExpressions;

public class AccoutRegisterPanelControl : MonoBehaviour
{

    private GameObject regTypeSelectPanel;

    //手机注册相关
    private GameObject mobileRegPanel;

    public GameObject MobileRegPanel
    {
        get { return mobileRegPanel; }
    }
    private UIInput mobileReg_mobile;
    private UIInput mobileReg_verifyCode;
    private UIInput mobileReg_password;
    private UIInput mobileReg_confirmPassword;
    private UICheckbox mobileReg_accept;
    private UIImageButton mobileReg_submit;
    private GameObject mobileReg_permission;
    private GameObject mobileReg_verifyBtnGo;

    //个性注册相关
    private GameObject normalRegPanel;

    public GameObject NormalRegPanel
    {
        get { return normalRegPanel; }
    }
    private UIInput normalReg_userName;
    private UIInput normalReg_password;
    private UIInput normalReg_confirmPassword;
    private UIInput normalReg_mobile;
    private UICheckbox normalReg_accept;
    private UIImageButton normalReg_submit;
    private GameObject normalReg_permission;

    //完成注册页面相关
    private GameObject regSuccPanel;

    public GameObject RegSuccPanel
    {
        get { return regSuccPanel; }
    }

    //用户协议页面相关
    private GameObject agreementPanel;

    //记录前一个面板
    private GameObject lastPanel = null;

    private string userName;
    private string password;

    void Awake()
    {
        //选择注册方式页面
        this.regTypeSelectPanel = transform.Find("SelectPanel").gameObject;

        //手机注册页面
        this.mobileRegPanel = transform.Find("MobileRegPanel").gameObject;
        this.mobileReg_mobile = this.mobileRegPanel.transform.Find("Items/UserName/Input").gameObject.GetComponent<UIInput>();
        this.mobileReg_verifyCode = this.mobileRegPanel.transform.Find("Items/VerificationCode/Input").gameObject.GetComponent<UIInput>();
        this.mobileReg_password = this.mobileRegPanel.transform.Find("Items/Password/Input").gameObject.GetComponent<UIInput>();
        this.mobileReg_confirmPassword = this.mobileRegPanel.transform.Find("Items/RePassword/Input").gameObject.GetComponent<UIInput>();
        this.mobileReg_permission = this.mobileRegPanel.transform.Find("Commond/Permission/Content").gameObject;
        this.mobileReg_accept = this.mobileRegPanel.transform.Find("Commond/Permission/Checkbox").gameObject.GetComponent<UICheckbox>();
        this.mobileReg_submit = this.mobileRegPanel.transform.Find("SubmitBtn").gameObject.GetComponent<UIImageButton>();
        this.mobileReg_verifyBtnGo = this.mobileRegPanel.transform.Find("Items/VerificationCode/GetVerifiyCodeBtn").gameObject;

        //普通注册页面
        this.normalRegPanel = transform.Find("NormalRegPanel").gameObject;
        this.normalReg_userName = this.normalRegPanel.transform.Find("Items/UserName/Input").gameObject.GetComponent<UIInput>();
        this.normalReg_password = this.normalRegPanel.transform.Find("Items/Password/Input").gameObject.GetComponent<UIInput>();
        this.normalReg_confirmPassword = this.normalRegPanel.transform.Find("Items/RePassword/Input").gameObject.GetComponent<UIInput>();
        this.normalReg_mobile = this.normalRegPanel.transform.Find("Items/Mobile/Input").gameObject.GetComponent<UIInput>();
        this.normalReg_permission = this.normalRegPanel.transform.Find("Commond/Permission/Content").gameObject;
        this.normalReg_accept = this.normalRegPanel.transform.Find("Commond/Permission/Checkbox").gameObject.GetComponent<UICheckbox>();
        this.normalReg_submit = this.normalRegPanel.transform.Find("SubmitBtn").gameObject.GetComponent<UIImageButton>();

        //注册成功页面
        this.regSuccPanel = transform.Find("RegSuccPanel").gameObject;

        //通行证协议页面
        this.agreementPanel = transform.Find("Agreement").gameObject;
        //PluginTools.Init(name);
    }

    // Use this for initialization
    void Start()
    {
        //注册方式选择页面事件
        UIEventListener.Get(this.regTypeSelectPanel.transform.Find("MobileRegBtn").gameObject).onClick += onMobileReg;
        UIEventListener.Get(this.regTypeSelectPanel.transform.Find("NormalRegBtn").gameObject).onClick += onNormalReg;
        UIEventListener.Get(this.regTypeSelectPanel.transform.Find("Close").gameObject).onClick += onCloseBtn;

        //注册手机注册页面事件
        this.mobileReg_mobile.onSubmit += check_mobileReg_mobile;
        this.mobileReg_verifyCode.onSubmit += check_mobileReg_verifyCode;
        this.mobileReg_password.onSubmit += check_mobileReg_password;
        this.mobileReg_confirmPassword.onSubmit += check_mobileReg_confirmPassword;

        this.mobileReg_accept.onStateChange += onStateChange_mobileReg_accept;
        UIEventListener.Get(this.mobileReg_verifyBtnGo).onClick += onGetVerifyCode;
        UIEventListener.Get(this.mobileRegPanel.transform.Find("Commond/Close").gameObject).onClick += onCloseBtn;
        UIEventListener.Get(this.mobileReg_submit.gameObject).onClick += onMobileRegSubmit;
        UIEventListener.Get(this.mobileReg_permission).onClick += onOpenPermission;


        //注册普通注册页面事件
        this.normalReg_userName.onSubmit += check_normalReg_userName;
        this.normalReg_password.onSubmit += check_normalReg_password;
        this.normalReg_confirmPassword.onSubmit += check_normalReg_confirmPassword;
        this.normalReg_mobile.onSubmit += check_normalReg_mobile;

        this.normalReg_accept.onStateChange += onStateChange_normalReg_accept;
        UIEventListener.Get(this.normalReg_submit.gameObject).onClick += onNormalRegSubmit;
        UIEventListener.Get(this.normalRegPanel.transform.Find("Commond/Close").gameObject).onClick += onCloseBtn;
        UIEventListener.Get(this.normalReg_permission).onClick += onOpenPermission;


        //注册成功页面事件
        UIEventListener.Get(this.regSuccPanel.transform.Find("BeginGameBtn").gameObject).onClick += onStartGame;

        //用户协议界面
        UIEventListener.Get(this.agreementPanel.transform.Find("SubmitBtn").gameObject).onClick += onCloseAgreement;
    }

    #region InputCheck(Mobile) method

    void check_mobileReg_mobile(string inputStr)
    {
        this.checkInputHandle(MathUtils.RegExp(inputStr, Global.RegExp_Phone_Number),
            this.mobileReg_mobile,
            "Register_Error_1"
            );
    }

    void check_mobileReg_verifyCode(string inputStr) //不合法
    {
        this.checkInputHandle(!string.IsNullOrEmpty(inputStr),
            this.mobileReg_verifyCode,
            "Register_Error_2"
            );
    }

    void check_mobileReg_password(string inputStr)
    {
        this.checkInputHandle(MathUtils.RegExp(inputStr, Global.RexExp_Password),
            this.mobileReg_password,
            "Register_Error_3"
            );
    }

    void check_mobileReg_confirmPassword(string inputStr)
    {
        this.checkInputHandle(!string.IsNullOrEmpty(this.mobileReg_confirmPassword.text) && (string.Compare(this.mobileReg_password.text, this.mobileReg_confirmPassword.text, false) == 0),
            this.mobileReg_confirmPassword,
            "Register_Error_4"
            );
    }
    #endregion

    #region InputCheck(Normal) method

    void check_normalReg_userName(string inputStr)
    {
        this.checkInputHandle(MathUtils.RegExp(inputStr, Global.RexExp_Account),
            this.normalReg_userName,
            "Register_Error_5"
            );
    }

    void check_normalReg_password(string inputStr)
    {
        this.checkInputHandle(MathUtils.RegExp(inputStr, Global.RexExp_Password),
            this.normalReg_password,
            "Register_Error_3"
            );
    }

    void check_normalReg_confirmPassword(string inputStr)
    {
        this.checkInputHandle(!string.IsNullOrEmpty(this.normalReg_confirmPassword.text) && (string.Compare(this.normalReg_password.text, this.normalReg_confirmPassword.text, false) == 0),
        this.normalReg_confirmPassword,
        "Register_Error_4"
        );
    }

    void check_normalReg_mobile(string inputStr)
    {
        //允许为空
        this.checkInputHandle(string.IsNullOrEmpty(inputStr) || MathUtils.RegExp(inputStr, Global.RegExp_Phone_Number),
            this.normalReg_mobile,
            "Register_Error_1"
            );
    }

    #endregion

    #region UI EventHandle(Mobile)

    //处理点击手机注册
    void onMobileReg(GameObject go)
    {
        this.regTypeSelectPanel.SetActive(false);
        this.mobileRegPanel.SetActive(true);
    }

    //处理点击普通注册
    void onNormalReg(GameObject go)
    {
        this.regTypeSelectPanel.SetActive(false);
        this.normalRegPanel.SetActive(true);
    }

    //处理获取验证码
    void onGetVerifyCode(GameObject go)
    {
        string mobile = this.mobileReg_mobile.text;
        PluginTools.SendSMS(mobile);


        UIImageButton verifyBtn = mobileReg_verifyBtnGo.GetComponent<UIImageButton>();
        UILabel verifyTxt = mobileReg_verifyBtnGo.transform.Find("Label").gameObject.GetComponent<UILabel>();

        if (null != verifyBtn && null != verifyTxt)
        {
            verifyTxt.text = UITextConfig.Instance.GetUIText("Register_SmsCode_CD"); ;
            verifyBtn.isEnabled = false;
        }

        UnityTimer.Start(this, 120f, delegate()
        {
            if (null != verifyBtn && null != verifyTxt)
            {
                verifyTxt.text = UITextConfig.Instance.GetUIText("Register_Get_SmsCode");
                verifyBtn.isEnabled = true;
            }
        });
    }

    //打开用户协议
    void onOpenPermission(GameObject go)
    {
        if (this.normalRegPanel.activeSelf)
        {
            this.lastPanel = normalRegPanel;
            this.normalRegPanel.SetActive(false);
        }
        else
        {
            this.lastPanel = mobileRegPanel;
            this.mobileRegPanel.SetActive(false);
        }

        UILabel content = this.agreementPanel.transform.Find("Contents/Panel/content").gameObject.GetComponent<UILabel>();
        if (null != content)
        {
            content.text = Global.Text.GetText("Register_Agreement_Content");
        }
        this.agreementPanel.SetActive(true);
    }


    //处理手机注册提交
    void onMobileRegSubmit(GameObject go)
    {
        string mobile = this.mobileReg_mobile.text;
        string password = this.mobileReg_password.text;
        string verifyCode = this.mobileReg_verifyCode.text;
        //检查所有输入框
        check_mobileReg_mobile(mobile);
        check_mobileReg_password(password);
        check_mobileReg_confirmPassword(this.mobileReg_confirmPassword.text);
        check_mobileReg_verifyCode(verifyCode);

        if (!isHasError(this.mobileRegPanel))
        {
            this.userName = mobile;
            this.password = password;
            PluginTools.MobileRegister(mobile, password, verifyCode);
        }
    }

    //点击打开用户协议
    void onStateChange_mobileReg_accept(bool state)
    {
        this.mobileReg_submit.isEnabled = state;
    }

    //点击打开用户协议
    void onStateChange_normalReg_accept(bool state)
    {
        this.normalReg_submit.isEnabled = state;
    }

    //处理普通注册提交
    void onNormalRegSubmit(GameObject go)
    {
        string userName = this.normalReg_userName.text;
        string password = this.normalReg_password.text;

        //检查所有输入框
        check_normalReg_userName(userName);
        check_normalReg_password(password);
        check_normalReg_confirmPassword(this.normalReg_confirmPassword.text);
        check_normalReg_mobile(this.normalReg_mobile.text);

        if (!isHasError(this.normalRegPanel))
        {
            this.userName = userName;
            this.password = password;

            PluginTools.CommondRegister(userName, password);
        }
    }

    //注册成功,进入游戏
    void onStartGame(GameObject go)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.AccoutRegisterPanel))
        {
            GUIManager.Instance.RemoveUIView(UIConfig.AccoutRegisterPanel);
        }

        EventManager.PostEvent(ObjectEvent.GAME_ACCOUNT_REGISTER_SUCC, new AccountInfo() { userName = userName, password = password });
    }

    //关闭蜗牛通行证页面
    void onCloseAgreement(GameObject go)
    {
        if (lastPanel != null)
            lastPanel.SetActive(true);

        this.agreementPanel.SetActive(false);
    }

    //关闭注册界面
    void onCloseBtn(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.AccoutRegisterPanel);
    }

    #endregion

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
                this.mobileRegPanel.SetActive(false);
                this.normalRegPanel.SetActive(false);
                this.regSuccPanel.SetActive(true);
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
                this.mobileRegPanel.SetActive(false);
                this.normalRegPanel.SetActive(false);
                this.regSuccPanel.SetActive(true);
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
    /// 接收返回的错误信息
    /// </summary>
    /// <param name="errorMsg"></param>
    public void registerError(string errorMsg)
    {
        GUIManager.Instance.ShowDialogBox(errorMsg);
    }

    #endregion

    #region common method
    /// <summary>
    /// 输入信息验证
    /// </summary>
    /// <param name="succeed">验证结果</param>
    /// <param name="uiInput">UIInput对象</param>
    /// <param name="errorTip">错误提示</param>
    void checkInputHandle(bool succeed, UIInput uiInput, string errorTip)
    {
        UILabel errorText = GetErrorLable(uiInput);
        if (!succeed) //不合法
        {
            errorText.text = UITextConfig.Instance.GetUIText(errorTip);
        }
        else
        {
            errorText.text = "";
        }
    }

    /// <summary>
    /// 提交前错误检测
    /// </summary>
    /// <param name="panelRoot">UIPanel对象</param>
    /// <returns></returns>
    bool isHasError(GameObject panelRoot)
    {
        Transform mTrans = panelRoot.transform.Find("Items");
        foreach (Transform t in mTrans)
        {
            foreach (Transform t2 in t)
            {
                if (string.Compare(t2.name, "Error", true) == 0)
                {
                    UILabel errorText = t2.gameObject.GetComponent<UILabel>();
                    if (null != errorText && !string.IsNullOrEmpty(errorText.text))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// 处理错误提示
    /// </summary>
    /// <param name="inputGo">UIInput对象</param>
    /// <returns></returns>
    UILabel GetErrorLable(UIInput inputGo)
    {
        return inputGo.transform.parent.transform.Find("Error").gameObject.GetComponent<UILabel>();
    }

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

    #endregion
}


public class AccountInfo : EventManager.EventParamInterface
{
    public string userName;
    public string password;
}

//public class RegisterResult
//{
//    public int msgCode;
//    public string message;
//}