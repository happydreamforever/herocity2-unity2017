using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
public class EquipEnhancePanelControl : MonoBehaviour, EventManager.EventProcessInterface
{
    private bool isInit = false;
    private UIListControl heroList;
    private UIDragListControl equipList;
    private EnhanceShow enhanceShow;
    public EnhanceShow EnhanceControl
    {
        get
        {
            if (enhanceShow == null)
                enhanceShow = transform.Find("Enhance").GetComponent<EnhanceShow>();
                //enhanceShow = UnityEngine.Object.FindObjectOfType(typeof(EnhanceShow)) as EnhanceShow;
            if (enhanceShow == null)
                enhanceShow = transform.Find("Enhance").gameObject.AddComponent<EnhanceShow>();
            return enhanceShow;
        }
    }
    private static EquipEnhancePanelControl mInstance;
    public static EquipEnhancePanelControl GetInstance()
    {
        if(mInstance == null)
            mInstance = UnityEngine.Object.FindObjectOfType(typeof(EquipEnhancePanelControl)) as EquipEnhancePanelControl;
        return mInstance;
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.ROLE_RES_CHANGE:
                EnhanceControl.RefreshShow();
                break;
            default:
                break;
        }
    }

    void Awake()
    {
        mInstance = this;
        EnhanceShow es = EnhanceControl;
        InitBackpackEquipment();
    }
    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
        mInstance = null;
    }

    GameObject heroParent;
    GameObject equipParent;

    private bool initBackpackEquip = false;
    private List<GameItemEx> backpackEquipment = new List<GameItemEx>();

    private void InitBackpackEquipment()
    {
        backpackEquipment = BackpackCache.GetCategoryItems(BackpackCategory.Equipment);
    }

    public List<GameItemEx> BackpackEquipment
    {
        get { return backpackEquipment; }
        set { backpackEquipment = value; }
    }
	// Use this for initialization
	void Start () {
        if (isInit == false)
        {
            isInit = true;
            heroParent = transform.Find("HeroList/UIGrid").gameObject;
            GameObject heroPrefab = Resources.Load("UI/Prefab/EnhanceHeroItem") as GameObject;
            heroList = new UIListControl(heroParent, heroPrefab);
            List<HeroCurInfo> datas = new List<HeroCurInfo>(HeroListManager.mHeroList);
            if (HeroListManager.mHeroList.Count >= 5)
                datas.Insert(4, null);
            else
                datas.Add(null);
            heroList.RefreshList<UIEnhanceHeroItem, HeroCurInfo, int>(datas, EquipListRefresh);
            equipParent = transform.Find("EquipList/UIGrid").gameObject;
            GameObject equipPrefab = Resources.Load("UI/Prefab/EnhanceEquipItem") as GameObject;
            if (equipPrefab.GetComponent<UIEnhanceEquipItem>() == null)
                equipPrefab.AddComponent<UIEnhanceEquipItem>();
            equipList = new UIDragListControl(equipParent, equipPrefab, equipParent.transform.parent.GetComponent<UIDraggablePanel>());
            CustomDragHelper.GetInstance().AddCustomDrag(equipList, 0.15f);
            CustomDragHelper.GetInstance().AddCustomDrop(equipList, EnhanceControl);

            GameObject closeButton = transform.Find("CloseButton").gameObject;
            UIEventListener.Get(closeButton).onClick += OnCloseClick;
            GameObject background = transform.Find("Background").gameObject;
            UIEventListener.Get(background).onClick += OnSwapPanel;
            GetStoneLuck();
            EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
        }
	}


    private void OnSwapPanel(GameObject go)
    {
        GUIManager.Instance.SwapView(UIConfig.EquipEnhancePanel);
    }

    private void OnCloseClick(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.EquipEnhancePanel);
    }

    #region 代码操控选择
    public void SwitchTo(int heroId, int itemIndex)
    {
        Start();
        bool oneLevel = false;
        StartCoroutine(WaitAFrameAndDo(() =>
        {
            UIEnhanceHeroItem[] hItems = heroParent.GetComponentsInChildren<UIEnhanceHeroItem>(false);
            foreach (UIEnhanceHeroItem hItem in hItems)
            {
                if (hItem.info == heroId)
                {
                    UICheckbox checkbox = hItem.GetComponent<UICheckbox>();
                    if (checkbox)
                    {
                        checkbox.isChecked = true;
                        Debug.Log(hItem.name);
                        oneLevel = true;
                    }
                    break;
                }
            }
        }));
        if (oneLevel == false)
            return;
        StartCoroutine(WaitAFrameAndDo(() =>
        {
            Debug.Log("StartCoroutine(WaitAFrameAndDo)");
            UIEnhanceEquipItem[] eItems = equipParent.GetComponentsInChildren<UIEnhanceEquipItem>(false);
            foreach (UIEnhanceEquipItem eItem in eItems)
            {
                GameItemEx ex = eItem.info as GameItemEx;
                if (ex != null && ex.Index == itemIndex)
                {
                    Debug.Log(eItem.name);
                    UICheckbox checkbox = eItem.GetComponent<UICheckbox>();
                    if (checkbox)
                    {
                        Debug.Log("checked = " + eItem.name);
                        checkbox.isChecked = true;
                    }
                    break;
                }
            }
        }));
    }

    IEnumerator WaitAFrameAndDo(System.Action action)
    {
        yield return null;
        if (action != null)
            action();
    }

    #endregion

    #region 委托实现
    /// <summary>
    /// 刷新装备列表栏
    /// </summary>
    /// <param name="heroId">选中英雄id，背包则为-1</param>
    private void EquipListRefresh(int heroId)
    {
        //TODO 记录英雄id，强化请求时需要
        EnhanceControl.heroId = heroId;
        if(heroId == -1)
        {
            ////请求背包
            //if (!initBackpackEquip)
            //{
            //    //GetBackpackEquipment();
            //    initBackpackEquip = true;
            //}
            //else
            //{
            equipList.RefreshList<UIEnhanceEquipItem, GameItemEx, GameItem>(backpackEquipment, EnhanceShow);
            if (backpackEquipment.Count > 0)
                EnhanceShow(backpackEquipment[0]);
            else
                EnhanceShow(null);
            //}
            return;
        }
        HeroCurInfo hci = HeroListManager.GetHeroInfo(heroId);
        if (HeroListManager.GetHeroInfo(heroId) != null)
        {
            List<GameItemEx> itemList = new List<GameItemEx>();
            if (HeroListManager.GetHeroInfo(heroId).EquipmentsInfo != null)
            {
                foreach (KeyValuePair<int, int> pair in HeroListManager.GetHeroInfo(heroId).EquipmentsInfo)
                {
                    Equipment tmpEquip = XMLManager.Item.GetItemById(pair.Key) as Equipment;
                    itemList.Add(new GameItemEx(tmpEquip, pair.Value));
                }
            }
            equipList.RefreshList<UIEnhanceEquipItem, GameItemEx, GameItem>(itemList, EnhanceShow);
            if(itemList.Count > 0)
                EnhanceShow(itemList[0]);
            else
                EnhanceShow(null);
        }
    }

    private void EnhanceShow(GameItem gi)
    {
        EnhanceControl.RefreshShow(gi);
    }
    #endregion

    #region 通信接口
    private void GetStoneLuck()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_ENHANCE_STONELUCK_REQ, null);
    }

    private void GetBackpackEquipment()
    {
        Utility.SendNetPacket(MSGID_C2S.C2S_ENHANCE_BACKPACKEQUIP_REQ, null);
    }
    #endregion

    #region 响应处理

    public void StoneLuck(string stoneLuck)
    {
        Debug.Log(stoneLuck);
        if (string.IsNullOrEmpty(stoneLuck))
            return;
        else
        {
            string[] itemStrs = stoneLuck.Split(';');
            int itemId, itemNum;
            foreach (string itemStr in itemStrs)
            {
                if (!string.IsNullOrEmpty(itemStr))
                {
                    string[] raw = itemStr.Split(':');
                    int.TryParse(raw[0].Trim(), out itemId);
                    int.TryParse(raw[1].Trim(), out itemNum);
                    if (itemId > 0 && itemNum >= 1)
                    {
                        if (!EnhanceControl.StoneAndCharms.ContainsKey(itemId))
                            EnhanceControl.StoneAndCharms.Add(itemId, itemNum);
                        else
                            EnhanceControl.StoneAndCharms[itemId] = itemNum;
                    }
                }
            }
            EnhanceControl.RefreshShow();
        }
    }

    public void RefreshBackpackEquipList()
    {
        Debug.Log("RefreshBackpackEquipList, EnhanceControl.heroId = " + EnhanceControl.heroId);
        if(EnhanceControl.heroId == -1)
            equipList.RefreshList<UIEnhanceEquipItem, GameItemEx, GameItem>(backpackEquipment, EnhanceShow);
    }

    public void EnhanceResult(int heroId, int index, int enhanceLevel, int flag)
    {
        //更新英雄或背包缓存数据()前半个不依赖该面板是否打开，而且英雄需更新属性信息
        //判断当前选中是否一致，一致则刷新显示
        //TODO
        if(EnhanceControl.EnhancedItem == null)
            return;
        Debug.Log("EnhanceResult:heroId = " + heroId);
        if (heroId == EnhanceControl.heroId)
        {
            UIEnhanceEquipItem[] mItems = equipParent.GetComponentsInChildren<UIEnhanceEquipItem>(false);
            foreach (UIEnhanceEquipItem item in mItems)
            {
                if (item.info == EnhanceControl.EnhancedItem)
                {
                    item.enhancedLabel.text = UITextConfig.Instance.GetUIText("EnhancedLevel") + enhanceLevel.ToString();
                    break;
                }
            }
        }
        if (heroId == EnhanceControl.heroId && index == EnhanceControl.EnhancedItem.Index)
        {
            if(flag == 1)
                EnhanceControl.EnhancedItem.EnhanceSuccess();
            EnhanceControl.RefreshShow();
        }
    }

    public void Deduct(EnhanceInfo enhanceInfo, int luckCost)
    {
        EnhanceControl.StoneAndCharms[enhanceInfo.StoneId] -= enhanceInfo.StoneNum;
        EnhanceControl.StoneAndCharms[enhanceInfo.LuckId] -= luckCost;
        EnhanceControl.RefreshShow();
    }

    public void EnhanceFail(EnhanceInfo enhanceInfo)
    {
        if (!EnhanceControl.StoneAndCharms.ContainsKey(enhanceInfo.FailureId))
            EnhanceControl.StoneAndCharms.Add(enhanceInfo.FailureId, enhanceInfo.FailureNum);
        else
            EnhanceControl.StoneAndCharms[enhanceInfo.FailureId] += enhanceInfo.FailureNum;
    }

    #endregion
}
