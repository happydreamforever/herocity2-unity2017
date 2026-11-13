using System.Collections;
using System.Collections.Generic;
public class EndFightResponse : MessageBody
{
    private int fightId;
    private int winnerId; // 胜利角色Id 
    private int loserId; // 失败角色ID 
    private int roleId; // 角色Id 
    private int heroId; // 英雄Id 
    private int targetId; // 目标Id 
    private int targetHeroId; // 目标英雄Id 
    private int category; // 战斗类型 
    private int ftype; // 战斗种类 
    private int fightInfoId;
    private int count;
    private ArrayList list;
    private int roleCount;
    private ArrayList roleList;
    private int heroExp; //英雄获得的经验值 
    private int repute; //角色的声望值 
    private string dropItems; //itemId:num;掉落的装备 
    private string resource; //快速补兵消耗的资源 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("fightId");
        ps.add("winnerId");
        ps.add("loserId");
        ps.add("roleId");
        ps.add("heroId");
        ps.add("targetId");
        ps.add("targetHeroId");
        ps.add("category");
        ps.add("ftype");
        ps.add("fightInfoId");
        ps.add("count");
        ps.addObjectArray("list", "GroupVo2", "count");
        ps.add("roleCount");
        ps.addObjectArray("roleList", "RoleFightInfo", "roleCount");
        ps.add("heroExp");
        ps.add("repute");
        ps.addString("dropItems", "flashCode");
        ps.addString("resource", "flashCode");
    }

    public int getFightId()
    {
        return fightId;
    }

    public void setFightId(int fightId)
    {
        this.fightId = fightId;
    }

    public int getWinnerId()
    {
        return winnerId;
    }

    public void setWinnerId(int winnerId)
    {
        this.winnerId = winnerId;
    }

    public int getLoserId()
    {
        return loserId;
    }

    public void setLoserId(int loserId)
    {
        this.loserId = loserId;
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

    public int getTargetId()
    {
        return targetId;
    }

    public void setTargetId(int targetId)
    {
        this.targetId = targetId;
    }

    public int getTargetHeroId()
    {
        return targetHeroId;
    }

    public void setTargetHeroId(int targetHeroId)
    {
        this.targetHeroId = targetHeroId;
    }

    public int getCategory()
    {
        return category;
    }

    public void setCategory(int category)
    {
        this.category = category;
    }

    public int getFtype()
    {
        return ftype;
    }

    public void setFtype(int ftype)
    {
        this.ftype = ftype;
    }

    public int getFightInfoId()
    {
        return fightInfoId;
    }

    public void setFightInfoId(int fightInfoId)
    {
        this.fightInfoId = fightInfoId;
    }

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

    public int getRoleCount()
    {
        return roleCount;
    }

    public void setRoleCount(int roleCount)
    {
        this.roleCount = roleCount;
    }

    public ArrayList getRoleList()
    {
        return roleList;
    }

    public void setRoleList(ArrayList list)
    {
        this.roleList = list;
    }

    public int getHeroExp()
    {
        return heroExp;
    }

    public void setHeroExp(int heroExp)
    {
        this.heroExp = heroExp;
    }

    public int getRepute()
    {
        return repute;
    }

    public void setRepute(int repute)
    {
        this.repute = repute;
    }

    public string getDropItems()
    {
        return dropItems;
    }

    public void setDropItems(string dropItems)
    {
        this.dropItems = dropItems;
    }

    public string getResource()
    {
        return resource;
    }

    public void setResource(string resource)
    {
        this.resource = resource;
    }

}