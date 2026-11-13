using UnityEngine;
using System.Collections;

public class ChatContentInfo{
    /// <summary>
    /// 0--综合聊天
    /// 1--工会聊天
    /// 2--私人聊天
    /// </summary>
    private string type;
    private string content;
    private int index;
    public int Index
    {
        get { return index; }
        set { index = value; }
    }
    public string Type
    {
        get { return type; }
        set { type = value; }
    }
    public string Content
    {
        get { return content; }
        set { content = value; }
    }
}
