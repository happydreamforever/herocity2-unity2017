using UnityEngine;
using System.Collections;

public class MonsterHeroInfo : HeroInfo {

    private int level;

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

    private int fightId;
    public int FightId
    {
        get { return fightId; }
        set { fightId = value; }
    }
}
