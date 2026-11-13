using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Diagnostics;
using System.Text;
/// <summary>
/// 异常收集类
/// author: tianyt
/// </summary>
public static class GameException
{
    private static List<string> errList = new List<string>();
    public static event Action<string> ErrorEvent;

    public static List<string> GetErrorList()
    {
        return errList;
    }

    public static string GetFramesDesc(int start, int count)
    {
        StackFrame[] frames = new StackTrace().GetFrames();
        StringBuilder builder = new StringBuilder();
        for (int i = start; i < (start + count); i++)
        {
            if (i >= frames.Length)
            {
                break;
            }
            builder.AppendFormat("{0}.{1} ", frames[i].GetMethod().DeclaringType.Name, frames[i].GetMethod().Name);
        }
        return builder.ToString();
    }

    public static void OnLogCallback(string condition, string stackTrace, UnityEngine.LogType type)
    {
        if (((type == UnityEngine.LogType.Assert) || (type == UnityEngine.LogType.Error)) || (type == UnityEngine.LogType.Exception))
        {
            string item = string.Format("type: {0}, condition: {1}, stackTrace: {2}", type, condition, stackTrace);
            Debugging.Log(item);
            errList.Add(item);
            if (ErrorEvent != null)
            {
                try
                {
                    ErrorEvent(item);
                }
                catch (Exception ex)
                {
                    Debugging.Log("OnLogCallback Failed:" + ex.Message);
                }
            }
        }
    }

    public static bool HasError
    {
        get
        {
            return (errList.Count > 0);
        }
    }
}
