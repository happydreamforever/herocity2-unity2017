using UnityEngine;
using System.Collections;

public class ArmyItemCursorIconControl : MonoBehaviour
{
    public enum ArmyItemCursorType
    {
        FightArmy,
        Recruit,
        Other
    }
    public static ArmyItemCursorType type;
    private Camera guiCamera;
    private GameObject child;
	// Use this for initialization
	void Start () {
        if (guiCamera == null)
        {
            guiCamera = GameObject.Find("UI/UICamera").gameObject.GetComponent<Camera>();
        }
	}
	
	// Update is called once per frame
	void Update () {
        if (guiCamera != null)
        {
            Vector3 pos = Input.mousePosition;
            pos.x = Mathf.Clamp01(pos.x / Screen.width);
            pos.y = Mathf.Clamp01(pos.y / Screen.height);
            transform.position = guiCamera.ViewportToWorldPoint(pos);

            if (guiCamera.orthographic)
            {
                //transform.localPosition = NGUIMath.ApplyHalfPixelOffset(transform.localPosition, transform.localScale);
            }
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, -20f);
        }
        else
        { 
            
        }
	}

    public void Set(GameObject go)
    {
        if (child != null)
        {
            Destroy(child);
        }
        if (go != null)
        {
            child = NGUITools.AddChild(gameObject, go);
            if (child.GetComponent<BoxCollider>() == null)
                return;
            child.GetComponent<BoxCollider>().enabled = false;
        } 
    }
}
