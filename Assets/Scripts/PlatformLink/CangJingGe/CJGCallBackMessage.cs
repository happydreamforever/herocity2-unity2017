using UnityEngine;
using System.Collections;

public class CJGCallBackMessage : MonoBehaviour {
    public static string uuid = null;
    public static string token = null;
    public static string CJGErrorCode = null;
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
    public void sendAuthorizationDebug(string error)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) != null)
        {
            //GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate("藏经阁错误信息：" + error);
        }
    }
    /// <summary>
    /// 返回UUID和TOKEN
    /// </summary>
    /// <param name="token"></param>
    public void sendAuthorization(string tokenAndUUid)
    {
        string[] str = tokenAndUUid.Split(',');
        if (str != null && str.Length == 2)
        {
            uuid = str[0];
            token = str[1];
            //login();
        }
        else//验证字符串不符合规格，退出游戏
        {
            //Application.Quit();
        }
    }

    public void sendAuthorizationError(string error)
    {
        CJGErrorCode = error;
        //未输入账号密码或者账号密码错误等等
    }

    public void login()
    {
        switch (CJGErrorCode)
        {
                //蜗牛商店未安装
            case "30015":
                DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                dbc.ShowButton(true, 1);
                dbc.SetDialogBoxContent(UITextConfig.Instance.GetUIText("CJGTokenError1"));
                UnityTimer.Start(this, 8f, delegate {
                    Application.Quit();
                });
                return;
        }
        if (token == null || "".Equals(token) || uuid == null || "".Equals(uuid))
        {
            CJGGameSdk.getAuthorization();
            StartCoroutine(OnLogin());
        }
        else
        {
            ServiceInfo.validate = "#cjg_gmid" + token + "," + uuid;
            PlatformLink.ConnectServerAndVerify();
            StartCoroutine(sendUserVerifyReq());
        }
    }

    private IEnumerator OnLogin()
    {
        yield return new WaitForSeconds(.1f);
        if (token == null || "".Equals(token) || uuid == null || "".Equals(uuid))
        {
            StartCoroutine(OnLogin());
        }
        else
        {
            login();
        }
    }

    private IEnumerator sendUserVerifyReq()
    {
        yield return new WaitForSeconds(.5f);
        if (ModelManager.GetModel<Model>().IsNetConnected)
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                //不管有没有建立连接，直接发送验证不登陆消息
                SceneControl control = ControlManager.GetControl<SceneControl>();
                if (control != null)
                {
                    //control.SendUserVerifyReq();
                    control.SendLoginToServer();
                }
            }
            yield return null;
        }
        else
        {
            StartCoroutine(sendUserVerifyReq());
        }
    }
#endif
}
