using UnityEngine;
using System.Collections;

public class UIEquipmentItem : UIGameItem
{

    public UIEquipment equipManager;
    public Equipment.Slot slot;

    void Start()
    {
        equipManager = UIEquipment.GetInstance();

    }

    protected override GameItem observedItem
    {
        get
        {
            return (equipManager != null) ? equipManager.GetItem(slot) : null;
        }
    }

    protected override void AttachTipButtonEvent()
    {
        //GameObject[]  go = UIItemTip.GetFunctionButton(1);
        //UIEventListener.Get(go[0]).onClick += OnUnequip;
        //UIItemTip.SetButtonString = new string[] { UITextConfig.Instance.GetUIText("ItemInfoButtonUnequip") };
        UIItemTip.SetButtons(new ButtonEvent[] { new ButtonEvent(UITextConfig.Instance.GetUIText("ItemInfoButtonUnequip"), OnUnequip) });
    }

    protected override void RemoveTipButtonEvent()
    {
        //GameObject[] go = UIItemTip.GetFunctionButton(1);
        //UIEventListener.Get(go[0]).onClick -= OnUnequip;

    }

    protected override GameItem Replace(GameItem item)
    {
        return (item != null) ? equipManager.Replace(slot, item) : item;
    }

    protected override void SetDraggedItemIndex()
    {
        mDraggedItemIndex = -1;
    }

    protected override void SetItem(int index, GameItem gameItem)
    {

        if (!equipManager.HasEquipped(gameItem))
        {
            equipManager.Equip(gameItem);
        }
    }

    protected override void OnClick()
    {
        if (mGameItem != null)
        {
            AttachTipButtonEvent();
            if (mGameItem.BaseItem.Sort != BaseItem.Category.Equipment)
                UIItemTip.ShowText(mGameItem.BaseItem.GetFullDesc(0));
            else
            {
                Equipment equip = (Equipment)mGameItem.BaseItem;
                //exchange old suit to skill version,2014.1 one line 
                //EquipSuitInfo esi = XMLManager.EquipSuit.GetSuitById(equip.SetNo);
                EquipSuitInfoSkillVer esi = XMLManager.EquipSuit.GetSuitById(equip.SetNo);
                //end change
                if(esi != null)
                    UIItemTip.ShowTexts(new string[] { mGameItem.BaseItem.GetFullDesc(mGameItem.EnhancedLevel), esi.GetFullDesc(UIEquipment.GetInstance().CheckEquipSuit(equip)), equip.DescThird() });//esi.GetFullDesc(UIEquipment.GetInstance().CheckSuit(equip)) //exchange old suit to skill version,2014.1 one param
                else
                    UIItemTip.ShowTexts(new string[] { mGameItem.BaseItem.GetFullDesc(mGameItem.EnhancedLevel), equip.DescThird() });

            }
            //UIItemTip.
        }
        //如果装备格子为空，则弹出背包界面（英雄和背包分开）
        //else
        //{
        //    if(GUIManager.Instance.GetUIView(UIConfig.BackpackPanel) == null)
        //        GUIManager.Instance.AddUIView(UIConfig.BackpackPanel);
        //    //GUIManager.Instance.SwapView(UIConfig.TipPanel);
        //}
    }

    private void OnUnequip()//GameObject go)
    {
        int heroIndex = HeroBackpackPanelControl.GetCurrentHeroIndex();
        UIBackpack mUIBackpack = UIBackpack.GetInstance();

        if(BackpackCache.FindNextEmpty() != -1)
        {
            //发送卸下请求
            //服务器约定：发送指定部位-物品id ->返回背包中物品位置，或只返回成功（交由客户端自行处理）
            Equipment tmpEquip = this.mGameItem.BaseItem as Equipment;
            UIEquipment.GetInstance().UnequipIndex = this.slot;
            TakeOffEquipForHeroReq request = new TakeOffEquipForHeroReq();
            request.setBodyIndex((int)this.slot);
            request.setEquipId(this.mGameItem.BaseItem.ID);
            request.setHeroId(HeroListManager.mHeroList[heroIndex].ID);
            Debug.Log("Send ---MSGID_C2S.C2S_HERO_TAKEOFF_REQ---BodyIndex:" + request.getBodyIndex() + ";EquipId:" + request.getEquipId() + ";HeroId:" + request.getHeroId());
            Utility.SendNetPacket(MSGID_C2S.C2S_HERO_TAKEOFF_REQ, request);
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_zhuangbei);
        }
        else
        {
            GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
            DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            dbc.SetDialogBoxContent(Global.Text.GetText("Prompt_PackageIsFull"));
            dbc.ShowButton(true);
            dbc.ShowNumControl(false);
        }

        UIItemTip.ShowText(null);
        RemoveTipButtonEvent();
    }
}

