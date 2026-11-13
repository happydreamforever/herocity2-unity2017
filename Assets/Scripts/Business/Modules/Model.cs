using System;
using System.Collections;
using System.Collections.Generic;

public class Model : ModelBase
{
    private Network _net = Client.network;

    public void SendNetPacket(int msgType, MessageBody messageBody)
    {
        if (this.IsNetConnected)
        {
            this._net.SendPacket(msgType, messageBody);
            return;
        }
        else
        {
#if PLATFORM_PP
            Client.network.AsyncConnectToServer();
           this._net.SendPacket(msgType, messageBody);
#endif
        }
        Debugging.LogError("SendNetPacket error, conn is colse!");
    }

    public NetPack GetNetworkMsg()
    {
        return this._net.GetRecvPacket();
    }

    public void GetSystemTime()
    {
        this._net.GetSystemTime();
    }

    public void PingServer()
    {
        this._net.PingServer();
    }

    public override void PostInit()
    {
    }

    public bool IsNetConnected
    {
        get
        {
            return this._net.IsConnected();
        }
        set
        {
        }
    }

    public Network NetworkObject
    {
        get
        {
            return this._net;
        }
    }
}

