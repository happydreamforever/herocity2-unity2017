using UnityEngine;
using System.Collections;

public class ServerOption : MonoBehaviour
{
    public static bool Is_Open_CJG_SHOP = false;
    static private ServerOption mInstance;
    static public ServerOption Instance
    {
        set
        {
            mInstance = value;
        }
        get
        {
            return mInstance;
        }
    }
    public static bool logining = false;
    Transform myTransform = null;
    // PlayerPrefs.
    //==============ServerOne================
    Transform mServerOne = null;
    UILabel mCurServerName = null;
    Transform mOtherServer = null;
    Transform mEnterGame = null;

    //=============ServerTwo=================
    Transform mServerTwo = null;
    UILabel mWell = null;                 //良好
    UILabel mCrowd = null;                //拥挤
    UILabel mFull = null;                 //爆满
    UILabel mMaintain = null;             //维护
    Transform mServerType = null;
    Transform mSure = null;

    string mCurServer1 = "CurServer1";     //当前服务器
    string mCurServer2 = "CurServer2";
    string mCurServer3 = "CurServer3";

    int mServerId = 0;

    // Use this for initialization
    void Awake()
    {
        mInstance = this;
        Initialization();
        if (Utility.GetPlayerPrefs(mCurServer1) == "")
            mServerId = 1;
        else
            mServerId = int.Parse(Utility.GetPlayerPrefs(mCurServer1));     
    }

    void Start()
    {
        if (Is_Open_CJG_SHOP)
        {
            //PluginTools.OpenCJGShop();
            Is_Open_CJG_SHOP = false;
        }
    }

    void Initialization()
    {
        myTransform = this.transform;

        mServerOne = myTransform.Find("ServerOne");
        mCurServerName = mServerOne.Find("CurServerName").GetComponent<UILabel>();
        mOtherServer = mServerOne.Find("OtherServer");
        mEnterGame = mServerOne.Find("EnterGame");
        UIEventListener.Get(mOtherServer.gameObject).onClick += OnClick;
        UIEventListener.Get(mEnterGame.gameObject).onClick += OnClick;

        mServerTwo = myTransform.Find("ServerTwo");
        mWell = mServerTwo.Find("Well").GetComponent<UILabel>();
        mCrowd = mServerTwo.Find("Crowd").GetComponent<UILabel>();
        mFull = mServerTwo.Find("Full").GetComponent<UILabel>();
        mMaintain = mServerTwo.Find("Maintain").GetComponent<UILabel>();
        mSure = mServerTwo.Find("Sure");
        UIEventListener.Get(mSure.gameObject).onClick += OnClick;

        mServerType = mServerTwo.Find("OptionChild");
        LayoutServerLegend();
        mServerTwo.gameObject.SetActive(false);
    }

    private void LayoutServerLegend()
    {
        UILabel[] captions = { mWell, mCrowd, mFull, mMaintain };
        for (int i = 0; i < captions.Length; ++i)
        {
            float markerX = -273f + i * 135f;
            Transform marker = mServerTwo.Find("Back/BackGround" + (i + 2));
            Vector3 position = marker.localPosition;
            position.x = markerX;
            marker.localPosition = position;
            captions[i].pivot = UIWidget.Pivot.Left;
            EnglishUILayout.SetX(captions[i], markerX + 14f);
            EnglishUILayout.FitSingleLine(captions[i], 112f, 16f);
        }
    }

    private void LayoutServerRow(Transform row)
    {
        UILabel name = row.Find("ServerName").GetComponent<UILabel>();
        name.pivot = UIWidget.Pivot.Left;
        EnglishUILayout.SetX(name, -59f);
        EnglishUILayout.FitSingleLine(name, 104f, 17f);
        Transform marker = row.Find("ServerState");
        Vector3 position = marker.localPosition;
        position.x = -75f;
        marker.localPosition = position;
    }

    //void OnApplicationPause()
    //{
    //    WebViewBehavior webview = mServerOne.transform.Find("Border").GetComponent<WebViewBehavior>();
    //    if (!string.IsNullOrEmpty(UrlManager.ANNOUNCEWEBSITE))
    //    {
    //        webview.SetVisibility(false);
    //    }
    //}

    //void OnApplicationFocus()
    //{
    //    WebViewBehavior webview = mServerOne.transform.Find("Border").GetComponent<WebViewBehavior>();
    //    if (!string.IsNullOrEmpty(UrlManager.ANNOUNCEWEBSITE))
    //    {
    //        webview.SetVisibility(true);
    //    }
    //}

    //IEnumerator CancelLogining()
    //{
    //    yield return new WaitForSeconds(10f);
    //    logining = false;
    //}
    //响应点击事件
    void OnClick(GameObject go)
    {
        if (logining)
        {
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("LoginErrorTips1"));
            return;
        }
        WebViewBehavior webview = mServerOne.transform.Find("Border").GetComponent<WebViewBehavior>();
        if (string.IsNullOrEmpty(UrlManager.ANNOUNCEWEBSITE))
            webview = null;
        switch (go.name)
        {
            case "OtherServer":
                mServerOne.gameObject.SetActive(false);
                if (webview)
                    webview.SetVisibility(false);
                mServerTwo.gameObject.SetActive(true);
                int serverCount = 1;
                if (Utility.GetPlayerPrefs(mCurServer2) != "" && Utility.GetPlayerPrefs(mCurServer1) != Utility.GetPlayerPrefs(mCurServer2))
                    ++serverCount;
                if (Utility.GetPlayerPrefs(mCurServer3) != "" && Utility.GetPlayerPrefs(mCurServer2) != Utility.GetPlayerPrefs(mCurServer3)
                    && Utility.GetPlayerPrefs(mCurServer1) != Utility.GetPlayerPrefs(mCurServer3))
                    ++serverCount;
                CreateLatelyServer(serverCount);
                CreateAllServer(Global.ServrtCount);
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                break;
            case "EnterGame":
                GetServer();
                if (webview)
                    webview.SetVisibility(false);
                
#if (COH_LEGACY_ANDROID_SDK && (PLATFORM_UC || PLATFORM_CJG)) || PLATFORM_PP
                if (PlatformLink.ShowLoginView())
                {
                    AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_jinruyouxi);
                    //logining = true;
                    //StartCoroutine(CancelLogining());
                    return;
                }
#else
                GUIManager.Instance.AddAndGetUIView(UIConfig.LoginPanelAssetId);
                gameObject.SetActive(false);
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_jinruyouxi);
#endif

                break;
            case "Sure":
                mServerOne.gameObject.SetActive(true);
                if (webview)
                    webview.SetVisibility(true);
                mServerTwo.gameObject.SetActive(false);
                AcquiesceInServer();
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                break;
        }
    }

    /// <summary>
    /// 显示默认服务器
    /// </summary>
    /// <param name="serverId"></param>
    public void AcquiesceInServer()
    {
        if (mServerId > Global.ServrtCount)
            mServerId = 1;
        ServerInfo serverInfo = ServerInfoLoader.Instance.GetServerByNo(mServerId);
        mCurServerName.text = serverInfo.Name;//Global.Text.GetText("CurServer") + 
        Utility.SetPlayerPrefs(mCurServer1, mServerId.ToString());
    }

    /// <summary>
    /// 显示最近登录服务器
    /// </summary>
    /// <param name="serverCount"></param>
    public void CreateLatelyServer(int serverCount)
    {
        DestoryServer();
        for (int i = 1; i <= serverCount; i++)
        {
            ServerInfo serverInfo = ServerInfoLoader.Instance.GetServerByNo(int.Parse(Utility.GetPlayerPrefs("CurServer" + i)));
            GameObject go = NGUITools.AddChild(mServerTwo.gameObject, mServerType.gameObject);
            if (i == 1)
            {
                go.GetComponent<UICheckbox>().startsChecked = true;
            }
            go.transform.name = "Server" + int.Parse(Utility.GetPlayerPrefs("CurServer" + i));
            UIEventListener.Get(go).onClick += OnChooseServer;
            go.transform.localPosition = new Vector3(-188 + (i - 1) * 200, 115, -0.05f);
            go.transform.Find("ServerName").GetComponent<UILabel>().text = serverInfo.Name;
            LayoutServerRow(go.transform);
            string serverState = "";
            bool isRecommend = false;
            if (serverInfo.Condition == 1)
            {
                isRecommend = true;
            }
            switch (serverInfo.State)
            {
                case 1:
                    serverState = "hero_lianghao_01";
                    break;
                case 2:
                    serverState = "hero_yongji_03";
                    break;
                case 3:
                    serverState = "hero_baoman_00";
                    break;
                case 4:
                    serverState = "hero_weihu_02";
                    break;
            }
            go.transform.Find("ServerState").GetComponent<UISprite>().spriteName = serverState;
            go.transform.Find("Recommend").GetComponent<UISprite>().enabled = isRecommend;
        }
       
    }

    /// <summary>
    /// 显示所有服务器
    /// </summary>
    /// <param name="serverCount"></param>
    public void CreateAllServer(int serverCount)
    {
        for (int i = 1; i <= serverCount; i++)
        {
            ServerInfo serverInfo = ServerInfoLoader.Instance.GetServerByNo(i);
            GameObject go = NGUITools.AddChild(mServerTwo.gameObject, mServerType.gameObject);
            go.transform.name = "Server" + i;
            UIEventListener.Get(go).onClick += OnChooseServer;
            go.transform.localPosition = new Vector3(-188 + ((i - 1) % 3) * 200, -10 + (i / 4) * (-70), -0.05f);
            go.transform.Find("ServerName").GetComponent<UILabel>().text = serverInfo.Name;
            LayoutServerRow(go.transform);
            string serverState = "";
            bool isRecommend = false;
            if (serverInfo.Condition == 1)
            {
                isRecommend = true;
            }
            switch (serverInfo.State)
            {
                case 1:
                    serverState = "hero_lianghao_01";
                    break;
                case 2:
                    serverState = "hero_yongji_03";
                    break;
                case 3:
                    serverState = "hero_baoman_00";
                    break;
                case 4:
                    serverState = "hero_weihu_02";
                    break;
            }
            go.transform.Find("ServerState").GetComponent<UISprite>().spriteName = serverState;
            go.transform.Find("Recommend").GetComponent<UISprite>().enabled = isRecommend;
        }
    }

    /// <summary>
    /// 点击选择的服务器
    /// </summary>
    /// <param name="go"></param>
    void OnChooseServer(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        mServerId = int.Parse(go.transform.name.Substring(6));
        if (Utility.GetPlayerPrefs(mCurServer1) == mServerId.ToString())
            return;
        if (Utility.GetPlayerPrefs(mCurServer2) == mServerId.ToString())
        {
            Utility.SetPlayerPrefs(mCurServer2, Utility.GetPlayerPrefs(mCurServer1));
            Utility.SetPlayerPrefs(mCurServer1, mServerId.ToString());
            return;
        }
        if (Utility.GetPlayerPrefs(mCurServer3) != Utility.GetPlayerPrefs(mCurServer2))
        {
            Utility.SetPlayerPrefs(mCurServer3, Utility.GetPlayerPrefs(mCurServer2));
        }
        if (Utility.GetPlayerPrefs(mCurServer2) != Utility.GetPlayerPrefs(mCurServer1))
        {
            Utility.SetPlayerPrefs(mCurServer2, Utility.GetPlayerPrefs(mCurServer1));
        }
        if (Utility.GetPlayerPrefs(mCurServer1) != mServerId.ToString())
        {
            Utility.SetPlayerPrefs(mCurServer1, mServerId.ToString());
        }   
    }

    /// <summary>
    /// 获取Ip和端口
    /// </summary>
    public void GetServer()
    {
        ServerInfo serverInfo = ServerInfoLoader.Instance.GetServerByNo(mServerId);
        ServiceInfo.ip = serverInfo.Serverip;
        ServiceInfo.game_server_name = serverInfo.Name;
        ServiceInfo.port = ushort.Parse(serverInfo.Port);
    }

    private void DestoryServer()
    {
        int index = mServerTwo.transform.childCount;
        for (int i = 0; i < index; i++)
        {
            if (mServerTwo.transform.GetChild(i).name.StartsWith("Server"))
            {
                Destroy(mServerTwo.transform.GetChild(i).gameObject);
            }
        }
    }
}
