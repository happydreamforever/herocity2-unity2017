using UnityEngine;
using System.Collections;

/// <summary>
/// 消息事件xml对象
/// anthor: tianyt
/// </summary>
public class InformationXMLInfo {

    private int no;
    private string name;
    private string format;
    private string translate;

    public int No
    {
        get { return no; }
        set { no = value; }
    }
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public string Format
    {
        get { return format; }
        set { format = value; }
    }
    public string Translate
    {
        get { return translate; }
        set { translate = value; }
    }
}
