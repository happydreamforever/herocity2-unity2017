using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TakeOffEquipForHeroResp : MessageBody
{
    private int heroId;
    private int attack;
    private int defense;
    private int command;

    //private int count;
    //private ArrayList list;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("heroId");
        ps.add("attack");
        ps.add("defense");
        ps.add("command");
        //ps.add("count");
        //ps.addObjectArray(" list", "HeroInfoMsg", "count");
    }

    public int getHeroId()
    {
        return heroId;
    }

    public void setHeroId(int heroId)
    {
        this.heroId = heroId;
    }

    public int getAttack()
    {
        return attack;
    }

    public void setAttack(int attack)
    {
        this.attack = attack;
    }

    public int getDefense()
    {
        return defense;
    }

    public void setDefense(int defense)
    {
        this.defense = defense;
    }

    public int getCommand()
    {
        return command;
    }

    public void setCommand(int command)
    {
        this.command = command;
    }

    //public int getCount()
    //{
    //    return count;
    //}

    //public void setCount(int count)
    //{
    //    this.count = count;
    //}

    //public ArrayList getList()
    //{
    //    return list;
    //}

    //public void setlList(ArrayList list)
    //{
    //    this.list = list;
    //}
}