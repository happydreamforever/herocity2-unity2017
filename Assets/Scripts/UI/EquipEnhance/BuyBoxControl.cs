using UnityEngine;
using System.Collections;
using System;

public class BuyBoxControl : MonoBehaviour {

    public Action<int> UINumDidChanged;
    public Action<int, int> EnsureReq;
    private UILabel itemName;
    private UISprite image;
    private UISprite quality;
    private UINumControl numControl;
    private UILabel totalCost;
    private GameObject ensureButton;
    private GameObject cancelButton;

    private int itemId = -1;
	// Use this for initialization
    void Awake()
    {
        numControl = transform.Find("NumControl").GetComponent<UINumControl>();
        itemName = transform.Find("Item/NameLabel").GetComponent<UILabel>();
        image = transform.Find("Item/Icon").GetComponent<UISprite>();
        quality = transform.Find("Item/ColorMask").GetComponent<UISprite>();
        totalCost = transform.Find("ConsumeLabel").GetComponent<UILabel>();
        ensureButton = transform.Find("EnsureButton").gameObject;
        cancelButton = transform.Find("CancelButton").gameObject;
        UIEventListener.Get(transform.Find("CloseButton").gameObject).onClick = (GameObject go) => DoRemove();
        UIEventListener.Get(ensureButton).onClick = (GameObject go) => SendReq();
        UIEventListener.Get(cancelButton).onClick = (GameObject go) => DoRemove();
	}

    private void DoRemove()
    {
        Debug.Log("DoRemove");
        GUIManager.Instance.RemoveUIView(UIConfig.BuyBoxPanel);
    }

    private void SendReq()
    {
        //numControl.Num
        //
        if (EnsureReq != null)
            EnsureReq(itemId, numControl.Num);
    }

    public void SetItem(int itemId, int initialNum)
    {
        BaseItem item = XMLManager.Item.GetItemById(itemId);
        if (item != null)
        {
            this.itemId = itemId;
            itemName.text = item.ColorName;
            image.spriteName = item.IconID;
            quality.spriteName = item.QualityColor;
            totalCost.text = (item.PurchaseMoney * initialNum).ToString();
            //初始化数字控制器显示数字
            numControl.Init(initialNum, 1, 99, (int num) =>
            {
                totalCost.text = (item.PurchaseMoney * num).ToString();
            });
        }
    }
	
}
