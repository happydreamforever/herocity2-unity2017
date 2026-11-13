using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class Statistics
{
    private static HashSet<string> _bugs = new HashSet<string>();
    private static bool _init;
    private static string _player_id;
    private static string _req_url;

    public static void Init(string path, int player_id)
    {
        if (!string.IsNullOrEmpty(path) && (player_id > 0))
        {
            _req_url = UrlManager.GAME_BUG_REPORT;
            _player_id = player_id.ToString();
            _init = true;
        }
    }

    public static void ReportBug(string content)
    {
        ProcessExceptionReport(content);
    }

    private static void ProcessExceptionReport(string content)
    {
        WWWForm form = new WWWForm();
        form.AddField("ProjectName", ServiceInfo.gameName);
        form.AddField("roleName", ServiceInfo.account);
        form.AddField("content", content);
        SendRequest(form);
    }

    public static void ReportBugToServer(int pid, int cid, string nick, string content)
    {
        //if (Application.isWebPlayer && App.network.IsConnected())
        //{
        //    string item = StringUtils.GetMD5String(content);
        //    if (!_bugs.Contains(item))
        //    {
        //        _bugs.Add(item);
        //        Hashtable ht = new Hashtable();
        //        ht["opcode"] = 0x5f1;
        //        ht["pid"] = pid;
        //        ht["cid"] = cid;
        //        ht["nick"] = nick;
        //        ht["content"] = content;
        //        ht["md5"] = item;
        //        App.network.SendPacket(ht);
        //    }
        //}
    }

    public static void ReportEnterAppliction(float time)
    {
        if (_init)
        {
            WWWForm form = new WWWForm();
            form.AddField("event", "enterApp");
            form.AddField("pid", _player_id);
            form.AddField("time", Mathf.Ceil(time).ToString());
            SendRequest(form);
        }
    }

    public static void ReportEnterCreateRole(float time)
    {
        if (_init)
        {
            WWWForm form = new WWWForm();
            form.AddField("event", "enterCreateRole");
            form.AddField("pid", _player_id);
            form.AddField("time", Mathf.Ceil(time).ToString());
            SendRequest(form);
        }
    }

    public static void ReportEnterSceneTime(float time, string scene_id)
    {
        if (_init)
        {
            WWWForm form = new WWWForm();
            form.AddField("event", "enterScene");
            form.AddField("pid", _player_id);
            form.AddField("time", Mathf.Ceil(time).ToString());
            form.AddField("scene_id", scene_id);
            SendRequest(form);
        }
    }

    public static void ReportFirstEnterSceneTime(float time, string scene_id)
    {
        if (_init)
        {
            WWWForm form = new WWWForm();
            form.AddField("event", "firstEnterScene");
            form.AddField("pid", _player_id);
            form.AddField("time", Mathf.Ceil(time).ToString());
            form.AddField("scene_id", scene_id);
            SendRequest(form);
        }
    }

    public static void ReportFps(int fps, int scene_id)
    {
        if (_init)
        {
            WWWForm form = new WWWForm();
            form.AddField("event", "fps");
            form.AddField("pid", _player_id);
            form.AddField("fps", fps.ToString());
            form.AddField("scene_id", scene_id);
            SendRequest(form);
        }
    }

    private static void SendRequest(WWWForm form)
    {
        if (!string.IsNullOrEmpty(_req_url))
        {
            CoroutineManager.StartCoroutine(SendRequest(_req_url, form));
        }
    }

    private static IEnumerator SendRequest(string url, WWWForm form)
    {
        WWW www = new WWW(url, form);
        yield return www;
        
        if (!string.IsNullOrEmpty(www.error))
        {
            UnityEngine.Debug.Log("Reprot Event:  Submit Exception Reprot Failed! " + www.error + "," + www.isDone);
        }
        UnityEngine.Debug.Log("Reprot Event: Submit Exception Reprot Succ!");
        yield return true;
    }
}

