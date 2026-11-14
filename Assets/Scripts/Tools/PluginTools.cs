using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

/// <summary>
/// * SnailSDK(IOS版)与Unity对接类
/// * 兼容SDK版本v20131106
/// * tianyt 2013-11-07
/// * gc 2014-02-08 追加微博微信分享，以小鱼代码为基础修改
/// </summary>
public class PluginTools
{
    public delegate void CompleteHandler(RegisterResult result);
    public delegate void ActivationCodeHandler(string code);
    public delegate void ChooseImageURLHandler(string url);

    //private static CompleteHandler commonRegisterHandler;
    //private static CompleteHandler mobileRegisterHandler;
    //private static CompleteHandler sendSMSRegisterHandler;
    //private static CompleteHandler registerHandler;
    //private static CompleteHandler registerPushServerHandler;
    private static ChooseImageURLHandler chooseImageHandler;

    public static ChooseImageURLHandler ChooseImageHandler
    {
        get { return PluginTools.chooseImageHandler; }
    }
    private static CompleteHandler wxSenderHandler;

    public static CompleteHandler WxSenderHandler
    {
        get { return PluginTools.wxSenderHandler; }
    }

    private static string accessId;
    private static string accessPassword;
    private static string accessType;
    private static string accessSeed;
    private static string registerServerUrl;
    private static string checkUpdateUrl;

    private const string CHANNEL_ID = "A0001"; //渠道ID
    private const string GAME_ID = "30"; //GameID

    //账号注册相关
    [DllImport("__Internal")]
    private static extern void U3DSetCallBack(string gameObjectName);
    [DllImport("__Internal")]
    private static extern void U3DInitRegisterServerAddress(string registerServerAddress);
    [DllImport("__Internal")]
    private static extern void U3DCheckUpdate(string appUpdateUrl);
    [DllImport("__Internal")]
    private static extern void U3DSetDebug(bool isDebug);
    [DllImport("__Internal")]
    private static extern bool U3DGetDebugModel();
    [DllImport("__Internal")]
    private static extern void U3DCommondRegister(string uname, string password, string accessId, string accessPwd, string accessType, string seed, string gameId, string channelID);
    [DllImport("__Internal")]
    private static extern void U3DMobileRegister(string mobile, string password, string smscode, string accessId, string accessPwd, string accessType, string seed, string gameId, string channelID);
    [DllImport("__Internal")]
    private static extern void U3DSendSMS(string mobile);
    [DllImport("__Internal")]
    private static extern void U3DStartLoading(string tipText);
    [DllImport("__Internal")]
    private static extern void U3DStopLoading();

    //客户端消息推送
    [DllImport("__Internal")]
    private static extern void U3DPopSnailGameRegisterCenter(int gameId);

    //客户端数据采集相关
    [DllImport("__Internal")]
    private static extern void U3DDataCollectionInit(int gameId, int serverId, string serverIp, string account, string roleName, string channelID);
    [DllImport("__Internal")]
    private static extern void U3DCollectLogin(long time);
    [DllImport("__Internal")]
    private static extern void U3DCollectCreate(long time);
    [DllImport("__Internal")]
    private static extern void U3DCollectDisConnect(long time);
    [DllImport("__Internal")]
    private static extern void U3DCollectBackGround(long time);
    [DllImport("__Internal")]
    private static extern void U3DCollectLoadResource(bool isSuccess);
    [DllImport("__Internal")]
    private static extern void U3DAccountActive(string accout, string _actKey, string _gameId, string _serverId);

    public static void SetPluginPropertys()
    {
        accessId = ServiceInfo.accessId;
        accessPassword = ServiceInfo.accessPassword;
        accessType = ServiceInfo.accessType;
        accessSeed = ServiceInfo.seed;
        registerServerUrl = ServiceInfo.registerServerUrl;

#if UNITY_IPHONE && PLATFORM_PP
        checkUpdateUrl = ServiceInfo.version_update_path_pp;
#elif UNITY_IPHONE&&!PLATFORM_PP
        checkUpdateUrl = ServiceInfo.version_update_path;
#endif
        if (IsAllowRunning())
        {
            U3DSetDebug(ServiceInfo.debug);

            U3DInitRegisterServerAddress(registerServerUrl);
        }

#if UNITY_ANDROID && !UNITY_EDITOR && PLATFORM_UC && COH_LEGACY_ANDROID_SDK
        checkUpdateUrl = ServiceInfo.version_update_path_android_uc;
        InitToAndroid();
        checkUpdate.CallStatic("setDebugModel", ServiceInfo.debug);
        CallRegister("initRegisterServerAddress", new string[] { registerServerUrl });
#elif UNITY_ANDROID && !UNITY_EDITOR && PLATFORM_CJG && COH_LEGACY_ANDROID_SDK
        checkUpdateUrl = ServiceInfo. version_update_path_android_cjg;
        InitToAndroid();
        checkUpdate.CallStatic("setDebugModel", ServiceInfo.debug);
        CallRegister("initRegisterServerAddress", new string[] { registerServerUrl });
#elif UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        checkUpdateUrl = ServiceInfo.version_update_path_android;
        InitToAndroid();
        checkUpdate.CallStatic("setDebugModel", ServiceInfo.debug);
        CallRegister("initRegisterServerAddress", new string[] { registerServerUrl });
#endif

    }
    /// <summary>
    /// 获得MAC地址
    /// </summary>
    public static void GetMacAdress(string gameobject)
    {
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        CallRegister("getMacAddress", new string[] { gameobject });
#endif
    }

    public void sendMacAddress(string macAdd)
    {
        ServiceInfo.deviceToken = macAdd;
    }

    /// <summary>
    /// 初始化插件
    /// </summary>
    /// <param name="_gameObjectName">接收回调的gameObject</param>
    /// <param name="isDebugModel">true-内网环境 false-正式环境</param>
    public static void Init(string _gameObjectName)
    {
        if (IsAllowRunning())
            U3DSetCallBack(_gameObjectName);
    }

    /// <summary>
    /// 检测版本更新
    /// </summary>
    public static void CheckUpdate()
    {
        // Call plugin only when running on real device
        if (IsAllowRunning())
            if (checkUpdateUrl != "" || checkUpdateUrl!=null)
            {
                U3DCheckUpdate(checkUpdateUrl);
            }
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        CallRegister("checkUpdate", new string[] { checkUpdateUrl });
        curInfoMes = checkUpdateUrl;
#endif
    }

    /// <summary>
    /// 打开通用注册中心(含UI)
    /// </summary>
    public static void OpenRegisterCenter()
    {
        if (IsAllowRunning() && !string.IsNullOrEmpty(GAME_ID))
            U3DPopSnailGameRegisterCenter(Convert.ToInt32(GAME_ID));
    }

    /// <summary>
    /// 获取当前注册调用计费环境
    /// </summary>
    /// <returns>true-内测环境 false-正式环境</returns>
    public static bool GetDebugMode()
    {
        if (IsAllowRunning())
            return U3DGetDebugModel();
        return false;
    }

    /// <summary>
    /// 个性化账号注册
    /// </summary>
    /// <param name="uname">账号</param>
    /// <param name="password">密码</param>
    public static void CommondRegister(string uname, string password)
    {
        if (IsAllowRunning())
            U3DCommondRegister(uname, password, accessId, accessPassword, accessType, accessSeed, GAME_ID, CHANNEL_ID);
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        CallRegister("commonRegister", new string[] { uname, password, accessId, accessPassword, accessType, accessSeed, GAME_ID, CHANNEL_ID });
        curInfoMes = uname + "," + password + "," + GAME_ID;
#endif
    }

    /// <summary>
    /// 手机号码注册
    /// </summary>
    /// <param name="mobile">手机号</param>
    /// <param name="password">密码</param>
    /// <param name="smscode">短信验证码</param>
    public static void MobileRegister(string mobile, string password, string smscode)
    {
        if (IsAllowRunning())
            U3DMobileRegister(mobile, password, smscode, accessId, accessPassword, accessType, accessSeed, GAME_ID, CHANNEL_ID);
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        CallRegister("mobileRegister", new string[] { mobile, password, smscode, accessId, accessPassword, accessType, accessSeed, GAME_ID, CHANNEL_ID });
        curInfoMes = mobile + "," + password + smscode;
#endif
    }

    /// <summary>
    /// 发送验证码
    /// </summary>
    /// <param name="mobile">手机号</param>
    public static void SendSMS(string mobile)
    {
        if (IsAllowRunning())
            U3DSendSMS(mobile);
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        CallRegister("sendSMS", new string[] { mobile });
        curInfoMes = mobile;
#endif
    }
    /** 帐号激活
    * @param accout        帐号
    * @param actKey       激活码
    **/
    public static void AccountActive(string accout, string actKey)
    {
        if (IsAllowRunning())
            U3DAccountActive(accout, actKey, PluginTools.GAME_ID, "0");
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        checkUpdate.CallStatic("accountActive", accout, actKey, PluginTools.GAME_ID, "0");
#endif
    }

    /// <summary>
    /// 开启Loading(原生API)
    /// </summary>
    /// <param name="tipText">显示内容</param>
    public static void StartLoading(string tipText)
    {
        if (IsAllowRunning())
            U3DStartLoading(tipText);
    }

    /// <summary>
    /// 停止Loading(原生API)
    /// </summary>
    public static void StopLoading()
    {
        if (IsAllowRunning())
            U3DStopLoading();
    }

    /// <summary>
    /// 初始化采集
    /// </summary>
    /// <param name="serverId">服务器ID</param>
    /// <param name="serverIp">服务器IP</param>
    /// <param name="account">账号</param>
    /// <param name="roleName">角色名</param>
    public static void DataCollectionInit(int serverId, string serverIp, string account, string roleName)
    {
        if (IsAllowRunning() && !string.IsNullOrEmpty(GAME_ID))
            U3DDataCollectionInit(Convert.ToInt32(GAME_ID), serverId, serverIp, account, roleName, CHANNEL_ID);
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        checkUpdate.CallStatic("dataCollectionInit", Convert.ToInt32(GAME_ID), serverId, serverIp, account, roleName, CHANNEL_ID);
#endif
    }

    /// <summary>
    /// 采集账号登录
    /// </summary>
    /// <param name="time">耗时(毫秒)</param>
    public static void CollectLogin(long time)
    {
        if (IsAllowRunning())
            U3DCollectLogin(time);
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        checkUpdate.CallStatic("collectLogin", (int)Math.Min(int.MaxValue, Math.Max(0L, time)));
#endif
    }

    /// <summary>
    /// 采集创建角色
    /// </summary>
    /// <param name="time">耗时(毫秒)</param>
    public static void CollectCreateRole(long time)
    {
        if (IsAllowRunning())
            U3DCollectCreate(time);
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        checkUpdate.CallStatic("collectCreateRole", (int)Math.Min(int.MaxValue, Math.Max(0L, time)));
#endif
    }

    /// <summary>
    /// 采集断线时间
    /// </summary>
    /// <param name="time">耗时(毫秒)</param>
    public static void CollectDisConnect(long time)
    {
        if (IsAllowRunning())
            U3DCollectDisConnect(time);
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        checkUpdate.CallStatic("collectOffLine", (int)Math.Min(int.MaxValue, Math.Max(0L, time)));
#endif
    }

    /// <summary>
    /// 采集资源加载
    /// </summary>
    /// <param name="isSuccess">是否完成</param>
    public static void CollectLoadResource(bool isSuccess)
    {
        if (IsAllowRunning())
            U3DCollectLoadResource(isSuccess);
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        InitToAndroid();
        checkUpdate.CallStatic("collectLoadResource", isSuccess);
#endif
    }

    private static bool IsAllowRunning()
    {
        if (Application.platform != RuntimePlatform.IPhonePlayer)
        {
            Debug.Log("Call plugin only when running on real device");
            return false;
        }

        return true;
    }

    public static string curInfoMes = "";
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
    private const string SDK_JAVA_CLASS_REGISTER = "com.snail.adr.hero.UnityRegisterService";


    //控制包名
#if PLATFORM_UC
    private const string SDK_JAVA_CLASS_UPDATE = "com.snail.adr.hero.uc.MainActivity";//uc
#elif PLATFORM_CJG
    private const string SDK_JAVA_CLASS_UPDATE = "com.snail.adr.hero.snail.MainActivity";//免商店（原蜗牛藏经阁）
#else
    private const string SDK_JAVA_CLASS_UPDATE = "com.snail.adr.hero.MainActivity";//snail
#endif
    private static AndroidJavaClass checkUpdate = null;

    //初始化Android
    static void InitToAndroid()
    {
        if (checkUpdate == null)
        {
            checkUpdate = new AndroidJavaClass(SDK_JAVA_CLASS_UPDATE);
            curInfoMes = checkUpdate.ToString();
        }
    }

    public static void InitSnailSDK(int appId, string appKey)
    {
#if !UNITY_EDITOR
        InitToAndroid();
        checkUpdate.CallStatic("initSnailSDK", appId, appKey);
#endif
    }
    /// <summary>
    /// 获得藏经阁的uuid和token 
    /// </summary>
    /// <param name="gameObjectName"></param>
    public static void getAuthorization(string gameObjectName)
    {
#if !UNITY_EDITOR
        //checkUpdate.CallStatic("getAuthorization", "SnailPluginsUtils");
        InitToAndroid();
        checkUpdate.CallStatic("getAuthorization", gameObjectName);
#endif
    }
    /// <summary>
    /// 打开蜗牛商城
    /// </summary>
    public static void OpenCJGShop(string gameObjectName)
    {
#if !UNITY_EDITOR
        CJGCallBackMessage.uuid = null;
        CJGCallBackMessage.token = null;
        InitToAndroid();
        checkUpdate.CallStatic("openShop", gameObjectName);
#endif
    }

    //调用Android注册接口
    static void CallRegister(string methods, object[] objs)
    {
        InitToAndroid();
        checkUpdate.CallStatic(methods, objs);
    }
#endif

#if !PLATFORM_PP && !PLATFORM_UC
    #region 对xcode接口 微信
    /// <summary>
    /// 初始化注册微信
    /// <param name="appleid">wxAppleid</param> 
    /// </summary>
    [DllImport("__Internal")]
    private static extern void U3DRegistWebChat(string appleid);
    /// <summary>
    /// 设置官网地址
    /// <param name="url">官网地址</param> 
    /// </summary>
    [DllImport("__Internal")]
    private static extern void U3DSetAppStoreURL(string url);
    /// <summary>
    /// 切换平台
    /// <param name="sceneid">ShareSceneType枚举</param> 
    /// </summary>
    [DllImport("__Internal")]
    private static extern void U3DChangeShareScene(int sceneid);
    /// <summary>
    /// 发送文本数据
    /// <param name="title">文本标题</param>
    /// <param name="content">文本内容</param>
    /// </summary>
    [DllImport("__Internal")]
    private static extern void U3DSendShareStringContent(string title, string content, string customXML);
    /// <summary>
    /// 发送带图片的文本数据
    /// <param name="title">文本标题</param>
    /// <param name="content">文本内容</param>
    /// <param name="url">图片本地绝对路径</param>
    /// </summary>
    [DllImport("__Internal")]
    private static extern void U3DSendShareImageStringContent(string title, string content, string url, string customXML);
    /// <summary>
    /// 发送图片
    /// <param name="url">图片本地绝对路径</param>
    /// </summary>
    [DllImport("__Internal")]
    private static extern void U3DSendImageContent(string title, string content, string url);
    #endregion
    #region 对xcode接口 新浪微博
    /// <summary>
    /// 初始化注册新浪微博
    /// <param name="appleid">wxAppleid</param> 
    /// </summary>
    [DllImport("__Internal")]
    private static extern void U3DRegistXinLangWeiBo(string appleid);
    #endregion
    #region 对xcode接口 腾讯微博
    /// <summary>
    /// 初始化注册腾讯微博
    /// <param name="appleid">appleid</param> 
    /// <param name="secret">secret</param> 
    /// </summary>
    [DllImport("__Internal")]
    private static extern void U3DRegistTenXunWeiBo(string appleid, string secret);
    #endregion
    #region 选择相片
    /// <summary>
    /// 选择相片
    /// </summary>
    [DllImport("__Internal")]
    private static extern void U3DChooseImage();
    #endregion
    #region 获取网络状态0 无网络 1 wifi 2 2G/3G
    /// <summary>
    /// 选择相片
    /// </summary>
    [DllImport("__Internal")]
    private static extern int U3DgetCurrentNetState();
    #endregion
#endif
    #region 微信 新浪微博 腾讯微博 选择相片 Android接口
#if UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
    private static AndroidJavaClass jc = null;
    private static int platformType = 0;
    //private static AndroidJavaObject jo = null;
    private static void InitAndroidJava()
    {
        if (jc == null)// && jo == null
        {
            jc = new AndroidJavaClass("com.snailgame.wx.WxPush");
            //jc = new AndroidJavaClass("com.snailgames.CrazyFish.CrazyFishActivity");
            //jo = jc.GetStatic<AndroidJavaObject>("currentActivity");
        }
    }
    /// <summary>
    /// 注册微信appId
    /// </summary>
    /// <param name="appId"></param>
    private static void RegisterWXAndroidAppId(string appId)
    {
        InitAndroidJava();
        jc.CallStatic("init", appId, "PluginToolsCallback");
        //Debug.Log(jo.Call<string>("SetCallback", new object[] { "PluginToolsCallback", "PrintCallback" }));
        //Debug.Log(jo.Call<string>("RegisterWX", new object[] { appId }));
    }
    /// <summary>
    /// 注册腾讯微博
    /// </summary>
    /// <param name="appid"></param>
    /// <param name="app_secket"></param>
    private static void RegisterTCWeiboAndroid(long appid, string app_secket)
    {
        InitAndroidJava();
        //Debug.Log(jo.Call<string>("SetCallback", new object[] { "PluginToolsCallback", "PrintCallback" }));
        //Debug.Log(jo.Call<string>("RegisterTCWeibo", new object[] { appid, app_secket }));
    }
    /// <summary>
    /// 注册新浪微博
    /// </summary>
    /// <param name="appKey"></param>
    private static void RegisterSinaWeiboAndroid(string appKey)
    {
        InitAndroidJava();
        //Debug.Log(jo.Call<string>("SetCallback", new object[] { "PluginToolsCallback", "PrintCallback" }));
        //Debug.Log(jo.Call<string>("RegisterSinaWeibo", new object[] { appKey }));
    }
    /// <summary>
    /// 分享图片标题内容
    /// </summary>
    /// <param name="title"></param>
    /// <param name="content"></param>
    /// <param name="url"></param>
    private static void ShareAndroidImageContent(string title, string content, string url)
    {
        InitAndroidJava();
        jc.CallStatic("shared",url, platformType, title, content, 150, "http://hero2.woniu.com");
        //Debug.Log(jo.Call<string>("SetCallback", new object[] { "PluginToolsCallback", "wxSendFinished" }));
        //Debug.Log(jo.Call<string>("ShareImageContent", new object[] { title, content, url }));
    }
    /// <summary>
    /// 设置分享到哪个平台
    /// </summary>
    /// <param name="platform"></param>
    private static void SetSharePlatform(int platform)
    {
        InitAndroidJava();
        if(platform ==1)
            platformType = 0;
        else
            platformType = 1;
        //Debug.Log(jo.Call<string>("SetCallback", new object[] { null, null }));
        //Debug.Log(jo.Call<string>("SetSharePlatform", new object[] { platform }));
    }
    /// <summary>
    /// 选头像
    /// </summary>
    private static void PlayerHeaderAndroid()
    {
        InitAndroidJava();
        //Debug.Log(jo.Call<string>("SetCallback", new object[] { "PluginToolsCallback", "chooseImageFinishedAndroid" }));
        //Debug.Log(jo.Call<string>("PlayerHeader", new object[] { Application.persistentDataPath + "/myPlayerHeader.jpg" }));
    }
#endif
    #endregion

    /// <summary>
    /// 注册微信
    /// </summary>
    public static void registWebChat(string appId)
    {
        Debugging.Log("registWebChat");
#if UNITY_IPHONE && !UNITY_EDITOR &&!PLATFORM_PP
        U3DRegistWebChat(appId);
#elif UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        RegisterWXAndroidAppId(appId);
#endif
    }

    /// <summary>
    /// 注册新浪微博
    /// </summary>
    public static void registXinLangWeiBo(string appleID)
    {
        Debugging.Log("registXinLangWeiBo");
#if UNITY_IPHONE && !UNITY_EDITOR &&!PLATFORM_PP
        U3DRegistXinLangWeiBo(appleID);
//#elif UNITY_ANDROID && !UNITY_EDITOR
//        RegisterSinaWeiboAndroid(appleID);
#endif
    }

    /// <summary>
    /// 注册腾讯微博
    /// </summary>
    public static void registTenXunWeiBo(string appleID, string secret)
    {
        Debugging.Log("registTenXunWeiBo");
#if UNITY_IPHONE && !UNITY_EDITOR &&!PLATFORM_PP
        U3DRegistTenXunWeiBo(appleID, secret);
//#elif UNITY_ANDROID && !UNITY_EDITOR
//        RegisterTCWeiboAndroid(long.Parse(appleID), secret);
#endif
    }

    /// <summary>
    /// 设置AppStore地址
    /// </summary>
    public static void setAppStoreURL(string url)
    {
        Debugging.Log("setAppStoreURL");
#if UNITY_IPHONE && !UNITY_EDITOR &&!PLATFORM_PP
        U3DSetAppStoreURL(url);
#endif
    }

    /// <summary>
    /// 切换平台
    /// <param name="sceneid">ShareSceneType枚举</param> 
    /// </summary>
    public static void changeShareScene(ShareSceneType sceneid)
    {
        Debugging.Log("changeShareScene:" + (int)sceneid);
#if UNITY_IPHONE && !UNITY_EDITOR &&!PLATFORM_PP
        U3DChangeShareScene((int)sceneid);
#elif UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        SetSharePlatform((int)sceneid);
#endif
    }

    /// <summary>
    /// 发送文本数据
    /// <param name="title">文本标题</param>
    /// <param name="content">文本内容</param>
    /// </summary>
    public static void sendShareStringContent(string title, string content, CompleteHandler handler)
    {
        Debugging.Log("sendShareStringContent:" + title + "  " + content);
        wxSenderHandler = handler;
#if UNITY_IPHONE && !UNITY_EDITOR &&!PLATFORM_PP
        U3DSendShareStringContent(title, content, "");
#endif
    }

    /// <summary>
    /// 发送带Icon的文本数据
    /// <param name="title">文本标题</param>
    /// <param name="content">文本内容</param>
    /// <param name="url">图片本地绝对路径</param>
    /// <param name="customXML">自定义数据xml格式</param>
    /// </summary>
    public static void sendShareImageStringContent(string title, string content, string url, CompleteHandler handler)
    {
        Debugging.Log("sendShareImageStringContent:" + title + "  " + content + "  " + url);
        wxSenderHandler = handler;
#if UNITY_IPHONE && !UNITY_EDITOR &&!PLATFORM_PP
        U3DSendShareImageStringContent(title, content, url, "");
#endif
    }

    /// <summary>
    /// 发送图片
    /// <param name="title">文本标题</param>
    /// <param name="content">文本内容</param>
    /// <param name="url">图片本地绝对路径</param>
    /// </summary>
    public static void sendImageContent(string title, string content, string url, CompleteHandler handler)
    {
        Debugging.Log("sendImageContent:" + title + "  " + content + "  " + url);
        wxSenderHandler = handler;
#if UNITY_IPHONE && !UNITY_EDITOR &&!PLATFORM_PP
        U3DSendImageContent(title, content, url);
#elif UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        ShareAndroidImageContent(title, content, url);
#endif

    }

    /// <summary>
    /// 选择相片
    /// </summary>
    public static void chooseImage(ChooseImageURLHandler handler)
    {
        Debugging.Log("chooseImage");
        chooseImageHandler = handler;
#if UNITY_IPHONE && !UNITY_EDITOR &&!PLATFORM_PP
        U3DChooseImage();
#elif UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        PlayerHeaderAndroid();
#endif
    }
    /// <summary>
    /// 获取网络状态0 无网络 1 wifi 2 2G/3G
    /// </summary>
    public static NetStateType currentNetState()
    {
        Debugging.Log("currentNetState");
#if UNITY_IPHONE && !UNITY_EDITOR 
        int state = U3DgetCurrentNetState();
        return (NetStateType)state;
#else
        return NetStateType.WIFI;
#endif
    }
}

public enum NetStateType
{
    /// <summary>
    /// 无网络
    /// </summary>
    NONE = 0,
    /// <summary>
    /// wifi
    /// </summary>
    WIFI = 1,
    /// <summary>
    /// 2G/3G
    /// </summary>
    GPRS = 2
}

public enum ShareSceneType
{
    /// <summary>
    /// 微信
    /// </summary>
    WX_SESSION = 0,
    /// <summary>
    /// 朋友圈
    /// </summary>
    WX_TIMELINE = 1,
    /// <summary>
    /// 新浪微博
    /// </summary>
    XINLANGWEIBO = 2,
    /// <summary>
    /// 腾讯微博
    /// </summary>
    TENXUNWEIBO = 3
}
