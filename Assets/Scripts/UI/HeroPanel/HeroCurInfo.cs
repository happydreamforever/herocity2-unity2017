using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class HeroCurInfo : ItemData  {

    //以下为不变的本地配置表属性
    private HeroInfo heroBaseInfo;
    private string nameColor;//含品质颜色

    //以下为变动属性
    private int level;//当前等级
    private int currExp;//当前经验
    private int attack; //攻击属性
    private int defense; //防御属性
    private int command; //统御力
    private int status; //0-空闲,1-忙碌
    private int currX; //当前坐标x


    public int CurrX
    {
        get { return currX; }
        set { currX = value; }
    }
    private int currY;  //当前坐标y

    public int CurrY
    {
        get { return currY; }
        set { currY = value; }
    }

    private Dictionary<string, string> specialities;//英雄专长，最多三条，不定

    private List<int> equipmentsId;
    //            itemId -> enhancedLevel
    private Dictionary<int, int> equipmentsInfo;

    //private Dictionary<int, int> euqipments;

    //public HeroCurInfo(int id, int level, int currExp, int attack, int defense, int command, int status, string speciality)
    //{

    //    heroBaseInfo = XMLManager.HeroInfo.GetHeroInfoByNo(id);
    //    EncodeNameColor();
    //    this.level = level;
    //    this.currExp = currExp;
    //    this.attack = attack;
    //    this.defense = defense;
    //    this.command = command;
    //    this.status = status;
    //    string[] specialities = speciality.Split(';');
    //    this.specialities = new Dictionary<string, string>();
    //    int index = 0;
    //    foreach (string key in heroBaseInfo.Properties.Keys)
    //    {
    //        if (index == specialities.Length)
    //            break;
    //        this.specialities.Add(key, specialities[index++]);
    //    }
    //}

    public HeroCurInfo(int id, int level, int currExp, int attack, int defense, int command, int status, string equipments)
    {
        heroBaseInfo = XMLManager.HeroInfo.GetHeroInfoByNo(id);
        EncodeNameColor();
        this.level = level;
        this.currExp = currExp;
        this.attack = attack;
        this.defense = defense;
        this.command = command;
        this.status = status;
        this.specialities = heroBaseInfo.Properties;
        if(string.IsNullOrEmpty(equipments))
            //this.equipmentsId = null;
            this.equipmentsInfo = null;
        else
        {
            string[] equipment = equipments.Split(';');
            //this.equipmentsId = new List<int>();
            //int mm;
            //foreach(string key in equipment)
            //{
            //    int.TryParse(key.Trim(), out mm);
            //    if(mm > 0)
            //        equipmentsId.Add(int.Parse(key.Trim()));
            //}
            this.equipmentsInfo = new Dictionary<int, int>();
            int itemId, enhancedLevel;
            foreach (string equipStr in equipment)
            {
                if (!string.IsNullOrEmpty(equipStr))
                {
                    Debug.Log("equipStr = " + equipStr);
                    string[] raw = equipStr.Split('-');
                    int.TryParse(raw[0].Trim(), out itemId);
                    int.TryParse(raw[1].Trim(), out enhancedLevel);
                    if (itemId > 0 && enhancedLevel >= 0)
                        this.equipmentsInfo.Add(itemId, enhancedLevel);
                }
            }
        }
    }

    public HeroCurInfo(int id)
    {
        heroBaseInfo = XMLManager.HeroInfo.GetHeroInfoByNo(id);
        EncodeNameColor();
        this.level = 1;
        this.currExp = 0;
        this.attack = heroBaseInfo.Attack;
        this.defense = heroBaseInfo.Defense;
        this.command = heroBaseInfo.Command;
        this.status = 0;
        this.specialities = heroBaseInfo.Properties;
        this.equipmentsId = null;
    }

    public void RefreshInfo(int level, int currExp, int attack, int defense, int command, int status)
    {
        this.level = level;
        this.currExp = currExp;
        this.attack = attack;
        this.defense = defense;
        this.command = command;
        this.status = status;
    }

    public int ID
    {
        get
        {
            return this.heroBaseInfo.ID;
        }
    }

    public string ColoredName
    {
        get
        {
            return this.nameColor;
        }
        set
        {
            this.nameColor = "[7153BE]" + value + "[-]";
        }
    }

    public int Quality
    {
        get
        {
            return this.heroBaseInfo.Color;
        }
    }

    public string StrLevel
    {
        get
        {
            return this.level.ToString();
        }
    }

    public int Level
    {
        get
        {
            return this.level;
        }
    }

    public string Race
    {
        get
        {
            return this.heroBaseInfo.Race;
        }
    }

    public string[] Attributes
    {
        get
        {
            return new string[] {this.attack.ToString(), this.defense.ToString(), this.command.ToString() };
        }
    }

    public Dictionary<string, string> Specialities
    {
        get
        {
            return this.specialities;
        }
    }

    public int Attack
    {
        set
        {
            this.attack = value;
        }
        get
        {
            return this.attack;
        }
    }

    public int Defense
    {
        set
        {
            this.defense = value;
        }
        get
        {
            return this.defense;
        }
    }

    public int Command
    {
        set
        {
            this.command = value;
        }
        get
        {
            return this.command;
        }
    }

    public string HeadImage
    {
        get
        {
            return this.heroBaseInfo.HeadImage;
        }
    }

    public string HalfImage
    {
        get
        {
            return this.heroBaseInfo.HalfImage;
        }
    }

    public string Image
    {
        get
        {
            return this.heroBaseInfo.Image;
        }
    }

    public int Status
    {
        get
        {
            return this.status;
        }
    }
    /// <summary>
    /// 返回当前经验值
    /// </summary>
    public int CurrExp
    {
        get
        {
            return this.currExp;
        }
    }
    /// <summary>
    /// 返回当前等级升级剩余经验值
    /// </summary>
    /// 
    public int LvUpNeedExp
    {
        get
        {
            return XMLManager.Exp.GetExpByLevel(this.level) - this.currExp;
        }
    }
    /// <summary>
    /// 返回当前经验进度
    /// </summary>
    public float ExpPercent
    {
        get
        {
            return (float)this.currExp / XMLManager.Exp.GetExpByLevel(this.level);
        }
    }

    /// <summary>
    /// 装备物品id，理论上只通过这个就可配置装备栏
    /// </summary>
    public List<int> EquipmentsID
    {
        get
        {
            return this.equipmentsId;
        }
        set
        {
            this.equipmentsId = value;
        }
    }

    public Dictionary<int, int> EquipmentsInfo
    {
        get
        {
            return this.equipmentsInfo;
        }
        set
        {
            this.equipmentsInfo = value;
        }
    }

    public int ArmyLimit
    {
        get
        {
            return heroBaseInfo.ArmyLimitOrigin + heroBaseInfo.ArmyLimitIncre * (level - 1);
        }
    }

    private void EncodeNameColor()
    {
        string color;
        switch (heroBaseInfo.Color)
        {
            case 1:
                color = "[BCB6B6]";
                break;
            case 2:
                color = "[78BB30]";
                break;
            case 3:
                color = "[30A9BB]";
                break;
            case 4:
                color = "[7153BE]";
                break;
            case 5:
                color = "[BB8230]";
                break;
            default:
                color = "[BCB6B6]";
                break;
        }
        nameColor = color + heroBaseInfo.Name + "[-]";
    }


    public static int SimpleSort(HeroCurInfo a, HeroCurInfo b)
    {
        if (a == null || b == null)
        {
            return 0;
        }
        int ia = a.Status * 10000;
        int ib = b.Status * 10000;
        if (ia == ib)
        {
            ia += a.Quality * 1000;
            ib += b.Quality * 1000;

            if (ia == ib)
            {
                ia += a.Level;
                ib += b.Level;
            }
        }

        if (ia > ib)
            return -1;
        else if (ia < ib)
            return 1;
        else
            return 0;
    }
}
