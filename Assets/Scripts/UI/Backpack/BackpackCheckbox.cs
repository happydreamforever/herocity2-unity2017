using UnityEngine;
using System.Collections;

public class BackpackCheckbox : MonoBehaviour {

	
	//public bool inverse = false;
    public BaseItem.Category category;

    public UILabel text;
    public Color highLight = Color.white;
    public Color normal = Color.gray;
	bool mUsingDelegates = false;

    void Awake()
    {
        if (text == null)
            text = GetComponentInChildren<UILabel>();
    }

	void Start ()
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

	void OnActivateDelegate (bool isActive)
	{
        if (isActive)
        {
            //Debug.Log("------------" + gameObject.name + "------------");
            //UIBackpack.GetInstance().RefreshItemShow(category);
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
            BackpackCategory bpCategory = BackpackCategory.All;
            switch (category)
            {
                case BaseItem.Category.UnKnown:
                    bpCategory = BackpackCategory.All;
                    break;

                case BaseItem.Category.Equipment:
                    bpCategory = BackpackCategory.Equipment;
                    break;
                //case BaseItem.Category.Stuff:
                //    bpCategory = BackpackCategory.Stuff;
                //    break;

                //case BaseItem.Category.TaskProp:
                //    bpCategory = BackpackCategory.TaskStuff;
                //    break;

                //case BaseItem.Category.ImageBook:
                //case BaseItem.Category.TreasureBox:
                //case BaseItem.Category.ScriptProp:
                //case BaseItem.Category.Other:
                //    bpCategory = BackpackCategory.Other;
                //    break;
                ///新分类
                ///在检视面板上只可选择UnKnown， Equipment， Other三种，其余一律按全部对待
                case BaseItem.Category.Other:
                    bpCategory = BackpackCategory.Item;
                    break;
                default:
                    break;
            }
            UIBackpack.GetInstance().RefreshShow(bpCategory);
            text.color = normal;
            TweenColor.Begin(text.gameObject, 0.5f, highLight);
        }
        else
        {
            text.color = highLight;
            TweenColor.Begin(text.gameObject, 0.5f, normal);
        }
        //UIBackpack.GetInstance().
	}

	/// <summary>
	/// Legacy functionality -- keeping it for backwards compatibility.
	/// </summary>

	void OnActivate (bool isActive) { if (!mUsingDelegates) OnActivateDelegate(isActive); }

}
