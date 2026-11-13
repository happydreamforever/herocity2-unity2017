// 0XB004
public class RoleFightInfo : MessageBody
{
    private int roleId; // 角色Id 
    private int heroId; // 英雄Id 
    private int roleHeroAttack;
    private int roleHeroDefend;
    private string skillInfos;
    private string name;
    private string icon;
    private int sex; //0-女 1-男 
    private int equipEffect; //套装效果 
    private int mp; //英雄魔法值 
    private int race; //种族 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("roleId");
        ps.add("heroId");
        ps.add("roleHeroAttack");
        ps.add("roleHeroDefend");
        ps.addString("skillInfos", "flashCode");
        ps.addString("name", "flashCode");
        ps.addString("icon", "flashCode");
        ps.add("sex");
        ps.add("equipEffect");
        ps.add("mp");
        ps.add("race");
    }

    public int getRoleId()
    {
        return roleId;
    }

    public void setRoleId(int roleId)
    {
        this.roleId = roleId;
    }

    public int getHeroId()
    {
        return heroId;
    }

    public void setHeroId(int heroId)
    {
        this.heroId = heroId;
    }

    public int getRoleHeroAttack()
    {
        return roleHeroAttack;
    }

    public void setRoleHeroAttack(int roleHeroAttack)
    {
        this.roleHeroAttack = roleHeroAttack;
    }

    public int getRoleHeroDefend()
    {
        return roleHeroDefend;
    }

    public void setRoleHeroDefend(int roleHeroDefend)
    {
        this.roleHeroDefend = roleHeroDefend;
    }

    public string getSkillInfos()
    {
        return skillInfos;
    }

    public void setSkillInfos(string skillInfos)
    {
        this.skillInfos = skillInfos;
    }

    public string getName()
    {
        return name;
    }

    public void setName(string name)
    {
        this.name = name;
    }

    public string getIcon()
    {
        return icon;
    }

    public void setIcon(string icon)
    {
        this.icon = icon;
    }

    public int getSex()
    {
        return sex;
    }

    public void setSex(int sex)
    {
        this.sex = sex;
    }

    public int getEquipEffect()
    {
        return equipEffect;
    }

    public void setEquipEffect(int equipEffect)
    {
        this.equipEffect = equipEffect;
    }

    public int getMp()
    {
        return mp;
    }

    public void setMp(int mp)
    {
        this.mp = mp;
    }

    public int getRace()
    {
        return race;
    }

    public void setRace(int race)
    {
        this.race = race;
    }

}