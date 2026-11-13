using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArrangArmyInfo{
    private ArrangArmyHeroInfo heroInfo;//英雄属性
    public ArrangArmyHeroInfo HeroInfo
    {
        get { return heroInfo; }
        set { heroInfo = value; }
    }

    private Dictionary<int, ArrangArmyArmyInfo> arrangInfo;//阵上的部队
    public Dictionary<int, ArrangArmyArmyInfo> ArrangInfo
    {
        get { return arrangInfo; }
        set { arrangInfo = value; }
    }

    private Dictionary<int, ArrangArmyArmyInfo> armys;//总共部队
    public Dictionary<int, ArrangArmyArmyInfo> Armys
    {
        get { return armys; }
        set { armys = value; }
    }



    public static Dictionary<int, ArrangArmyArmyInfo> parseArmys(string armyList)
    {
        Dictionary<int, ArrangArmyArmyInfo> info = new Dictionary<int, ArrangArmyArmyInfo>();
        if (armyList != null && !armyList.Equals(""))
        {
            string[] armys = armyList.Split(';');
            if (armys != null)
            {
                for (int idx = 0; idx < armys.Length; idx++)
                {
                    string[] armyInfo = armys[idx].Split(':');
                    if (armyInfo != null && armyInfo.Length == 3)
                    {
                        ArrangArmyArmyInfo army = new ArrangArmyArmyInfo();
                        army.ArmyId = armyInfo[0];
                        army.ArmyNum = int.Parse(armyInfo[1]);
                        army.OwnFlag = int.Parse(armyInfo[2]);
                        army.ArmyIconName = XMLManager.ArmyInfo.GetArmyById(int.Parse(army.ArmyId)).getFullImage();
                        info.Add(int.Parse(army.ArmyId), army);
                    }
                }
            }
        }
        return info;
    }
}


public class ArrangArmyArmyInfo
{
    private string armyId;
    public string ArmyId
    {
        get { return armyId; }
        set { armyId = value; }
    }

    private int armyNum;
    public int ArmyNum
    {
        get { return armyNum; }
        set { armyNum = value; }
    }

    private string armyIconName;
    public string ArmyIconName
    {
        get { return armyIconName; }
        set { armyIconName = value; }
    }

    private int armyIndex = -1;
    public int ArmyIndex
    {
        get { return armyIndex; }
        set { armyIndex = value; }
    }

    private int ownFlag;//是否是赠送兵种 0 是赠送的兵种 1是自己有的兵种
    public int OwnFlag
    {
        get { return ownFlag; }
        set { ownFlag = value; }
    }

    private int firstArmyLimit;//初始部队数
    public int FirstArmyLimit
    {
        get { return firstArmyLimit; }
        set { firstArmyLimit = value; }
    }

    private int leaderNum;//所占统御值
    public int LeaderNum
    {
        get { return leaderNum; }
        set { leaderNum = value; }
    }

    private int start;
    public int Start
    {
        get { return start; }
        set { start = value; }
    }
}
/// <summary>
/// 排兵界面英雄属性
/// </summary>
public class ArrangArmyHeroInfo
{
    private string heroId;
    public string HeroId
    {
        get{ return heroId; }
        set{ heroId = value; }
    }
    private string heroName;
    public string HeroName
    {
        get { return heroName; }
        set { heroName = value; }
    }

    private string heroLv;
    public string HeroLv
    {
        get { return heroLv; }
        set { heroLv = value; }
    }

    private string heroIconName;
    public string HeroIconName
    {
        get { return heroIconName; }
        set { heroIconName = value; }
    }

    private int heroArmyLimit;//部队数
    public int HeroArmyLimit
    {
        get { return heroArmyLimit; }
        set { heroArmyLimit = value; }
    }

    private int heroArmyCommander;//英雄统御力
    public int HeroArmyCommander
    {
        get { return heroArmyCommander; }
        set { heroArmyCommander = value; }
    }
}
