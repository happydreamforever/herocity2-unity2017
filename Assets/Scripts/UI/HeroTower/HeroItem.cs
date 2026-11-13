using UnityEngine;
using System.Collections;
using System;

public class HeroItem : MonoBehaviour {
    public UISprite headImage;
    public UISprite statusIcon;
    public int heroId = -1;

    bool mUsingDelegates = false;

    public Action<bool> checkAction;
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
        if(checkAction != null)
            checkAction(isActive);
    }

    /// <summary>
    /// Legacy functionality -- keeping it for backwards compatibility.
    /// </summary>
    void OnActivate(bool isActive) { if (!mUsingDelegates) OnActivateDelegate(isActive); }
}
