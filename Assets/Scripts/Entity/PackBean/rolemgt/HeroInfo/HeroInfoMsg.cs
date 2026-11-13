using System.Collections;


//public class Equip : MessageBody
//{
//    private byte index;
//    private int id;

//    public override void setSequnce(ProtocolSequence ps)
//    {
//        ps.add("index");
//        ps.add("id");
//    }

//    public byte getIndex()
//    {
//        return index;
//    }

//    public void setIndex(byte index)
//    {
//        this.index = index;
//    }

//    public int getId()
//    {
//        return id;
//    }

//    public void setId(int id)
//    {
//        this.id = id;
//    }
//}

public class HeroInfoMsg : MessageBody
{
    private int id;
    private string name; //英雄的名字
    private byte level; //英雄的等级
    //private string description; //英雄的专长
    //private string race; //种族
    private int currExp; //当前经验
    private int attack; //攻击属性
    private int defense; //防御属性
    private int commander; //统御力
    //private int color; //英雄的品质 1-白, 2-绿, 3-蓝, 4-紫, 5-橙
    private int status; //0-空闲,1-忙碌

    private string equipmemts;//装备们
    //private int count;
    //private ArrayList equipList;//装备列表

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("id");
        ps.addString("name", "flashCode");
        ps.add("level");
        //ps.addString("description", "flashCode");
        //ps.addString("race", "flashCode");
        ps.add("currExp");
        ps.add("attack");
        ps.add("defense");
        ps.add("commander");
        //ps.add("color");
        ps.add("status");
        ps.addString("equipmemts", "flashCode");
        //ps.add("count");
        //ps.addObjectArray("equipList", "Equip", "count");
    }

    public int getId()
    {
        return id;
    }

    public void setId(int id)
    {
        this.id = id;
    }

    public string getName()
    {
        return name;
    }

    public void setName(string name)
    {
        this.name = name;
    }

    public byte getLevel()
    {
        return level;
    }

    public void setLevel(byte level)
    {
        this.level = level;
    }

    //public string getDescription()
    //{
    //    return description;
    //}

    //public void setDescription(string description)
    //{
    //    this.description = description;
    //}

    //public string getRace()
    //{
    //    return race;
    //}

    //public void setRace(string race)
    //{
    //    this.race = race;
    //}

    public int getCurrExp()
    {
        return currExp;
    }

    public void setCurrExp(int currExp)
    {
        this.currExp = currExp;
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

    public int getCommander()
    {
        return commander;
    }

    public void setCommander(int commander)
    {
        this.commander = commander;
    }

    //public int getColor()
    //{
    //    return color;
    //}

    //public void setColor(int color)
    //{
    //    this.color = color;
    //}

    public int getStatus()
    {
        return status;
    }

    public void setStatus(int status)
    {
        this.status = status;
    }

    public string getEquipmemts()
    {
        return equipmemts;
    }

    public void setEquipmemts(string equipmemts)
    {
        this.equipmemts = equipmemts;
    }

    //public int getCount()
    //{
    //    return count;
    //}

    //public void setCount(int count)
    //{
    //    this.count = count;
    //}

    //public ArrayList getEquipList()
    //{
    //    return equipList;
    //}

    //public void setEquipList(ArrayList equipList)
    //{
    //    this.equipList = equipList;
    //}
}