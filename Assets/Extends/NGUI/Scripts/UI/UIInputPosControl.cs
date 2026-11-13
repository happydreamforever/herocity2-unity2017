using UnityEngine;

public class UIInputPosControl : MonoBehaviour {
    public UILabel uilabel;
    private UIInput uiInput;
    public GameObject bg;
    private GameObject uiLabelGameObject;
    private Vector3 labelPos;
    public float errorGap = 20;
    private float singleWidht = 10;
	// Use this for initialization
	void Awake () {
        uiLabelGameObject = uilabel.gameObject;
        labelPos = uiLabelGameObject.transform.localPosition;
	}

    private void OnInputChanged()
    {
        if (uilabel.relativeSize.x * uiLabelGameObject.transform.localScale.x > bg.transform.localScale.x - errorGap)
        {
            float tmp = (uilabel.relativeSize.x * uiLabelGameObject.transform.localScale.x) - bg.transform.localScale.x;
            Vector3 v = uiLabelGameObject.transform.localPosition;
            uiLabelGameObject.transform.localPosition = new Vector3(labelPos.x - tmp - errorGap - 10, v.y, v.z);
        }
        //Debug.Log("xxxx" + uilabel.text);
    }
    void Ondestroy()
    {
        
    }
}
