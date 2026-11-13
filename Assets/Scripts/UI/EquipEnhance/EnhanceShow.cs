using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnhanceShow : MonoBehaviour , CustomDrop{
    public struct Item
    {
        public Transform parent;
        public UILabel name;
        public UISprite image;
        public UISprite quality;
        public UILabel num;
        public int itemId;
        public Item(Transform t)
        {
            parent = t;
            name = parent.Find("NameLabel").GetComponent<UILabel>();
            image = parent.Find("Icon").GetComponent<UISprite>();
            quality = parent.Find("ColorMask").GetComponent<UISprite>();
            num = parent.Find("NumLabel").GetComponent<UILabel>();
            itemId = -1;
        }

        public void Show(bool show)
        {
            name.enabled = image.enabled = quality.enabled = num.enabled = show;
        }

    }

    public struct EquipAttribute
    {
        public GameObject parent;
        public UILabel name, value, raiseValue;
        public UISprite arrow;
        public EquipAttribute(Transform t)
        {
            parent = t.gameObject;
            name = t.Find("Str").GetComponent<UILabel>();
            value = t.Find("ValueLabel").GetComponent<UILabel>();
            raiseValue = t.Find("RaiseLabel").GetComponent<UILabel>();
            arrow = t.Find("Arrow").GetComponent<UISprite>();
        }
    }

    private Item equipment, enhanceStone, luckCharm;
    private UILabel[] sourceNum;
    private EquipAttribute[] equipAttributes;
    public UILabel restLuckNum;
    public UISlider successRatio;
    public UILabel successRatioText;
    public UINumControl numControl;
    public UIImageButton enhanceButton;

    public int heroId;
    public int gridIndex = -1;
    //                id -> num
    private Dictionary<int, int> stoneAndCharms = new Dictionary<int, int>();
    public Dictionary<int, int> StoneAndCharms
    {
        get { return stoneAndCharms; }
        set { stoneAndCharms = value; }
    }


    private GameItem enhancedItem;

    public GameItemEx EnhancedItem
    {
        get { return enhancedItem as GameItemEx; }
    }

	// Use this for initialization
	void Start () {
        equipment = new Item(transform.Find("EquipAttribute"));
        UIEventListener.Get(equipment.parent.gameObject).onDrop = DropDown;
        enhanceStone = new Item(transform.Find("Demand/EnhanceStone"));
        luckCharm = new Item(transform.Find("Demand/LuckCharm"));
        sourceNum = new UILabel[2];
        sourceNum[0] = transform.Find("Demand/SourceNum0").GetComponent<UILabel>();
        sourceNum[1] = transform.Find("Demand/SourceNum1").GetComponent<UILabel>();
        equipAttributes = new EquipAttribute[4];
        for (int i = 0; i < equipAttributes.Length; i++)
            equipAttributes[i] = new EquipAttribute(transform.Find("EquipAttribute/Attributes/Item" + i));
        if (restLuckNum == null)
            restLuckNum = transform.Find("Demand/LuckCharmRestNum").GetComponent<UILabel>();
        if (successRatio == null)
            successRatio = transform.Find("SuccessRatio").GetComponent<UISlider>();
        if (successRatioText == null)
            successRatioText = transform.Find("SuccessRatio/Label").GetComponent<UILabel>();
        if (numControl == null)
            numControl = transform.Find("Demand/NumControl").GetComponent<UINumControl>();
        if (enhanceButton == null)
            enhanceButton = transform.Find("Button").GetComponent<UIImageButton>();
	}

    private void DropDown(GameObject go, GameObject draggedObject)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null && draggedObject != null && CustomDragHelper.GetInstance().CustomDragging(this))
        {
            draggedObject.GetComponent<UICheckbox>().isChecked = true;
        }
    }

    public int HasCharmNum(int charmId)
    {
        return stoneAndCharms.ContainsKey(charmId) ? stoneAndCharms[charmId] : 0;
    }

    public int HasStoneNum(int stoneId)
    {
        return stoneAndCharms.ContainsKey(stoneId) ? stoneAndCharms[stoneId] : 0;
    }

    public bool CharmEnough(int targetLevel)
    {
        EnhanceInfo ei = XMLManager.Enhance.GetByLevel(targetLevel);
        return HasCharmNum(ei.LuckId) >= ei.LuckNum;
    }

    public bool StoneEnough(int targetLevel)
    {
        EnhanceInfo ei = XMLManager.Enhance.GetByLevel(targetLevel);
        return HasStoneNum(ei.StoneId) >= ei.StoneNum;
    }

    public enum SourceType
    {
        Gold = 0,
        Wood = 1,
        All = 2
    }

    private int NeedSource(int targetLevel, int equipLevel, int quality, SourceType sourceType)
    {
        EnhanceInfo ei = XMLManager.Enhance.GetByLevel(targetLevel);
        //EnhanceConsume ec = XMLManager.EnhanceConsume.GetByLevel(equipLevel / 10 + 1);
        EnhanceConsume ec = XMLManager.EnhanceConsume.GetByLevel(equipLevel);
        EnhanceQuality eq = XMLManager.EnhanceQuality.GetByQuality(quality);
        switch (sourceType)
        {
            case SourceType.Gold:
                return (int)(ec.GoldConsume * ei.ConsumeFactor * eq.ConsumeFactor);
            case SourceType.Wood:
                return (int)(ec.WoodConsume * ei.ConsumeFactor * eq.ConsumeFactor);
            case SourceType.All:
                return -1;
            default:
                return -1;
        }
    }

    public bool SourceEnough(int targetLevel, int equipLevel, int quality, SourceType sourceType)
    {
        //EnhanceInfo ei = XMLManager.Enhance.GetByLevel(targetLevel);
        //EnhanceConsume ec = XMLManager.EnhanceConsume.GetByLevel(equipLevel / 10);
        //EnhanceQuality eq = XMLManager.EnhanceQuality.GetByQuality(quality);
        bool goldFlag = RoleInfo.goldCost >= NeedSource(targetLevel, equipLevel, quality, SourceType.Gold);
        bool woodFlag = RoleInfo.woodCost >= NeedSource(targetLevel, equipLevel, quality, SourceType.Wood);
        
        switch (sourceType)
        {
            case SourceType.Gold:
                return goldFlag;
            case SourceType.Wood:
                return woodFlag;
            case SourceType.All:
                return goldFlag && woodFlag;
            default:
                return false;
        }
    }


    public void RefreshShow()
    {
        if (enhancedItem != null)
            RefreshShow(enhancedItem);
    }

    public void RefreshShow(GameItem gi)
    {
        if (gi == null)
        {
            ClearShow();
            return;
        }
        Equipment equipData = gi.BaseItem as Equipment;
        if (equipData != null)
        {
            //保存引用，以备资源购买后刷新显示时做判断
            enhancedItem = gi;

            equipment.Show(true);
            equipment.name.text = equipData.ColorName;
            equipment.image.spriteName = equipData.IconID;
            equipment.quality.spriteName = equipData.QualityColor;
            bool flag = gi.EnhancedLevel < XMLManager.Enhance.MaxLevel();
            equipAttributes[0].parent.SetActive(true);
            equipAttributes[0].name.text = UITextConfig.Instance.GetUIText("EnhanceLevel");
            equipAttributes[0].value.text = gi.EnhancedLevel.ToString();
            equipAttributes[0].arrow.enabled = flag;
            equipAttributes[0].raiseValue.text = flag ? (gi.EnhancedLevel + 1).ToString() : UITextConfig.Instance.GetUIText("EnhancedFullLevel");
            EnhanceInfo enhanceInfoNow = XMLManager.Enhance.GetByLevel(gi.EnhancedLevel);
            float enhanceFactorNow = enhanceInfoNow == null ? 0 : enhanceInfoNow.EnhanceFactor;
            EnhanceInfo enhanceInfoNext = XMLManager.Enhance.GetByLevel(flag ? gi.EnhancedLevel + 1 : gi.EnhancedLevel);
            int count = 1;
            foreach (KeyValuePair<Equipment.Property, int> pair in equipData.Properties)
            {
                if (pair.Value > 0)
                {
                    equipAttributes[count].parent.SetActive(true);
                    equipAttributes[count].name.text = UITextConfig.Instance.GetUIText("EEquipInfo" + pair.Key.ToString());
                    equipAttributes[count].value.text = ((int)(pair.Value * (1 + enhanceFactorNow))).ToString();
                    equipAttributes[count].arrow.enabled = flag;
                    equipAttributes[count].raiseValue.text = flag ? "(+" + ((int)(pair.Value * enhanceInfoNext.EnhanceFactor) - (int)(pair.Value *enhanceFactorNow)) + ")" : "";
                    count++;
                }
            }
            for (int i = count; i < equipAttributes.Length; i++)
                equipAttributes[i].parent.SetActive(false);

            enhanceStone.Show(flag);
            luckCharm.Show(flag);
            numControl.gameObject.SetActive(flag);
            if (flag)
            {
                //强化石和幸运符显示
                BaseItem stone = XMLManager.Item.GetItemById(enhanceInfoNext.StoneId);
                
                BaseItem charm = XMLManager.Item.GetItemById(enhanceInfoNext.LuckId);
                Debug.Log("charm = " + (charm == null));
                enhanceStone.itemId = enhanceInfoNext.StoneId;
                enhanceStone.image.spriteName = stone.IconID;
                enhanceStone.name.text = stone.ColorName;
                enhanceStone.quality.spriteName = stone.QualityColor;
                int hasStoneNum = stoneAndCharms.ContainsKey(stone.ID) ? stoneAndCharms[stone.ID] : 0;
                bool stoneEnough = hasStoneNum >= enhanceInfoNext.StoneNum;
                enhanceStone.num.text = stoneEnough ? hasStoneNum + "/" + enhanceInfoNext.StoneNum : "[FF0000]" + hasStoneNum + "[-]/" + enhanceInfoNext.StoneNum;

                luckCharm.itemId = enhanceInfoNext.LuckId;
                luckCharm.image.spriteName = charm.IconID;
                luckCharm.name.text = charm.ColorName;
                luckCharm.quality.spriteName = charm.QualityColor;
                int hasCharmNum = stoneAndCharms.ContainsKey(charm.ID) ? stoneAndCharms[charm.ID] : 0;
                //luckCharm.num.text = hasCharmNum + "/" + enhanceInfoNext.LuckNum;
                luckCharm.num.text = "0/" + enhanceInfoNext.LuckNum;
                restLuckNum.text = hasCharmNum.ToString();
                bool charmEnough = hasCharmNum >= enhanceInfoNext.LuckNum;
                //luckCharm.num.text = charmEnough ? hasCharmNum + "/" + enhanceInfoNext.LuckNum : "[FF0000]" + hasCharmNum + "[-]/" + enhanceInfoNext.LuckNum;

                //资源显示
                sourceNum[0].text = SourceEnough(gi.EnhancedLevel + 1, equipData.UseLevel, (int)equipData.GetQuality(), SourceType.Gold) ? RoleInfo.goldCost + "/" + NeedSource(gi.EnhancedLevel + 1, equipData.UseLevel, (int)equipData.GetQuality(), SourceType.Gold) : "[FF0000]" + RoleInfo.goldCost + "[-]/" + NeedSource(gi.EnhancedLevel + 1, equipData.UseLevel, (int)equipData.GetQuality(), SourceType.Gold);
                sourceNum[1].text = SourceEnough(gi.EnhancedLevel + 1, equipData.UseLevel, (int)equipData.GetQuality(), SourceType.Wood) ? RoleInfo.woodCost + "/" + NeedSource(gi.EnhancedLevel + 1, equipData.UseLevel, (int)equipData.GetQuality(), SourceType.Wood) : "[FF0000]" + RoleInfo.woodCost + "[-]/" + NeedSource(gi.EnhancedLevel + 1, equipData.UseLevel, (int)equipData.GetQuality(), SourceType.Wood);

                //设置数量控制器
                numControl.Init(0,0, charmEnough ? enhanceInfoNext.LuckNum : hasCharmNum, (int num) =>
                {
                    //实际上物体不变，如即使强化成功后强化等级上升那么直接会重新设置所有显示，故，不需要用全局变量放入delegate中//暂时保险起见吧
                    //if (!CharmEnough(enhancedItem.EnhancedLevel + 1) && num == HasCharmNum(XMLManager.Enhance.GetByLevel(enhancedItem.EnhancedLevel + 1).LuckId))
                    if (!CharmEnough(gi.EnhancedLevel + 1) && num == HasCharmNum(enhanceInfoNext.LuckId))
                        ShowBuyBox(XMLManager.Enhance.GetByLevel(enhancedItem.EnhancedLevel + 1).LuckId, enhanceInfoNext.LuckNum - num);

                    luckCharm.num.text = num + "/" + enhanceInfoNext.LuckNum;

                    successRatio.sliderValue = enhanceInfoNext.SuccessRatio + num * enhanceInfoNext.LuckAddEnhanceFactor;
                    successRatioText.text = UITextConfig.Instance.GetUIText("EnhanceSuccessRate") + successRatio.sliderValue * 100 + "%";
                });

                //设置成功率显示
                successRatio.sliderValue = enhanceInfoNext.SuccessRatio;
                successRatioText.text = UITextConfig.Instance.GetUIText("EnhanceSuccessRate") + successRatio.sliderValue * 100 + "%";
                UIEventListener.Get(enhanceButton.gameObject).onClick = (GameObject go) => 
                {
                    GameItemEx giEx = gi as GameItemEx; 
                    if (giEx != null)
                        EnhanceReq(numControl.Num, giEx);
                };
                //设置按钮显示和事件， heroId, itemId, charmNum
                if (SourceEnough(gi.EnhancedLevel + 1, gi.BaseItem.UseLevel, (int)gi.BaseItem.GetQuality(), SourceType.All) && StoneEnough(gi.EnhancedLevel + 1))
                {
                    enhanceButton.isEnabled = true;
                }
                else
                {
                    enhanceButton.isEnabled = false;
                }
            }
        }
        else
        {
            ClearShow();
        }
    }

    private void ClearShow()
    {
        equipment.Show(false);
        foreach (EquipAttribute ea in equipAttributes)
            ea.parent.SetActive(false);
        enhanceStone.Show(false);
        luckCharm.Show(false);
        numControl.gameObject.SetActive(false);
        foreach (UILabel label in sourceNum)
            label.text = "";
        restLuckNum.text = "";
        successRatioText.text = "";
        successRatio.sliderValue = 0;
        enhanceButton.isEnabled = false;
    }

    public void ShowBuyBox(int itemId, int initialNum)
    {
        GUIManager.Instance.AddUIView(UIConfig.BuyBoxPanel);
        BuyBoxControl bbc = GUIManager.Instance.GetUIView(UIConfig.BuyBoxPanel).GetComponent<BuyBoxControl>();
        bbc.SetItem(itemId, initialNum);
        bbc.EnsureReq = BuyLuck;
    }

    #region 通信接口
    public void EnhanceReq(int charmNum, GameItemEx giEx)
    {
        EnhanceItemReq request = new EnhanceItemReq();
        if (heroId == -1)
        {
            request.setId(0);
            
        }
        else
        {
            request.setId(heroId);
        }
        request.setIndex(giEx.Index);
        request.setLuckNum(charmNum);
        Debug.Log(request.getId() +"-" + request.getIndex() + "-" + request.getLuckNum());
        Utility.SendNetPacket(MSGID_C2S.C2S_ENHANCE_ENHANCEEQUIP_REQ, request);
        
    }

    public void BuyLuck(int itemId, int num)
    {
        Debug.Log("itemId = " + itemId + ", num = " + num);
        BuyLuckReq request = new BuyLuckReq();
        request.setLuckId(itemId);
        request.setNum(num);
        Utility.SendNetPacket(MSGID_C2S.C2S_ENHANCE_BUYLUCK_REQ, request);
    }

    #endregion
}
