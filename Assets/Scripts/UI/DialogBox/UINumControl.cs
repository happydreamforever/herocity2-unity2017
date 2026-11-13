using UnityEngine;
using System.Collections;
using System;

public class UINumControl : MonoBehaviour {
    public delegate void UINumCtrlChanged(int num);

    public GameObject[] buttons;
    public UILabel numLabel;

    [HideInInspector]
    public int maxNum = 99;
    private int minNum = 1;
    private int num = 1;
    private UINumCtrlChanged numChanged;

    private float time;
    private float startPressTime;
    private bool isPressDown = false;
    private int startPressNum = 1;
    private bool isAdd = true;

    private bool isInit = false;
	// Use this for initialization
	void Start () {
        if (buttons == null || (buttons.Length ==2 && (buttons[0] == null || buttons[1] == null)))
        {
            buttons[0] = transform.Find("AddButton").gameObject;
            buttons[1] = transform.Find("MinusButton").gameObject;
        }
        if (numLabel == null)
        {
            numLabel = transform.Find("NumLabel").gameObject.GetComponent<UILabel>();
        }
        //UIEventListener.Get(buttons[0].gameObject).onClick += Add;
        //UIEventListener.Get(buttons[1].gameObject).onClick += Minus;
        UIEventListener.Get(buttons[0]).onPress += Add;
        UIEventListener.Get(buttons[1]).onPress += Minus;
	}

    public int Num
    {
        get
        {
            return this.num;
        }
    }

    public void SetNumChangedHandle(UINumCtrlChanged numChangedHandle)
    {
        this.numChanged += numChangedHandle;
    }

    public void Init(int nowNum, int min, int max, UINumCtrlChanged numChangedHandle)
    {
        this.minNum = min;
        this.maxNum = max;
        this.numChanged = numChangedHandle;
        this.num = nowNum;
        if (numLabel == null)
        {
            numLabel = transform.Find("NumLabel").gameObject.GetComponent<UILabel>();
        }
        numLabel.text = num.ToString();
    }

    //void Add(GameObject go)
    //{
    //    if (numLabel == null)
    //    {
    //        numLabel = transform.FindChild("NumLabel").gameObject.GetComponent<UILabel>();
    //    }
    //    num += 1;
    //    num = (num > maxNum) ? maxNum : num;
    //    numLabel.text = num.ToString();
    //    if (numChanged != null)
    //        numChanged(this.num);
    //}

    //void Minus(GameObject go)
    //{
    //    if (numLabel == null)
    //    {
    //        numLabel = transform.FindChild("NumLabel").gameObject.GetComponent<UILabel>();
    //    }
    //    num -= 1;
    //    num = (num < 1) ? 1 : num;
    //    numLabel.text = num.ToString();
    //    if (numChanged != null)
    //        numChanged(this.num);
    //}

    void Add(GameObject go, bool isDown)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        isPressDown = isDown;
        isAdd = true;
        if (isDown)
        {
            //Debug.Log("isDown = " + isDown);
            startPressTime = Time.time;
            startPressNum = num;
            time = Time.time;
            if (numLabel == null)
            {
                numLabel = transform.Find("NumLabel").gameObject.GetComponent<UILabel>();
            }
            num += 1;
            num = (num > maxNum) ? maxNum : num;
            numLabel.text = num.ToString();
            if (numChanged != null)
                numChanged(this.num);
        }
        
    }

    void Minus(GameObject go, bool isDown)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        isPressDown = isDown;
        isAdd = false;
        if (isDown)
        {
            startPressTime = Time.time;
            startPressNum = num;
            time = Time.time;

            if (numLabel == null)
            {
                numLabel = transform.Find("NumLabel").gameObject.GetComponent<UILabel>();
            }
            num -= 1;
            num = (num < minNum) ? minNum : num;
            numLabel.text = num.ToString();
            if (numChanged != null)
                numChanged(this.num);
        }

    }

    /// <summary>
    /// 该函数只是为按下按钮后根据时间进程和特定公式更新num数值的值
    /// </summary>
    void Update()
    {
        if (isPressDown && Time.time - startPressTime > 1)
        {
            //Debug.Log("isPressDown = " + isPressDown);
            int increment = 0;
            if (Time.time - time > 0.1f)
            {
                increment = Mathf.Abs(startPressNum - num);
                //Debug.Log("increment = " + increment);
                if (numLabel == null)
                {
                    numLabel = transform.Find("NumLabel").gameObject.GetComponent<UILabel>();
                }
                int tmp = Mathf.FloorToInt(increment * 0.1f);
                if (tmp == 0)
                    tmp = 1;
                else if (tmp > 5)
                    tmp = 5;
                if (isAdd)
                {
                    num += tmp;
                    num = (num > maxNum) ? maxNum : num;
                }
                else
                {
                    num -= tmp;
                    num = (num < 1) ? 1 : num;
                }
                numLabel.text = num.ToString();
                if (numChanged != null)
                    numChanged(this.num);
                time = Time.time;
            }
        }
    }
}
