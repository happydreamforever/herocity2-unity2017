// 0xB002
public class StartFightRes : MessageBody
{
    private int roleId; //角色ID 
    private int npcId; // NpcId 
    private byte groupId; // 方阵Id 
    private int armyType; // 兵种 
    private int initMembers; // 初始数量 
    private int members; // 剩余数量 
    private int initHp; // 初始HP 
    private int hp; // 剩余HP 
    private int x; // 站立X点 
    private int y; // 站立Y点 
    private int moveRange; // 移动距离 
    private int attackType; // 攻击类型 1-近战 2-远战 
    private int attack; // 攻击力 
    private int defense; // 防御力 
    private int position; //0-左 1-右 

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("roleId");
        ps.add("npcId");
        ps.add("groupId");
        ps.add("armyType");
        ps.add("initMembers");
        ps.add("members");
        ps.add("initHp");
        ps.add("hp");
        ps.add("x");
        ps.add("y");
        ps.add("moveRange");
        ps.add("attackType");
        ps.add("attack");
        ps.add("defense");
        ps.add("position");
    }

    public int getRoleId()
    {
        return roleId;
    }

    public void setRoleId(int roleId)
    {
        this.roleId = roleId;
    }

    public int getNpcId()
    {
        return npcId;
    }

    public void setNpcId(int npcId)
    {
        this.npcId = npcId;
    }

    public byte getGroupId()
    {
        return groupId;
    }

    public void setGroupId(byte groupId)
    {
        this.groupId = groupId;
    }

    public int getArmyType()
    {
        return armyType;
    }

    public void setArmyType(int armyType)
    {
        this.armyType = armyType;
    }

    public int getInitMembers()
    {
        return initMembers;
    }

    public void setInitMembers(int initMembers)
    {
        this.initMembers = initMembers;
    }

    public int getMembers()
    {
        return members;
    }

    public void setMembers(int members)
    {
        this.members = members;
    }

    public int getInitHp()
    {
        return initHp;
    }

    public void setInitHp(int initHp)
    {
        this.initHp = initHp;
    }

    public int getHp()
    {
        return hp;
    }

    public void setHp(int hp)
    {
        this.hp = hp;
    }

    public int getX()
    {
        return x;
    }

    public void setX(int x)
    {
        this.x = x;
    }

    public int getY()
    {
        return y;
    }

    public void setY(int y)
    {
        this.y = y;
    }

    public int getMoveRange()
    {
        return moveRange;
    }

    public void setMoveRange(int moveRange)
    {
        this.moveRange = moveRange;
    }

    public int getAttackType()
    {
        return attackType;
    }

    public void setAttackType(int attackType)
    {
        this.attackType = attackType;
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

    public int getPosition()
    {
        return position;
    }

    public void setPosition(int position)
    {
        this.position = position;
    }

}