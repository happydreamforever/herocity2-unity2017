using System;
using System.Collections;

public class EventPointXMLInfo {

    private int no;

    public int No
    {
        get { return no; }
        set { no = value; }
    }
    private string name;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    private int coordinateX;
    /// <summary>
    /// 坐标X
    /// </summary>
    public int CoordinateX
    {
        get { return coordinateX; }
        set { coordinateX = value; }
    }
    private int coordinateY;
    /// <summary>
    /// 坐标Y
    /// </summary>
    public int CoordinateY
    {
        get { return coordinateY; }
        set { coordinateY = value; }
    }
    private string tips;
    /// <summary>
    /// 提示
    /// </summary>
    public string Tips
    {
        get { return tips; }
        set { tips = value; }
    }
    private string image;
    /// <summary>
    /// 怪物资源
    /// </summary>
    public string Image
    {
        get { return image; }
        set { image = value; }
    }
    private int eventId;
    /// <summary>
    /// 触发事件ID
    /// </summary>
    public int EventId
    {
        get { return eventId; }
        set { eventId = value; }
    }

    private int missionId;

    /// <summary>
    /// 所属关卡，关联关卡地图表MissionMap.xml
    /// </summary>
    public int MissionId
    {
        get { return missionId; }
        set { missionId = value; }
    }

    private int eventType;
    /// <summary>
    /// (事件类型)  作者:1:战斗-Fightinfo.xml2.传送门-Transmit.xml3.宝箱-Drop.xml
    /// </summary>
    public int EventType
    {
        get { return eventType; }
        set { eventType = value; }
    }

    private int eventDate;
    /// <summary>
    /// 触发数据,根据eventType决定取哪张xml数据
    /// </summary>
    public int EventDate
    {
        get { return eventDate; }
        set { eventDate = value; }
    }

    private int nextEventType;

    public int NextEventType
    {
        get { return nextEventType; }
        set { nextEventType = value; }
    }

    private int nextEventDataNo;

    public int NextEventDataNo
    {
        get { return nextEventDataNo; }
        set { nextEventDataNo = value; }
    }

}
