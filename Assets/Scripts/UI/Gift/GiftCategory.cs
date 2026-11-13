using UnityEngine;
using System.Collections;
using System;

public enum GiftType
{
    Online = 0,
    Daily = 1,
    VIP = 2,
    CDKey = 3,
    Level = 4,
    Spread = 5,
    Code = 6
}

public class GiftCategory : MonoBehaviour {

    public GiftType category = GiftType.Daily;

    public Action<GiftType> action;

    bool mUsingDelegates = false;
	// Use this for initialization
	void Start () {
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
            if (action != null)
                action(category);
        }
    }

    /// <summary>
    /// Legacy functionality -- keeping it for backwards compatibility.
    /// </summary>

    void OnActivate(bool isActive) { if (!mUsingDelegates) OnActivateDelegate(isActive); }
}
