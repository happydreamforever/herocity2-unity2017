
using System.Collections.Generic;
public class MissionMapXMLInfo {

    private int no = -1;
    private string name;
    private int areaMapsNo;
    private int previous;
    private int next;
    private int hardModelNo;
    private int x;
    private int y;
    private string mapData;
    private string missionLv; //关卡图片
    private string mapText;

    public string MapText
    {
        get { return mapText; }
        set { mapText = value; }
    }
    /// <summary>
    /// 进阶（困难）模式地图id
    /// </summary>
    public int HardModelNo
    {
        get { return hardModelNo; }
        set { hardModelNo = value; }
    }

    /// <summary>
    /// 关卡级别 1-普通关卡  2-精英关卡
    /// </summary>
    public string MissionLv
    {
        get { return missionLv; }
        set { missionLv = value; }
    }
    private List<DropItemEntity> fixedList = new List<DropItemEntity>();

    /// <summary>
    /// 掉落
    /// </summary>
    public List<DropItemEntity> FixedList
    {
        get { return fixedList; }
        set { fixedList = value; }
    }

    private List<DropItemEntity> fixedListHard = new List<DropItemEntity>();
    /// <summary>
    /// 掉落（困难模式）
    /// </summary>
    public List<DropItemEntity> FixedListHard
    {
        get { return fixedListHard; }
        set { fixedListHard = value; }
    }

    /// <summary>
    /// 编号
    /// </summary>
    public int No
    {
        get { return no; }
        set { no = value; }
    }
    /// <summary>
    /// 关卡名称
    /// </summary>
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    /// <summary>
    /// 关卡区域Id . 所属小区域地图，关联地图区域表，AreaMaps.xml
    /// </summary>
    public int AreaMapsNo
    {
        get { return areaMapsNo; }
        set { areaMapsNo = value; }
    }
    /// <summary>
    /// 上一个关卡
    /// </summary>
    public int Previous
    {
        get { return previous; }
        set { previous = value; }
    }
    /// <summary>
    /// 下一个关卡
    /// </summary>
    public int Next
    {
        get { return next; }
        set { next = value; }
    }
    /// <summary>
    /// 关卡坐标x
    /// </summary>
    public int X
    {
        get { return x; }
        set { x = value; }
    }
    /// <summary>
    /// 关卡坐标Y
    /// </summary>
    public int Y
    {
        get { return y; }
        set { y = value; }
    }
    /// <summary>
    /// 关卡地图资源名称
    /// </summary>
    public string MapData
    {
        get { return mapData; }
        set { mapData = value; }
    }

    private int goldCostNormal;

    public int GoldCostNormal
    {
        get { return goldCostNormal; }
        set { goldCostNormal = value; }
    }
    private int goldCostHard;

    public int GoldCostHard
    {
        get { return goldCostHard; }
        set { goldCostHard = value; }
    }
    private int woodCostNormal;

    public int WoodCostNormal
    {
        get { return woodCostNormal; }
        set { woodCostNormal = value; }
    }
    private int woodCostHard;

    public int WoodCostHard
    {
        get { return woodCostHard; }
        set { woodCostHard = value; }
    }
    private int rockCostNormal;

    public int RockCostNormal
    {
        get { return rockCostNormal; }
        set { rockCostNormal = value; }
    }
    private int rockCostHard;

    public int RockCostHard
    {
        get { return rockCostHard; }
        set { rockCostHard = value; }
    }
    private int crystalCostNormal;

    public int CrystalCostNormal
    {
        get { return crystalCostNormal; }
        set { crystalCostNormal = value; }
    }
    private int crystalCostHard;

    public int CrystalCostHard
    {
        get { return crystalCostHard; }
        set { crystalCostHard = value; }
    }
}
