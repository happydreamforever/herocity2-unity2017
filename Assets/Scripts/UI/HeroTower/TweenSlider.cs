using UnityEngine;

[AddComponentMenu("NGUI/Tween/Slider")]
public class TweenSlider : UITweener
{
    public float from = 1;
    public float to = 1;

    private UISlider mSlider;

    public float Value
    {
		get
		{
            if (mSlider != null) return mSlider.sliderValue;
			return 0;
		}
		set
		{
            if (mSlider != null && value <= 1) mSlider.sliderValue = value;
		}

    }

    void Awake()
    {
        mSlider = GetComponent<UISlider>();
    }

    override protected void OnUpdate(float factor, bool isFinished) { Value = Mathf.Lerp(from, to, factor); }

    /// <summary>
    /// Start the tweening operation.
    /// </summary>

    static public TweenSlider Begin(GameObject go, float duration, float value)
    {
        TweenSlider comp = UITweener.Begin<TweenSlider>(go, duration);
        comp.from = comp.Value;
        comp.to = value;

        if (duration <= 0f)
        {
            comp.Sample(1f, true);
            comp.enabled = false;
        }
        return comp;
    }
}
