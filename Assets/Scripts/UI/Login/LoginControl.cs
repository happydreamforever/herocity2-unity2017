using UnityEngine;
using System.Collections;

public class LoginControl : MonoBehaviour, EventManager.EventProcessInterface
{
    private Transform mTransform;

    private GameObject loginBtn;
    private GameObject registerBtn;

    private string useName = "test01";
    private string useNamePrefsKey = "useName";
    private string passWord = "";
    private string passWordPrefsKey = "passWord";
    private string isUseNameCheck = "checkUseNameWord";
    private string isPassWordCheck = "checkPassWord";


    private UIInput useNameLabel;
    private UIInput passWordLabel;
    private UILabel useNameL;
    private UILabel passWordL;

    private UICheckbox useNameCheck;
    private UICheckbox passWordCheck;
	// Use this for initialization
    void Awake()
    {
//#if UNITY_ANDROID
//        //gameObject.name = "SnailPluginsUtils";
//        //deviceToken = GlobalUI.GetMacAdress();
//        PluginTools.GetMacAdress();
//#endif
        mTransform = transform;
        loginBtn = mTransform.Find("loginPanelMutual/loginBtn").gameObject;
        registerBtn = mTransform.Find("loginPanelMutual/zhuceBtn").gameObject;
        useNameLabel = mTransform.Find("loginPanelMutual/loginUseNamePassWord/loginUseName/loginUseNameInput").gameObject.GetComponent<UIInput>();
        useNameL = mTransform.Find("loginPanelMutual/loginUseNamePassWord/loginUseName/loginUseNameInput/Label").gameObject.GetComponent<UILabel>();
        passWordLabel = mTransform.Find("loginPanelMutual/loginUseNamePassWord/loginPassWord/loginPassWordInput").gameObject.GetComponent<UIInput>();
        passWordL = mTransform.Find("loginPanelMutual/loginUseNamePassWord/loginPassWord/loginPassWordInput/Label").gameObject.GetComponent<UILabel>();
        passWordLabel.label.password = true;
        SetPlayerPrefs();
        UIEventListener.Get(loginBtn).onClick += toLoginGame;
        UIEventListener.Get(registerBtn).onClick += toAccountRegister;
        transform.Find("loginPanelBG/loginBG").GetComponent<UITexture>().shader = Shader.Find("Unlit/Transparent Colored");
        transform.Find("loginPanelBG/Sprite").GetComponent<UITexture>().shader = Shader.Find("Unlit/Transparent Colored");
        useNameCheck = transform.Find("loginPanelMutual/loginUseNamePassWord/loginUseName/Checkbox").GetComponent<UICheckbox>();
        passWordCheck = transform.Find("loginPanelMutual/loginUseNamePassWord/loginPassWord/Checkbox").GetComponent<UICheckbox>();
        CreateAudio();

        useNameLabel.onSubmit += UseNameOnSubit;
        passWordLabel.onSubmit += PassWorldOnSubit;
        if (PlayerPrefs.GetInt(isUseNameCheck) == 1)
            useNameCheck.isChecked = true;
        else
            useNameCheck.isChecked = false;

        if (PlayerPrefs.GetInt(isPassWordCheck) == 1)
            passWordCheck.isChecked = true;
        else
            passWordCheck.isChecked = false;

        useNameCheck.onStateChange += OnUseNameCheck;
        passWordCheck.onStateChange += OnPassWordCheck;

        UIEventListener.Get(transform.Find("loginPanelMutual/buttomLeft/returnBtn").gameObject).onClick += OnReturnClick;
        //ScreenEvent.OnScreenChangEvent += OnScreenChange;
	}

    private void OnReturnClick(GameObject go)
    {
        GUIManager.Instance.GetUIView(UIConfig.ServerOptionPanel).SetActive(true);
        GUIManager.Instance.RemoveUIView(UIConfig.LoginPanelAssetId);
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
    }

    private void OnPassWordCheck(bool check)
    {
        passWord = passWordL.text;
        if (check)//如果记住密码，就单独记住密码
        {
            PlayerPrefs.SetString(passWordPrefsKey, passWord);
            PlayerPrefs.SetInt(isPassWordCheck, 1);
        }
        else 
        {
            PlayerPrefs.DeleteKey(passWordPrefsKey);
            PlayerPrefs.SetInt(isPassWordCheck, 0);
        }
    }

    private void OnUseNameCheck(bool check)
    {
        useName = useNameL.text;
        if (check)//如果记住账号就单独记住账号和CHECK的状态
        {
            PlayerPrefs.SetString(useNamePrefsKey, useName);
            PlayerPrefs.SetInt(isUseNameCheck, 1);
        }
        else//如果不是，就要把记住密码设成flase并且删除所有
        {
            PlayerPrefs.DeleteKey(useNamePrefsKey);
            PlayerPrefs.SetInt(isUseNameCheck, 0);
            passWordCheck.isChecked = false;
        }
    }

    private void PassWorldOnSubit(string str)
    {
        if (!MathUtils.RegExp(useNameLabel.text, Global.RexExp_Password))
        {
            //GUIManager.Instance.ShowDialogBox(UITextConfig.Instance.GetUIText("Register_Error_3"));
        }
    }

    private void UseNameOnSubit(string str)
    {
        if (!MathUtils.RegExp(useNameLabel.text, Global.RexExp_Account))
        {
            //GUIManager.Instance.ShowDialogBox(UITextConfig.Instance.GetUIText("Register_Error_5"));
        }
    }

    void Start()
    {
        if (StrUtil.ReciveCommandLine(System.Environment.GetCommandLineArgs()))
        {
            this.toLoginGame(null);
        }
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.GAME_NETWORK_CONNECT_SUCC:
                OnLoginGame();
                break;
                
            case ObjectEvent.GAME_ACCOUNT_REGISTER_SUCC:
                AccountInfo accountInfo = param as AccountInfo;
                this.useNameL.text = accountInfo.userName;
                this.passWordL.text = accountInfo.password;
                Debug.Log(accountInfo.userName + "|" + accountInfo.password);
                this.toLoginGame(null);
                break;

            default:
                break;
        }
    }

    void OnDestroy()
    {
        //ScreenEvent.OnScreenChangEvent -= OnScreenChange;
    }

    private void OnScreenChange(Vector2 vec)
    {
        transform.Find("loginPanelBG/loginBG").localScale = new Vector3(vec.x, vec.y, 1f);
    }

    private void SetPlayerPrefs()
    {
        useNameLabel.text = useName = Utility.GetPlayerPrefs(useNamePrefsKey);
        passWordLabel.text = passWord = Utility.GetPlayerPrefs(passWordPrefsKey);
    }

    public void OnLoginGame()
    {
        if (!string.IsNullOrEmpty(ServiceInfo.validate))
        {
            this.SendLoginVerifyToServer();
            return;
        }

        useName = useNameL.text;
        passWord = passWordL.text;
        if (useName.Equals(""))
        {
            if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("UseNameError"));
            return;
        }
        if (!useName.Equals(Utility.GetPlayerPrefs(useNamePrefsKey)))
        {
            Debug.Log("not the same count, so reset the fog");
            RoleInfo.ResetFog = true;
        }
        if (useNameCheck.isChecked)
        {
            PlayerPrefs.SetString(useNamePrefsKey, useName);
            PlayerPrefs.SetInt(isUseNameCheck, 1);
            if (passWordCheck.isChecked)
            {
                PlayerPrefs.SetString(passWordPrefsKey, passWord);
                PlayerPrefs.SetInt(isPassWordCheck, 1);
            }
            else
            {
                PlayerPrefs.DeleteKey(passWordPrefsKey);
                PlayerPrefs.SetInt(isPassWordCheck, 0);
            }
        }
        else
        {
            PlayerPrefs.DeleteKey(useNamePrefsKey);
            PlayerPrefs.SetInt(isUseNameCheck, 0);
            PlayerPrefs.DeleteKey(passWordPrefsKey);
            PlayerPrefs.SetInt(isPassWordCheck, 0);
        }
        //if (passWordCheck.isChecked)
        //    Utility.SetPlayerPrefs(passWordPrefsKey, passWord);
        //else
        //    Utility.DeletePrefs(passWordPrefsKey);

        //if (useNameCheck.isChecked)
        //    Utility.SetPlayerPrefs(useNamePrefsKey, useName);
        //else
        //{
        //    passWordCheck.isChecked = false;
        //    Utility.DeletePrefs(useNamePrefsKey);
        //}
        ServiceInfo.account = useName;
        ServiceInfo.MD5Pass = StrUtil.getMa5PassStr(passWord);

        this.SendLoginVerifyToServer();
    }

    void SendLoginVerifyToServer()
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        SceneControl control = ControlManager.GetControl<SceneControl>();
        if (control != null)
        {
            control.SendUserVerifyReq();
            Debug.Log(string.Format("account:{0}, pwd:{1}, validate:{2}", ServiceInfo.account, ServiceInfo.MD5Pass, ServiceInfo.validate));
        }
    }

    void toAccountRegister(GameObject go)
    {
        if (Global.REGISTER_IS_OPEN == 0)
        {
            GUIManager.Instance.ShowDialogBox(Global.Text.GetText("Prompt_ThisFunctionNotOpen"));
            return;
        }

        if (Application.platform != RuntimePlatform.WindowsEditor && Application.platform != RuntimePlatform.OSXEditor)
            GUIManager.Instance.AddAndGetUIView(UIConfig.AccoutRegisterPanel);
        else
            Application.OpenURL(UrlManager.GAME_WONIU_REGISTER_URL);
    }
    private bool CanLogin = true;
    private void toLoginGame(GameObject go)
    {
        UnityTimer.Start(this, Global.LoginProtectTime, delegate { CanLogin = true; });
        if (CanLogin)
        {
            CanLogin = false;
            if (Client.network.IsConnected())
            {
                Client.network.ReConnect();
            }

            Client.network.AsyncConnectToServer();
            Debug.Log("==toLoginGame==");
#if UNITY_ANDROID && COH_LEGACY_ANDROID_SDK
            if (Application.platform == RuntimePlatform.Android)
            {
                OnLoginGame();
                Debug.Log("==toLoginGameAndroid==");
            }
#endif
        }
        else
        {
            //Debug.Log("~~~~aoyun nimei nimei nimei nimei~~~~");
            //GUIManager.Instance.ShowView(UIConfig.RegisterPanel);
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("LoginErrorTips1"));
        }
    }

    private void OnEnable()
    {
        EventManager.RegisterEvent(ObjectEvent.GAME_NETWORK_CONNECT_SUCC, this);
        EventManager.RegisterEvent(ObjectEvent.GAME_ACCOUNT_REGISTER_SUCC, this);
    }

    private void OnDisable()
    {
        EventManager.UnRegisterEvent(ObjectEvent.GAME_NETWORK_CONNECT_SUCC, this);
        EventManager.UnRegisterEvent(ObjectEvent.GAME_ACCOUNT_REGISTER_SUCC, this);
    }

    void CreateAudio()
    {
        UnityTimer.Start(this, 0.6f, delegate()
        {           
            AudioManagerControl.Instance.PlayAudio(AudioType.Login);
        });
    }    
}
