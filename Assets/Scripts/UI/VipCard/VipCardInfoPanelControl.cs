using UnityEngine;
using System.Collections;

public class VipCardInfoPanelControl : MonoBehaviour {
    static VipCardInfoPanelControl mInstance;

    public Camera uiCamera;
    public UILabel title;
    public UILabel expireTimeLabel;
    public UILabel privilegeLabel;
    public UISprite background;
    public float appearSpeed = 10f;
    public bool scalingTransitions = true;
    public Collider fullScreenCollider;
    Transform mTrans;
    float mTarget = 0f;
    float mCurrent = 0f;
    Vector3 mPos;
    Vector3 mSize;

    UIWidget[] mWidgets;

    private bool isInited = false;

    void Awake() { mInstance = this; }
    void OnDestroy() { mInstance = null; }

    /// <summary>
    /// Get a list of widgets underneath the tooltip.
    /// </summary>

    void Start()
    {
        isInited = true;
        mTrans = transform;
        mWidgets = GetComponentsInChildren<UIWidget>();
        mPos = mTrans.localPosition;
        mSize = mTrans.localScale;

        if (uiCamera == null) uiCamera = NGUITools.FindCameraForLayer(gameObject.layer);
        if (uiCamera.GetComponent<UICamera>() == null && transform.parent.parent.GetComponent<Camera>() != null)
            uiCamera = GameObject.Find("UI/UICamera").GetComponent<Camera>();
        if (fullScreenCollider == null)
            fullScreenCollider = transform.Find("Background").GetComponent<BoxCollider>();
        //fullScreenCollider.enabled = false;
        title = transform.Find("Labels/Name").GetComponent<UILabel>();
        privilegeLabel = transform.Find("Labels/Privilege").GetComponent<UILabel>();
        expireTimeLabel = transform.Find("Labels/ExpireTime").GetComponent<UILabel>();
        SetAlpha(0f);
    }
    /// <summary>
    /// 设置碰撞体
    /// </summary>
    /// <param name="enable"></param>
    void ScreenCollider(bool enable)
    {
        Debug.Log("ScreenCollider ~~ " + enable);
        fullScreenCollider.enabled = enable;
        if (enable)
            UIEventListener.Get(fullScreenCollider.gameObject).onClick = OnDisapear;
        else
            UIEventListener.Get(fullScreenCollider.gameObject).onClick = null;
    }

    void OnDisapear(GameObject go)
    {
        Debug.Log("OnDisapear");
        //SetAlpha(0f);
        GUIManager.Instance.RemoveUIView(UIConfig.VipCardInfoPanel);
    }

    /// <summary>
    /// Update the tooltip's alpha based on the target value.
    /// </summary>

    void Update()
    {
        if (mCurrent != mTarget)
        {
            mCurrent = Mathf.Lerp(mCurrent, mTarget, Time.deltaTime * appearSpeed);
            if (Mathf.Abs(mCurrent - mTarget) < 0.001f)
            {
                mCurrent = mTarget;
                Debug.Log("VipCardInfoPanelControl ~~~mTarget =  " + mTarget);
                if (mCurrent == 0)
                {
                    ScreenCollider(false);
                }
            }
            SetAlpha(mCurrent * mCurrent);

            if (scalingTransitions)
            {
                Vector3 offset = mSize * 0.25f;
                offset.y = -offset.y;

                Vector3 size = Vector3.one * (1.5f - mCurrent * 0.5f);
                Vector3 pos = Vector3.Lerp(mPos - offset, mPos, mCurrent);

                mTrans.localPosition = pos;
                mTrans.localScale = size;
            }
        }
    }

    /// <summary>
    /// Set the alpha of all widgets.
    /// </summary>

    void SetAlpha(float val)
    {
        for (int i = 0, imax = mWidgets.Length; i < imax; ++i)
        {
            UIWidget w = mWidgets[i];
            Color c = w.color;
            c.a = val;
            w.color = c;
        }
    }

    public void SetInfo(int vipCardNo, System.DateTime expireTime)
    {
        VipCardInfo vipCard = XMLManager.VipCardInfo.GetVipCardById(vipCardNo);
        if (vipCard == null)
            return;
        if (!isInited)
            Start();
        mTarget = 1f;
        ScreenCollider(true);
        title.text = vipCard.Name;
        expireTimeLabel.text = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("VipCardExpire"), expireTime.ToString());
        Debug.Log("expireTime = " + expireTime);
        privilegeLabel.text = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("VipCardPrivilege"), vipCard.AllResourceUp.ToString(), vipCard.AddCombat.ToString(), vipCard.AddTrialTower.ToString(), vipCard.AddAttack.ToString());//, vipCard.AddCourageTower.ToString()
        // Orthographic camera positioning is trivial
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
            float z = mTrans.localPosition.z;
            // Update the absolute position and save the local one
            mTrans.position = uiCamera.ViewportToWorldPoint(mPos);
            mPos = mTrans.localPosition;
            mPos.x = Mathf.Round(mPos.x);
            mPos.y = Mathf.Round(mPos.y);
            mPos.z = z;
            mTrans.localPosition = mPos;
        }
        else
        {
            // Don't let the tooltip leave the screen area
            if (mPos.x + mSize.x > Screen.width) mPos.x = Screen.width - mSize.x;
            if (mPos.y - mSize.y < 0f) mPos.y = mSize.y;

            // Simple calculation that assumes that the camera is of fixed size
            mPos.x -= Screen.width * 0.5f;
            mPos.y -= Screen.height * 0.5f;
        }

    }

    ///// <summary>
    ///// Show a tooltip with the specified text.
    ///// </summary>

    //static public void ShowInfo(int vipCardNo, System.DateTime expireTime)
    //{
    //    if (mInstance != null)
    //    {
    //        mInstance.SetText(vipCardNo, expireTime);
    //    }
    //}
}
