using UnityEngine;
using System.Collections;
using System;

public static class MonoScriptManager
{
    /// <summary>
    /// 组件列表
    /// </summary>
    private static string[] componentList = 
    { 
        "Fps",
        "ScreenEvent",
        "MouseControl",
    };

    /// <summary>
    /// 循环初始化组件
    /// </summary>
    /// <param name="owner">GameObject</param>
    public static void Init(GameObject owner)
    { 
        if(null == owner)  return;

        foreach(string scriptName in componentList)
        {
            try
            {
                //屏蔽FPS显示（qc和运营）
                if (scriptName.Equals("Fps") && (Global.clientType == ClientType.QC || Global.clientType == ClientType.INTERNET || Global.clientType == ClientType.INTERNET_2 || Global.clientType == ClientType.INTERNET_3))
                {
                    continue;
                }
                owner.AddComponent(System.Type.GetType(scriptName));
            }
            catch (Exception e)
            {
                Debug.LogError("AddComponent to GameObject Failed ! ScriptName:"+ scriptName + "," + e.Data);
            }
        }
    }
}
