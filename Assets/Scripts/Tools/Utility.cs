using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net;

public class Utility {

    private static int _default_layer_mask = 0;
    public static List<Color> HairColorList = new List<Color> { 
            new Color(1f, 1f, 1f, 1f), 
            new Color(0.8509804f, 0.5960785f, 0.2470588f, 1f), 
            new Color(0.5058824f, 0.2039216f, 0.06666667f, 1f), 
            new Color(0.3607843f, 0.2196078f, 0.3411765f, 1f), 
            new Color(0.3372549f, 0.3607843f, 0.5686275f, 1f), 
            new Color(0.3058824f, 0.3098039f, 0.1803922f, 1f), 
            new Color(0.2f, 0.282353f, 0.3372549f, 1f), 
            new Color(0.2862745f, 0.01960784f, 0.01960784f, 1f), 
            new Color(0.254902f, 0.1294118f, 0.1058824f, 1f), 
            new Color(0.1843137f, 0.1843137f, 0.1843137f, 1f)
        };

    public static int LightLevel = SceneBuilder.LightLevel;
    public static float SelfEmisionNum = 1.4f;
    public static float SelfEmisionNumHighQuality = 1.2f;
    private static RoleModel _main_role_model;
    public static readonly WaitForSeconds timeWaitForDownload = new WaitForSeconds(0.02f);


    public static void AddException(string str)
    {
        Debugging.LogError(str);
    }
    public static int GetCharacterId()
    {
        return ModelManager.GetModel<RoleModelManager>().MainRoleId;
    }

    public static UICamera m_UICamera;
    public static UICamera GetUIMainCamera()
    {
        if (m_UICamera != null)
            return m_UICamera;
        m_UICamera = GameObject.Find("UI/UICamera").GetComponent<UICamera>();
        return m_UICamera;
    }

    public static TBPan GetMainCamera()
    {
        if (Camera.main == null)
        {
            return null;
        }
        return Camera.main.gameObject.GetComponent<TBPan>();
    }

    public static int GetMainRoleID()
    {
        return ((RoleModelManager)ModelManager.GetModel("RoleModelManager")).MainRoleId;
    }

    public static RoleModel GetMainRoleModel()
    {
        if (_main_role_model == null)
        {
            _main_role_model = ((RoleModelManager)ModelManager.GetModel("RoleModelManager")).MainRoleModel;
        }
        return _main_role_model;
    }

    public static void SendNetPacket(MSGID_C2S msgType, MessageBody messageBody)
    {
        ModelManager.GetModel<Model>().SendNetPacket((int)msgType, messageBody);
    }

    public static float GetHeight(int layerMask, Vector2 position)
    {
        return GetHeight(layerMask, position.x, position.y);
    }

    public static float GetHeight(int layerMask, float x, float y)
    {
        RaycastHit hit;
        if (layerMask < 0)
        {
            if (_default_layer_mask == 0)
            {
                _default_layer_mask = ((((((int)1) << LayerMask.NameToLayer("Terrain")) | (((int)1) << LayerMask.NameToLayer("Building_Normal"))) | (((int)1) << LayerMask.NameToLayer("Moutain"))) | (((int)1) << LayerMask.NameToLayer("Small_Normal"))) | (((int)1) << LayerMask.NameToLayer("TmpEmptyObj"));
            }
            layerMask = _default_layer_mask;
        }
        if (Physics.Linecast(new Vector3(x, 1000f, y), new Vector3(x, -1000f, y), out hit, layerMask))
        {
            return hit.point.y;
        }
        return 0f;
    }

    public static void CreatRagDoll(GameObject gameObj)
    {
        foreach (Collider collider in gameObj.GetComponentsInChildren<Collider>())
        {
            if (collider.gameObject != gameObj)
            {
                collider.isTrigger = true;
            }
        }
        foreach (Rigidbody rigidbody in gameObj.GetComponentsInChildren<Rigidbody>())
        {
            if (rigidbody.gameObject != gameObj)
            {
                rigidbody.isKinematic = true;
                rigidbody.useGravity = false;
            }
        }
    }

    public static string UnGzipString(byte[] compbytes)
    {
        byte[] bytes = UnGzipByte(compbytes);
        return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
    }

    public static byte[] UnGzipByte(byte[] compbytes)
    {
        //using (Stream stream = new GZipInputStream(new MemoryStream(compbytes)))
        //{
        //    using (MemoryStream stream2 = new MemoryStream())
        //    {
        //        byte[] buffer = new byte[compbytes.Length * 20];
        //        StreamUtils.Copy(stream, stream2, buffer);
        //        return stream2.ToArray();
        //    }
        //}
        return null;
    }

    public static string GetPlayerPrefs(string key)
    {
        return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : "";
    }
    public static void SetPlayerPrefs(string key, string value)
    {
        PlayerPrefs.SetString(key, value);
    }
    public static void DeletePrefs(string key)
    {
        PlayerPrefs.DeleteKey(key);
    }

    public static string GetIPAddress()
    {
        // UnityEngine.Network was removed; resolve the local IPv4 address instead
        try
        {
            foreach (IPAddress ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
        }
        catch
        {
        }
        return "127.0.0.1";
    }

    /// <summary>
    /// 获取客户调类型
    /// </summary>
    /// <returns>0-未知 1-IOS 2-ANDROID 3-PC</returns>
    public static int GetClientType()
    {
        int clientType;
        switch (Application.platform)
        {
            case RuntimePlatform.IPhonePlayer:
                clientType = 1;
                break;

            case RuntimePlatform.Android:
                clientType = 2;
                break;

            case RuntimePlatform.WindowsEditor:
            case RuntimePlatform.OSXEditor:
                clientType = 3;
                break;

            default:
                clientType = 0;
                break;
        }
        return clientType;
    }
}
