using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MoveConfirmPanelControl : MonoBehaviour
{
    private GameObject confirmBtnObj = null;
    private GameObject bgObj = null;

    private List<Vector3> paths = null;

    private Vector3 mPos = Vector3.zero;
    private Camera uiCamera;
    private Transform mTrans;
    private Vector3 mSize;

    void Awake()
    {
        confirmBtnObj = transform.Find("ConfirmBtn").gameObject;
        bgObj = transform.Find("ConfirmBtn/Background").gameObject;
        confirmBtnObj.SetActive(false);
    }

	// Use this for initialization
	void Start () {
        this.mTrans = transform;
        this.mSize = bgObj.transform.localScale;
        this.uiCamera = GameObject.Find("UI/UICamera").GetComponent<Camera>();

        if (confirmBtnObj != null)
            UIEventListener.Get(confirmBtnObj).onClick += OnMoveBtn;
	}

    /// <summary>
    /// 数据调用
    /// </summary>
    /// <param name="paths"></param>
    public void SetData(List<Vector3> paths)
    {
        if (ParamIsNull(paths))
        {
            if(confirmBtnObj.activeSelf)
                confirmBtnObj.SetActive(false);
            return;
        }

        if (!confirmBtnObj.activeSelf)
            confirmBtnObj.SetActive(true);

        this.paths = paths;

        this.ResetShowLocation();
    }

    private void ResetShowLocation()
    {
        mPos = Input.mousePosition;
        if (uiCamera != null)
        {
            // Since the screen can be of different than expected size, we want to convert
            // mouse coordinates to view space, then convert that to world position.
            mPos.x = Mathf.Clamp01(mPos.x / Screen.width);
            mPos.y = Mathf.Clamp01(mPos.y / Screen.height);

            // Calculate the ratio of the camera's target orthographic size to current screen size
            float activeSize = uiCamera.orthographicSize / mTrans.parent.lossyScale.y;
            float ratio = (Screen.height * 0.5f) / activeSize;

            // Calculate the maximum on-screen size of the tooltip window
            Vector2 max = new Vector2(ratio * mSize.x / Screen.width, ratio * mSize.y / Screen.height);

            // Limit the tooltip to always be visible
            mPos.x = Mathf.Min(mPos.x, 1f - max.x);
            mPos.y = Mathf.Max(mPos.y, max.y);

            // Update the absolute position and save the local one
            mTrans.position = uiCamera.ViewportToWorldPoint(mPos);
            mPos = mTrans.localPosition;

            mPos.x = Mathf.Round(mPos.x);
            mPos.y = Mathf.Round(mPos.y);
            mPos.z = 0;
            mTrans.localPosition = mPos;
        }
        else
        {
            // Don't let the tooltip leave the screen area
            if (mPos.x + mSize.x > Screen.width) 
                mPos.x = Screen.width - mSize.x;
            if (mPos.y - mSize.y < 0f) mPos.y = mSize.y;

            // Simple calculation that assumes that the camera is of fixed size
            mPos.x -= Screen.width * 0.5f;
            mPos.y -= Screen.height * 0.5f;
        }
    }

    void OnMoveBtn(GameObject go)
    {
        if (ParamIsNull(paths)) return;

        //发送移动事件
        EventManager.PostEvent(ObjectEvent.PVE_HERO_MOVE_BENGIN, new HeroMoveParam() { movePaths = paths});
    }

    public void HiddConfirmBtn()
    {
        //隐藏
        confirmBtnObj.SetActive(false);
        paths = null;
    }

    bool ParamIsNull(List<Vector3> list)
    {
        return (list == null) || (list.Count < 1);
    }
}
