// 0xB060
using System.Collections;
using System.Collections.Generic;
public class GroupAttackResponse : MessageBody
{
    private byte groupId; // 攻击方阵 
    private string destGroupId; // 受击方阵:剩余HP:剩余人数 1:5:10 
    private string skillId; //方阵ID：技能编号 
    private int startX; // 方阵开始行动站立X点 
    private int startY; // 方阵开始行动站立Y点 
    private int endX; // 方阵发生行动站立X点,如果攻击时无移动则传输startX相同值 
    private int endY; // 方阵发生行动站立Y点,如果攻击时无移动则传输startY相同值 
    private string actionList; //行动列表 
    private string path;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("groupId");
        ps.addString("destGroupId", "flashCode");
        ps.addString("skillId", "flashCode");
        ps.add("startX");
        ps.add("startY");
        ps.add("endX");
        ps.add("endY");
        ps.addString("actionList", "flashCode");
        ps.addString("path", "flashCode");
    }

    public byte getGroupId()
    {
        return groupId;
    }

    public void setGroupId(byte groupId)
    {
        this.groupId = groupId;
    }

    public string getDestGroupId()
    {
        return destGroupId;
    }

    public void setDestGroupId(string destGroupId)
    {
        this.destGroupId = destGroupId;
    }

    public string getSkillId()
    {
        return skillId;
    }

    public void setSkillId(string skillId)
    {
        this.skillId = skillId;
    }

    public int getStartX()
    {
        return startX;
    }

    public void setStartX(int startX)
    {
        this.startX = startX;
    }

    public int getStartY()
    {
        return startY;
    }

    public void setStartY(int startY)
    {
        this.startY = startY;
    }

    public int getEndX()
    {
        return endX;
    }

    public void setEndX(int endX)
    {
        this.endX = endX;
    }

    public int getEndY()
    {
        return endY;
    }

    public void setEndY(int endY)
    {
        this.endY = endY;
    }

    public string getActionList()
    {
        return actionList;
    }

    public void setActionList(string actionList)
    {
        this.actionList = actionList;
    }

    public string getPath()
    {
        return path;
    }

    public void setPath(string path)
    {
        this.path = path;
    }

}