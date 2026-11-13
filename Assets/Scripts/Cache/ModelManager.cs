using System;
using System.Collections.Generic;

public static class ModelManager
{
    private static Dictionary<string, ModelBase> _modelHashTable = new Dictionary<string, ModelBase>();

    public static T GetModel<T>() where T: ModelBase
    {
        return (GetModel(typeof(T).Name) as T);
    }

    public static object GetModel(string name)
    {
        if (!_modelHashTable.ContainsKey(name))
        {
            return null;
        }
        return _modelHashTable[name];
    }

    public static void Init()
    {
    }

    public static void PostInit()
    {
        foreach (KeyValuePair<string, ModelBase> pair in _modelHashTable)
        {
            pair.Value.PostInit();
        }
    }

    public static void Register(ModelBase obj)
    {
        _modelHashTable.Add(obj.GetType().Name, obj);
    }

    public static void UnRegister(ModelBase obj)
    {
        _modelHashTable.Remove(obj.GetType().Name);
    }
}

