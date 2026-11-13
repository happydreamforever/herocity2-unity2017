using System;
using System.Collections.Generic;

public static class ViewManager
{
    private static ViewBase[] _viewArray = null;
    private static Dictionary<string, ViewBase> _viewHashTable = new Dictionary<string, ViewBase>();

    private static ViewBase[] CheckViews()
    {
        if (_viewArray == null)
        {
            _viewArray = new ViewBase[_viewHashTable.Count];
            _viewHashTable.Values.CopyTo(_viewArray, 0);
        }
        return _viewArray;
    }

    public static T GetView<T>() where T: ViewBase
    {
        return (GetView(typeof(T).Name) as T);
    }

    public static object GetView(string name)
    {
        if (!_viewHashTable.ContainsKey(name))
        {
            return null;
        }
        return _viewHashTable[name];
    }

    public static int GetViewCount()
    {
        return _viewHashTable.Count;
    }

    public static void Init()
    {

    }

    public static void OnGUI()
    {

    }

    public static void OnResize(int oldx, int oldy)
    {
        foreach (ViewBase base2 in CheckViews())
        {
            base2.OnResize(oldx, oldy);
        }
    }

    public static void PostInit()
    {
        
        foreach (ViewBase base2 in CheckViews())
        {
            if (!base2.IsGUI)
            {
                base2.PostInit();
            }
        }
    }

    public static void Register(Type t, ViewBase obj)
    {
        _viewHashTable.Add(t.Name, obj);
        _viewArray = null;
    }

    public static void UnRegister(Type t, ViewBase obj)
    {
        _viewHashTable.Remove(t.Name);
        _viewArray = null;
    }
    
    /// <summary>
    ///  被主启动类Update函数驱动
    /// </summary>
    public static void Update()
    {
        foreach (ViewBase base2 in CheckViews())
        {
            base2.Update();
        }
    }
}

