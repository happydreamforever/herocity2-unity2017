using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Item : MessageBody
{
    private int index;
    private int id;
    private int num;
    private int enhancedLevel;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("index");
        ps.add("id");
        ps.add("num");
        ps.add("enhancedLevel");
    }

    public int getIndex()
    {
        return index;
    }

    public void setIndex(int index)
    {
        this.index = index;
    }

    public int getId()
    {
        return id;
    }

    public void setId(int id)
    {
        this.id = id;
    }

    public int getNum()
    {
        return num;
    }

    public void setNum(int num)
    {
        this.num = num;
    }

    public int getEnhancedLevel()
    {
        return enhancedLevel;
    }

    public void setEnhancedLevel(int enhancedLevel)
    {
        this.enhancedLevel = enhancedLevel;
    }

}

public class RoleBackpackResp : MessageBody {


    //private List<Item> items;
    private int count;
    private ArrayList list;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("count");
        ps.addObjectArray("list", "Item", "count");
    }

    //public void SetCount(

    public int getCount()
    {
        return count;
    }

    public void setCount(int count)
    {
        this.count = count;
    }

    public ArrayList getList()
    {
        return list;
    }

    public void setList(ArrayList list)
    {
        this.list = list;
    }

}
