using System;
using UnityEngine;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class ChatTools{
    public static string REG_STR_HEAD = @"<Link>|<Pic>";
    public static string REG_STR_END = @"</Link>|</Pic>";
    /// <summary>
    /// 解析字符串
    /// </summary>
    /// <param name="labelText">格式为XXX<Link>xxx;type;id</Link>xxx<Pic>xxxx</Pic></param>
    /// <returns></returns>
    public static List<ChatItemInfo> ParseText(string labelText)
    {
        List<ChatItemInfo> list = new List<ChatItemInfo>();
        string labelTemp = labelText;
        Regex reg = new Regex(REG_STR_HEAD);
        string[] str = reg.Split(labelText);

        foreach (string s in str)
        {
            Regex regEnd = new Regex(REG_STR_END);
            Match match = regEnd.Match(s);

            ChatItemInfo labelItem = new ChatItemInfo();
            labelItem.Type = "label";
            if (match.Length > 0)
            {
                int idx = s.IndexOf(match.Value);
                switch (match.Value)
                {
                    case "</Link>":
                        labelItem.Type = "link";
                        string tmp = s.Substring(0, idx);
                        string[] tmpStr = tmp.Split(';');
                        if (tmpStr.Length > 2)
                        {
                            labelItem.Content = tmpStr[0];
                            labelItem.LinkType = tmpStr[1];
                            labelItem.LinkContent = tmpStr[2];
                        }
                        break;
                    case "</Pic>":
                        labelItem.Type = "pic";
                        labelItem.Content = s.Substring(0, idx);
                        break;
                    default:
                        break;
                }
                if (labelItem.Content.Length > 0)
                {
                    list.Add(labelItem);
                }
                if (idx + match.Length <= s.Length)
                {
                    ChatItemInfo labelItemEnd = new ChatItemInfo();
                    labelItemEnd.Type = "label";
                    labelItemEnd.Content = s.Substring(idx + match.Length);
                    if (labelItemEnd.Content.Length > 0)
                    {
                        list.Add(labelItemEnd);
                    }
                }
            }
            else
            {
                labelItem.Content = s;
                if (labelItem.Content.Length > 0)
                {
                    list.Add(labelItem);
                }
            }
        }
        return list;
    }


    public static List<ColorMark> ParseStringColor(ref string str)
    {
        if(str.Equals(""))
            return null;
        List<ColorMark> list = new List<ColorMark>();
        //string[] s = Regex.Split(str, Global.RegExp_StringColorMark);
        MatchCollection matches = Regex.Matches(str, Global.RegExp_StringColorMark);
        foreach (Match match in matches)
        {
            //list.Add(match);
            string s = match.ToString();
            string content = s.Substring(8, s.Length - 11);
            string color = s.Substring(0, 8);
            ColorMark mark = new ColorMark();
            mark.Color = color;
            mark.Index = match.Index;
            mark.Content = content;
            list.Add(mark);
            str = str.Replace(s, content);
        }
        return list;
    }
}

public class ColorMark
{
    private int index;
    public int Index
    {
        get { return index; }
        set { index = value; }
    }

    private string color;
    public string Color
    {
        get { return color; }
        set { color = value; }
    }

    private string content;
    public string Content
    {
        get { return content; }
        set { content = value; }
    }
}
