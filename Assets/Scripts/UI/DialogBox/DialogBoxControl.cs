using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

public class DialogBoxControl : MonoBehaviour
{
    public const string queryIcon = "hero_public_034";
    public const string promptIcon = "hero_pve_03";

    public enum Title
    {
        None = 0,
        Warn = 1,
        Prompt = 2
    }

    public enum Type
    {
        Query = 0,
        Prompt = 1
    }

    public delegate void OnRemove();
    public event OnRemove onRemove;
    public delegate void UINumDidChanged(int num);
    public enum ButtonFunc
    {
        Ensure = 0,
        Cancel = 1,
        Close = 2
    }
    private UINumDidChanged numDidChanged;
    private UILabel titleLabel;
    private UILabel contentLabel;
    private float wordSize = 16f;
    private GameObject ensureButton;
    private GameObject cancelButton;
    private UINumControl numControl;
    private UISprite typeIcon;
    private Vector3 originTextPos;
    private bool showNum = false;

    private List<GameObject> extraContents = new List<GameObject>();
    //记录确定按钮原始的x轴位置
    private float buttonXOffset = 97f;

    void Awake()
    {
        transform.localPosition = new Vector3(0f, 0f, -10f);
        contentLabel = transform.Find("Content").gameObject.GetComponent<UILabel>();
        wordSize = contentLabel.transform.localScale.x;
        originTextPos = contentLabel.transform.localPosition;
        titleLabel = transform.Find("Title").gameObject.GetComponent<UILabel>();
        typeIcon = transform.Find("TypeIcon").GetComponent<UISprite>();
        ensureButton = transform.Find("EnsureButton").gameObject;
        cancelButton = transform.Find("CancelButton").gameObject;
        numControl = transform.Find("NumControl").gameObject.GetComponent<UINumControl>();
        numControl.SetNumChangedHandle(NumChanged);
        UIEventListener.Get(transform.Find("CloseButton").gameObject).onClick = (GameObject go) => DoRemove();
        UIEventListener.Get(ensureButton).onClick += OnPlayAudio;
        UIEventListener.Get(cancelButton).onClick += OnPlayAudio;
        ShowButton(false);
        ShowNumControl(false);
        SetDialogBoxType(Type.Query);
        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
        transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        TweenScale.Begin(gameObject, .3f, new Vector3(1f, 1f, 1f));
        TweenAlpha tw = TweenAlpha.Begin<TweenAlpha>(gameObject, .3f);
        tw.from = 0f;
        tw.to = 1f;
        UIEventListener.Get(ensureButton).onClick += OnPlayAudio;
        UIEventListener.Get(cancelButton).onClick += OnPlayAudio;
    }

    void OnPlayAudio(GameObject go)
    {
        Debug.Log("***************");
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
    }

    void OnDisable()
    {
        for (int i = 0; i < extraContents.Count; i++)
        {
            UnityEngine.Object.Destroy(extraContents[i]);
        }
        extraContents.Clear();
        UIEventListener.Get(transform.Find("CloseButton").gameObject).onClick = (GameObject go) => DoRemove();
        SetDialogBoxContentStyle(wordSize);
        contentLabel.pivot = UIWidget.Pivot.Center;
        ShowButton(false);
        ShowNumControl(false);
        SetDialogBoxType(Type.Query);
        gameObject.SetActive(false);
        onRemove = null;
    }

    private void NumChanged(int num)
    {
        if (this.numDidChanged != null)
            numDidChanged(num);
    }

    public void SetNumChangeHandler(UINumDidChanged numChanged)
    {
        this.numDidChanged += numChanged;
    }

    public void SetDialogBoxType(Type type)
    {
        switch (type)
        {
            case Type.Query:
                this.typeIcon.spriteName = queryIcon;
                break;
            case Type.Prompt:
                this.typeIcon.spriteName = promptIcon;
                break;
            default:
                break;
        }
    }

    public void SetDialogBoxTitle(string str)
    {
        titleLabel.text = str;
    }

    public void SetDialogBoxTitle(Title type)
    {
        switch (type)
        {
            case Title.None:
                titleLabel.text = "";
                break;
            case Title.Warn:
                titleLabel.text = UITextConfig.Instance.GetUIText("DialogBoxWarn");
                break;
            case Title.Prompt:
                titleLabel.text = UITextConfig.Instance.GetUIText("DialogBoxPrompt");
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// 如需使用此函数，务必在SetDialogBoxContent前使用，否则排版会出错
    /// </summary>
    /// <param name="size"></param>
    /// <param name="effect"></param>
    public void SetDialogBoxContentStyle(float size, UILabel.Effect effect = UILabel.Effect.None)
    {
        contentLabel.transform.localScale = new Vector3(size, size, 1);
        contentLabel.effectStyle = effect;
        contentLabel.effectColor = Color.white;
        if (contentLabel.effectStyle != null)
            contentLabel.effectDistance = Vector2.one * size / 18;
    }

    public void SetDialogBoxContent(string str)
    {
        gameObject.SetActive(true);
        contentLabel.text = str;
        Vector3 tmpV3 = contentLabel.transform.localPosition;
        if (contentLabel.relativeSize.y > 1.5f)
        {
            if (contentLabel.pivot == UIWidget.Pivot.Center)
            {
                tmpV3.x -= (float)contentLabel.lineWidth * 0.5f;
                //Debug.Log("Center");
                contentLabel.pivot = UIWidget.Pivot.Left;

            }
        }
        else
        {
            if (contentLabel.pivot == UIWidget.Pivot.Left)
            {
                tmpV3.x = originTextPos.x;
                contentLabel.pivot = UIWidget.Pivot.Center;
                //Debug.Log("Left");
            }
        }
        StartCoroutine(waitFrame(() => { contentLabel.transform.localPosition = showNum ? tmpV3 + Vector3.up * 10 : tmpV3; showNum = false; }));

    }

    /// <summary>
    /// 该方法提供了增强布局的文字内容（以及图标文字混排<暂不支持>， 变动的文字等）
    /// </summary>
    /// <param name="str"></param>
    public void AddExtraContent(string str)
    {
        Debug.Log(str);
        GameObject subLabelObject = NGUITools.AddChild(gameObject, contentLabel.gameObject);
        extraContents.Add(subLabelObject);
        subLabelObject.transform.localScale = new Vector3(14, 14, 1);
        UILabel subLabel = subLabelObject.GetComponent<UILabel>();
        //subLabel.text = "[A08A6F]" + str + "[-]";
        subLabel.pivot = UIWidget.Pivot.Left;
        subLabelObject.transform.localPosition = new Vector3(originTextPos.x - subLabel.lineWidth * 0.5f, -13f, -0.1f);

        string pattern = @"\<countTime\>(?<TIME>[\d]+)\<\\countTime\>";
        string replace = "              ";
        List<string> timeStr = new List<string>();
        List<int> cutIndex = new List<int>();
        Match m = Regex.Match(str, pattern, RegexOptions.IgnoreCase);
        int preDeleteChar = 0;
        while (m.Success)
        {
            if (!string.IsNullOrEmpty(m.Groups["TIME"].Value))
            {
                //timeStr.Add(m.Groups[0].Value);
                Debug.Log("m.Groups[0].Value = " + m.Groups[0].Value);
                Debug.Log(m.Result("${TIME}"));
                timeStr.Add(m.Result("${TIME}"));
                cutIndex.Add(m.Groups[0].Index - preDeleteChar);
                preDeleteChar += m.Groups[0].Length - replace.Length;
            }
            m = m.NextMatch();
        }
        Debug.Log("timeStr.Count = " + timeStr.Count);
        for (int i = 0; i < timeStr.Count; i++)
        {
            int time = 0;
            Debug.Log("timeStr[i] = " + timeStr[i]);
            if (!int.TryParse(timeStr[i], out time))
                continue;
            subLabel.text = Regex.Replace(str.Substring(0, cutIndex[i]), pattern, replace);
            float timeYRelativePos = (subLabel.relativeSize.y / 1.333f - 1) * subLabelObject.transform.localScale.y * (0.5f + 0.1666f);//暂时方法
            Debug.Log(subLabel.text + ", subLabel.text.Length = " + subLabel.text.Length + ",subLabel.relativeSize.x = " + subLabel.relativeSize.x);
            string tmpTotal = subLabel.text;
            int newLineIndex = subLabel.text.Length - 1;
            if (subLabel.relativeSize.y > 1.5f && subLabel.relativeSize.y < 3f)
            {

                for (int j = tmpTotal.Length - 1; j > 0; j--)
                {
                    subLabel.text = str.Substring(0, j);
                    if (subLabel.relativeSize.y < 1.5f)
                    {
                        newLineIndex = j;
                        break;
                    }
                }
            }
            subLabel.lineWidth = 0;
            subLabel.text = tmpTotal.Substring(newLineIndex);
            Debug.Log(subLabel.text + ", subLabel.text.Length = " + subLabel.text.Length + ",subLabel.relativeSize.x = " + subLabel.relativeSize.x);
            float timeXRelativePos = subLabel.relativeSize.x * subLabelObject.transform.localScale.x;
            GameObject timeObject = NGUITools.AddChild(gameObject, subLabelObject.gameObject);
            CountDown timeCD = timeObject.AddComponent<CountDown>();
            timeObject.GetComponent<UILabel>().pivot = UIWidget.Pivot.Left;
            Debug.Log("timeXRelativePos = " + timeXRelativePos);
            timeObject.transform.localPosition = subLabelObject.transform.localPosition + new Vector3(timeXRelativePos, -timeYRelativePos, 0);
            timeObject.transform.localScale = new Vector3(14, 14, 1);
            extraContents.Add(timeObject);
            timeCD.StartCount(time);
        }
        subLabel.lineWidth = 350;
        subLabel.text = "[A08A6F]" + Regex.Replace(str, pattern, replace) + "[-]";
        //subLabelObject.transform.localPosition = new Vector3(originTextPos.x - subLabel.lineWidth * 0.5f, contentLabel.transform.localPosition.y - contentLabel.relativeSize.y * contentLabel.transform.localScale.y * 0.5f - subLabel.relativeSize.y * subLabelObject.transform.localScale.y * 0.5f, 0);

        GameObject line = NGUITools.AddChild(gameObject, typeIcon.gameObject);
        extraContents.Add(line);
        UISprite lineSprite = line.GetComponent<UISprite>();
        lineSprite.spriteName = "xiaoxian";
        lineSprite.type = UISprite.Type.Sliced;
        lineSprite.depth = 3;
        line.transform.localScale = new Vector3(355f, 2f, 1f);
        line.transform.localPosition = new Vector3(0, 11f, 0);

        line = NGUITools.AddChild(gameObject, typeIcon.gameObject);
        extraContents.Add(line);
        lineSprite = line.GetComponent<UISprite>();
        lineSprite.spriteName = "xiaoxian";
        lineSprite.type = UISprite.Type.Sliced;
        lineSprite.depth = 3;
        line.transform.localScale = new Vector3(355f, 2f, 1f);
        line.transform.localPosition = new Vector3(0, -35f, 0);

    }

    private IEnumerator waitFrame(Action action)
    {
        yield return new WaitForEndOfFrame();
        if (action != null)
            action();
    }

    private void DoRemove()
    {
        if (onRemove != null)
        {
            onRemove();
        }
        if (InitToFight.Instance != null)
        {
            InitToFight.Instance.bUIShow = false;
        }
        GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
        UIEventListener.Get(ensureButton).onClick = null;
        UIEventListener.Get(cancelButton).onClick = null;
        onRemove = null;
    }

    /// <summary>
    /// 设置显示按钮，当show为false时第二个参数无效
    /// </summary>
    /// <param name="show">是否显示，控制按钮整体的显示和隐藏</param>
    /// <param name="button">如果show为true，可设置显示按钮数，可选1和2，其他数值都当做2来处理</param>
    public void ShowButton(bool show, int buttonNum = 2)
    {
        if (show)
        {
            if (buttonNum == 1)
            {
                Vector3 tmpPos = ensureButton.transform.localPosition;
                tmpPos.x = 0;
                ensureButton.transform.localPosition = tmpPos;
                ensureButton.SetActive(true);
                cancelButton.SetActive(false);
                UIEventListener.Get(ensureButton).onClick += (GameObject go) => DoRemove();
            }
            else
            {
                Vector3 tmpPos = ensureButton.transform.localPosition;
                tmpPos.x = buttonXOffset;
                ensureButton.transform.localPosition = tmpPos;
                ensureButton.SetActive(true);
                cancelButton.SetActive(true);
                UIEventListener.Get(ensureButton).onClick += (GameObject go) => DoRemove();
                UIEventListener.Get(cancelButton).onClick += (GameObject go) => DoRemove();
            }
        }
        else
        {
            UIEventListener.Get(ensureButton).onClick = null;
            UIEventListener.Get(cancelButton).onClick = null;
            ensureButton.SetActive(false);
            cancelButton.SetActive(false);
        }
    }

    public void ShowNumControl(bool show)
    {
        numControl.gameObject.SetActive(show);
        showNum = show;
        contentLabel.transform.localPosition = show ? originTextPos + Vector3.up * 20 : originTextPos;
    }

    public void ShowNumControl(bool show, int maxNum)
    {
        ShowNumControl(show);
        numControl.maxNum = maxNum;
    }

    public void SetButtonEventDelegate(ButtonFunc buttonFunc, UIEventListener.VoidDelegate buttonDelegate)
    {
        switch (buttonFunc)
        {
            case ButtonFunc.Ensure:
                UIEventListener.Get(ensureButton).onClick += buttonDelegate;
                break;
            case ButtonFunc.Cancel:
                UIEventListener.Get(cancelButton).onClick += buttonDelegate;
                break;
            case ButtonFunc.Close:
                UIEventListener.Get(transform.Find("CloseButton").gameObject).onClick += buttonDelegate;
                break;
            default:
                break;
        }
    }
}

/// <summary>
/// "[s#18]de de de /n[s#18]de de de de/n [s#18]/n [s#16]lailailailai[t#123444]sfsf"
/// </summary>
public abstract class AbstracExpression
{
    public void Analysis(string context)
    {

    }
}
