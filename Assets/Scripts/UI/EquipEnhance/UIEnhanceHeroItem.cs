using UnityEngine;
using System.Collections;

public class UIEnhanceHeroItem : UIItem<int> {
    public enum Type
    {
        Hero = 0,
        Backpack = 1
    }
    public Type type = Type.Hero;

    public UISprite headImage;
    public UISprite statusIcon;
    //private int heroId = -1;

    bool mUsingDelegates = false;
	// Use this for initialization
    void Start()
    {

        if (headImage == null)
            headImage = transform.Find("Icon").GetComponent<UISprite>();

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
            //action(heroId);
            if(action != null)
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
        HeroCurInfo hci = itemData as HeroCurInfo;
        if (hci != null)
        {
            type = Type.Hero;
            info = hci.ID;
            //heroId = hci.ID;
            headImage.spriteName = hci.HeadImage;
            statusIcon.alpha = 1;
            statusIcon.spriteName = hci.Status == 0 ? "hero_shuxing_06" : "hero_shuxing_05";//06-空闲，05-忙碌
            headImage.transform.localScale = new Vector3(84, 84, 1);
        }
        else
        {
            type = Type.Backpack;
            info = -1;
            //heroId = -1;
            headImage.spriteName = "hero_qianghua_06";//背包
            statusIcon.alpha = 0;
            headImage.transform.localScale = new Vector3(64, 64, 1);
        }
    }
    #endregion
}
