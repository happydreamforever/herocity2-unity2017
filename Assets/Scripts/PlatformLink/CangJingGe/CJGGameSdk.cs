using UnityEngine;
using System.Collections;

public class CJGGameSdk : MonoBehaviour {
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK

    private const string CJGCallBackName = "CJGCallBack";
    public static CJGCallBackMessage cjgCallBack = null;

    public static void InitCJGSKD()
    {
        GameObject ucCallBack = new GameObject(CJGCallBackName);
        cjgCallBack = ucCallBack.AddComponent<CJGCallBackMessage>();
        UnityEngine.Object.DontDestroyOnLoad(ucCallBack);
        PluginTools.InitSnailSDK(151899, "2CB1F1BA69D1FAD623918B741921BF05");
        getAuthorization();
    }

    public static void Login()
    { 
        
    }
    /// <summary>
    /// 处理藏经阁登陆过程
    /// </summary>
    public static void getAuthorization()
    {
        PluginTools.getAuthorization(CJGCallBackName);
    }
    /// <summary>
    /// 藏经阁登陆
    /// </summary>
    public static void login()
    {
        cjgCallBack.login();
        if (cjgCallBack != null)
        {
            //getAuthorization();
        }
        else
        {
            //InitCJGSKD();
            //cjgCallBack.login();
        }
    }

#endif
}
