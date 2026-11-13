using UnityEngine;
using System.Collections;

public class SoulStoneItem : MonoBehaviour
{
    Transform myTransform = null;

    Transform mBack = null;
    public UISprite mIcon = null;
    public UILabel mSoulName = null;
    public UISprite mIsUseBack = null;
    public UISprite mIsUse = null;

    // Use this for initialization
    void Awake()
    {
        Initialization();
    }

    /// <summary>
    /// 初始化
    /// </summary>
    private void Initialization()
    {
        myTransform = this.transform;
        mBack = myTransform.Find("Back");
        mIcon = myTransform.Find("Icon").GetComponent<UISprite>();
        mSoulName=myTransform.Find("Name").GetComponent<UILabel>();
        if (myTransform.Find("IsUseBack") != null)
        {
            mIsUseBack = myTransform.Find("IsUseBack").GetComponent<UISprite>();
            mIsUse = myTransform.Find("IsUse").GetComponent<UISprite>();
        }
    }

    /// <summary>
    /// 设置魂石Icon
    /// </summary>
    /// <param name="icon"></param>
    public void SetIcon(string icon)
    {
        if (icon != "")
        {
            mIcon.enabled = true;
            mIcon.spriteName = icon.ToString();
        }
        else
        {
            mIcon.enabled = false;
        }
    }

    /// <summary>
    /// 设置魂石名字
    /// </summary>
    /// <param name="soulName"></param>
    public void SetSoulName(string soulName)
    {
        if (soulName != "")
        {
            mSoulName.enabled = true;
            mSoulName.text = soulName;
        }
        else
        {
            mSoulName.enabled = false;
        }
    }

    /// <summary>
    /// 是否显示使用背景
    /// </summary>
    /// <param name="isShow"></param>
    public void IsShowUseBack(bool isShow)
    {
        mIsUseBack.enabled=isShow;
    }

    /// <summary>
    /// 显示是否使用
    /// </summary>
    /// <param name="isShow"></param>
    public void IsShowUse(bool isShow)
    {
        mIsUse.enabled = isShow;
    }
}
