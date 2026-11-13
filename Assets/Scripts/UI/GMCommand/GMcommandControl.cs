using UnityEngine;
using System.Collections;

public class GMcommandControl : MonoBehaviour {
    private UILabel input;
    private GameObject send;
	// Use this for initialization
	void Start () {
        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, -100f);
        input = transform.Find("Input").GetComponentInChildren<UILabel>();
        send = transform.Find("Send").gameObject;
        UIEventListener.Get(send).onClick += OnSendCommand;
	}

    private void OnSendCommand(GameObject go)
    {
        if (!input.text.Equals(""))
        {
            GMCmdReq req = new GMCmdReq();
            req.setCmd(input.text);
            Utility.SendNetPacket(MSGID_C2S.C2S_GMCOMMAND_REQ, req);
            GUIManager.Instance.RemoveUIView(UIConfig.GMCommondPanel);    
        }
    }
}
