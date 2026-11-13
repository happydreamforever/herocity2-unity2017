using UnityEngine;
using System.Collections;

public class MonsterInfo
{
    private string no;
    public string No
    {
        get
        {
            return no;
        }
        set
        {
            no = value;
        }
    }

    private string name;
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value; 
        }
    }

    private int hp;
    public int Hp
    {
        get
        {
            return hp;
        }
        set
        {
            hp = value;
        }
    }

    private int attack;
    public int Attack
    {
        get
        {
            return attack;
        }
        set
        {
            attack = value;
        }
    }

    private string defense;
    public string Defense
    {
        get
        {
            return defense;
        }
        set
        {
            defense = value;
        }
    }

    private string moveRange;
    public string MoveRange
    {
        get
        {
            return moveRange;
        }
        set
        {
            moveRange = value;
        }
    }

    private string attackType;
    public string AttackType
    {
        get
        {
            return attackType;
        }
        set
        {
            attackType = value;
        }
    }

    private int speed;
    public int Speed
    {
        get
        {
            return speed;
        }
        set
        {
            speed = value;
        }
    }

    private string luck;
    public string Luck
    {
        get
        {
            return luck;
        }
        set
        {
            luck = value;
        }
    }

    private string fullImage;

    public string FullImage
    {
        get 
        { 
            return fullImage;
        }
        set 
        { 
            fullImage = value;
        }
    }

    private string model;
    public string Model
    {
        get
        {
            return model;
        }
        set
        {
            model = value;
        }
    }

    private string attackEffect;
    public string AttackEffect
    {
        get 
        { 
            return attackEffect;
        }
        set 
        { 
            attackEffect = value;
        }
    }

    private int armySkillOne;
    public int ArmySkillOne
    {
        get
        {
            return armySkillOne;
        }
        set
        {
            armySkillOne = value;
        }
    }

    private int armySkillTwo;
    public int ArmySkillTwo
    {
        get
        {
            return armySkillTwo;
        }
        set
        {
            armySkillTwo = value;
        }
    }

    private string skillAttackEffect;
    public string SkillAttackEffect
    {
        get
        {
            return skillAttackEffect;
        }
        set
        {
            skillAttackEffect = value;
        }
    }

    private string attackedEffect;
    public string AttackedEffect
    {
        get
        {
            return attackedEffect;
        }
        set
        {
            attackedEffect = value;
        }
    }

    private float modelRadius;
    public float getModelRadius()
    {
        return modelRadius;
    }

    public void setModelRadius(float modelRadius)
    {
        this.modelRadius = modelRadius;
    }

    private string attackMusic;
    public string getAttackMusic()
    {
        return attackMusic;
    }

    public void setAttackMusic(string attackMusic)
    {
        this.attackMusic = attackMusic;
    }

    private string deadMusic;
    public string getDeadMusic()
    {
        return deadMusic;
    }

    public void setDeadMusic(string deadMusic)
    {
        this.deadMusic = deadMusic;
    }
}
