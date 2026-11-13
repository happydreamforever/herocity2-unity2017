// 0xB002
public class RoleRes : MessageBody
{
    private int position; //0-左 1-右 
    private int heroId; //英雄ID 
    private string skillInfos; //技能ID:技能等级 
    private int roleId; //角色ID 
    private string name; //名字 
    private string icon; //头像 
    private int sex; //0女1男 
    private int mp; //魔法值 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("position");
        ps.add("heroId");
        ps.addString("skillInfos", "flashCode");
        ps.add("roleId");
        ps.addString("name", "flashCode");
        ps.addString("icon", "flashCode");
        ps.add("sex");
        ps.add("mp");
    }

    public int getPosition()
    {
        return position;
    }

    public void setPosition(int position)
    {
        this.position = position;
    }

    public int getHeroId()
    {
        return heroId;
    }

    public void setHeroId(int heroId)
    {
        this.heroId = heroId;
    }

    public string getSkillInfos()
    {
        return skillInfos;
    }

    public void setSkillInfos(string skillInfos)
    {
        this.skillInfos = skillInfos;
    }

    public int getRoleId()
    {
        return roleId;
    }

    public void setRoleId(int roleId)
    {
        this.roleId = roleId;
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

    public int getMp()
    {
        return mp;
    }

    public void setMp(int mp)
    {
        this.mp = mp;
    }

}