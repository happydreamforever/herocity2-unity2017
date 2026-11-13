using UnityEngine;
using System.Collections;

public class ArmyInfo 
{
    private int no;
    public int getNo()
    {
        return no;
    }

    public void setNo(int no)
    {
        this.no = no;
    }

    private string name;
    public string getName()
    {
        return name;
    }

    public void setName(string name)
    {
        this.name = name;
    }

    private string armyclass;
    public string ArmyClass
    {
        get
        {
            return armyclass;
        }
        set
        {
            armyclass = value;
        }
    }

    private string classNum;
    public string ClassNum
    {
        get
        {
            return classNum;
        }
        set
        {
            classNum = value;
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
    public int getAttack()
    {
        return attack;
    }

    public void setAttack(int attack)
    {
        this.attack = attack;
    }

    private float heroAttackRatio;
    public float HeroAttackRatio
    {
        set
        {
            heroAttackRatio = value;
        }
        get
        {
            return heroAttackRatio;
        }
    }

    private int defense;
    public int getDefense()
    {
        return defense;
    }

    public void setDefense(int defense)
    {
        this.defense = defense;
    }

    private float heroDefenseRatio;
    public float HeroDefenseRatio
    {
        set
        {
            heroDefenseRatio = value;
        }
        get
        {
            return heroDefenseRatio;
        }
    }

    private int moverange;
    public int getMoveRange()
    {
        return moverange;
    }

    public void setMoveRange(int moverange)
    {
        this.moverange = moverange;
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

    private int leaderNum;
    public int LeaderNum
    {
        get
        {
            return leaderNum;
        }
        set
        {
            leaderNum = value;
        }
    }

    private int race;
    public int Race
    {
        get
        {
            return race;
        }
        set
        {
            race = value;
        }
    }

   
    private string compose1;
    public string Compose1
    {
        get
        {
            return compose1;
        }
        set
        {
            compose1 = value;
        }
    }

    private string composeItem1;
    public string ComposeItem1
    {
        get
        {
            return composeItem1;
        }
        set
        {
            composeItem1 = value;
        }
    }

    private string composeNum1;
    public string ComposeNum1
    {
        get
        {
            return composeNum1;
        }
        set
        {
            composeNum1 = value;
        }
    }

    private string compose2;
    public string Compose2
    {
        get
        {
            return compose2;
        }
        set
        {
            compose2 = value;
        }
    }

    private string composeItem2;
    public string ComposeItem2
    {
        get
        {
            return composeItem2;
        }
        set
        {
            composeItem2 = value;
        }
    }

    private string composeNum2;
    public string ComposeNum2
    {
        get
        {
            return composeNum2;
        }
        set
        {
            composeNum2 = value;
        }
    }

    private string composeName;
    public string ComposeName
    {
        get
        {
            return composeName;
        }
        set
        {
            composeName = value;
        }
    }

    private string composeGold;
    public string ComposeGold
    {
        get
        {
            return composeGold;
        }
        set
        {
            composeGold = value;
        }
    }

    private string composeWood;
    public string ComposeWood
    {
        get
        {
            return composeWood;
        }
        set
        {
            composeWood = value;
        }
    }

    private string composeRock;
    public string ComposeRock
    {
        get
        {
            return composeRock;
        }
        set
        {
            composeRock = value;
        }
    }

    private string composeCrystal;
    public string ComposeCrystal
    {
        get
        {
            return composeCrystal;
        }
        set
        {
            composeCrystal = value;
        }
    }

    private string goldCost;
    public string GoldCost
    {
        get
        {
            return goldCost;
        }
        set
        {
            goldCost = value;
        }
    }

    private string woodCost;
    public string WoodCost
    {
        get
        {
            return woodCost;
        }
        set
        {
            woodCost = value;
        }
    }

    private string rockCost;
    public string RockCost
    {
        get
        {
            return rockCost;
        }
        set
        {
            rockCost = value;
        }
    }

    private string crystalCost;
    public string CrystalCost
    {
        get
        {
            return crystalCost;
        }
        set
        {
            crystalCost = value;
        }
    }

    private int armySkill;
    public int ArmySkill
    {
        get
        {
            return armySkill;
        }
        set
        {
            armySkill = value;
        }
    }

    private int armySkill2;
    public int ArmySkill2
    {
        get
        {
            return armySkill2;
        }
        set
        {
            armySkill2 = value;
        }
    }

    private string fullImage;
    public string getFullImage()
    {
        return fullImage;
    }

    public void setFullImage(string fullImage)
    {
        this.fullImage = fullImage;
    }

    private string model;
    public string getModel()
    {
        return model;
    }

    public void setModel(string model)
    {
        this.model = model;
    }

    private string attackEffect;
    public string getAttackEffect()
    {
        return attackEffect;
    }

    public void setAttackEffect(string attackEffect)
    {
        this.attackEffect = attackEffect;
    }

    private string skillAttackEffect;
    public string SkillAttackEffect
    {
        set
        {
            skillAttackEffect = value;
        }
        get
        {
            return skillAttackEffect;
        }
    }

    private string attackedEffect;
    public string AttackedEffect
    {
        set
        {
            attackedEffect = value;
        }
        get
        {
            return attackedEffect;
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
    public string AttackMusic
    {
        set
        {
            attackMusic = value;
        }
        get
        {
            return attackMusic;
        }
    }

    private string deadMusic;
    public string DeadMusic
    {
        set
        {
            deadMusic = value;
        }
        get
        {
            return deadMusic;
        }
    }

    private string rank;
    public string Rank
    {
        get { return rank; }
        set { rank = value; }
    }

    private int firstArmyLimit;
    public int FirstArmyLimit
    {
        get
        {
            return firstArmyLimit;
        }
        set
        {
            firstArmyLimit = value;
        }
    }

    private string moveMusic;
    public string MoveMusic
    {
        get
        {
            return moveMusic;
        }
        set
        {
            moveMusic = value;
        }
    }
}
