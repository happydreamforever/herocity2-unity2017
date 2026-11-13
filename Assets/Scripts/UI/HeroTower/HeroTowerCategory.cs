using UnityEngine;
using System.Collections;

public class HeroTowerCategory : MonoBehaviour {

    public enum TowerCategory
    {
        Train = 0,
        Inherit = 1
    }

    public TowerCategory category = TowerCategory.Train;

    public GameObject categoryPage;
    public UILabel text;
    public Color highLight = Color.white;
    public Color normal = Color.gray;
    bool mUsingDelegates = false;

    void Awake()
    {
        if (text == null)
            text = GetComponentInChildren<UILabel>();
        if (categoryPage == null)
            categoryPage = transform.parent.parent.Find(category.ToString()).gameObject;
    }

    void Start()
    {
        UICheckbox chk = GetComponent<UICheckbox>();
        if (chk != null)
        {
            mUsingDelegates = true;
            chk.onStateChange += OnActivateDelegate;
            if (!chk.isChecked)
                text.color = normal;
        }

    }

    void OnActivateDelegate(bool isActive)
    {
        //这里写触发选中条件的事件
        categoryPage.SetActive(isActive);
        if(isActive)
            HeroTowerPanelControl.GetInstance().HeroListControl.SetActionAndShow(HeroListManager.mHeroList, this.category);
        TweenColor.Begin(text.gameObject, 0.5f, isActive ? highLight : normal);
    }

    /// <summary>
    /// Legacy functionality -- keeping it for backwards compatibility.
    /// </summary>

    void OnActivate(bool isActive) { if (!mUsingDelegates) OnActivateDelegate(isActive); }
}
