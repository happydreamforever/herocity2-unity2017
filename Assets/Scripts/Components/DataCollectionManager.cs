using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class DataCollectionManager : Singleton<DataCollectionManager>
{
    private Dictionary<DataCollectType, DateTime> dic = new Dictionary<DataCollectType, DateTime>();
    private bool isInit = false;

    public void init()
    {
        dic.Clear();
        this.isInit = true;
        this.DataCollectionInit(0, "", "", "");
    }

    /// <summary>
    /// 采集初始化(需多次调用，以补足采集参数信息)
    /// </summary>
    /// <param name="serverId"></param>
    /// <param name="serverIp"></param>
    /// <param name="account"></param>
    /// <param name="roleName"></param>
    public void DataCollectionInit(int serverId, string serverIp, string account, string roleName)
    {
        if (!this.isInit)
            return;
        
        PluginTools.DataCollectionInit(serverId, serverIp, account, roleName);
        Debug.Log("DataCollection serverId:" + serverId + ", serverIp=" + serverIp + ", account=" + account + ", roleName" + roleName);
    }

    /// <summary>
    /// 消息采集(开始)
    /// </summary>
    /// <param name="type">采集类型</param>
    public void StartCollect(DataCollectType type)
    {
        if (dic.ContainsKey(type))
        {
            dic[type] = DateTime.Now;
            return;
        }

        dic.Add(type, DateTime.Now);
    }

    /// <summary>
    /// 消息采集(提交)
    /// </summary>
    /// <param name="type">采集类型</param>
    public void SubmitCollect(DataCollectType type)
    {
        if (!dic.ContainsKey(type))
            return;

        TimeSpan span = DateTime.Now - dic[type];

        SubmitToServer(type, (long)span.TotalMilliseconds);
    }

    /// <summary>
    /// 移除指定的类型
    /// </summary>
    /// <param name="type"></param>
    public void RemoveType(DataCollectType type)
    {
        if (dic.ContainsKey(type))
            dic.Remove(type);
    }

    /// <summary>
    /// 采集资源加载是否成功
    /// </summary>
    /// <param name="isSucc"></param>
    public void ResourceLoadComp(bool isSucc)
    {
        SubmitToServer(DataCollectType.RESOURCE_LOAD, 0, isSucc);
    }

    /// <summary>
    /// 提交采集数据至Server
    /// </summary>
    /// <param name="type"></param>
    /// <param name="intervalTime"></param>
    /// <param name="isSucc"></param>
    private void SubmitToServer(DataCollectType type, long intervalTime, bool isSucc = false)
    {

        if (!isInit) return;

        Debug.Log("DataCollection SubmitToServer:" + type + ", time=" + intervalTime + ", isSucc=" + isSucc);

        switch (type)
        {
            case DataCollectType.LOGIN:
                PluginTools.CollectLogin(intervalTime);
                break;

            case DataCollectType.CREATE_ROLE:
                PluginTools.CollectCreateRole(intervalTime);
                break;

            case DataCollectType.DIS_CONNECT:
                PluginTools.CollectDisConnect(intervalTime);
                break;

            case DataCollectType.RESOURCE_LOAD:
                PluginTools.CollectLoadResource(isSucc);
                break;

            default:
                Debug.Log("not find type:" + type);
                break;
        }
    }


    public double NowMilliseconds
    {
      get { return TimeSpan.Parse(DateTime.Now.ToString()).TotalMilliseconds; }
    }
}


public enum DataCollectType
{
    INIT,
    CREATE_ROLE,
    LOGIN,
    DIS_CONNECT,
    RESOURCE_LOAD
}