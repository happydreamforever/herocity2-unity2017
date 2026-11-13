public class InheritHeroResp : MessageBody
{
    private int heroId;
    private int level;
    private int exp;
    private int attack;
    private int defense;
    //private int command;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("heroId");
        ps.add("level");
        ps.add("exp");
        ps.add("attack");
        ps.add("defense");
        //ps.add("command");
    }

    public int getHeroId()
    {
        return heroId;
    }

    public void setHeroId(int heroId)
    {
        this.heroId = heroId;
    }

    public int getLevel()
    {
        return level;
    }

    public void setLevel(int level)
    {
        this.level = level;
    }

    public int getExp()
    {
        return exp;
    }

    public void setExp(int exp)
    {
        this.exp = exp;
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

    //public int getCommand()
    //{
    //    return command;
    //}

    //public void setCommand(int command)
    //{
    //    this.command = command;
    //}
}
