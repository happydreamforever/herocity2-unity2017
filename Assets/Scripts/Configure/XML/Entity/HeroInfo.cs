using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class HeroInfo
{
    private int id;
    private string name;
    private int color;
    private string image;
    private string halfImage;
    private string headImage;
    private string heroSequenceImge; //2D序列帧编号
    private string heroModel;
    
    private string desc;
    private string race;
    private int level;
    private int exp;
    private int attack;
    private int defense;
    private int command;
    //初始带兵数
    private int armyLimitOrigin;
    //每级带兵数成长
    private int armyLimitIncre;

    private int price;
    private int sellPrice;

    private Dictionary<string, string> properties;



    public int ID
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

    public string Name
    {
       set
        {
            this.name = value;
        }
        get
        {
            return this.name;
        }
    }

    public int Color
    {
        set
        {
            this.color = value;
        }
        get
        {
            return this.color;
        }
    }

    public string Image
    {
        set
        {
            this.image = value;
        }
        get
        {
            return this.image;
        }
    }

    public string HalfImage
    {
        set
        {
            this.halfImage = value;
        }
        get
        {
            return this.halfImage;
        }
    }

    public string HeadImage
    {
        set
        {
            this.headImage = value;
        }
        get
        {
            return this.headImage;
        }
    }

    /// <summary>
    /// 2D序列帧编号
    /// </summary>
    public string HeroSequenceImge
    {
        get { return heroSequenceImge; }
        set { heroSequenceImge = value; }
    }

    public string HeroModel
    {
        get
        {
            return heroModel;
        }
        set
        {
            heroModel = value;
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

    public string Race
    {
        set
        {
            this.race = value;
        }
        get
        {
            return this.race;
        }
    }

    public int Level
    {
        set
        {
            this.level = value;
        }
        get
        {
            return this.level;
        }
    }


    public int Exp
    {
        set
        {
            this.exp = value;
        }
        get
        {
            return this.exp;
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

    public int ArmyLimitOrigin
    {
        set
        {
            this.armyLimitOrigin = value;
        }
        get
        {
            return this.armyLimitOrigin;
        }
    }

    public int ArmyLimitIncre
    {
        set
        {
            this.armyLimitIncre = value;
        }
        get
        {
            return this.armyLimitIncre;
        }
    }

    public int Price
    {
        set
        {
            this.price = value;
        }
        get
        {
            return this.price;
        }
    }

    public int SellPrice
    {
        set
        {
            this.sellPrice = value;
        }
        get
        {
            return this.sellPrice;
        }
    }

    public void AddProperty(string property, string amount)
    {
        if (properties == null)
            properties = new Dictionary<string, string>();
        if (!properties.ContainsKey(property))
            properties.Add(property, amount);
        else
            properties[property] = amount;
    }

    public Dictionary<string, string> Properties
    {
        get
        {
            return this.properties;
        }
    }
}
