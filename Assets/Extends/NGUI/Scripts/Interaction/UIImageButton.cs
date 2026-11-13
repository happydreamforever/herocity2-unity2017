//----------------------------------------------
//            NGUI: Next-Gen UI kit
// Copyright ?2011-2012 Tasharen Entertainment
//----------------------------------------------

using UnityEngine;

/// <summary>
/// Sample script showing how easy it is to implement a standard button that swaps sprites.
/// </summary>

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Image Button")]
public class UIImageButton : MonoBehaviour
{
	public UISprite target;
	public string normalSprite;
	public string hoverSprite;
	public string pressedSprite;
    public string disabledSprite;
    private UILabel buttonLabel;
    private Color buttonNativeColor;

    public bool isEnabled
    {
        get
        {
            Collider col = GetComponent<Collider>();
            return col && col.enabled;
        }
        set
        {
            Collider col = GetComponent<Collider>();
            if (!col) return;

            if (col.enabled != value)
            {
                col.enabled = value;
                UpdateImage();
            }
        }
    }
    void UpdateImage()
    {
        if (target != null)
        {
            if (isEnabled)
            {
                target.spriteName = UICamera.IsHighlighted(gameObject) ? hoverSprite : normalSprite;
                if (buttonLabel != null)
                {
                    buttonLabel.color = buttonNativeColor;
                    if (buttonLabel.effectStyle == UILabel.Effect.Outline)
                        buttonLabel.effectColor = buttonNativeColor;
                }
            }
            else
            {
                target.spriteName = disabledSprite;
                if (buttonLabel != null)
                {
                    buttonLabel.color = new Color(0.82353f, 0.7961f, 0.7961f);
                    if (buttonLabel.effectStyle == UILabel.Effect.Outline)
                        buttonLabel.effectColor = buttonLabel.color;
                }
            }
            target.MakePixelPerfect();
        }
    }
	void OnEnable ()
	{
		if (target != null)
		{
			//target.spriteName = UICamera.IsHighlighted(gameObject) ? hoverSprite : normalSprite;
		}
        UpdateImage();
	}

    void Awake()
	{
		if (target == null) target = GetComponentInChildren<UISprite>();
        buttonLabel = GetComponentInChildren<UILabel>();
        if(buttonLabel != null)
            buttonNativeColor = buttonLabel.color;
	}

	void OnHover (bool isOver)
	{
		if (enabled && target != null && GetComponent<Collider>().enabled)
		{
			target.spriteName = isOver ? hoverSprite : normalSprite;
			target.MakePixelPerfect();
		}
	}

	void OnPress (bool pressed)
	{
		if (enabled && target != null && GetComponent<Collider>().enabled)
		{
			target.spriteName = pressed ? pressedSprite : normalSprite;
			target.MakePixelPerfect();
		}
        else UpdateImage();
	}
}