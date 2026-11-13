using UnityEngine;
using System;
using System.Collections;
using System.Text;
using System.IO;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Reflection;

public class SocketReceiveHandle
{

    public SocketReceiveHandle()
    {

    }

    public static NetPack HandelMessage(byte[] data, MessageCode messageCode)
    {
        if (data.Length == 0)
        {
            return null;
        }

        if (GlobalConfig.MESSAGE_ENCRYPT_OPEN)
        {
            //消息解密
            data = BaseMessageHandle.getDecodeMessage(GlobalConfig.MESSAGE_ENCRYPT_KEY, data);
            if (data.Length == 0)
            {
                Debugging.LogError("HandleMessage DecodeMessage Filed!");
                return null;
            }
        }

        NetPack netPack = new NetPack();
        Stream stream = new MemoryStream();
        stream.Write(data, 0, data.Length);
        stream.Position = 0;

        GameMessageHead gameMessageHead = new GameMessageHead();
        messageCode.getMessageHead(ServiceInfo.game_server_name, stream, gameMessageHead);
        
        int protocolId = gameMessageHead.getMsgType();
        netPack.opcode = protocolId;

        Debugging.LogWaring("Receive Server Message, MsgId = 0x" + Convert.ToString(protocolId, 16).ToUpper() + "|" + gameMessageHead.getUserID2());

        if (protocolId == (int)MSGID_S2C.S2C_USER_LOGIN_RESP) //登录
        {
            ServiceInfo.game_server_sequence = gameMessageHead.getUserID2();
        }

        if (data.Length == stream.Position) // no messageBody
        {
            return netPack;
        }

        MessageBody messageBody = ClassMapping.buildBody("" + protocolId);
        if (messageBody == null)
        {
            Debugging.LogError("ClassMapping buildBody not found,protocolId=:0x" + Convert.ToString(protocolId, 16));
            return null;
        }
        //转换
        messageCode.getMessageBody(stream, "" + protocolId, messageBody);
        stream.Close();
        netPack.messageBody = messageBody;
        return netPack;
    }
}
