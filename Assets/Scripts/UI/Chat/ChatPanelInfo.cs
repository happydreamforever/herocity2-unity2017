using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ChatPanelInfo {
    /// <summary>
    /// 公共聊天信息
    /// </summary>
    public static List<ChatContentInfo> publicChatInfo;
    /// <summary>
    /// 添加一条公共聊天信息
    /// </summary>
    /// <param name="info"></param>
    public static void AddPublicChatInfo(ChatContentInfo info)
    {
        if (publicChatInfo == null)
            publicChatInfo = new List<ChatContentInfo>();
        publicChatInfo.Add(info);
    }
}
