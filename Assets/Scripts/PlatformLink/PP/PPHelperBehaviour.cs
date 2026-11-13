using UnityEngine;
using System.Collections;

public class PPHelperBehaviour : MonoBehaviour {
    public enum VerifyType
    {
        UserVerify = 0,//验证不登录
        CreateRole,
        Login,
        ReConnect,
        ReConnectWaitGameServer,
    }
    public VerifyType verifyType = VerifyType.UserVerify;
    private static PPHelperBehaviour mInstance;
    public static PPHelperBehaviour Instance
    {
        get
        {
            if (mInstance == null)
            {
                mInstance = UnityEngine.Object.FindObjectOfType(typeof(PPHelperBehaviour)) as PPHelperBehaviour;
            }
            if (mInstance == null)
            {
                GameObject iapObejct = new GameObject("PPHelperCallback");
                UnityEngine.Object.DontDestroyOnLoad(iapObejct);
                mInstance = iapObejct.AddComponent<PPHelperBehaviour>();
            }
            return mInstance;
        }
    }

    void U3D_payResultCallBack(string paramNoti)
    {
        if (int.Parse(paramNoti) == (int)Common.PPPayResultCode.PPPayResultCodeSucceed)
        {
            Utility.SendNetPacket(MSGID_C2S.C2S_BILL_TRANSACT_SUCCESS_REQ, null);
            //购买成功
        }

    }

    void U3D_closePageViewCallBack(string paramNoti)
    {

        //System.Console.WriteLine("U3D_closePageViewCallBack-" + paramNoti);
        int code = -1;
        if (int.TryParse(paramNoti, out code))
        {
            if ((Common.PPPageCode)code == Common.PPPageCode.PPLoginViewPageCode)
            {
                if ((!Application.loadedLevelName.Equals(UIConfig.GameLoginScenes)) && (!Application.loadedLevelName.Equals(UIConfig.GameStartScenes)) && (!Client.network.IsConnected()))
                {
                    ChangerSceneParam sceneParam = new ChangerSceneParam();
                    sceneParam.ChangerScene = UIConfig.GameStartScenes;
                    sceneParam.AssetList = null;
                    sceneParam.LoadSceneName = UIConfig.GameLoginScenes;
                    Debug.Log("==OnQuitGame==");
                    Client.network.ReConnect(); //关闭Socket
                    EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
                }
            }
        }

    }

    void U3D_closeWebViewCallBack(string paramNoti)
    {

        System.Console.WriteLine("U3D_closeWebViewCallBack-" + paramNoti);
    }


    void U3D_loginCallBack(string paramNoti)
    {
        //Bonjour.currentUserName();
        //System.Console.WriteLine("U3D_loginCallBack------token" + paramNoti + "-userid:" + Bonjour.currentUserId
#if UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP
        ServiceInfo.account = PPHelperLink.currentUserId().ToString();
        ServiceInfo.validate = "#pp_gmid" + paramNoti + "," + PPHelperLink.currentUserId(); //System.Guid.NewGuid().ToString().Replace("-", "");//
        if (mInstance.verifyType == VerifyType.UserVerify)
            PlatformLink.ConnectServerAndVerify();
        else if (mInstance.verifyType == VerifyType.CreateRole)
            EventManager.PostEvent(ObjectEvent.CREATE_ROLE_VERIFY, null);
        else if (mInstance.verifyType == VerifyType.Login)
            EventManager.PostEvent(ObjectEvent.LOGIN_VERIFY, null);
        else if (mInstance.verifyType == VerifyType.ReConnect)
        {
            Client.network.AsyncConnectToServer();
            mInstance.verifyType = VerifyType.ReConnectWaitGameServer;
        }
        //Debug.Log("PPHelperLink.currentUserId = " + PPHelperLink.currentUserId());
#endif
    }

    void U3D_logOffCallBack()
    {
        mInstance.verifyType = VerifyType.UserVerify;
		if(Client.network.IsConnected())
		{
			if (Application.loadedLevelName != UIConfig.GameLoginScenes)
        	{
            	ChangerSceneParam sceneParam = new ChangerSceneParam();
            	sceneParam.ChangerScene = UIConfig.GameStartScenes;
            	sceneParam.AssetList = null;
            	sceneParam.LoadSceneName = UIConfig.GameLoginScenes;
            	Debug.Log("==OnQuitGame==");
            	Client.network.ReConnect(); //关闭Socket
            	EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
        	}

        	GameSystemControl control = ControlManager.GetControl<GameSystemControl>();
        	if (control != null)
        	{
            	control.ColseTryConnect();
        	}
		}
        //System.Console.WriteLine("U3D_logOffCallBack-");
    }





    void U3D_currentUserName(string paramCurrentUserName)
    {
        System.Console.WriteLine("paramCurrentUserName-" + paramCurrentUserName);
    }

    void U3D_ppVerifyingUpdatePassCallBack()
    {
        //Bonjour.showLoginView();

    }

}
