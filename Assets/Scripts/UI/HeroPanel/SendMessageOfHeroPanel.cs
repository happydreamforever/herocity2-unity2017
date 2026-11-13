using UnityEngine;
using System.Collections;

public class SendMessageOfHeroPanel : MonoBehaviour
{
    static private SendMessageOfHeroPanel mInstance;
    static public SendMessageOfHeroPanel Instance
    {
        set
        {
            mInstance = value;
        }
        get
        {
            return mInstance;
        }
    }
    // Use this for initialization
    void Awake()
    {
        mInstance = this;
    }

    void Start()
    {

    }

    public void SendGetHeroReq(int heroId)
    {
        //GetHeroAttrReq req = new GetHeroAttrReq();
        //req.setHeroId(210001);
        //Utility.SendNetPacket(MSGID_C2S.C2S_HEROPANEL_GETHEROINFO_REQ, req);
        //Debug.Log("jfjjafjfjffjf");
    }
}
