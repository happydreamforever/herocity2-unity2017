using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Timers;
using UnityEngine;
using System.IO;

public class NetConnect
{
    private ClientRpc _clientRpc;
    private ServerRpc _serverRpc;
    private string _ip;
    private int _port;
    private bool _isConn;
    private volatile bool closing;
    public bool IsClosing { get { return closing; } }
    private DateTime _lastSend = DateTime.Now;
    private List<NetPack> _packList = new List<NetPack>();
    private object _plLock = new object();
    public Socket _socket;

    private TimeSpan m_ping_span;
    private bool _isTryConnecting; //是否断线重连中
    private bool awakeFrame = false;//是否是切后台后的唤醒第一帧。之所以需要这个标志位，是因为检测断线重连和发心跳包在mainthread的不同的两个update中，而且心跳包update比重连优先级高，故如果不做限制会出现在不知道当前socket是否有效的情况下先发了心跳消息然后再进行了重连，此时send返回又发现socket error，于是就把新建的重连socket也关闭掉了，导致断线重连流程失败

    public bool AwakeFrame
    {
        get { return awakeFrame; }
        set { awakeFrame = value; }
    }
    public MessageCode messageCode = new MessageCode();

    //连接超时(毫秒)
    private int timeoutMSec = 5000;

    public NetConnect()
    {
        this._clientRpc = new ClientRpc(this);
        this._serverRpc = new ServerRpc(this);
    }

    public void AsyncConnect(string ip, int port)
    {
        //if (this._isConn)
        //{
        //    Debugging.Log("connected!");
        //}
        //else
        if ((this._isConn && this._isTryConnecting) || (!this._isConn))
        {
            try
            {
                this._ip = ip;
                this._port = port;
                this._serverRpc.ClearSendQueue();
                this._socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                this.closing = false;
                this._socket.NoDelay = true;
                
                IAsyncResult ir = this._socket.BeginConnect(this._ip, this._port, new AsyncCallback(this.OnConnected), this._socket);
                Debugging.Log(string.Concat(new object[] { "start to connect: ", this._ip, ":", this._port }));

                if (!ir.AsyncWaitHandle.WaitOne(timeoutMSec, false))
                {
                    Debugging.LogError("connect Time Out");
                    this._socket.Close();
                }
            }
            catch (Exception exception)
            {
                Debugging.Log("NetWork Info On AsyncConnect:" + exception.ToString(), 3);
                this.OnError();
            }
        }
    }

    public void Close()
    {
        if (closing) return;
        closing = true;
        this._isConn = false;
        try
        {
            this._isTryConnecting = false;
            if (_socket != null && _socket.Connected)
            {
                this._socket.Shutdown(SocketShutdown.Both);
                this._socket.Close();
            }

            Debugging.Log("connection close");
        }
        catch (System.Exception ex)
        {
            Debugging.Log("NetWork Info On Close:" + ex.ToString(), 3);
        }        
    }

    public void ClearSendQueue()
    {
        this._serverRpc.ClearSendQueue();
    }

    public void TryAsyncConnect()
    {
        this._isTryConnecting = true;
        //暂时只有PP重连出现问题，如后面UC也出现验证错误，//可以将这里的宏定义判断直接改成#if 平台宏定义名1 && 平台宏定义名2 && 其他平台
        //执行语句：PlatformLink.ShowLoginView();
        //注：还需要增加获取token后的不同操作，因为普通登录比断线重连多了“断开当前socket”的操作
//#if UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP
//        if(PPHelperBehaviour.Instance.verifyType != PPHelperBehaviour.VerifyType.ReConnectWaitGameServer && !DeviceManager.Instance.IsPause && Client.network.IsConnected())
//        {
//            PPHelperBehaviour.Instance.verifyType = PPHelperBehaviour.VerifyType.ReConnect;
//            PPHelperLink.showLoginView();
//        }
//        else
//            this.AsyncConnect(this._ip, this._port);
//#else
        this.AsyncConnect(this._ip, this._port);
//#endif
    }

    public NetState GetNetState()
    {
        return this._clientRpc.state;
    }

    public void GetQueueSize()
    {
        this._serverRpc.GetLineCount();
    }

    public int GetSendQueueSize()
    {
        return this._serverRpc.GetSendQueueSize();
    }

    public bool isConn()
    {
        return this._isConn;
    }

    private void OnConnected(IAsyncResult ia)
    {
        try
        {
            Socket asyncState = ia.AsyncState as Socket;

            if (!asyncState.Connected)
            {
                Debugging.Log("Network connected error.", 3);
                this.OnError();
                return;
            }
            asyncState.EndConnect(ia);
        }
        catch (Exception exception)
        {
            Debugging.Log("NetWork Info On OnConnected:" + exception.ToString(), 3);
            this.OnError();
            return;
        }
        this._isConn = true;
        this._clientRpc.StartRead();

        Debugging.Log("socket info: " + this.DumpSocketInfo());

        if (_isTryConnecting)
        {
            this._serverRpc.SendDisconnReConnect();
            this._isTryConnecting = false;//收到服务器的重连成功响应后才算结束“连接尝试”吧？可能会影响其逻辑，先保持原样，只作个标记
#if UNITY_IPHONE && !UNITY_EDITOR && PLATFORM_PP
            PPHelperBehaviour.Instance.verifyType = PPHelperBehaviour.VerifyType.UserVerify;
#endif
        }
        else
        {
            EventManager.PostEvent(ObjectEvent.GAME_NETWORK_CONNECT_SUCC, null);
        }
    }

    /// <summary>
    /// 发送“断线重连”请求（ANDROID连接特殊处理）
    /// </summary>
    public void SendDisconnReConnect()
    {
        this._serverRpc.SendDisconnReConnect();
    }

    public void OnError()
    {
        Debugging.Log("socket err");

        this._isTryConnecting = false;
        this._clientRpc.state.ErrMsg = "Network error: disconnected.";
        this._clientRpc.state.ConnState = -1;
        if (this._isConn)
        {
            try
            {
                this.Close();
            }
            catch (Exception exception)
            {
                Debugging.LogError(exception.ToString());
            }
        }
        EventManager.PostEvent(ObjectEvent.GAME_NETWORD_CONNECT_ERROR, null);
    }

    public void OnPack(NetPack pack)
    {
        object obj2 = this._plLock;
        lock (obj2)
        {
            this._packList.Add(pack);
        }
    }


    public void PingServer()
    {
        if (!this._isConn)
            return;
        if (this._isTryConnecting)
            return;
        if (awakeFrame)
        {
            awakeFrame = false;
            return;
        }
        m_ping_span = (TimeSpan)(DateTime.Now - this._lastSend);
        if (m_ping_span.TotalSeconds >= GlobalConfig.PING_SERVER_INTERVAL_TIME)
        {
            if (!this._socket.Connected)
            {
                this._isConn = false;
            }
            else
                this._serverRpc.PingServer();

            this._lastSend = DateTime.Now;
        }
    }

    public NetPack Read()
    {
        NetPack pack = null;
        object obj2 = this._plLock;
        lock (obj2)
        {
            if (this._packList.Count <= 0)
            {
                return null;
            }
            pack = this._packList[0];
            this._packList.RemoveAt(0);
        }
        return pack;
    }

    public bool SendPacket(int msgType, MessageBody messageBody)
    {
        if (!this.isConn() || (msgType <= 0))
        {
            object[] args = new object[] { "SendPacket Error,connect:", this.isConn(), ",msgType:", msgType };
            Debugging.LogError(string.Concat(args));
            return false;
        }
        Message message = new Message();
        GameMessageHead messageHead = BaseMessageHandle.getMessageHead(1, 1, 0, msgType, 1);
        message.setHead(messageHead);
        if (null != messageBody) message.setBody(messageBody);

        Stream stream = messageCode.setMessageSteam(ServiceInfo.game_server_name, message);
        if (stream == null) return false;

        SendPacket(stream);
        return true;
    }

    public bool SendPacket(Stream stream)
    {
        byte[] b = new byte[stream.Length];
        stream.Position = 0;
        stream.Read(b, 0, b.Length);

        if (GlobalConfig.MESSAGE_ENCRYPT_OPEN)
        {
            //消息加密
            b = BaseMessageHandle.getEncryptMessage(GlobalConfig.MESSAGE_ENCRYPT_KEY, b);
            if (b.Length == 0)
            {
                Debugging.LogError("NetConnect EncryptMessage Filed!");
                return false;
            }
        }

        byte[] lenByte = BaseMessageHandle.getSendInt(b.Length);

        int dataLength = b.Length; //数据长度
        int length = lenByte.Length; //数据长度标示

        byte[] packbuff = new byte[dataLength + length];

		
		Array.Copy(lenByte, 0, packbuff, 0, length);
        Array.Copy(b, 0, packbuff, length, dataLength);

        stream.Close();

        if (this.isConn())
        {
            this.Send(packbuff);
        }

        return true;
    }

    public int Send(byte[] bdata)
    {
        if (this._isConn)
        {
            return this._serverRpc.Route(bdata);
        }
        Debugging.Log("Connection Error,donnt send" + this._isConn, 3);
        return 0;
    }

    public void SetCloseServer(int seconds)
    {
        this._clientRpc.state.ConnState = 2;
        this._clientRpc.state.CloseTime = DateTime.Now.AddSeconds((double) seconds);
    }

    private string DumpSocketInfo()
    {
        StringBuilder builder = new StringBuilder();
        builder.AppendFormat("ReceiveBufferSize: {0}\n", this._socket.ReceiveBufferSize);
        builder.AppendFormat("ReceiveTimeout: {0}\n", this._socket.ReceiveTimeout);
        builder.AppendFormat("SendBufferSize: {0}\n", this._socket.SendBufferSize);
        builder.AppendFormat("SendTimeout: {0}\n", this._socket.SendTimeout);
        builder.AppendFormat("Ttl: {0}\n", this._socket.Ttl);
        builder.AppendFormat("NoDelay: {0}\n", this._socket.NoDelay);
        builder.AppendFormat("ExclusiveAddressUse: {0}\n", this._socket.ExclusiveAddressUse);
        return builder.ToString();
    }
}

