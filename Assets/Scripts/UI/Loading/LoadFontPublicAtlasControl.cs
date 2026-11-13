using UnityEngine;
using System.Collections;

public class LoadFontPublicAtlasControl : MonoBehaviour {

    private UILabel ui;
	// Use this for initialization
	void Start () {
        ui = gameObject.GetComponentInChildren<UILabel>();
	}

    public void SetUILabelContent(string content)
    {
        ui.text = content;
    }
}
