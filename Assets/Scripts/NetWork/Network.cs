using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.IO;

public class Network
{
    private NetConnect _conn = new NetConnect();
    private bool _is_get_system_time;

    /// <summary>
    /// 与服务器建立连接(异步)
    /// </summary>
    /// <param name="ip"></param>
    /// <param name="port"></param>
    public void AsyncConnectToServer()
    {
        this._conn.AsyncConnect(ServiceInfo.ip, ServiceInfo.port);
    }

    /// <summary>
    /// 启动断线重连
    /// </summary>
    public void TryAsyncConnect()
    {
        this._conn.TryAsyncConnect();
    }

    /// <summary>
    /// 发送“断线重连”请求（ANDROID连接特殊处理）
    /// </summary>
    public void SendDisconnReConnect()
    {
        this._conn.SendDisconnReConnect();
    }

    /// <summary>
    /// 获取网络状态
    /// </summary>
    /// <returns></returns>
    public NetState GetNetState()
    {
        return this._conn.GetNetState();
    }

    /// <summary>
    /// 获取服务器排队数(暂时没用)
    /// </summary>
    public void GetQueueSize()
    {
        this._conn.GetQueueSize();
    }

    /// <summary>
    /// 读取已接收消息包
    /// </summary>
    /// <returns></returns>
    public NetPack GetRecvPacket()
    {
        return this._conn.Read();
    }

    /// <summary>
    /// 获取待发送队列大小
    /// </summary>
    /// <returns></returns>
    public int GetSendQueueSize()
    {
        return this._conn.GetSendQueueSize();
    }

    /// <summary>
    /// 获取服务器时间(暂时没用)
    /// </summary>
    public void GetSystemTime()
    {
        //return this._conn.GetSystemTime();
    }

    /// <summary>
    /// 网络是否连接
    /// </summary>
    /// <returns></returns>
    public bool IsConnected()
    {
        return this._conn.isConn();
    }

    /// <summary>
    /// Ping服务器
    /// </summary>
    public void PingServer()
    {
        this._conn.PingServer();
    }

    /// <summary>
    /// 强制关闭连接
    /// </summary>
    public void ReConnect()
    {
        this._conn.ClearSendQueue();
        this._conn.Close();
    }

    public void SendPacket(int msgType, MessageBody messageBody)
    {
        this._conn.SendPacket(msgType, messageBody);
    }

    public bool AwakeFrame
    {
        get { return this._conn.AwakeFrame; }
        set { this._conn.AwakeFrame = value; }
    }
}

