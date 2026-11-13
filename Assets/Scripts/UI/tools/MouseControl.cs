using UnityEngine;
using System.Collections;

public class MouseControl : MonoBehaviour
{
	// Update is called once per frame
	void Update () {
        if (Application.loadedLevelName == "2_GamePVE" || Application.loadedLevelName == "3_GameCity")
        {
            if (Input.GetKeyDown(KeyCode.F10))
            {
                Debug.Log("GM Command");
                if (GUIManager.Instance.GetUIView(UIConfig.GMCommondPanel) == null)
                    GUIManager.Instance.AddUIView(UIConfig.GMCommondPanel);
                else
                    GUIManager.Instance.RemoveUIView(UIConfig.GMCommondPanel);
            }
        }
        if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
            int count = Input.touchCount;
            for (int idx = 0; idx < count; idx++)
            {
                if (Input.GetTouch(idx).phase == TouchPhase.Began)
                {
                    SendMouseEvent(ObjectEvent.MOUSE_DOWN_EVENT);
                    //发送鼠标按下事件
                }
                if (Input.GetTouch(idx).phase == TouchPhase.Moved)
                { 
                    //发送鼠标移动事件
                    SendMouseEvent(ObjectEvent.MOUSE_MOVE_EVENT);
                }
                if (Input.GetTouch(idx).phase == TouchPhase.Ended)
                { 
                    //发送鼠标弹起事件
                    SendMouseEvent(ObjectEvent.MOUSE_UP_EVENT);
                }
            }
        }
        else if (Application.platform == RuntimePlatform.Android)//安卓未做处理
        {

        }
        else
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
            { 
                //发送鼠标按下事件
                SendMouseEvent(ObjectEvent.MOUSE_DOWN_EVENT);
            }
            if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2))
            { 
                //发送鼠标弹起事件
                SendMouseEvent(ObjectEvent.MOUSE_UP_EVENT);
            }
        }
	}

    private void SendMouseEvent(string eventId)
    {
        EventManager.PostEvent(eventId, null);
    }
}
