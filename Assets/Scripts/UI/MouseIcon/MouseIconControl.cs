using UnityEngine;
using System.Collections;

public class MouseIconControl : MonoBehaviour, EventManager.EventProcessInterface
{
    private GameObject prefab;

    enum MouseType
    { 
        mouseDown,
        mouseUp, 
        mouseMove
    }

    private MouseType curMouseType;
	// Use this for initialization
	void Awake () {
        curMouseType = MouseType.mouseUp;
        transform.localPosition = new Vector3(0f, 0f, -20f);
        prefab = transform.Find("item").gameObject;
        EventManager.RegisterEvent(ObjectEvent.MOUSE_DOWN_EVENT, this);
        EventManager.RegisterEvent(ObjectEvent.MOUSE_UP_EVENT, this);
        EventManager.RegisterEvent(ObjectEvent.MOUSE_MOVE_EVENT, this);
	}
    private Camera uiCamera;
    private void ClonePrefab()
    {
        if (prefab == null)
            return;
        Vector3 vec = Input.mousePosition;
        //Camera uiCamera = CameraTools.GetGUICamera();
        if (uiCamera == null)
            uiCamera = GameObject.Find("UITips/UICamera").GetComponent<Camera>();
        if (uiCamera != null)
        {
            vec.x = Mathf.Clamp01(vec.x / Screen.width);
            vec.y = Mathf.Clamp01(vec.y / Screen.height);
            Vector3 prefabVec = uiCamera.ViewportToWorldPoint(vec);
            GameObject child = NGUITools.AddChild(gameObject, prefab);
            child.SetActive(true);
            child.transform.position = prefabVec;
            UITools.MoveGameObjectZ(child, GUIManager.Instance.GetMaxLayer());
            TweenScale scale = TweenScale.Begin(child, .4f, new Vector3(0.1f, 0.1f, 0.1f));
            Destroy(child, .4f);
        }
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.MOUSE_DOWN_EVENT:
                curMouseType = MouseType.mouseDown;
                ClonePrefab();
                break;
            case ObjectEvent.MOUSE_UP_EVENT:
                curMouseType = MouseType.mouseUp;
                ClonePrefab();
                break;
            case ObjectEvent.MOUSE_MOVE_EVENT:
                curMouseType = MouseType.mouseMove;
                ClonePrefab();
                break;
            default:
                break;
        }
    }
}
