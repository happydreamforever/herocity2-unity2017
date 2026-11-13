public class RoleRankInfo : MessageBody
{
    private int roleId; // 角色ID;
    private string roleName; // 角色;
    private int title; // 爵位;
    private int heroId; // 英雄ID;
    private string heroName; // 英雄名称;
    private int level; // 英雄等级;
    private int armyNo1; // 兵种ID1;
    private int armyNo2; // 兵种ID2;
    private int armyNo3; // 兵种ID3;
    private int rankNum; // 排名;
    private int enemy; ////反击对象 1反击 0挑战;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("roleId");
        ps.addString("roleName", "flashCode");
        ps.add("title");
        ps.add("heroId");
        ps.addString("heroName", "flashCode");
        ps.add("level");
        ps.add("armyNo1");
        ps.add("armyNo2");
        ps.add("armyNo3");
        ps.add("rankNum");
        ps.add("enemy");
    }

    public int getRoleId()
    {
        return roleId;
    }

    public void setRoleId(int roleId)
    {
        this.roleId = roleId;
    }

    public string getRoleName()
    {
        return roleName;
    }

    public void setRoleName(string roleName)
    {
        this.roleName = roleName;
    }

    public int getTitle()
    {
        return title;
    }

    public void setTitle(int title)
    {
        this.title = title;
    }

    public int getHeroId()
    {
        return heroId;
    }

    public void setHeroId(int heroId)
    {
        this.heroId = heroId;
    }

    public string getHeroName()
    {
        return heroName;
    }

    public void setHeroName(string heroName)
    {
        this.heroName = heroName;
    }

    public int getLevel()
    {
        return level;
    }

    public void setLevel(int level)
    {
        this.level = level;
    }

    public int getArmyNo1()
    {
        return armyNo1;
    }

    public void setArmyNo1(int armyNo1)
    {
        this.armyNo1 = armyNo1;
    }

    public int getArmyNo2()
    {
        return armyNo2;
    }

    public void setArmyNo2(int armyNo2)
    {
        this.armyNo2 = armyNo2;
    }

    public int getArmyNo3()
    {
        return armyNo3;
    }

    public void setArmyNo3(int armyNo3)
    {
        this.armyNo3 = armyNo3;
    }

    public int getRankNum()
    {
        return rankNum;
    }

    public void setRankNum(int rankNum)
    {
        this.rankNum = rankNum;
    }

    public int getEnemy()
    {
        return enemy;
    }

    public void setEnemy(int enemy)
    {
        this.enemy = enemy;
    }

}