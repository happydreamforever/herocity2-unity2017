using UnityEngine;
using System.Collections;

public class CurosrIconControl : MonoBehaviour {
	// Use this for initialization
    private GameObject prefabGameObject;
    private string curosrIconType = "";
    public string CurosrIconType
    {
        get
        {
            return curosrIconType;
        }
        set
        {
            curosrIconType = value;
        }
    }
    private GameObject child;
    private Camera guiCamera;
    private float myPositionZ = -14f;
	// Update is called once per frame
	void Update () {
        //CameraTools.GameObjectFollowMouse(transform);

        if (guiCamera != null && prefabGameObject != null)
        {
            Vector3 pos = Input.mousePosition;
            pos.x = Mathf.Clamp01(pos.x / Screen.width);
            pos.y = Mathf.Clamp01(pos.y / Screen.height);
            transform.position = guiCamera.ViewportToWorldPoint(pos);

            if (guiCamera.orthographic)
            {
                //transform.localPosition = NGUIMath.ApplyHalfPixelOffset(transform.localPosition, transform.localScale);
            }
            //GUIManager.Instance.SwapView(UIConfig.CurosrIconPanel);
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, myPositionZ);
            //transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, GUIManager.Instance.MCurrentLay - GUIManager.UIPanelDepth * 2f);
        }
        else
        {

        }
	}
    void Start()
    {
        if (guiCamera == null)
        {
               guiCamera = GameObject.Find("UITips/UICamera").gameObject.GetComponent<Camera>();
        }
        //myPositionZ = transform.localPosition.z;
    }
    void OnDisable()
    {
        prefabGameObject = null;
    }
    void OnEnable()
    {
        //myPositionZ = transform.localPosition.z;
        prefabGameObject = null;
    }
    public void HideDragGameObject()
    {
        if (child != null)
            child.SetActive(false);
    }
    //设置gameobject
    public GameObject SetGameObject(GameObject go)
    {
        //GUIManager.Instance.SwapView(UIConfig.CurosrIconPanel);
        //myPositionZ = transform.localPosition.z;
        //if (GUIManager.Instance.GetUIView(UIConfig.GuidePanel) != null && Mathf.RoundToInt(GUIManager.Instance.GetUIView(UIConfig.GuidePanel).transform.localPosition.z) != 0)//新手引导，需要重新定位ICON的位置
            //myPositionZ = GUIManager.Instance.GetUIView(UIConfig.GuidePanel).transform.localPosition.z - 2f;
        if (prefabGameObject != null && prefabGameObject == go)
        {

        }
        else
        {
            if (child != null)
            {
                Destroy(child);
            }
            child = NGUITools.AddChild(gameObject, go);
            BoxCollider box = child.GetComponent<BoxCollider>();
            if (box != null)
            {
                box.enabled = false;
            }

            Collider collider = child.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }
            float temp = child.transform.localScale.x;
            //child.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            //TweenScale tween = TweenScale.Begin(child, 0.1f, new Vector3(temp + addTemp, temp + addTemp, temp + addTemp));
            //tween.onFinished = delegate
            //{

            //};
            StartCoroutine(TweenScaleFunction(child, temp * 1.5f, false, temp));
            prefabGameObject = go;
        }
        //transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, GUIManager.Instance.MCurrentLay - GUIManager.UIPanelDepth);
        //transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, GUIManager.Instance.MCurrentLay - GUIManager.UIPanelDepth);
        return child;
    }

    private IEnumerator TweenScaleFunction(GameObject go, float temp, bool isReturn, float oldScale)
    {
        if (temp >= oldScale)
        {
            Vector3 tempVec = new Vector3();
            if (isReturn)
            {
                tempVec = new Vector3(oldScale, oldScale, oldScale);
            }
            else
            {
                tempVec = new Vector3(temp, temp, temp);
            }
            TweenScale tween = TweenScale.Begin(child, 0.05f, tempVec);
            tween.onFinished = delegate
            {
                temp -= .1f;
                StartCoroutine(TweenScaleFunction(child, temp, !isReturn, oldScale));
            }; 
        }
        yield return 0;
    }
}
