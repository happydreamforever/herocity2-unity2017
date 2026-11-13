public class RefreshHeroInfoResp : MessageBody
{
    //private string name; //英雄的名字
    private int id;
    private byte level; //英雄的等级
    private int currExp; //当前经验
    private int attack; //攻击属性
    private int defense; //防御属性
    private int commander; //统御力
    private int status; //0-空闲,1-忙碌

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("id");
        //ps.addString("name", "flashCode");
        ps.add("level");
        //ps.addString("description", "flashCode");
        //ps.addString("race", "flashCode");
        ps.add("currExp");
        ps.add("attack");
        ps.add("defense");
        ps.add("commander");
        ps.add("status");
    }

    public int getId()
    {
        return id;
    }

    public void setId(int id)
    {
        this.id = id;
    }
    //public string getName()
    //{
    //    return name;
    //}

    //public void setName(string name)
    //{
    //    this.name = name;
    //}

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

}