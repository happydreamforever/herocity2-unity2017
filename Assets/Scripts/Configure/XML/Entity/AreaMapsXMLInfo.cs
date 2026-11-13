
public class AreaMapsXMLInfo
{

    private int no;
    private string name;
    private string areaText;
    private int previous;
    private int next;
    private string image;
    private int placeAreaNo;

    /// <summary>
    /// 编号
    /// </summary>
    public int No
    {
        get { return no; }
        set { no = value; }
    }
    /// <summary>
    /// 区域名称
    /// </summary>
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    /// <summary>
    /// 区域描述
    /// </summary>
    public string AreaText
    {
        get { return areaText; }
        set { areaText = value; }
    }
    /// <summary>
    /// 上一个区域
    /// </summary>
    public int Previous
    {
        get { return previous; }
        set { previous = value; }
    }
    /// <summary>
    /// 下一个区域
    /// </summary>
    public int Next
    {
        get { return next; }
        set { next = value; }
    }
    /// <summary>
    /// 图片名称
    /// </summary>
    public string Image
    {
        get { return image; }
        set { image = value; }
    }
    /// <summary>
    /// 所属大陆 .  所属的大陆区域块，外键 关联大陆大陆区域表PlaceArea.xml
    /// </summary>
    public int PlaceAreaNo
    {
        get { return placeAreaNo; }
        set { placeAreaNo = value; }
    }

}
