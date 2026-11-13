using UnityEngine;
using System.Collections;

public class RoleBackpackReq : MonoBehaviour {

    //// Use this for initialization
    //void Start () {
	
    //}

    void OnClick()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null);
        Debug.Log("Start RoleBackpack Request!");
    }

    //// Update is called once per frame
    //void Update () {
	
    //}
}
