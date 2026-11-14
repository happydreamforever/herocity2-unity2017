using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;

public class ChatModel : ModelBase {



    public void ChatSendToServer(ChatInfo chatInfo)
    {
        ChatReq req = new ChatReq();
        req.setMsgType((int)chatInfo.MsgType);
        req.setSendRoleId(chatInfo.SendRoleId);
        req.setSendRoleName(chatInfo.SendRoleName);
        req.setRecRoleId(chatInfo.ReceRoleId);
        req.setRecRoleName(chatInfo.ReceRoleName);
        req.setMsgContent(chatInfo.MsgContent);

        Utility.SendNetPacket(MSGID_C2S.C2S_CHAT_MESSAGE_REQ, req);
    }	

    public void ServerChatExecute(ChatParam param)
    {
        ChatType msgType = param.ChatType;
        string message = param.MsgContent;
        switch (msgType)
        {
            case ChatType.System: //系统
                message = StrUtil.FormatStringByIndex(XMLManager.Chat.GetChatFormat("System"), message);
                callUIShowMsg(msgType, message);
                break;

            case ChatType.Privately: //私聊
                message = StrUtil.FormatStringByIndex(XMLManager.Chat.GetChatFormat("Privately"), param.SendRoleName, param.ReceRoleName, message);
                callUIShowMsg(msgType, message);
                break;

            case ChatType.Kingdom: //公会
                message = StrUtil.FormatStringByIndex(XMLManager.Chat.GetChatFormat("Kingdom"), param.SendRoleName, message);
                callUIShowMsg(msgType, message);
                break;

            case ChatType.World:  //世界
                message = StrUtil.FormatStringByIndex(XMLManager.Chat.GetChatFormat("World"), param.SendRoleName, message);
                callUIShowMsg(msgType, message);
                break;

            case ChatType.GameMaster:  //GM(客服)
                if (message.Equals(""))
                    return;
                message = StrUtil.FormatStringByIndex(XMLManager.Chat.GetChatFormat("GameMaster"), message);
                callUIShowMsg(msgType, message);
                break;

            case ChatType.Notice:  //公告
                message = StrUtil.FormatStringByIndex(XMLManager.Chat.GetChatFormat("Notice"), message);
                callUIShowMsg(msgType, message);
                break;

            case ChatType.Bulletin: //事件&通报
                message = StrUtil.TranslateInfomation(param.MsgContent);
                message = StrUtil.FormatStringByIndex(XMLManager.Chat.GetChatFormat("Bulletin"), message);
                callUIShowMsg(msgType, message);
                break;

            case ChatType.FriendActive: //好友提示
                message = StrUtil.FormatStringByIndex(XMLManager.Chat.GetChatFormat("FriendActive"), message);
                callUIShowMsg(msgType, message);
                break;
            case ChatType.GMCCVote:
                if (!Application.loadedLevelName.Equals("4_Loading"))
                    GUIManager.Instance.GetUIView(UIConfig.GMCCPanel).GetComponent<GMCCControl>().StartApprise();
                break;
            case ChatType.GMCCList://获得GMCC聊天类型
                GMCCControl.GMCCList = message;
                break;
            default :
                Debug.LogError("ServerChatExecute failed ! not find msgType" + param.ChatType);
                break;
        }
    }

    private void callUIShowMsg(ChatType channel, string message)
    {
        switch (channel)
        {
            case ChatType.Privately:
                break;
            case ChatType.World:
                if (GUIManager.Instance.GetUIView(UIConfig.ChatPanel) != null)//添加大对话框聊天内容
                    GUIManager.Instance.GetUIView(UIConfig.ChatPanel).GetComponent<ChatUIControl>().ShowMessage(channel, message);
                if (GUIManager.Instance.GetUIView(UIConfig.CityPanel) != null)//添加小对话框的聊天内容
                    GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>().AppendMiniChatMessage(message);
                break;
            case ChatType.Kingdom:
                break;
            case ChatType.GameMaster:
                //if (NGUITools.GetActive(GUIManager.Instance.GetUIView(UIConfig.GuidePanel).transform.FindChild("bg").gameObject))
                if(GuideStatic.IsGuide())
                    return;
                GMCCControl gmcc = GUIManager.Instance.GetUIView(UIConfig.GMCCPanel).GetComponent<GMCCControl>();
                gmcc.ShowSelectPanel(false);
                if(!message.Equals(""))
                    gmcc.AppendChatInfo(message);
                break;
            case ChatType.FriendActive:
                Debug.Log(string.Format("Chat message received. Type: {0}, content: {1}", channel, message));
                break;

            case ChatType.Bulletin:
            case ChatType.Notice:
                BroadcastNotice(message);
                Debug.Log(string.Format("Announcement received. Type: {0}, content: {1}", channel, message));
                break;
            case ChatType.System:
                BroadcastSystemInfo(message);
                Debug.Log(string.Format("System dialog message received. Type: {0}, content: {1}", channel, message));
                break;
            default:
                Debug.Log(string.Format("Unknown message received. Type: {0}, content: {1}", channel, message));
                break;
        }
    }
    
    /// <summary>
    /// 发送系统消息
    /// </summary>
    /// <param Name="content"></param>
    public void BroadcastSystemInfo(string content)
    {
        //GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
        GameObject guiView = GUIManager.Instance.GetUIView(UIConfig.RegisterPanel);
        if (guiView != null)
        {
            RegisterControl control = guiView.GetComponent<RegisterControl>();
            if (control != null)
            {
                control.SetRegisterDate(content);
                return;
            }
            Debug.LogError("Call BroadcastSystemInfo  method failed, RegisterControl component not find!");
        }
        Debug.LogError("Call BroadcastSystemInfo  method failed, UIConfig.RegisterPanel not find!");


        
    }

    /// <summary>
    /// 发送公告消息
    /// </summary>
    /// <param Name="content"></param>
    public void BroadcastNotice(string content)
    {
        GameObject guiView = GUIManager.Instance.GetUIView(UIConfig.NotificationPlanel);
        if (guiView != null)
        {
            NotificationCanvas_Control control = guiView.GetComponent<NotificationCanvas_Control>();
            if (control != null)
            {
                control.setGMMsg(content);
                return;
            }
            else
            {
                Debug.LogError("Call BroadcastNotice  method failed, NotificationCanvas_Control component not find!");
            }
        }
        Debug.LogError("Call BroadcastSystemInfo  method failed, UIConfig.NotificationPlanel not find!");
    }
}






public enum ChatType : int
{
    /// <summary>
    /// 系统消息
    /// </summary>
    System = 0,
    /// <summary>
    /// 私聊消息
    /// </summary>
    Privately = 1,
    /// <summary>
    /// 公会消息
    /// </summary>
    Kingdom = 2,
    /// <summary>
    /// 世界消息
    /// </summary>
    World = 3,
    /// <summary>
    /// GM消息(客服)
    /// </summary>
    GameMaster = 4,
    /// <summary>
    /// 滚动公告
    /// </summary>
    Notice = 5,
    /// <summary>
    /// 通报
    /// </summary>
    Bulletin = 6,
    /// <summary>
    /// 好友提醒
    /// </summary>
    FriendActive = 7,
    /// <summary>
    /// 评价GM
    /// </summary>
    GMCCVote = 41,
    /// <summary>
    /// GMCC列表
    /// </summary>
    GMCCList = 45
}

public class ChatInfo
{
    private ChatType msgType;
    private int sendRoleId;
    private string sendRoleName;
    private int _receRoleId;
    private string _receRoleName;
    private string _msgContent;

    public ChatType MsgType
    {
        get { return msgType; }
        set { msgType = value; }
    }


    public int SendRoleId
    {
        get { return sendRoleId; }
        set { sendRoleId = value; }
    }


    public string SendRoleName
    {
        get { return sendRoleName; }
        set { sendRoleName = value; }
    }

    public int ReceRoleId
    {
        get { return _receRoleId; }
        set { _receRoleId = value; }
    }

    public string ReceRoleName
    {
        get { return _receRoleName; }
        set { _receRoleName = value; }
    }

    public string MsgContent
    {
        get { return _msgContent; }
        set { _msgContent = value; }
    }
}

public class ChatParam : EventManager.EventParamInterface
{
    private ChatType _chatType;
    private int _sendRoleId;
    private string _sendRoleName;
    private int _receRoleId;
    private string _receRoleName;
    private string _msgContent;
    private bool _isGm;


    public ChatType ChatType
    {
        get { return _chatType; }
        set { _chatType = value; }
    }

    public int SendRoleId
    {
        get { return _sendRoleId; }
        set { _sendRoleId = value; }
    }

    public string SendRoleName
    {
        get { return _sendRoleName; }
        set { _sendRoleName = value; }
    }

    public int ReceRoleId
    {
        get { return _receRoleId; }
        set { _receRoleId = value; }
    }

    public string ReceRoleName
    {
        get { return _receRoleName; }
        set { _receRoleName = value; }
    }

    public string MsgContent
    {
        get { return _msgContent; }
        set { _msgContent = value; }
    }

    public bool IsGm
    {
        get { return _isGm; }
        set { _isGm = value; }
    }
}
