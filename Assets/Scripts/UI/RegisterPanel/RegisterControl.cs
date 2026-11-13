using UnityEngine;
using System.Collections;

public class RegisterControl : MonoBehaviour {

	// Use this for initialization
    private GameObject uiLabel;
    private GameObject uiAnchor;
    private float speed;
	void Awake () {
        speed = 1.5f;
        uiAnchor = transform.Find("registerAnchor").gameObject;
        uiAnchor.GetComponent<UIAnchor>().uiCamera = GameObject.Find("UITips/UICamera").GetComponent<Camera>();
        uiLabel = transform.Find("registerAnchor/Label").gameObject;
	}

    public void SetSpeed(float sp)
    {
        speed = sp;
    }

    public void SetRegisterDate(string content)
    {
        GameObject child = NGUITools.AddChild(uiAnchor, uiLabel);
        child.transform.localPosition = new Vector3(0f, -104f, 0f);
        child.SetActive(true);
        UILabel ui = child.GetComponentInChildren<UILabel>();
        ui.text = content;
        child.transform.Find("Sprite").localScale = new Vector3(ui.relativeSize.x * 24f + 20f, ui.relativeSize.y * 24f + 20f, 0f);
        float z = GUIManager.Instance.MCurrentLay - GUIManager.UIPanelDepth;
        uiAnchor.transform.localPosition = new Vector3(uiAnchor.transform.localPosition.x, uiAnchor.transform.localPosition.y, z); //设定至最上层
        TweenPosition.Begin(child, speed, new Vector3(0f, 5f, 0f));
        TweenAlpha.Begin(child, speed, 0f);
        Destroy(child, 1f);
    }
}
