using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

public class ServerRpc
{
    private NetConnect _conn;
    //private static byte[] _cookie = new byte[8];
    private int _endSend;
    private object _lock = new UnityEngine.Object();
    private List<PacketOut> _outPackList = new List<PacketOut>();
    private int _postSend;
    private const byte CLIENT_GROUP_ID = 1;
    private int packet_id;
    public const int SendBufferCount = 0x3e8;

    public ServerRpc(NetConnect conn)
    {
        this._conn = conn;
    }

    public void GetLineCount()
    {
        //this.Send(packBuff);
    }

    public int GetSendQueueSize()
    {
        object obj2 = this._lock;
        lock (obj2)
        {
            return this._outPackList.Count;
        }
    }

    public void ClearSendQueue()
    {
        if(GetSendQueueSize() <= 0)
            return;
        
        object obj2 = this._lock;
        lock (obj2)
        {
            this._outPackList.Clear();
        }
    }

    private void OnSend(IAsyncResult ar)
    {
        PacketOut asyncState = ar.AsyncState as PacketOut;
        Socket socket = asyncState == null ? null : asyncState.s;
        if (GameMain.IsQuitting || this._conn.IsClosing || !object.ReferenceEquals(socket, this._conn._socket)) return;
        if ((socket == null) || !socket.Connected)
        {
            this._conn.OnError();
        }
        else
        {
            try { socket.EndSend(ar); }
            catch (Exception exception)
            {
                if (GameMain.IsQuitting || this._conn.IsClosing || !object.ReferenceEquals(socket, this._conn._socket)) return;
                Utility.AddException(exception.ToString());
                this._conn.OnError();
                return;
            }
            this._endSend++;
            if (asyncState != null)
            {
                object obj2 = this._lock;
                lock (obj2)
                {
                    asyncState.state = 2;
                    this._outPackList.Remove(asyncState);
                    if (this._outPackList.Count > 0)
                    {
                        this.StartSend();
                    }
                }
            }
            else
            {
                Debugging.Log("send error,return pack is null", 3);
            }
        }
    }

    public void PingServer()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_SERVER_ACTIVE_REQ, null);
    }

    public void SendDisconnReConnect()
    {
        Message message = new Message();
        GameMessageHead messageHead = BaseMessageHandle.getMessageHead(1, 1, ServiceInfo.game_server_sequence, (int)MSGID_C2S.C2S_RECONNECT_REQ, 1);
        message.setHead(messageHead);
        System.IO.Stream stream = this._conn.messageCode.setMessageSteam(ServiceInfo.game_server_name, message);
        if (stream != null)
        {
            Debug.Log("===Send Reconnect to Server..." + ServiceInfo.game_server_sequence + "," + messageHead.getUserID2());
            this._conn.SendPacket(stream);
        }
    }

    public int Route(byte[] packBuff)
    {
        if (packBuff.Length > 0)
        {
            return this.Send(packBuff);
        }
        return 0;
    }

    private int Send(byte[] packBuff)
    {
        return this.SendImp(packBuff);
    }

    private int SendImp(byte[] packBuff)
    {
        PacketOut item = new PacketOut {
            id = PacketOut.GetNewID(),
            buff = packBuff,
            state = 0,
            s = this._conn._socket
        };
        object obj2 = this._lock;
        lock (obj2)
        {
            this._outPackList.Insert(this._outPackList.Count, item);
            if (this._outPackList.Count == 1)
            {
                this.StartSend();
            }
            if (this._outPackList.Count >= 1000)
            {
                Debugging.LogError("Wait send buffer too big.");
                this._conn.OnError();
                return 0;
            }
        }
        return 1;
    }

    private void StartSend()
    {
        if (GameMain.IsQuitting || this._conn.IsClosing) return;
        if (this._outPackList.Count != 0)
        {
            PacketOut state = this._outPackList[0];
            state.state = 1;
            uint length = (uint) state.buff.Length;
            if ((this._conn._socket == null) || !this._conn._socket.Connected)
            {
                this._conn.OnError();
            }
            else
            {
                this._conn._socket.BeginSend(state.buff, 0, (int) length, SocketFlags.None, new AsyncCallback(this.OnSend), state);
                this._postSend++;
            }
        }
    }

    public class PacketOut
    {
        private static ulong _id = 0;
        private static object _lock = new UnityEngine.Object();
        public byte[] buff;
        public ulong id;
        public Socket s;
        public int state;

        public static ulong GetNewID()
        {
            object obj2 = _lock;
            lock (obj2)
            {
                if (_id == ulong.MaxValue)
                {
                    _id = 0;
                }
                _id++;
            }
            return _id;
        }
    }
}

