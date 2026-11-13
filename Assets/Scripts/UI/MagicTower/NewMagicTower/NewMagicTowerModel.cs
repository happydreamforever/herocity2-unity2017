using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NewMagicTowerModel
{
    private static NewMagicTowerModel _Instance = null;
    public static NewMagicTowerModel Instance
    {
        get 
        {
            if(_Instance == null)
            {
                _Instance = new NewMagicTowerModel();
            }
            return _Instance;
        }
    }
    //玩家所有技能
    private List<SkillInfo> magicPool = null;
    public List<SkillInfo> MagicPool
    {
        get
        {
            return magicPool;
        }
        set
        {
            if (value != null)
            {
                magicPool = value;
                magicPool.Sort(SortOfMagicPool);
            }
        }
    }

    private int SortOfMagicPool(SkillInfo skill1, SkillInfo skill2)
    {
        int result = 0;
        if (skill1.Level > skill2.Level)
            result = 1;
        else
            result = -1;
        return result;
    }

    public void AddMagicPool(string skillNo)
    {
        SkillInfo info = XMLManager.Skill.GetSkillById(skillNo);
        if (info != null)
        {
            magicPool.Add(info);
            magicPool.Sort(SortOfMagicPool);
        }
    }

    public void RemoveMagicPool(string skillNo)
    {
        if (magicPool != null)
        {
            SkillInfo skill = null;
            foreach (SkillInfo info in magicPool)
            {
                if (info.No.Equals(skillNo))
                {
                    skill = info;
                }
            }
            if (skill != null)
                magicPool.Remove(skill);
        }
    }

    public bool CheckUpMagic(string skillid)
    {
        bool ishave = false;
        if (magicPool != null)
        {
            foreach (SkillInfo info in magicPool)
            {
                if (info.No.Equals(skillid))
                {
                    ishave = true;
                    break;
                }
            }
        }
        return ishave;
    }

    //玩家装备技能
    private Dictionary<int, SkillInfo> collocateSkill = null;
    public Dictionary<int, SkillInfo> CollocateSkill
    {
        get {
            return collocateSkill;
        }
        set {
            collocateSkill = value;
        }
    }
    //技能学习碎片数量
    public int skillStudyPatchNum = 0;
    //技能升级碎片数量
    public int skillComplexPatchNum = 0;

    public int costNum = 0;
}
