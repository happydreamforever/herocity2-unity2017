using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class UIBackpackItem : UIGameItem
{
    public UIBackpack backpack;
    public int index;

    static int sellNum = 1;
    protected override GameItem observedItem
    {
        get {
            return (backpack != null) ? backpack.GetItem(index) : null;
        }
    }

    protected override GameItem Replace(GameItem item)
    {
        return (backpack != null) ? backpack.Replace(index, item) : item;
    }

    protected override void SetItem(int index, GameItem item)
    {
        backpack.SetItem(index, item);
    }

    protected override void SetDraggedItemIndex()
    {
        mDraggedItemIndex = this.index;
    }

    protected override void AttachTipButtonEvent()
    {
        switch (this.mGameItem.BaseItem.Sort)
        {
            case BaseItem.Category.UnKnown:
                break;
            case BaseItem.Category.Equipment:
                if (this.mGameItem.BaseItem.CanSell)
                    UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonEquip"), OnEquip), new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonSell"), OnSell) });//new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonEnhance"), OnEnhance),强化去掉
                else
                {
                    UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonEquip"), OnEquip)});
                }
                break;

            case BaseItem.Category.ImageBook:
            case BaseItem.Category.Stuff:
            case BaseItem.Category.TaskProp:
                if(this.mGameItem.BaseItem.CanSell)
                    UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonSell"), OnSell) });
                break;

            case BaseItem.Category.TreasureBox:
            case BaseItem.Category.ScriptProp:
                if(this.mGameItem.BaseItem.CanSell)
                    UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonOpen"), OnOpenBox), new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonSell"), OnSell) });
                else
                    UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonOpen"), OnOpenBox)});
                break;
            case BaseItem.Category.ArmyPackage:
                if(this.mGameItem.BaseItem.CanSell)
                    UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonOpen"), OnOpenGiveArmy), new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonSell"), OnSell) });
                else
                    UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonOpen"), OnOpenGiveArmy) });
                break;
            case BaseItem.Category.BattleMedal:
                if(this.mGameItem.BaseItem.CanSell)
                    UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonUse"), OnOpenBattleMedal), new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonSell"), OnSell) });
                else
                    UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonUse"), OnOpenBattleMedal) });
                break;
            case BaseItem.Category.Other:
                break;
            case BaseItem.Category.VipCard:
                UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonUse"), OnUseVipCard) });
                break;
            default:
                break;
        }
        
    }

    protected override void RemoveTipButtonEvent()
    {
    }

    private void OnUse()//GameObject go)
    {
        Debug.Log(observedItem.BaseItem.Name + " now be use");
        if (RoleInfo.title < this.mGameItem.BaseItem.RankLevel)
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Prompt_RankTooLow"));
        else if((HeroBackpackPanelControl.GetInstance() != null && HeroListManager.mHeroList[HeroBackpackPanelControl.GetCurrentHeroIndex()].Level < this.mGameItem.BaseItem.UseLevel) || (HeroBackpackPanelControl.GetInstance() == null && HeroListManager.mHeroList[HeroLinkPackage.GetInstance().CurrentHeroIndex].Level < this.mGameItem.BaseItem.UseLevel))
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Prompt_LevelTooLow"));

        BpSingleItemOperReq bsior = new BpSingleItemOperReq();
        //if (backpack.IsAll)
        //    bsior.setIndex(this.index + 1);
        //else
        //{
        //    Debug.Log("this.index = " + this.index + "backpack.ItemsIndex[this.index] = " + backpack.ItemsIndex[this.index]);
        //    bsior.setIndex(backpack.ItemsIndex[this.index] + 1);
        //}
        ///static date
        bsior.setIndex(BackpackCache.GetAllIndex(this.index, backpack.Category) + 1);

        bsior.setCount(1);
        Utility.SendNetPacket(MSGID_C2S.C2S_USE_BACKPACK_REQ, bsior);
        //使用物品后Tip也会消失
        UIItemTip.ShowText(null);
        RemoveTipButtonEvent();
    }

    private void OnSell()//GameObject go)
    {
        sellNum = 1;
        UIItemTip.ShowText(null);
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        Debug.Log("this.mGameItem != null : " + this.mGameItem != null + "#########");
        string content = Global.Text.GetText("Question_BackpackSell0") + this.mGameItem.BaseItem.Name + Global.Text.GetText("Question_BackpackSell1") + this.mGameItem.BaseItem.SellMoney + this.mGameItem.BaseItem.SellMoneyDesc;//* this.mGameItem.ItemNum
        dbc.SetDialogBoxContent(content);
        dbc.ShowButton(true);
        dbc.ShowNumControl(true, this.mGameItem.ItemNum);
        dbc.SetNumChangeHandler(OnSellNumChanged);
        dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnSellEnsure);
        RemoveTipButtonEvent();
    }

    private void OnOpenGiveArmy()
    {
        GiveArmyReq request = new GiveArmyReq();
        request.setIndex(BackpackCache.GetAllIndex(this.index, backpack.Category) + 1);
        Utility.SendNetPacket(MSGID_C2S.C2S_OPEN_TMPARMYITEM_REQ, request);
        //使用物品后Tip也会消失
        UIItemTip.ShowText(null);
    }

    private void OnOpenBattleMedal()
    {
        if (RoleInfo.fightValue >= XMLManager.baseInfo.GetBaseInfo().MaxFightValue)
        {
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Prompt_FightPointFull"));
            return;
        }
        BattleCostItemUseReq request = new BattleCostItemUseReq();
        request.setIndex(BackpackCache.GetAllIndex(this.index, backpack.Category) + 1);
        Utility.SendNetPacket(MSGID_C2S.C2S_OPEN_BCITEM_REQ, request);
        //使用物品后Tip也会消失
        UIItemTip.ShowText(null);
    }

    private void OnUseVipCard()
    {
        VipCardReq request = new VipCardReq();
        request.setIndex(BackpackCache.GetAllIndex(this.index, backpack.Category) + 1);
        Utility.SendNetPacket(MSGID_C2S.C2S_USE_VIPCARD_REQ, request);
        //使用物品后Tip也会消失
        UIItemTip.ShowText(null);
    }


    private void OnOpenBox()
    {
        GetRewardBoxReq request = new GetRewardBoxReq();
        request.setBoxId(BackpackCache.GetAllIndex(this.index, backpack.Category) + 1);
        Utility.SendNetPacket(MSGID_C2S.C2S_OPEN_TREASUREBOX_REQ, request);
        //使用物品后Tip也会消失
        UIItemTip.ShowText(null);
    }

    private void OnEquip()//GameObject go)
    {
        //判断角色条件是否满足装备条件，不满足弹窗

        if (RoleInfo.title < this.mGameItem.BaseItem.RankLevel)
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Prompt_RankTooLow"));
        else if ((HeroBackpackPanelControl.GetInstance() != null && HeroListManager.mHeroList[HeroBackpackPanelControl.GetCurrentHeroIndex()].Level < this.mGameItem.BaseItem.UseLevel) || (HeroBackpackPanelControl.GetInstance() == null && HeroListManager.mHeroList[HeroLinkPackage.GetInstance().CurrentHeroIndex].Level < this.mGameItem.BaseItem.UseLevel))
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Prompt_LevelTooLow"));

        int heroIndex;
        if (HeroBackpackPanelControl.GetInstance() != null)
            heroIndex = HeroBackpackPanelControl.GetCurrentHeroIndex();
        else
        {
            heroIndex = HeroLinkPackage.GetInstance().CurrentHeroIndex;
            if (GUIManager.Instance.GetUIView(UIConfig.HeroPanel) == null)
            {
                GUIManager.Instance.AddUIView(UIConfig.HeroPanel);
                //GUIManager.Instance.SwapView(UIConfig.TipPanel);
            }
        }
        Equipment equip = mGameItem.BaseItem as Equipment;
        //Debug.Log("---------Equipment");
        if(equip == null)
            return;
        //Debug.Log("---------Equipment != null" + HeroListManager.mHeroList.Count);
        if (heroIndex >= 0 && heroIndex < HeroListManager.mHeroList.Count)
        {
            HeroCurInfo hci = HeroListManager.mHeroList[heroIndex];
            //Debug.Log("---------HeroListManager.mHeroList[heroIndex]");
            if (hci.Level >= mGameItem.BaseItem.UseLevel)
            {
                //考虑加一下限定，先判断下是否为 -1，是才能装备，另外必须在装备成功响应的函数中重置该值为-1
                //int mIndex;
                ////在分类中和在全部中要获取不同的index
                //if (backpack.IsAll)
                //    mIndex = this.index;
                //else
                //    mIndex = backpack.ItemsIndex[this.index];
                int mIndex = BackpackCache.GetAllIndex(this.index, backpack.Category);
                //使用时不需要减1了
                UIBackpack.EquipIndex = mIndex;//this.index;
                PutOnEquipForHeroReq request = new PutOnEquipForHeroReq();
                request.setHeroId(hci.ID);
                request.setBodyIndex((int)equip.Position);
                //服务器和客户端对应的index相差1
                request.setPackageIndex(mIndex + 1);
                //Debug.Log("---------MSGID_C2S.C2S_HERO_PUTON_REQ");
                Utility.SendNetPacket(MSGID_C2S.C2S_HERO_PUTON_REQ, request);
                AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhuangbei);
            }
        }
        UIItemTip.ShowText(null);
        RemoveTipButtonEvent();

    }

    private void OnEnhance()
    {
        if (GUIManager.Instance.GetUIView(UIConfig.EquipEnhancePanel) == null)
        {
            GUIManager.Instance.AddUIView(UIConfig.EquipEnhancePanel);
            GUIManager.Instance.GetUIView(UIConfig.EquipEnhancePanel).GetComponent<EquipEnhancePanelControl>().SwitchTo(-1, BackpackCache.GetAllIndex(this.index, UIBackpack.GetInstance().Category));
        }
        UIItemTip.ShowText(null);
    }

    private void OnSellEnsure(GameObject go)
    {
        BpSingleItemOperReq bsior = new BpSingleItemOperReq();
        //if (backpack.IsAll)
        //    bsior.setIndex(this.index + 1);
        //else
        //    bsior.setIndex(backpack.ItemsIndex[this.index] + 1);
        bsior.setIndex(BackpackCache.GetAllIndex(this.index, backpack.Category) + 1);

        bsior.setCount(sellNum);//(int)(this.mGameItem.ItemNum * 0.2f)
        Utility.SendNetPacket(MSGID_C2S.C2S_SELL_BACKPACK_REQ, bsior);
        Debug.Log(observedItem.BaseItem.Name + " will be sell");
    }


    private void OnSellNumChanged(int num)
    {
        sellNum = num;
        DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        string content = Global.Text.GetText("Question_BackpackSell0") + this.mGameItem.BaseItem.Name + Global.Text.GetText("Question_BackpackSell1") + this.mGameItem.BaseItem.SellMoney * num + this.mGameItem.BaseItem.SellMoneyDesc;
        dbc.SetDialogBoxContent(content);
    }
}
