using System;
using System.Collections;

public class ChatControl : ControlBase, IChatControl {

    private ChatModel _model;
    private RoleModelManager _roleModelManager;

    public ChatControl() : base()
    {
    }

    public override void PostInit()
    {
        _model = ModelManager.GetModel<ChatModel>();
        _roleModelManager = ModelManager.GetModel < RoleModelManager>();
    }

    /// <summary>
    /// 接收服务器通知消息
    /// </summary>
    /// <param name="message"></param>
    public void OnReceiveChatMsg(MessageBody message)
    {
        ChatResp resp = message as ChatResp;
        if (resp.getResult() != ResultInfo.SUCCESS && resp.getResult() != ResultInfo.SessionError)
        {
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Result.getErrorInfo(resp.getResult()));
            return;
        }
        ChatParam param = new ChatParam();
        param.ChatType = (ChatType)resp.getMsgType();
        param.SendRoleId = resp.getSendRoleId();
        param.SendRoleName = resp.getSendRoleName();
        param.ReceRoleId = resp.getRecRoleId();
        param.ReceRoleName = resp.getRecRoleName();
        param.MsgContent = resp.getMsgContent();
        param.IsGm = resp.getSendRoleId() == 0;
        
        this._model.ServerChatExecute(param);
    }


    /// <summary>
    /// 向聊天框展示装备
    /// </summary>
    /// <param name="equipId">装备ID</param>
    public void AddEquipShowFromPackage(int equipId)
    {
        
    }

    public void SendGMCCChat(string msgContent)
    {
        SendChatToServer(ChatType.GameMaster, msgContent, 0, "");
    }

    /// <summary>
    /// 世界频道聊天
    /// </summary>
    /// <param name="msgContent">聊天内容</param>
    public void SendWorldChat(string msgContent)
    {
        SendChatToServer(ChatType.World, msgContent, 0, "");
    }

     /// <summary>
     /// 公会频道聊天
     /// </summary>
     /// <param name="msgContent"></param>
    public void SendKingdomChat(string msgContent)
    {
        SendChatToServer(ChatType.Kingdom, msgContent, 0, "");
    }

    /// <summary>
    /// 私聊频道聊天
    /// </summary>
    /// <param name="receRoleId">接收者ID</param>
    /// <param name="receRoleName">接收者Name</param>
    /// <param name="msgContent">消息内容</param>
    public void SendPrivatelyChat(int receRoleId, string receRoleName, string msgContent)
    {
        SendChatToServer(ChatType.Privately, msgContent, receRoleId, receRoleName);
    }


    private void SendChatToServer(ChatType msgType, string msgContent, int receRoleId, string receRoleName)
    {
        RoleModel roleModel = _roleModelManager.MainRoleModel;

        ChatInfo chatInfo = new ChatInfo();
        chatInfo.SendRoleId = RoleInfo.roleId;
        chatInfo.SendRoleName = RoleInfo.roleName;
        chatInfo.MsgType = msgType;
        chatInfo.MsgContent = msgContent;
        chatInfo.ReceRoleId = receRoleId;
        chatInfo.ReceRoleName = receRoleName;

        _model.ChatSendToServer(chatInfo);
    }
}
