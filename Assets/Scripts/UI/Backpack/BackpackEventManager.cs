using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;
public class BackpackEventManager : ControlBase, EventManager.EventProcessInterface {

    
    public BackpackEventManager()
        : base()
    {
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        
    }


    public  void GetBackpackInfo(MessageBody messageBody)
    {
        Debug.Log("BackpackEventManager - GetBackpackInfo");
        RoleBackpackResp rbr = messageBody as RoleBackpackResp;
        if (rbr != null)
        {
            BackpackCache.ClearData();
            Debug.Log("BackpackCache.OccupyNum = " + BackpackCache.OccupyNum);
            foreach (Item item in rbr.getList())
            {
                GameItem gi = new GameItem(item.getId(), item.getEnhancedLevel(), item.getNum());
                BackpackCache.SetItem(item.getIndex() - 1, gi);
            }
            Debug.Log("Result ------ BackpackCache.OccupyNum = " + BackpackCache.OccupyNum);
        }
    }

    public void BackpackSingleItemOper(MessageBody messageBody)
    {
        BpSingleItemOperResp bsio = messageBody as BpSingleItemOperResp;
        Debug.Log("bsio.getCount() = " + bsio.getCount());
        if (bsio != null)
        {
            GameItem gi;
            if (bsio.getCount() >= 1)
                gi = new GameItem(BackpackCache.GetPackageItemByIndex(bsio.getIndex() - 1).BaseItem.ID, BackpackCache.GetPackageItemByIndex(bsio.getIndex() - 1).EnhancedLevel, bsio.getCount());
            else
                gi = null;
            BackpackCache.SetItem(bsio.getIndex() - 1, gi);
            GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
        }
    }

    public void OnVipCardUsed(MessageBody messageBody)
    {
        VipCardResp response = messageBody as VipCardResp;
        if (response != null)
        {
            GameItem gi;
            if (response.getCount() >= 1)
                gi = new GameItem(BackpackCache.GetPackageItemByIndex(response.getIndex() - 1).BaseItem.ID, BackpackCache.GetPackageItemByIndex(response.getIndex() - 1).EnhancedLevel, response.getCount());
            else
                gi = null;
            BackpackCache.SetItem(response.getIndex() - 1, gi);

            //更新RoleInfo中的VipNo和VipEndPoint
            RoleInfo.vipNo = response.getItemId();
            RoleInfo.vipEndPoint = response.getVipEndPoint();
            EventManager.PostEvent(ObjectEvent.VIPCARD_USED, null);
            //RoleInfo.vipEndPoint += XMLManager.VipCardInfo.GetVipCardById(response.getItemId()).Time * 24 * 3600 * 1000;
            //System.DateTime
        }
    }

    /// <summary>
    /// 使用临时兵种道具响应：、、、、~~~~先弹窗显示获得物品，再请求刷新背包
    /// </summary>
    /// <param name="messageBody"></param>
    public void GiveArmyUseResp(MessageBody messageBody)
    {
        GiveArmyResp response = messageBody as GiveArmyResp;
        if (response != null)
        {
            Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null);
            DialogBoxControl dialogBox = GUIManager.Instance.AddAndGetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            if (dialogBox != null)
            {
                dialogBox.ShowButton(true, 1);
                dialogBox.SetDialogBoxTitle("");
                dialogBox.SetDialogBoxType(DialogBoxControl.Type.Prompt);
                StringBuilder sb = new StringBuilder();
                GiveArmyInfo gai = XMLManager.GiveArmy.GetGiveArmyById(response.getNo());
                sb.Append(StrUtil.FormatStringByIndex(Global.Text.GetText("Prompt_GetArmy"), gai.GiveArmyNum.ToString(), XMLManager.ArmyInfo.GetArmyById(gai.ArmyId).getName()));
                //sb.Append(UITextConfig.Instance.GetUIText("ItemOpenGet"));
                dialogBox.SetDialogBoxContent(sb.ToString());
                //dialogBox.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, (GameObject go) => Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null));
                //dialogBox.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Close, (GameObject go) => Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null));
            }
        }
    }

    /// <summary>
    /// 使用战斗勋章道具响应：~~~~先弹窗显示获得物品，再请求刷新背包
    /// </summary>
    /// <param name="messageBody"></param>
    public void BattleMedalUseResp(MessageBody messageBody)
    {
        BattleCostItemUseResp response = messageBody as BattleCostItemUseResp;
        if (response != null)
        {
            Debug.Log("response.getFightPoint() = " + response.getFightPoint());
            RoleInfo.fightValue = response.getFightPoint();
            EventManager.PostEvent(ObjectEvent.FIGHTPOINT_RESUME, null);
            Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null);
        }
    }

    /// <summary>
    /// 打开宝箱响应：先弹窗显示获得物品，再请求刷新背包
    /// </summary>
    /// <param name="messageBody"></param>
    public void OpenTreasureBoxResp(MessageBody messageBody)
    {
        GetRewardBoxResp response = messageBody as GetRewardBoxResp;
        if (response != null)
        {
            List<DropItemEntity> dropItems = ControlManager.GetControl<FightLevelControl>().TransformDropStr(response.getItems());
            EventManager.PostEvent(ObjectEvent.BACKPACK_TREATUREBOX_OPEN, new DropItems { dropItems = dropItems });
            DialogBoxControl dialogBox = GUIManager.Instance.AddAndGetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            if (dialogBox != null)
            {
                dialogBox.ShowButton(true, 1);
                dialogBox.SetDialogBoxTitle("");
                dialogBox.SetDialogBoxType(DialogBoxControl.Type.Prompt);
                StringBuilder sb = new StringBuilder();
                sb.Append(UITextConfig.Instance.GetUIText("ItemOpenGet"));
                foreach (DropItemEntity item in dropItems)
                {
                    sb.Append(XMLManager.Item.GetItemById(item.DropItemNo).ColorName);
                    sb.Append("*");
                    sb.Append(item.DropItemNum.ToString());
                    sb.Append("; ");
                }
                dialogBox.SetDialogBoxContent(sb.ToString());
                dialogBox.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, (GameObject go) => Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null));
                dialogBox.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Close, (GameObject go) => Utility.SendNetPacket(MSGID_C2S.C2S_GET_BACKPACK_REQ, null));
            }
        }
    }

    public void BackpackExpend(MessageBody messageBody)
    {
        BackpackExpendResp ber = messageBody as BackpackExpendResp;
        UIBackpack mUIBackpack = UIBackpack.GetInstance();
        if (mUIBackpack != null)
        {
            mUIBackpack.OpenLock(ber.getCount());
            GUIManager.Instance.RemoveUIView(UIConfig.DialogBoxPanel);
        }
        BackpackCache.AppendActiveNum(ber.getCount());
    }

    public void UnequipItem(MessageBody messageBody)
    {
        TakeOffEquipForHeroResp takeOffResp = messageBody as TakeOffEquipForHeroResp;
        UIBackpack mUIBackpack = UIBackpack.GetInstance();
        UIEquipment mUIEquipment = UIEquipment.GetInstance();

        if (takeOffResp != null)///mUIBackpack && staticData化
        {

            int indexToPut = BackpackCache.FindNextEmpty();///mUIBackpack.FindNextEmptySlot(); staticData化
            if (indexToPut != -1)
            {
                //单个角色的话用下面两行就ok了，就怕服务器返回该消息前用户点击了其他英雄
                //GameItem gi = mUIEquipment.Unequip(mUIEquipment.UnequipIndex);
                //mUIBackpack.SetItem(indexToPut, gi);

                List<HeroCurInfo> heroInfoList = new List<HeroCurInfo>(HeroListManager.mHeroList);
                HeroCurInfo hero = null;
                foreach (HeroCurInfo hci in heroInfoList)
                {
                    if (takeOffResp.getHeroId() == hci.ID)
                    {
                        hero = hci;
                        break;
                    }
                }
                if (hero != null)
                {
                    hero.Attack = takeOffResp.getAttack();
                    hero.Defense = takeOffResp.getDefense();
                    hero.Command = takeOffResp.getCommand();
                    //-------强化级数介入-------
                    int beUequipedId = -1;
                    foreach (int itemId in hero.EquipmentsInfo.Keys)
                    {
                        Equipment tmpEquip = XMLManager.Item.GetItemById(itemId) as Equipment;
                        if (tmpEquip.Position == UIEquipment.GetInstance().UnequipIndex)
                        {
                            beUequipedId = itemId;
                            BackpackCache.SetItem(indexToPut, new GameItem(tmpEquip, hero.EquipmentsInfo[itemId]));
                            ///mUIBackpack.SetItem(indexToPut, new GameItem(tmpEquip, hero.EquipmentsInfo[itemId]));
                            break;
                        }
                    }
                    if(beUequipedId != -1)
                        hero.EquipmentsInfo.Remove(beUequipedId);
                    //END
                    if (HeroListManager.mHeroList[HeroBackpackPanelControl.GetCurrentHeroIndex()].ID == takeOffResp.getHeroId())
                    {
                        if (HeroBackpackPanelControl.GetInstance() != null)
                        {
                            HeroBackpackPanelControl.GetInstance().RefreshAttribute(HeroBackpackPanelControl.GetCurrentHeroIndex());
                            //-------强化级数介入-------
                            UIEquipment.GetInstance().BatchEquip(HeroListManager.mHeroList[HeroBackpackPanelControl.GetCurrentHeroIndex()].EquipmentsInfo);
                        }
                    }
                }
            }
        }
    }

    public void EquipItem(MessageBody messageBody)
    {
        PutOnEquipForHeroResp putOnResp = messageBody as PutOnEquipForHeroResp;
        UIEquipment mUIEquipment = UIEquipment.GetInstance();
        if (UIBackpack.EquipIndex > -1 && putOnResp != null)///mUIBackpack && 
        {
            ///GameItem gi = mUIBackpack.AllItems[UIBackpack.EquipIndex];
            GameItem gi = BackpackCache.GetPackageItemByIndex(UIBackpack.EquipIndex);
            //mUIBackpack.GetItem(UIBackpack.EquipIndex);
            //理论上显示图标只需要上下注释掉的两行，但由于考虑操作的速度和网络延迟等因素，则下面的比较保险。否则就在换装过程禁止点击
            //mUIBackpack.SetItem(UIBackpack.EquipIndex, mUIEquipment.Equip(gi));

            ///mUIBackpack.SetItem(UIBackpack.EquipIndex, null);
            BackpackCache.SetItem(UIBackpack.EquipIndex, null);

            List<HeroCurInfo> heroInfoList = new List<HeroCurInfo>(HeroListManager.mHeroList);
            HeroCurInfo hero = null;
            foreach (HeroCurInfo hci in heroInfoList)
            {
                if (putOnResp.getHeroId() == hci.ID)
                {
                    hero = hci;
                    break;
                }
            }
            if (hero != null)
            {
                hero.Attack = putOnResp.getAttack();
                hero.Defense = putOnResp.getDefense();
                hero.Command = putOnResp.getCommand();
                Equipment em = gi.BaseItem as Equipment;
                int beReplacedId = -1;
                if (em != null)
                {
                    Equipment.Slot equipSlot = em.Position;
                    //--------强化级数介入--------
                    if (hero.EquipmentsInfo == null)
                        hero.EquipmentsInfo = new Dictionary<int, int>();
                    foreach (int itemId in hero.EquipmentsInfo.Keys)
                    {
                        Equipment tmpEquip = XMLManager.Item.GetItemById(itemId) as Equipment;
                        if (tmpEquip.Position == equipSlot)
                        {
                            beReplacedId = itemId;
                            ///mUIBackpack.SetItem(UIBackpack.EquipIndex, new GameItem(tmpEquip, hero.EquipmentsInfo[itemId]));
                            BackpackCache.SetItem(UIBackpack.EquipIndex, new GameItem(tmpEquip, hero.EquipmentsInfo[itemId]));
                            break;
                        }
                    }
                    if (beReplacedId != -1)
                        hero.EquipmentsInfo.Remove(beReplacedId);
                    hero.EquipmentsInfo.Add(gi.BaseItem.ID, gi.EnhancedLevel);
                    //-------    end    --------
                    //如果还是当前换装英雄，则刷新英雄界面的属性数值和装备图标
                    int heroIndex;
                    if (HeroBackpackPanelControl.GetInstance() != null)
                    {
                        heroIndex = HeroBackpackPanelControl.GetCurrentHeroIndex();
                    }
                    else
                    {
                        heroIndex = HeroLinkPackage.GetInstance().CurrentHeroIndex;
                    }
                    if (HeroListManager.mHeroList[heroIndex].ID == putOnResp.getHeroId())//HeroBackpackPanelControl.GetCurrentHeroIndex();
                    {
                        if (HeroBackpackPanelControl.GetInstance() != null)
                        {
                            //heroIndex = HeroBackpackPanelControl.GetCurrentHeroIndex();
                            HeroBackpackPanelControl.GetInstance().RefreshAttribute(heroIndex);
                            //UIEquipment.GetInstance().BatchEquip(HeroListManager.mHeroList[HeroBackpackPanelControl.GetCurrentHeroIndex()].EquipmentsID);
                            //-------强化级数介入-------
                            UIEquipment.GetInstance().BatchEquip(HeroListManager.mHeroList[HeroBackpackPanelControl.GetCurrentHeroIndex()].EquipmentsInfo);
                        }      
                    }
                    
                }
            }
        }
    }
}

public class DropItems : EventManager.EventParamInterface
{
    public List<DropItemEntity> dropItems;
}
