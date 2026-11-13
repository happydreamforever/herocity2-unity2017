using UnityEngine;
using System.Collections;

public class UIEnhanceEquipItem : UIItem<GameItem>
{

    public UISprite icon;
    public UISprite mask;
    public UILabel nameLabel;
    public UILabel enhancedLabel;
    //private int itemId;
    //private int enhancedLevel;
    //private GameItem mGameItem;

    bool mUsingDelegates = false;
    void Awake()
    {
        if (icon == null)
            icon = transform.Find("DragObject/Icon").GetComponent<UISprite>();
        if (mask == null)
            mask = transform.Find("DragObject/ColorMask").GetComponent<UISprite>();
        if (nameLabel == null)
            nameLabel = transform.Find("NameLabel").GetComponent<UILabel>();
        if (enhancedLabel == null)
            enhancedLabel = transform.Find("EnhanceLevel").GetComponent<UILabel>();
    }
    // Use this for initialization
    void Start()
    {
        UICheckbox chk = GetComponent<UICheckbox>();

        if (chk != null)
        {
            mUsingDelegates = true;
            chk.onStateChange += OnActivateDelegate;
        }
    }

    void OnActivateDelegate(bool isActive)
    {
        if (isActive)
        {
            //if(mGameItem!= null)
            //    action(mGameItem);
            if (info != null)
                action(info);
        }
    }

    /// <summary>
    /// Legacy functionality -- keeping it for backwards compatibility.
    /// </summary>
    void OnActivate(bool isActive) { if (!mUsingDelegates) OnActivateDelegate(isActive); }

    #region override
    public override void SetContent(ItemData itemData)
    {
        GameItem gi = itemData as GameItem;
        if (gi != null)
        {
            //mGameItem = gi;////////////////////
            info = gi;
            icon.spriteName = gi.BaseItem.IconID;
            mask.spriteName = gi.BaseItem.QualityColor;
            nameLabel.text = gi.BaseItem.ColorName;
            enhancedLabel.text = UITextConfig.Instance.GetUIText("EnhancedLevel") + gi.EnhancedLevel;
        }
    }
    #endregion
}
