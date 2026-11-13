using UnityEngine;
using System.Collections;
/// <summary>
/// 解析过后的聊天信息
/// </summary>
public class ChatItemInfo{
    /// <summary>
    /// label
    /// link
    /// pic
    /// </summary>
    private string type;
    public string Type
    {
        get { return type; }
        set { type = value; }
    }
    /// <summary>
    /// 内容
    /// </summary>
    private string content;
    public string Content
    {
        get { return content; }
        set { content = value; }
    }
    /// <summary>
    /// 链接类型
    /// </summary>
    private string linkType;
    public string LinkType
    {
        get { return linkType; }
        set { linkType = value; }
    }
    /// <summary>
    /// 连接内容
    /// </summary>
    private string linkContent;
    public string LinkContent
    {
        get { return linkContent; }
        set { linkContent = value; }
    }
}
