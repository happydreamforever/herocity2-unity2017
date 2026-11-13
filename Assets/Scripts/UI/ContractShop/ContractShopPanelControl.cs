using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class ContractShopPanelControl : MonoBehaviour, EventManager.EventProcessInterface
{
    //public enum PanelType
    //{
    //    Goods = 1,
    //    Recharge = 2
    //}
    private int mPanelType;
    public int panelType
    {
        get
        {
            return mPanelType;
        }
    }

    private GameObject shopItemPrefab;
    private GameObject shopItemParent;

    private UILabel diamondLabel;

    private ContractShopItem mSelectItem;
    private List<ContractShopItem> mItemList;

    private static ContractShopPanelControl mInstance;
    public static ContractShopPanelControl GetInstance()
    {
        if (mInstance == null)
        {
            mInstance = Object.FindObjectOfType(typeof(ContractShopPanelControl)) as ContractShopPanelControl;
        }
        return mInstance;
    }

    void Awake()
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.OpenUI);
        mInstance = this;
        shopItemPrefab = transform.Find("SubPanel/Item").gameObject;
        shopItemParent = transform.Find("SubPanel/Grid").gameObject;
        diamondLabel = transform.Find("Diamond/Label").GetComponent<UILabel>();
        diamondLabel.text = RoleInfo.contractCount.ToString();
        UIEventListener.Get(transform.Find("BuyButton").gameObject).onClick = (GameObject go) => OnBuyClick();
        UIEventListener.Get(transform.Find("CloseButton").gameObject).onClick = (GameObject go) => OnClosePanel();
        transform.Find("Category/1").GetComponent<UICheckbox>().onStateChange = (bool state) =>
        {
            if (state)
            {
                Debug.Log("Category/1~~~~");
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                mSelectItem = null;
                Utility.SendNetPacket(MSGID_C2S.C2S_GET_MALLITEM_LIMIT_REQ, null);
                mPanelType = 1;//PanelType.Goods;
            }
        };
        transform.Find("Category/2").GetComponent<UICheckbox>().onStateChange = (bool state) =>
        {
            if (state)
            {
                //----charge
                //AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                //mSelectItem = null;
                //List<ContractShopItem> shopitems = new List<ContractShopItem>();
                //foreach (ShopInfo shopInfo in XMLManager.ShopInfo.GetAllRecharges())
                //{
                //    shopitems.Add(new ContractShopItem(shopInfo));
                //}
                //RefreshList(shopitems);
                //----charge
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
                mSelectItem = null;
                Utility.SendNetPacket(MSGID_C2S.C2S_GET_MALLITEM_LIMIT_REQ, null);
                mPanelType = 2;//PanelType.Recharge;
            }
        };
        EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }

    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
        mInstance = null;
    }

    private void OnClosePanel()
    {
        GUIManager.Instance.RemoveUIView(UIConfig.ContractShopPanel);
    }

    public void RefreshList(List<ContractShopItem> itemList)
    {
        for (int i = 0; i < shopItemParent.transform.childCount; i++)
        {
            Destroy(shopItemParent.transform.GetChild(i).gameObject);
        }
        transform.Find("SubPanel").GetComponent<UIDraggablePanel>().ResetPosition();

        mItemList = itemList;
        int index = 0;
        foreach (ContractShopItem itemData in mItemList)
        {
            GameObject newItem = NGUITools.AddChild(shopItemParent, shopItemPrefab);
            newItem.name = itemData.No.ToString();

            newItem.transform.Find("Price").GetComponent<UILabel>().text = itemData.ItemPrice.ToString();

            UISprite icon = newItem.transform.Find("Cell/Icon").GetComponent<UISprite>();
            //多张atlas
            if (itemData.BaseItemInfo.ID > 322000 && itemData.BaseItemInfo.ID < 323000)
            {
                if (!GlobalUI.SceneAtlas.ContainsKey("Army"))
                    continue;
                if (!icon.atlas.name.Equals("Army"))
                {
                    icon.atlas = GlobalUI.SceneAtlas["Army"];
                    Vector3 tmpV3 = icon.transform.localPosition;
                    tmpV3.z = -0.1f;
                    icon.transform.localPosition = tmpV3;
                }
            }
            else
            {
                if (!GlobalUI.SceneAtlas.ContainsKey("Backpack"))
                    continue;
                if (!icon.atlas.name.Equals("Backpack"))
                {
                    icon.atlas = GlobalUI.SceneAtlas["Backpack"];
                    Vector3 tmpV3 = icon.transform.localPosition;
                    tmpV3.z = 0f;
                    icon.transform.localPosition = tmpV3;
                }
            }
            //end
            icon.spriteName = itemData.ItemImage;
            UITools.NomalizeSpriteSize(icon, 64f, 1);
            newItem.transform.Find("Cell/Quality").GetComponent<UISprite>().spriteName = itemData.ItemQualityColor;

            newItem.transform.Find("Name").GetComponent<UILabel>().text = itemData.ItemName;
            newItem.transform.Find("Desc").GetComponent<UILabel>().text = itemData.ItemDesc;
            //UISprite currencyIcon = newItem.transform.Find("CurrencyIcon").GetComponent<UISprite>();
            //currencyIcon.spriteName = itemData.CurrencyIcon;
            //currencyIcon.MakePixelPerfect();

            if (itemData.LimitBuyTime >= 0)
                newItem.transform.Find("LimitBuyNum").GetComponent<UILabel>().text = UITextConfig.Instance.GetUIText("ShopDailyLimitBuy") + itemData.LimitBuyTime;
            newItem.SetActive(true);
            int indexIn = index;
            newItem.GetComponent<UICheckbox>().onStateChange = (bool state) =>
            {
                if (state)
                {
                    this.mSelectItem = mItemList[indexIn];
                }
            };
            index++;
        }
        StartCoroutine(DelayReposition());

    }

    IEnumerator DelayReposition()
    {
        yield return null;
        shopItemParent.GetComponent<UIGrid>().Reposition();
    }

    public void OnBuyClick()
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        if (mSelectItem == null)
            return;
        string currencyStr = "";
        switch (mSelectItem.CurrencyType)
        {
            case 304:
                currencyStr = "ItemInfoContract";
                if (RoleInfo.diamondNum < mSelectItem.ItemPrice)
                {
                    ShowDialog(Global.Text.GetText("Prompt_ContractNotEnough"), null);
                    return;
                }
                break;
            default://3 坐等点数 变量出现
                break;
        }
        Debug.Log("BackpackCache.ActiveNum = " + BackpackCache.ActiveNum + "; BackpackCache.OccupyNum = " + BackpackCache.OccupyNum);
        if (BackpackCache.ActiveNum - BackpackCache.OccupyNum <= 0)
        {
            ShowDialog(Global.Text.GetText("Prompt_PackageIsFull"), null);
            return;
        }
        if (mSelectItem.LimitBuyTime == 0)
        {
            ShowDialog(Global.Text.GetText("Prompt_NotEnoughBuyTime"), null);
            return;
        }
        string content = StrUtil.FormatStringByIndex(Global.Text.GetText("Question_EnsureBuyMallGoods"), mSelectItem.ItemPrice.ToString(), UITextConfig.Instance.GetUIText(currencyStr));
        ShowDialog(content, (GameObject go) =>
        {
            BuyGoodsReq requset = new BuyGoodsReq();
            requset.setNo(mSelectItem.No);
            Utility.SendNetPacket(MSGID_C2S.C2S_BUY_MALLITEM_REQ, requset);
        });

    }

    /// <summary>
    /// 本来设计成num为直接显示的剩余购买次数，现在为适配服务器，改成num为已购次数
    /// </summary>
    /// <param name="no"></param>
    /// <param name="num"></param>
    public void SetLimitBuyNum(int no, int num)
    {
        ContractShopItem shopItem = null;
        foreach (ContractShopItem shopInfo in mItemList)
        {
            if (shopInfo.No == no)
            {
                shopItem = shopInfo;
                break;
            }
        }
        if (shopItem != null)
        {
            GameObject item = shopItemParent.transform.Find(shopItem.No + "/LimitBuyNum").gameObject;
            if (item)
            {
                if (shopItem.IsLimited)
                {
                    num = shopItem.DayLimitedRaw - num;///为适配服务器，改成num为已购次数
                    item.GetComponent<UILabel>().text = UITextConfig.Instance.GetUIText("ShopDailyLimitBuy") + num;
                    shopItem.LimitBuyTime = num;
                }
            }
        }
    }

    private void ShowDialog(string content, UIEventListener.VoidDelegate ensureEvent)
    {
        DialogBoxControl dialogBox = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        dialogBox.SetDialogBoxContent(content);
        dialogBox.ShowButton(true);
        if (ensureEvent != null)
        {
            dialogBox.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, ensureEvent);
        }
        else
        {
            dialogBox.SetDialogBoxType(DialogBoxControl.Type.Prompt);
        }
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.ROLE_RES_CHANGE:
                diamondLabel.text = RoleInfo.contractCount.ToString();
                break;
            default:
                break;
        }
    }
}

public class ContractShopItem
{
    private ContractShopInfo mShopInfo;
    private BaseItem mBaseInfo;
    private int limitBuyTime;

    public int LimitBuyTime
    {
        get { return limitBuyTime; }
        set { limitBuyTime = value; }
    }

    public bool IsLimited
    {
        get
        {
            if (mShopInfo.BuyType == 0)
                return false;
            else
                return true;
        }
    }
    public BaseItem BaseItemInfo
    {
        get
        {
            return this.mBaseInfo;
        }
    }
    public int DayLimitedRaw
    {
        get { return this.mShopInfo.DayLimitedRaw; }
    }

    public int No
    {
        get { return mShopInfo.No; }
    }

    public string ItemImage
    {
        get { return mBaseInfo.IconID; }
    }

    public string ItemQualityColor
    {
        get { return mBaseInfo.QualityColor; }
    }

    public string ItemName
    {
        get { return mShopInfo.Name; }
    }

    public string ItemDesc
    {
        get { return mShopInfo.Desc; }
    }

    public int ItemPrice
    {
        get { return mShopInfo.Price; }
    }

    public int CurrencyType
    {
        get
        {
            return mShopInfo.GoldType;
        }
    }

    public string CurrencyIcon
    {
        get
        {
            return XMLManager.Item.GetItemById(mShopInfo.GoldType).IconID;
        }
    }

    public ContractShopItem(int shopId, int limitBuyTime)
    {
        this.mShopInfo = XMLManager.ContractShopInfo.GetShopItemById(shopId);///.ShopInfo.GetContractShopItemById(shopId);
        this.mBaseInfo = XMLManager.Item.GetItemById(this.mShopInfo.ItemId);
        this.limitBuyTime = this.mShopInfo.DayLimitedRaw - limitBuyTime;
    }

    public ContractShopItem(ContractShopInfo shopInfo)
    {
        this.mShopInfo = shopInfo;
        this.mBaseInfo = XMLManager.Item.GetItemById(this.mShopInfo.ItemId);
        if (this.mShopInfo.BuyType == 0)
            this.limitBuyTime = -1;
        else if (this.mShopInfo.BuyType == 1)
            this.limitBuyTime = this.mShopInfo.DayLimitedRaw;
    }

}
