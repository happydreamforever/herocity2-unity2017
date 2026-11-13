using UnityEngine;
using System.Collections;

public class ArmySkillInfo 
{
    int no;            //兵种技能编号
    public int No      
    {
        set
        {
            no = value;
        }
        get
        {
            return no;
        }
    }

    string name;      //兵种技能名称
    public string Name
    {
        set
        {
            name = value;
        }
        get
        {
            return name;
        }
    }

    int strikeType;    //触发条件
    public int StrikeType
    {
        set
        {
            strikeType = value;
        }
        get
        {
            return strikeType;
        }
    }

    int strikeProbability;    //技能发动几率
    public int StrikeProbability
    {
        set
        {
            strikeProbability = value;
        }
        get
        {
            return strikeProbability;
        }
    }

    int removeSkill;         //解除条件
    public int RemoveSkill
    {
        set
        {
            removeSkill = value;
        }
        get
        {
            return removeSkill;
        }
    }

    int skillType;            //技能类型
    public int SkillType
    {
        set
        {
            skillType = value;
        }
        get
        {
            return skillType;
        }
    }

    int attackType;          //攻击类型
    public int AttackType
    {
        set
        {
            attackType = value;
        }
        get
        {
            return attackType;
        }
    }

    int attackDate;           //效果参数
    public int AttackDate
    {
        set
        {
            attackDate = value; 
        }
        get
        {
            return attackDate;
        }
    }

    int skillRange;            //使用范围
    public int SkillRange
    {
        set
        {
            skillRange = value;
        }
        get
        {
            return skillRange;
        }
    }

    int keepTime;             //持续时间
    public int KeepTime
    {
        set
        {
            keepTime = value;
        }
        get
        {
            return keepTime;
        }
    }

    int skillPlus;             //效果叠加
    public int SkillPlus
    {
        set
        {
            skillPlus = value;
        }
        get
        {
            return skillPlus;
        }
    }

    int sameSkill;          //同类效果
    public int SameSkill
    {
        set
        {
            sameSkill = value;
        }
        get
        {
            return sameSkill;
        }
    }

    string effect;            //技能特效
    public string Effect
    {
        set
        {
            effect = value;
        }
        get
        {
            return effect;
        }
    }

    int effectTarger;
    public int EffectTarger
    {
        set
        {
            effectTarger = value;
        }
        get
        {
            return effectTarger;
        }
    }

    int buffType;          //buff类型
    public int BuffType
    {
        set
        {
            buffType = value;
        }
        get
        {
            return buffType;
        }
    }

    string buffIcon;          //Buff图标
    public string BuffIcon
    {
        set
        {
            buffIcon = value;
        }
        get
        {
            return buffIcon;
        }
    }

    string textEffect;     //文字特效
    public string TextEffect
    {
        set
        {
            textEffect = value;
        }
        get
        {
            return textEffect;
        }
    }

    int pullCamera;
    public int PullCamera
    {
        set
        {
            pullCamera = value;
        }
        get
        {
            return pullCamera;
        }
    }

    int skillShake;
    public int SkillShake
    {
        set
        {
            skillShake = value;
        }
        get
        {
            return skillShake;
        }
    }

    string skillMusic;
    public string SkillMusic
    {
        set
        {
            skillMusic = value;
        }
        get
        {
            return skillMusic;
        }
    }

    string skillExplain;    //技能说明
    public string SkillExplain
    {
        set
        {
            skillExplain = value;
        }
        get
        {
            return skillExplain;
        }
    }
}
