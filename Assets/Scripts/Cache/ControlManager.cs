using System;
using System.Collections.Generic;

public static class ControlManager
{
    private static Dictionary<string, ControlBase> _controlHashTable = new Dictionary<string, ControlBase>();

    public static T GetControl<T>() where T: ControlBase
    {
        return (GetControlByStr(typeof(T).Name) as T);
    }

    public static object GetControlByStr(string name)
    {
        if (!_controlHashTable.ContainsKey(name))
        {
            return null;
        }
        return _controlHashTable[name];
    }

    public static void Init()
    {
    }

    public static void PostInit()
    {
        foreach (KeyValuePair<string, ControlBase> pair in _controlHashTable)
        {
            pair.Value.PostInit();
            pair.Value.InitBehavior();
        }
    }

    public static void Register(ControlBase obj)
    {
        _controlHashTable.Add(obj.GetType().Name, obj);
    }

    public static void UnRegister(ControlBase obj)
    {
        _controlHashTable.Remove(obj.GetType().Name);
    }

    /// <summary>
    /// 被主启动类Update函数驱动
    /// </summary>
    public static void Update()
    {
        foreach (KeyValuePair<string, ControlBase> pair in _controlHashTable)
        {
            pair.Value.Update();
        }
    }
}

