using UnityEngine;
using System.Collections;
/// <summary>
/// 英雄专长配置表 id -- 编号 desc -- 专长描述 value -- 专长数值（不带百分号，自行补充）
/// </summary>
public class HeroSpeciality
{
    private int id;
    private string desc;
    private string value;

    public int Id
    {
        set
        {
            this.id = value;
        }
        get
        {
            return this.id;
        }
    }

    public string Desc
    {
       set
        {
            this.desc = value;
        }
        get
        {
            return this.desc;
        }
    }

    public string Value
    {
        set
        {
            this.value = value;
        }
        get
        {
            return this.value;
        }
    }
}
