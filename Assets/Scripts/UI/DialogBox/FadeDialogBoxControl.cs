using UnityEngine;
using System.Collections;
/// <summary>
/// 自动消失型弹窗，规则为：以设置总过程时间的0.3作淡入，停留0.4时间，再以0.3的时间淡出
/// </summary>
public class FadeDialogBoxControl : MonoBehaviour {

    private UILabel label;
    private UIPanel panel;
    private float intervalTime = 2f;
    //private TweenAlpha ta;
	// Use this for initialization
	void Start () {
        panel = transform.GetComponent<UIPanel>();
        label = transform.Find("Label").GetComponent<UILabel>();
        gameObject.SetActive(false);
	}

    public void PopupWithStr(string content)
    {
        if (panel == null || label == null)
            return;
        gameObject.SetActive(true);
       
        panel.alpha = 0f;
        label.text = content;
        if (intervalTime <= 0)
            intervalTime = 1f;
        TweenAlpha ta = TweenAlpha.Begin(gameObject, intervalTime * 0.3f, 1f);//
        ta.method = UITweener.Method.EaseIn;
        ta.onFinished += ReverseTween;
        GUIManager.Instance.SwapView(UIConfig.FadeDialogBox);
        
    }

    void ReverseTween(UITweener tween)
    {
        StartCoroutine(Reverse(tween));
    }

    IEnumerator Reverse(UITweener tween)
    {
        TweenAlpha ta = tween as TweenAlpha;
        ta.onFinished = Disable;
        yield return new WaitForSeconds(intervalTime * 0.4f);
        ta.Play(false);
    }

    void Disable(UITweener tween)
    {
        gameObject.SetActive(false);
    }

    public void PopupWithStr(string content, float duration)
    {
        intervalTime = duration;
        PopupWithStr(content);
    }
}
