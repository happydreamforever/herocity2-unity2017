//#define PLATFORM_UC
//#define PLATFORM_PP
//#define PLATFORM_CJG
/*
*PLATFORM_UC  uc平台
*/

using UnityEngine;
using System.Collections;

public class PlatformLink
{
    private static byte platformType;//2-PP,3-UC,4-CJG

    public static byte PlatformType
    {
        get { return PlatformLink.platformType; }
    }

    /// <summary>
    /// 开始各个平台对接
    /// </summary>
    public static bool InitPlatformLink()
    {
#if PLATFORM_UC && UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        //uc平台对接
        PlatformInfo platform = XMLManager.PlatformInfo.GetPlatformInfo("2");
        //UCGameSdk.initSDK(true, 0, UCConfig.cpid, UCConfig.gameid, UCConfig.serverid, UCConfig.servername, false, false);
        //UCGameSdk.initSDK(true, 0, platform.CpId, platform.AppId, ServiceInfo.serverId, ServiceInfo.game_server_name, false, false);
        UCGameSdk.initSDK(ServiceInfo.UC_DebugMode, 0, platform.CpId, platform.AppId, 2384, "Hero City II", false, false);
        platformType = 3;
        return true;
#elif UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP
        PlatformInfo platform = XMLManager.PlatformInfo.GetPlatformInfo("1");
        PPHelperLink.initSDK(platform.AppId,platform.AppKey,false,10,true,true,false,"close recharge message",true,true,true,true,PPHelperBehaviour.Instance.name);
        platformType = 2;
        return true;
#elif PLATFORM_CJG && UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        CJGGameSdk.InitCJGSKD();
        platformType = 4;
        return true;
#endif
        return false;
    }
    /// <summary>
    /// 登陆
    /// </summary>
    public static bool ShowLoginView()
    {
#if PLATFORM_UC && UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        //uc平台对接
        if (UCConfig.inited)
        {
            UCGameSdk.login(false, "");
            return true;
        }
        else
        {
            return false;
        }
        //UCGameSdk.login(false, "");
        return true;
#elif UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP
        PPHelperLink.showLoginView();
        return true;
#elif PLATFORM_CJG && UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        //CJGGameSdk.getAuthorization();
        CJGGameSdk.login();
        return true;
#endif
        return false;
    }

    
/// <summary>
/// 
/// </summary>
/// <param name="product">各平台上的商品标识，应该在平台上架时考虑统一</param>
    public static void Pay(ShopItem product, string info)
    {
#if PLATFORM_UC && UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        //uc平台对接
        info = ServiceInfo.gameId + "," + ServiceInfo.serverId.ToString() + "," + info;
        //UCGameSdk.pay(false, (float)product.ItemPrice, ServiceInfo.serverId, RoleInfo.roleId.ToString(), RoleInfo.roleName, RoleInfo.title.ToString(), "", XMLManager.WebAdressLoad.GetURLByID("3"));
        //UCGameSdk.pay(false, (float)product.ItemPrice, 2384, RoleInfo.roleId.ToString(), RoleInfo.roleName, RoleInfo.title.ToString(), info, XMLManager.WebAdressLoad.GetURLByID("3"));
        if(ServiceInfo.UC_CallBackUrl != string.Empty)
            UCGameSdk.pay(false, (float)product.ItemPrice, 2384, RoleInfo.roleId.ToString(), RoleInfo.roleName, RoleInfo.title.ToString(), info, ServiceInfo.UC_CallBackUrl);
        else
            UCGameSdk.pay(false, (float)product.ItemPrice, 2384, RoleInfo.roleId.ToString(), RoleInfo.roleName, RoleInfo.title.ToString(), info, XMLManager.WebAdressLoad.GetURLByID("3"));
#elif  UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP
        //UNITY_IPHONE && !UNITY_EDITOR &&
        //ChargeServiceReq request = new ChargeServiceReq();
        //request.setItemId(product.ItemPrice);
        //Utility.SendNetPacket(MSGID_C2S.C2S_SHOP_GENERATE_BILL_REQ, request);
        //PPHelperLink.exchangeGoods(product.ItemPrice, 
        PPHelperLink.exchangeGoods((double)product.ItemPrice, info, product.ItemName, PPHelperLink.currentUserId().ToString(), ServiceInfo.serverId);
#endif
    }
    /// <summary>
    /// 退出游戏
    /// </summary>
    public static void QuitGame()
    {
#if PLATFORM_UC && UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        //uc平台对接
        UCGameSdk.exitSDK();
#endif
    }

    /// <summary>
    /// 通用连接服务器，连接上服务器后会调用  回调  派发ObjectEvent.GAME_NETWORK_CONNECT_SUCC消息，暂在GameSystemControl里处理该消息以向服务器请求“验证不登录”
    /// 注：第三方平台在调用该方法前应按照
    /// UC：#uc_gmidssh1gamec53d5b0a78174b07aab462be45f1c436171878,3c38911c0a9f46eea47c182fff9ed95d 拼接
    /// #uc_gmid :固定字符
    /// ssh1gamec53d5b0a78174b07aab462be45f1c436171878 ：token
    /// 3c38911c0a9f46eea47c182fff9ed95d：uid
    /// PP：#pp_gmidtoken,uid
    /// </summary>
    public static void ConnectServerAndVerify()
    {
        ServerOption.logining = true;
        if (Client.network.IsConnected())
        {
            Client.network.ReConnect();
        }
        Client.network.AsyncConnectToServer();
    }

    public static void Logout()
    {
            //ChangerSceneParam sceneParam = new ChangerSceneParam();
            //sceneParam.ChangerScene = UIConfig.GameStartScenes;
            //sceneParam.AssetList = null;
            //sceneParam.LoadSceneName = UIConfig.GameLoginScenes;
            //Client.network.ReConnect(); //关闭Socket
            //EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
            //GameSystemControl control = ControlManager.GetControl<GameSystemControl>();
            //if (control != null)
            //{
            //    control.ColseTryConnect();
        //}
#if PLATFORM_UC && UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        UCGameSdk.logout();
#elif UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP
        PPHelperLink.PPlogout();
#endif

    }
}



