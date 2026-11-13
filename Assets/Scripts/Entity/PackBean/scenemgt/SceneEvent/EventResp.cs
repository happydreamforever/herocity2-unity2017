using System.Collections;
using System.Collections.Generic;
public class EventResp : MessageBody
{
    private int eventPointId;
    private int eventType; // 时间类型 1-战斗 2-传送 3-宝箱;
    private string items; // id:num;id:num;
    private string coordinate; // x,y;
    private int toMissionId; // 去往哪一个PVE地图;
    private int buildingState; //建筑物状态 1-已占领 2-已领兵
    private int count;
    private ArrayList list; //配置部队信息;
    private byte pveTalk;//剧情对话
    private byte fastFight;//是否可以快速结束战斗

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("eventPointId");
        ps.add("eventType");
        ps.addString("items", "flashCode");
        ps.addString("coordinate", "flashCode");
        ps.add("toMissionId");
        ps.add("buildingState");
        ps.add("count");
        ps.addObjectArray("list", "AssignArmyInfo", "count");
        ps.add("pveTalk");
        ps.add("fastFight");
    }

    public byte getFastFight()
    {
        return fastFight;
    }

    public void setFastFight(byte fastFight)
    {
        this.fastFight = fastFight;
    }

    public int getEventPointId()
    {
        return eventPointId;
    }

    public void setEventPointId(int eventPointId)
    {
        this.eventPointId = eventPointId;
    }

    public int getEventType()
    {
        return eventType;
    }

    public void setEventType(int eventType)
    {
        this.eventType = eventType;
    }

    public string getItems()
    {
        return items;
    }

    public void setItems(string items)
    {
        this.items = items;
    }

    public string getCoordinate()
    {
        return coordinate;
    }

    public void setCoordinate(string coordinate)
    {
        this.coordinate = coordinate;
    }

    public int getToMissionId()
    {
        return toMissionId;
    }

    public void setToMissionId(int toMissionId)
    {
        this.toMissionId = toMissionId;
    }

    public int getBuildingState()
    {
        return buildingState;
    }

    public void setBuildingState(int buildingState)
    {
        this.buildingState = buildingState;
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

    public byte getPveTalk()
    {
        return pveTalk;
    }

    public void setPveTalk(byte pveTalk)
    {
        this.pveTalk = pveTalk;
    }
}