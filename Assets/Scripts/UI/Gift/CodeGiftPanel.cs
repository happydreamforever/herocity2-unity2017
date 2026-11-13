using UnityEngine;
using System.Collections;

public class CodeGiftPanel : MonoBehaviour {
    private UIInput input;
	// Use this for initialization
	void Start () {
        input = transform.Find("Input").GetComponent<UIInput>();
        UIEventListener.Get(transform.Find("GetBtn").gameObject).onClick = (go) =>
        {
            if (!string.IsNullOrEmpty(input.text))
            {
                ActiveCodeReq request = new ActiveCodeReq();
                request.setActiveCode(input.text);
                Utility.SendNetPacket(MSGID_C2S.C2S_CODE_GIFT_REQ, request);
            }
        };
	}
}
