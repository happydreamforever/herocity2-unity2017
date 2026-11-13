using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class ButtonEvent
{
    public string name { get; private set; }
    public Action action { get; private set; }
    public ButtonEvent(string name, Action action)
    {
        this.name = name;
        this.action = action;
    }
}

public class UIItemTip : MonoBehaviour
{
    public enum Layout
    {
        TextSize = 0,
        ButtonSize = 1
    }
    static UIItemTip mInstance;

    public Camera uiCamera;
    public Layout layout = Layout.TextSize;
    public UISprite background;
    public UILabel textPrefab;
    public UISprite splitLinePrefab;
    public GameObject buttonPrefab;
    private int textMaxNum = 4, buttonMaxNum = 4;
    public Collider fullScreenCollider;

    public int xPadding = 5;
    public int splitPadding = 2;
    public float buttonPaddingRatio = 0.2f;
    public float appearSpeed = 10f;
    public bool scalingTransitions = true;

    Transform mTrans;
    float mTarget = 0f;
    float mCurrent = 0f;
    Vector3 mPos;
    Vector3 mSize;

    UIWidget[] mWidgets;

    List<UILabel> mTexts;
    List<UISprite> mSplitLines;
    List<GameObject> mButtons;
    GameObject buttonGroupRoot;

    Vector3 textsEnd;

    static string[] buttonString;
    private static int buttonNum = 0;
    private static int textNum = 0;

    void Awake()
    {
        mInstance = this;
        InitElements();
    }

    //void OnDestroy () { mInstance = null; }
    // Use this for initialization
    void Start()
    {
        mTrans = transform;
        mWidgets = GetComponentsInChildren<UIWidget>();
        mPos = mTrans.localPosition;
        mSize = mTrans.localScale;
        if (buttonPaddingRatio < 0 || buttonPaddingRatio > 1)
            buttonPaddingRatio = 0.5f;
        if (uiCamera == null) uiCamera = NGUITools.FindCameraForLayer(gameObject.layer);//gameObject.layer//LayerMask.NameToLayer("UI")
        if (uiCamera.GetComponent<UICamera>() == null && transform.parent.parent.GetComponent<Camera>() != null)
            uiCamera = GameObject.Find("UI/UICamera").GetComponent<Camera>();
        fullScreenCollider.enabled = false;
        SetAlpha(0f);
        //foreach (UISprite buttonBg in buttonBgs)
        //    buttonBg.alpha = 1;
        //Fixed method2： 用uiimagebutton后不存在此问题。原问题：动态加载时可能会使UIButton sprite的tween color没有及时add上
        //禁止按钮事件
        buttonGroupRoot.SetActive(false);
    }

    private void InitElements()
    {
        textPrefab = transform.Find("Label").GetComponent<UILabel>();
        textPrefab.lineWidth = 270;
        splitLinePrefab = transform.Find("Line").GetComponent<UISprite>();
        buttonPrefab = transform.Find("ButtonGroup/Button").gameObject;
        buttonGroupRoot = transform.Find("ButtonGroup").gameObject;

        mTexts = new List<UILabel>();
        mTexts.Add(textPrefab);
        for (int i = 1; i < textMaxNum; ++i)
        {
            GameObject label = NGUITools.AddChild(gameObject, textPrefab.gameObject);
            label.transform.localScale = textPrefab.transform.localScale;
            mTexts.Add(label.GetComponent<UILabel>());
        }

        mSplitLines = new List<UISprite>();
        mSplitLines.Add(splitLinePrefab);
        for (int i = 1; i < textMaxNum - 1; ++i)
        {
            GameObject line = NGUITools.AddChild(gameObject, splitLinePrefab.gameObject);
            line.transform.localScale = splitLinePrefab.transform.localScale;
            mSplitLines.Add(line.GetComponent<UISprite>());
        }

        mButtons = new List<GameObject>();
        mButtons.Add(buttonPrefab);
        for (int i = 0; i < buttonMaxNum - 1; ++i)
        {
            GameObject btn = NGUITools.AddChild(buttonGroupRoot, buttonPrefab);
            //不知为什么会自动添加panel
            UIPanel uselessPanel = btn.GetComponent<UIPanel>();
            if (uselessPanel != null)
                Destroy(uselessPanel);
            mButtons.Add(btn);//buttonGroupRoot
        }
    }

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

    void OnDisapear(GameObject go)
    {
        Debug.Log("OnDisapear");
        ShowText(null);
        for (int i = buttonNum; i > 0; --i)
            UIEventListener.Get(mButtons[i]).onClick = null;
    }
    // Update is called once per frame
    void Update()
    {
        if (mCurrent != mTarget)
        {
            mCurrent = Mathf.Lerp(mCurrent, mTarget, Time.deltaTime * appearSpeed);
            if (Mathf.Abs(mCurrent - mTarget) < 0.001f)
            {
                mCurrent = mTarget;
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
    /// 设置全屏碰撞体
    /// </summary>
    /// <param name="enable"></param>
    void ScreenCollider(bool enable)
    {
        fullScreenCollider.enabled = enable;
        if (enable)
            UIEventListener.Get(fullScreenCollider.gameObject).onClick = OnDisapear;
        else
            UIEventListener.Get(fullScreenCollider.gameObject).onClick = null;
    }

    void SetText(string[] texts)
    {
        GUIManager.Instance.SwapView(UIConfig.TipPanel);
        //texts传null的时实际texts长度为1且该元素为null
        if (texts.Length == 1 && texts[0] == null)
        {
            mTarget = 0f;
            buttonGroupRoot.SetActive(false);
            buttonNum = 0;
            textNum = 0;
            return;
        }
        ScreenCollider(true);
        mTarget = 1;

        textNum = texts.Length > mTexts.Count ? mTexts.Count : texts.Length;
        textNum++;//为了使tip标题大于其他文字尺寸，多加一个label。导致下面的排布逻辑中循环上限增加或减少，也导致其他个数没变的遍历元素的角标产生增减，详细改变对照上一版本
        Debug.Log("textNum = " + textNum);
        //隐藏不需要label
        for (int i = mTexts.Count - 1; i >= textNum; --i)
            mTexts[i].text = "";
        //隐藏不需要分割线
        for (int i = mSplitLines.Count - 1; i >= textNum - 2; --i)
            mSplitLines[i].enabled = false;
        //显示需要的分割线
        for (int i = 0; i < textNum - 2; ++i)
            mSplitLines[i].enabled = true;

        //有字符显示的label的x轴占用长度 的 数组
        float[] xAxisSizes = new float[texts.Length + 1];
        //有字符显示的label的y轴占用长度 的 数组
        float[] yAxisSizes = new float[texts.Length + 1];
        for (int i = 0; i < textNum; ++i)
        {
            //add
            if (i == 0)
            {
                mTexts[i].transform.localScale = Vector3.one * 19;
                mTexts[i].text = texts[i].Substring(0, texts[i].IndexOf("\n"));
                xAxisSizes[i] = mTexts[i].transform.localScale.x * (string.IsNullOrEmpty(texts[i]) ? 0 : mTexts[i].relativeSize.x);
                yAxisSizes[i] = mTexts[i].transform.localScale.y * (string.IsNullOrEmpty(texts[i]) ? 0 : mTexts[i].relativeSize.y);
                mTexts[i + 1].text = texts[i].Substring(texts[i].IndexOf("\n") + 1);
                i++;
            }
            else
            {
                mTexts[i].text = texts[i - 1];
            }
            //end add
            //mTexts[i].text = texts[i];
            xAxisSizes[i] = mTexts[i].transform.localScale.x * (string.IsNullOrEmpty(texts[i-1]) ? 0 : mTexts[i].relativeSize.x);
            yAxisSizes[i] = mTexts[i].transform.localScale.y * (string.IsNullOrEmpty(texts[i-1]) ? 0 : mTexts[i].relativeSize.y);
        }

        // Orthographic camera positioning is trivial
        mPos = Input.mousePosition;

        if (background != null)
        {
            Transform backgroundTrans = background.transform;

            mSize = Vector3.zero;
            mSize.x += Mathf.Max(xAxisSizes);
            //扩大空白边区域
            mSize.x += xPadding * 2;
            //END
            mSize.x += background.border.x + background.border.z + (mTexts[0].transform.localPosition.x - background.border.x) * 2;
            mSize.y += background.border.y + background.border.w + (-mTexts[0].transform.localPosition.y - background.border.y) * 2;
            mSize.z = 1f;

            Vector3 tmpV3 = mTexts[0].transform.localPosition - Vector3.up * yAxisSizes[0];
            mSize.y += yAxisSizes[0];

            for (int i = 1; i < textNum; ++i)
            {
                //tmpV3 = -mSize.y - mTexts[0].transform.localPosition
                //mTexts[i].transform.localPosition = tmpV3
                //设置分割线位置

                if (i != 1)
                {
                mSplitLines[i - 2].transform.localPosition = new Vector3(mSize.x * 0.5f, tmpV3.y - (mSplitLines[i - 2].transform.localScale.y + splitPadding) * 0.5f, mSplitLines[i - 2].transform.localPosition.z);
                mSplitLines[i - 2].transform.localScale = new Vector3(mSize.x, mSplitLines[i - 2].transform.localScale.y, mSplitLines[i - 2].transform.localScale.z);
                mSize.y += mSplitLines[i - 2].transform.localScale.y + splitPadding;
                tmpV3.y -= (mSplitLines[i - 2].transform.localScale.y + splitPadding);
                }

                //设置文字位置
                mTexts[i].transform.localPosition = tmpV3;
                mSize.y += yAxisSizes[i];
                tmpV3.y -= yAxisSizes[i];
            }

            //设置按钮显示, 说明需要设置显示布局
            textsEnd = tmpV3;
            if (buttonNum > 0)
            {
                SetButtonLayout();
                buttonNum = 0;
            }
            backgroundTrans.localScale = mSize;
        }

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
            if (mPos.x + mSize.x > Screen.width) mPos.x = Screen.width - mSize.x;
            if (mPos.y - mSize.y < 0f) mPos.y = mSize.y;

            // Simple calculation that assumes that the camera is of fixed size
            mPos.x -= Screen.width * 0.5f;
            mPos.y -= Screen.height * 0.5f;
        }
    }

    void SetButtonLayout()
    {
        if (buttonNum > 0)
        {
            buttonGroupRoot.SetActive(true);
            for (int i = 0; i < buttonNum; ++i)
                mButtons[i].SetActive(true);
            for (int i = buttonNum; i < mButtons.Count; ++i)
                mButtons[i].SetActive(false);
            UISprite[] buttonSprites = new UISprite[buttonNum];
            for (int i = 0; i < buttonNum; ++i)
            {
                buttonSprites[i] = mButtons[i].GetComponentInChildren<UISprite>();
                buttonSprites[i].MakePixelPerfect();
                mButtons[i].transform.localPosition = new Vector3(buttonSprites[0].transform.localScale.x * i * (1 + buttonPaddingRatio), 0, 0);
            }
            float offset = 0;
            if (buttonNum > 1)
                offset = buttonNum % 2 == 0 ? (mButtons[buttonNum / 2].transform.localPosition.x + mButtons[buttonNum / 2 - 1].transform.localPosition.x) / 2 : mButtons[buttonNum / 2].transform.localPosition.x;

            mSize.y += buttonSprites[0].transform.localScale.y;

            float buttonsSize = buttonSprites[0].transform.localScale.x * (buttonNum + (buttonNum - 1) * buttonPaddingRatio);
            if (buttonsSize > mSize.x)
                mSize.x = buttonsSize + xPadding * 2;
            //Debug.Log("buttonsSize = " + buttonsSize);
            buttonGroupRoot.transform.localPosition = new Vector3(mSize.x * 0.5f - offset, textsEnd.y - splitPadding - buttonSprites[0].transform.localScale.y * 0.5f, 0);
            mSize.y += splitPadding;
        }
        else
        {
            buttonGroupRoot.SetActive(false);
        }
    }

    void SetButtonText(string[] buttonTexts)
    {
        buttonNum = buttonTexts.Length > mButtons.Count ? mButtons.Count : buttonTexts.Length;
        UILabel[] buttonLabels = new UILabel[buttonNum];
        for (int i = 0; i < buttonNum; ++i)
        {
            mButtons[i].SetActive(true);
            buttonLabels[i] = mButtons[i].GetComponentInChildren<UILabel>();
            buttonLabels[i].text = buttonTexts[i];
        }
        //已设置过文本显示的情况，则自己继续排布局
        if (textNum > 0)
        {
            SetButtonLayout();
            background.transform.localScale = mSize;
            textNum = 0;
            buttonNum = 0;
        }
    }

    void SetButtonAction(Action[] buttonActions)
    {

        int actionNum = buttonActions.Length > mButtons.Count ? mButtons.Count : buttonActions.Length;
        for (int i = 0; i < buttonNum; ++i)
        {
            UIEventListener.Get(mButtons[i]).onClick = (GameObject go) => buttonActions[i]();
        }
        //已设置过文本显示的情况，则自己继续排布局
        if (textNum > 0)
        {
            SetButtonLayout();
            background.transform.localScale = mSize;
            textNum = 0;
            buttonNum = 0;
        }
    }

    void SetButtonEvent(ButtonEvent[] buttonEvents)
    {
        buttonNum = buttonEvents.Length > mButtons.Count ? mButtons.Count : buttonEvents.Length;
        UILabel[] buttonLabels = new UILabel[buttonNum];
        for (int i = 0; i < buttonNum; ++i)
        {
            mButtons[i].SetActive(true);
            buttonLabels[i] = mButtons[i].transform.Find("Label").GetComponent<UILabel>();//GetComponentInChildren<UILabel>();
            buttonLabels[i].text = buttonEvents[i].name;
            int index = i;
            UIEventListener.Get(mButtons[i]).onClick = (GameObject go) => buttonEvents[index].action();
        }
        //已设置过文本显示的情况，则自己继续排布局
        if (textNum > 0)
        {
            SetButtonLayout();
            background.transform.localScale = mSize;
            textNum = 0;
            buttonNum = 0;
        }
    }
    /// <summary>
    /// 设置tip显示文字，建议先设置按钮事件，因为如果后设按钮且按钮较多以致tip背景拉伸，可能会导致tip部分显示到屏幕外
    /// </summary>
    /// <param name="tipText">文字</param>
    public static void ShowText(string tipText)
    {
        if (mInstance != null)
        {
            //GUIManager.Instance.SwapView(UIConfig.TipPanel);
            mInstance.SetText(new string[] { tipText });
        }
    }
    /// <summary>
    /// 设置tip显示文字，建议先设置按钮事件，因为如果后设按钮且按钮较多以致tip背景拉伸，可能会导致tip部分显示到屏幕外
    /// </summary>
    /// <param name="tipTexts">分段文字们</param>
    public static void ShowTexts(string[] tipTexts)
    {
        if (mInstance != null)
        {
            //GUIManager.Instance.SwapView(UIConfig.TipPanel);
            mInstance.SetText(tipTexts);
        }
    }

    public static void SetButton(ButtonEvent button)
    {
        if (mInstance != null)
        {
            mInstance.SetButtonEvent(new ButtonEvent[] { button });
        }
    }

    public static void SetButtons(ButtonEvent[] buttons)
    {
        if (mInstance != null)
        {
            mInstance.SetButtonEvent(buttons);
        }
    }
}

