using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class ClientRpc
{
    private NetConnect _conn;
    private byte[] _dataBuffer;
    private uint _dataSize;
    private int _endRecvre;
    private object _lock = new object();
    private int _offset;
    private int _postRecvre;
    private int _state = 1;
    public const int PACK_HEAD_SIZE = 0x11;
    public const int READ_DATA_STAT = 2;
    public const int READ_HEAD_STAT = 1;
    public NetState state = new NetState();

    private MessageCode messageCode = new MessageCode();

    public ClientRpc(NetConnect conn)
    {
        this._conn = conn;
    }

    private bool IsInactiveSocket(Socket socket)
    {
        return GameMain.IsQuitting || this._conn.IsClosing ||
            !object.ReferenceEquals(socket, this._conn._socket);
    }

    private void ContinueRead()
    {
        Socket socket = this._conn._socket;
        if (IsInactiveSocket(socket)) return;
        try
        {
            socket.BeginReceive(this._dataBuffer, this._offset, ((int) this._dataSize) - this._offset, SocketFlags.None, new AsyncCallback(this.OnRead), socket);
            this._postRecvre++;
        }
        catch (Exception exception)
        {
            if (IsInactiveSocket(socket)) return;
            Debugging.Log(exception.ToString());
            this._conn.OnError();
        }
    }

    private void OnRead(IAsyncResult ar)
    {
        // Callbacks belong to their original connection, including after logout.
        Socket socket = ar.AsyncState as Socket;
        if (IsInactiveSocket(socket)) return;
        
        if (!this._conn.isConn())
        {
            Debugging.Log("ClientRpc.OnRead, has error, return.", 3);
            this.state.ErrMsg = "Network error: disconnected.";
            this.state.ConnState = -1;
            this._conn.Close();
        }
        else
        {
            object obj2 = this._lock;
            Monitor.Enter(obj2);
            try
            {
                if (IsInactiveSocket(socket)) return;
                int num = socket.EndReceive(ar);
                if (IsInactiveSocket(socket)) return;
                this._endRecvre++;
                this._offset += num;
                if (num <= 0)
                {
                    this.state.ErrMsg = "Network error: disconnected.";
                    this.state.ConnState = -1;
                    Debugging.Log("ClientRpc.OnRead, call EndReceive() error!, close!", 3);
                }
                else
                {
                    switch (this._state)
                    {
                        case 1:
                            BeginReadMsg();
                            break;
                        case 2:
                            ReadMessage();
                            break;
                    }
                }
                return;
            }
            catch (Exception exception)
            {
                if (IsInactiveSocket(socket)) return;
                #region exception info
                this.state.ErrMsg = "Network error: disconnected.";
                this.state.ConnState = -1;
                string str = string.Empty;
                if (exception.InnerException != null)
                {
                    string[] textArray2 = new string[] { exception.InnerException.Message, "\n", exception.StackTrace, "\n", exception.Source };
                    str = string.Concat(textArray2);
                }
                else
                {
                    string[] textArray3 = new string[] { exception.Message, "\n", exception.StackTrace, "\n", exception.Source };
                    str = string.Concat(textArray3);
                }
                Utility.AddException(str);
                this._conn.OnError();
                //Debug.LogError(str);
                #endregion
            }
            finally
            {
                Monitor.Exit(obj2);
            }
        }
    }

    private void BeginReadMsg()
    {
        if (this._offset == this._dataSize)
        {
            uint readLength = BaseMessageHandle.getRecUint(this._dataBuffer);
            this.StartRead(2, readLength);
        }
        else
        {
            this.ContinueRead();
        }
    }

    private void ReadMessage()
    {
        if (this._offset == this._dataSize) //消息接收完毕
        {
            NetPack pack = SocketReceiveHandle.HandelMessage(this._dataBuffer, messageCode);
            if (pack != null)
                this._conn.OnPack(pack);
            this.StartRead();
        }
        else
        {
            this.ContinueRead();
        }
    }

    public void StartRead()
    {
        int state = 1;
        uint dataSize = ClientRpcHeader.HEAD_SIZE;
        this.StartRead(state, dataSize);
    }

    public void StartRead(int state, uint dataSize)
    {
        Socket socket = this._conn._socket;
        object obj2 = this._lock;
        Monitor.Enter(obj2);
        try
        {
            if (IsInactiveSocket(socket)) return;
            this._offset = 0;
            this._dataSize = dataSize;
            this._state = state;
            this._dataBuffer = new byte[this._dataSize];
            socket.BeginReceive(this._dataBuffer, this._offset, ((int) this._dataSize) - this._offset, SocketFlags.None, new AsyncCallback(this.OnRead), socket);
            this._postRecvre++;
        }
        catch (Exception exception)
        {
            if (IsInactiveSocket(socket)) return;
            Debugging.Log(exception.ToString());
            this._conn.OnError();
        }
        finally
        {
            Monitor.Exit(obj2);
        }
    }
}

