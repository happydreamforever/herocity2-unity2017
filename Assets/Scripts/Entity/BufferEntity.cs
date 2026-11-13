using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BufferEntity
{
    public string effect_type = string.Empty;
    public float effect_value;
    public long expire_time;
    public GameObject gameobject;
    public int id;
    public bool partical_equiped;
    public int picture;
    public string texiao_id;
    private static Dictionary<int, string> tips_list = new Dictionary<int, string>();
    public string transformName = string.Empty;

    public static void AddTips(int id, string str)
    {
        tips_list[id] = str;
    }

    public static string GetTips(int id)
    {
        if (tips_list.ContainsKey(id))
        {
            return tips_list[id];
        }
        //...
        return string.Empty;
    }

    public void InitPartical(ActorModel actor, bool is_equip)
    {
        //...
    }
}

