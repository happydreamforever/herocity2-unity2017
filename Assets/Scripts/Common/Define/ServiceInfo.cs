using UnityEngine;
using System.Collections;
using System.Text;
using System.Collections.Generic;
using System.Reflection;
using System;
using Resource;

public class ServiceInfo {

    public static string account;
    public static string gameName;
    public static string MD5Pass;
    public static int clientType; //0-客户端 1-手机端
    public static string validate; //登录串
    public static int serverId;
    public static bool debug;
    public static string ip;
    public static ushort port;
    public static string res_path;
    public static string version_update_path;
    public static string version_update_path_pp;
    public static string version_update_path_android;
    public static string version_update_path_android_uc;
    public static string version_update_path_android_cjg;
    public static string config_path;
    public static string game_server_name;
    public static int game_server_sequence;
    private static DateTime _localTime;
    public static ulong ServerTime;
    private static ulong delayMs;

    public static string UC_CallBackUrl;
    public static bool UC_DebugMode;

    //注册中转服配置
    public static string registerServerUrl;
    public static string gameId;
    public static string accessId;
    public static string accessPassword;
    public static string accessType;
    public static string seed;

    public static string announceWebSite;
    public static string announceWebSitePP;
    public static string announceWebSiteUC;
    public static string appstorePIds;
    public static string deviceToken = string.Empty;
    public static string wxAppId;
    public static void SetDefault()
    {
        //ip = "127.0.0.1";
        //port = 8080;
        game_server_name = "GameServer";
        debug = false;
        clientType = Utility.GetClientType();
        gameName = "HeroCity2";
        game_server_sequence = 0;
        validate = string.Empty;
        version_update_path = string.Empty;
        version_update_path_android = string.Empty;
        res_path = ResourceManager.GetLocalAssetPath();
        config_path = string.Empty;
        UC_CallBackUrl = string.Empty;
        UC_DebugMode = false;
//#if UNITY_ANDROID
//        //deviceToken = GlobalUI.GetMacAdress();
//        PluginTools.GetMacAdress();
//#endif
    }

    public static void ParseStartupParams(string text)
    {
        StringBuilder builder = new StringBuilder();
        builder.AppendFormat("ParseStartupParams:\n", new object[0]);
        builder.AppendFormat("{0}\n--- convert to ---\n", text);
        System.Type type = typeof(ServiceInfo);
        foreach (KeyValuePair<string, string> pair in TextParser.ParseUrl(text))
        {
            object obj2;
            string key = pair.Key;
            if ((key.IndexOf('.') > 0) && SetGlobalValue(key, pair.Value, out obj2))
            {
                builder.AppendFormat("  {0} = {1}\n", pair.Key, obj2);
            }
            FieldInfo field = type.GetField(pair.Key);
            if (field != null)
            {
                obj2 = Convert.ChangeType(pair.Value, field.FieldType);
                builder.AppendFormat("  {0} = {1}\n", pair.Key, obj2);
                field.SetValue(null, obj2);
            }
        }
        Debugging.Log(builder.ToString());
    }

    public static bool SetGlobalValue(string name, object value, out object value2)
    {
        int length = name.LastIndexOf('.');
        if (length > 0)
        {
            string typeName = name.Substring(0, length);
            string str2 = name.Substring(length + 1);
            System.Type type = System.Type.GetType(typeName);
            if (type != null)
            {
                FieldInfo field = type.GetField(str2);
                if ((field != null) && field.IsStatic)
                {
                    value2 = Convert.ChangeType(value, field.FieldType);
                    field.SetValue(null, value2);
                    return true;
                }
            }
        }
        value2 = null;
        return false;
    }

    public static DateTime CurrentServerDateTime
    {
        get
        {
            return GetTimeFromStamp((ulong)CurrentServerTime);
        }
    }

    public static DateTime GetTimeFromStamp(ulong stamp)
    {
        return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(0x7b2, 1, 1)).AddSeconds((double)stamp);
    }

    public static uint CurrentServerTime
    {
        get
        {
            TimeSpan span = (TimeSpan)(DateTime.Now - _localTime);
            return (uint)(((ServerTime / 0x3e8) + ((uint)span.TotalSeconds)) + (delayMs / 0x3e8));
        }
    }
}
