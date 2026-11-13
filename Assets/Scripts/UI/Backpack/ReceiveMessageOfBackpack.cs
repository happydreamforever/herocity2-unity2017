using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ReceiveMessageOfBackpack : ControlBase, EventManager.EventProcessInterface {


    public ReceiveMessageOfBackpack()
        : base()
    {
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        
    }


    public  void GetBackpackInfo(MessageBody messageBody)
    {
        RoleBackpackResp rbr = messageBody as RoleBackpackResp;
        if (rbr != null)
        {
            BackpackCache.ClearData();
            foreach (Item item in rbr.getList())
            {
                GameItem gi = new GameItem(item.getId(), item.getEnhancedLevel(), item.getNum());
                BackpackCache.SetItem(item.getIndex() - 1, gi);
            }
        }
    }

    public void BackpackSingleItemOper(MessageBody messageBody)
    {
        BpSingleItemOperResp bsio = messageBody as BpSingleItemOperResp;
        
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