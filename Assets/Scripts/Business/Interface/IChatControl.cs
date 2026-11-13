using System;
using System.Collections;

public interface IChatControl
{
    void AddEquipShowFromPackage(int equipId);
    void SendWorldChat(string msgContent);
    void SendKingdomChat(string msgContent);
    void SendPrivatelyChat(int receRoleId, string receRoleName, string msgContent);
}
