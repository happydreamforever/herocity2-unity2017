using UnityEngine;
using System.Collections;
using System;

public class GameSystemControl : ControlBase, EventManager.EventProcessInterface
{

    private DateTime _lastReceiveTime;
    private int _tryConnectMaxNum = GlobalConfig.NETWORK_RECONNECT_MAX_NUM; //尝试重连数
    private bool _isTryConnecting = false; //是否重连中
    private float lastUpdateRealtime = -1f;


    public override void PostInit()
    {
        EventManager.RegisterEvent(ObjectEvent.GAME_NETWORD_CONNECT_ERROR, this);
        EventManager.RegisterEvent(ObjectEvent.GAME_NETWORK_CONNECT_DISCONNECT, this);
        EventManager.RegisterEvent(ObjectEvent.GAME_NETWORK_CONNECT_SUCC, this);
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.GAME_NETWORD_CONNECT_ERROR: //网络连接失败
                //网络连接失败，捕获于Socket的read 和send中的异常，说明此socket已异常，此时上层调用了NetConnect.OnError()关闭了异常的socket并发事件跳转到这里
                //如果此时处在游戏中的话，就弹出提示框，让玩家完成快速重登陆，即“确定 重新连接一下”
                //弃用原来直接报网络连接失败并跳转到登陆界面的方法“OnConnectError”
                //OnConnectError();
                if (GameObject.Find("UI/UICamera/LoadingPanel(Clone)") != null)
                    return;
                SceneControl control = ControlManager.GetControl<SceneControl>();
                if (control != null)
                {
                    if (GUIManager.Instance.GetUIView(UIConfig.Loading))
                        GUIManager.Instance.RemoveUIView(UIConfig.Loading);
                    control.ReConnectToGame(Global.Text.GetText("Prompt_ConnectionErrorTryReConnect"));
                }
                break;

            case ObjectEvent.GAME_NETWORK_CONNECT_DISCONNECT: //网络已断开
                OnConnectTimeOut();
                break;

            case ObjectEvent.GAME_NETWORK_CONNECT_SUCC://第三方平台接入，原来LoginControl上的ProcessEvent无效了，故在这里处理
#if (UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK && PLATFORM_UC) || (UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP)
                //SceneControl control = ControlManager.GetControl<SceneControl>();
                //if (control != null)
                //{
                //    control.SendUserVerifyReq();
                //}
                EventManager.PostEvent(ObjectEvent.LOGIN_VERIFY, null);
                this._lastReceiveTime = default(DateTime);
//#elif  UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP
//                if(PPHelperBehaviour.Instance.verifyType != PPHelperBehaviour.VerifyType.ReConnect)
//                    EventManager.PostEvent(ObjectEvent.LOGIN_VERIFY, null);
#else
                if (GUIManager.Instance.GetUIView(UIConfig.LoginPanelAssetId) == null)
                {
                    SceneControl sceneControl = ControlManager.GetControl<SceneControl>();
                    if (sceneControl != null)
                    {
                        //简易重登录时要关闭“断线重连”功能，即把_lastReceiveTime置为default。解决在真正socket error（如ios设备从休眠唤醒）后进入游戏但长时间不操作导致的继续“断线重连”的bug
                        this._lastReceiveTime = default(DateTime);
                        sceneControl.SendLoginToServer();
                        Debug.Log(string.Format("account:{0}, pwd:{1}, validate:{2}", ServiceInfo.account, ServiceInfo.MD5Pass, ServiceInfo.validate));
                    }
                }
#endif
                break;

            default:
                break;
        }
    }

    private void OnConnectTimeOut()
    {
        SceneControl control = ControlManager.GetControl<SceneControl>();
        if (control != null)
        {
            control.QuitToLogin(Global.Text.GetText("Prompt_ConnectionTimeOutFailure"));
        }
    }

    private void OnConnectError()
    {
        if (!_isTryConnecting)
        {
            SceneControl control = ControlManager.GetControl<SceneControl>();
            if (control != null)
            {
                control.QuitToLogin(Global.Text.GetText("Prompt_ConnectionClosedQuitGame"));
            }
        }
    }

    private void OnConnectErrorInFight()
    {
        if (!_isTryConnecting)
        {
            SceneControl control = ControlManager.GetControl<SceneControl>();
            if (control != null)
            {
                control.QuitToLogin(Global.Text.GetText("StopNet"));
                Global.BATTLESTATE = Global.BattleState.None;
            }
        }
    }

    /// <summary>
    /// 显示重连效果
    /// </summary>
    /// <param name="flag">false-关闭  true-打开</param>
    private void ShowTryConnect(bool flag)
    {
        if (flag)
        {
            GameObject loadingGameObject = GUIManager.Instance.GetUIView(UIConfig.Loading);
            if (loadingGameObject == null)
            {
                GUIManager.Instance.AddUIView(UIConfig.Loading);
            }
            loadingGameObject.SetActive(true);
            EventManager.PostEvent(ObjectEvent.GAME_CONTENT_ERROR, null);
        }
        else
        {
            GUIManager.Instance.RemoveUIView(UIConfig.Loading);

            //重连成功
            DataCollectionManager.Instance.SubmitCollect(DataCollectType.DIS_CONNECT);
        }
    }

    public override void Update()
    {
        float now = Time.realtimeSinceStartup;
        float gap = lastUpdateRealtime < 0f ? 0f : now - lastUpdateRealtime;
        lastUpdateRealtime = now;
        // A blocked local frame cannot send its scheduled ping. Give the resumed
        // ping a response window before inferring that the remote connection died.
        if (gap >= GlobalConfig.PING_SERVER_INTERVAL_TIME && !_isTryConnecting &&
            !_lastReceiveTime.Equals(default(DateTime)) && Client.network.IsConnected())
        {
            this._lastReceiveTime = DateTime.Now;
            Debug.Log("Resumed heartbeat window after local frame gap of " + gap.ToString("F1") + " seconds.");
        }
        if (this.allowTryConnect())
        {
            //if (Client.network.IsConnected())
            //{
            //    Client.network.ReConnect();
            //}

            BeginTryConnect();
        }
    }

    private void BeginTryConnect()
    {

        if (_tryConnectMaxNum > 0)
        {
            if (_tryConnectMaxNum == GlobalConfig.NETWORK_RECONNECT_MAX_NUM)
                DataCollectionManager.Instance.StartCollect(DataCollectType.DIS_CONNECT);

            if (Global.BATTLESTATE!=Global.BattleState.None)
            {
                OnConnectErrorInFight();
            }

            this._isTryConnecting = true;
            this._lastReceiveTime = this._lastReceiveTime.AddSeconds(GlobalConfig.PING_SERVER_INTERVAL_RANGE_TIME);
            ///考虑后台运行时，上次接收时间_lastReceiveTime为按下home的前几秒，那么如上语句只是加“心跳返回间隔时间”的话，可能在下一帧（这边重连也是靠update每帧检测）allowTryConnect又可以通过，那么就会导致两次相当于顺序执行的重连，而socket网络连接响应是有一定延迟的，那么在接收响应消息时极可能出现socket error

            this._tryConnectMaxNum--;
            if (this.allowTryConnect())
            {
                this._lastReceiveTime = DateTime.Now.AddSeconds(-GlobalConfig.PING_SERVER_INTERVAL_RANGE_TIME);
                this._tryConnectMaxNum = 0;
            }

            ////01.06 add 在可能两次以上重连的情况，不直接将 this._lastReceiveTime = DateTime.Now;避免相邻两帧近乎“并发”的重连，而是
            //if (this.allowTryConnect())
            //{
            //    while (this.allowTryConnect())
            //    {
            //        this._lastReceiveTime = this._lastReceiveTime.AddSeconds(GlobalConfig.PING_SERVER_INTERVAL_RANGE_TIME);
            //        this._tryConnectMaxNum--;
            //    }
            //    if (this._tryConnectMaxNum <= 0)
            //    {
            //        //this._lastReceiveTime = this._lastReceiveTime.AddSeconds(-GlobalConfig.PING_SERVER_INTERVAL_RANGE_TIME);
            //        this._tryConnectMaxNum = 1;
            //    }
            //}
            //end add
            this.ShowTryConnect(true);
            Client.network.TryAsyncConnect();
#if UNITY_ANDROID && COH_LEGACY_ANDROID_SDK
            Client.network.SendDisconnReConnect();
#endif
        }
        else
        {
            //超出重连次数，退回游戏
            this._lastReceiveTime = default(DateTime);
            this._isTryConnecting = false;
            this.ShowTryConnect(false);
            //EventManager.PostEvent(ObjectEvent.GAME_NETWORK_CONNECT_DISCONNECT, null);
            //原为断开连接后直接跳转到登陆界面，现按“简易登录”来处理
            if (Client.network.IsConnected())
            {
                Client.network.ReConnect();
            }
            EventManager.PostEvent(ObjectEvent.GAME_NETWORD_CONNECT_ERROR, null);
            //重连失败
            DataCollectionManager.Instance.SubmitCollect(DataCollectType.DIS_CONNECT);
        }
    }

    /// <summary>
    /// 确定按钮
    /// </summary>
    /// <param name="go"></param>
    void EnsureFunc(GameObject go)
    {
        if (Application.loadedLevelName != UIConfig.GameLoginScenes)
        {
            EventManager.PostEvent(ObjectEvent.PVE_INTO_COPY_SCENE, new NextLevelBean() { nextLevelNo = Global.PVE_LEVEL_NO });
            Global.BATTLESTATE = Global.BattleState.None;
        }
    }

    private bool allowTryConnect()
    {
        if (_lastReceiveTime == null || _lastReceiveTime.Equals(default(DateTime)))
            return false;

        return ((TimeSpan)(DateTime.Now - this._lastReceiveTime)).TotalSeconds >= GetTimeOutTime() && Client.network.IsConnected();
    }

    /// <summary>
    /// 获取超时时间(心跳频率+最大延迟时间)
    /// </summary>
    /// <returns></returns>
    float GetTimeOutTime()
    {
        return (GlobalConfig.PING_SERVER_INTERVAL_TIME + GlobalConfig.PING_SERVER_INTERVAL_RANGE_TIME);
    }

    /// <summary>
    /// 处理服务器心跳返回
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnServerActive(MessageBody messageBody)
    {
        this._lastReceiveTime = DateTime.Now;
#if DEVELOPMENT_BUILD
        MigrationInputDiagnostics.HeartbeatReply();
#endif
        this._tryConnectMaxNum = GlobalConfig.NETWORK_RECONNECT_MAX_NUM;
    }

    /// <summary>
    /// 处理服务器断线重连返回
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnTryConnect(MessageBody messageBody)
    {
        this._lastReceiveTime = DateTime.Now;
        this._tryConnectMaxNum = GlobalConfig.NETWORK_RECONNECT_MAX_NUM;
        this._isTryConnecting = false;
        this.ShowTryConnect(false);
    }

    public void ColseTryConnect()
    {
        this.ShowTryConnect(false);
        this._lastReceiveTime = default(DateTime);
    }

}
