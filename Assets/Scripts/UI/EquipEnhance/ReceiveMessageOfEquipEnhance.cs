using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;

public class ReceiveMessageOfEquipEnhance : ControlBase, EventManager.EventProcessInterface {

    public ReceiveMessageOfEquipEnhance()
        : base()
    {
        
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        
    }

    public void GetStoneAndCharmResp(MessageBody messageBody)
    {
        GetStoneLuckResp response = messageBody as GetStoneLuckResp;
        EquipEnhancePanelControl eeControl = EquipEnhancePanelControl.GetInstance();
        if (response != null && eeControl != null)
        {
            eeControl.StoneLuck(response.getStoneLuck());
        }
        if(GUIManager.Instance.GetUIView(UIConfig.BuyBoxPanel) != null)
            GUIManager.Instance.RemoveUIView(UIConfig.BuyBoxPanel);
    }

    public void BackpackEquipmentResp(MessageBody messageBody)
    {
        EnhanceItemListResp response = messageBody as EnhanceItemListResp;
        EquipEnhancePanelControl eeControl = EquipEnhancePanelControl.GetInstance();
        if (response != null && eeControl != null)
        {
            foreach (EnhanceItemInfo item in response.getList())
            {
                eeControl.BackpackEquipment.Add(new GameItemEx(item.getId(), item.getEnhanceLevel(), 1, item.getIndex()));
            }
            eeControl.RefreshBackpackEquipList();
        }
    }

    /// <summary>
    /// 装备强化等级变化后重新计算英雄各属性值；
    /// </summary>
    /// <param name="hci"></param>
    /// <param name="equip"></param>
    /// <param name="nowEnhancedLevel"></param>
    /// <param name="prevEnhancedLevel"></param>
    private void ReCaculateHeroAttributes(HeroCurInfo hci, Equipment equip, int nowEnhancedLevel, int prevEnhancedLevel = -1)
    {
        if (prevEnhancedLevel == -1)
            prevEnhancedLevel = nowEnhancedLevel - 1;
        int attackUp = 0;
        int defenceUp = 0;
        int commandUp = 0;
        EnhanceInfo enhanceInfoNow = XMLManager.Enhance.GetByLevel(nowEnhancedLevel);
        EnhanceInfo enhanceInfoPrev = XMLManager.Enhance.GetByLevel(prevEnhancedLevel);
        float enhanceFactorPrev = enhanceInfoPrev == null ? 0 : enhanceInfoPrev.EnhanceFactor;
        foreach (KeyValuePair<Equipment.Property, int> pair in equip.Properties)
        {
            if (pair.Value > 0)
            {
                switch (pair.Key)
                {
                    case Equipment.Property.Command:
                        commandUp = (int)(pair.Value * enhanceInfoNow.EnhanceFactor) - (int)(pair.Value * enhanceFactorPrev);
                        break;
                    case Equipment.Property.Damage:
                        attackUp = (int)(pair.Value * enhanceInfoNow.EnhanceFactor) - (int)(pair.Value * enhanceFactorPrev);
                        break;
                    case Equipment.Property.Armor:
                        defenceUp = (int)(pair.Value * enhanceInfoNow.EnhanceFactor) - (int)(pair.Value * enhanceFactorPrev);
                        break;
                    default:
                        break;
                }
            }
        }
        hci.RefreshInfo(hci.Level, hci.CurrExp, hci.Attack + attackUp, hci.Defense + defenceUp, hci.Command + commandUp, hci.Status);
    }

    public void EnhanceResp(MessageBody messageBody)
    {
        EnhanceItemResp response = messageBody as EnhanceItemResp;
        EquipEnhancePanelControl eeControl = EquipEnhancePanelControl.GetInstance();
        if (response != null)
        {
            Debug.Log(response.getId() + "-" + response.getIndex() + "-" + response.getEnhanceLevel() + "-" + response.getFlag());
            if (response.getId() != 0)
            {
                HeroCurInfo hero = HeroListManager.GetHeroInfo(response.getId());
                if (hero != null)
                {
                    int enhanceEquipId = -1;
                    foreach (int itemId in hero.EquipmentsInfo.Keys)
                    {
                        Equipment tmpEquip = XMLManager.Item.GetItemById(itemId) as Equipment;
                        if ((int)tmpEquip.Position == response.getIndex())
                        {
                            enhanceEquipId = itemId;
                            //提示条
                            string content = UITextConfig.Instance.GetUIText(response.getFlag() == 1 ? "EnhanceSuccess" : "EnhanceFail");
                            content = content.Replace("{equipment}", tmpEquip.ColorName);
                            content = response.getFlag() == 1 ? content.Replace("{enhancedLevel}", response.getEnhanceLevel().ToString()) : content.Replace("{itemName}", XMLManager.Item.GetItemById(XMLManager.Enhance.GetByLevel(response.getEnhanceLevel() + 1).FailureId).ColorName).Replace("{itemNum}", XMLManager.Enhance.GetByLevel(response.getEnhanceLevel() + 1).FailureNum.ToString());
                            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(content);
                            //提示条end
                            if (eeControl != null)
                                eeControl.EnhanceResult(response.getId() == 0 ? -1 : response.getId(), response.getIndex(), response.getEnhanceLevel(), response.getFlag());
                            break;
                        }
                    }
                    if (enhanceEquipId != -1)
                    {
                        hero.EquipmentsInfo[enhanceEquipId] = response.getEnhanceLevel();
                        //重新计算英雄各属性值
                        ReCaculateHeroAttributes(hero, XMLManager.Item.GetItemById(enhanceEquipId) as Equipment, hero.EquipmentsInfo[enhanceEquipId]);

                        if (eeControl != null)
                        {
                            if(response.getFlag() == 0)
                                eeControl.EnhanceFail(XMLManager.Enhance.GetByLevel(response.getEnhanceLevel() + 1));
                            eeControl.Deduct(XMLManager.Enhance.GetByLevel(response.getFlag() == 1 ? response.getEnhanceLevel() : response.getEnhanceLevel() + 1), response.getLuckNum());
                        }
                    }
                }
            }
            else
            {
                if (eeControl != null)
                {
                    foreach (GameItemEx giEx in eeControl.BackpackEquipment)
                    {
                        if (giEx.Index == response.getIndex())
                        {
                            if (response.getFlag() == 1)
                            {
                                giEx.EnhanceSuccess();
                            }
                            else
                            {
                                eeControl.EnhanceFail(XMLManager.Enhance.GetByLevel(response.getEnhanceLevel()));
                            }
                            eeControl.Deduct(XMLManager.Enhance.GetByLevel(response.getFlag() == 1 ? response.getEnhanceLevel() : response.getEnhanceLevel() + 1), response.getLuckNum());

                            //提示条
                            string content = UITextConfig.Instance.GetUIText(response.getFlag() == 1 ? "EnhanceSuccess" : "EnhanceFail");
                            content = content.Replace("{equipment}", giEx.BaseItem.ColorName);
                            content = response.getFlag() == 1 ? content.Replace("{enhancedLevel}", response.getEnhanceLevel().ToString()) : content.Replace("{itemName}", XMLManager.Item.GetItemById(XMLManager.Enhance.GetByLevel(response.getEnhanceLevel() + 1).FailureId).ColorName).Replace("{itemNum}", XMLManager.Enhance.GetByLevel(response.getEnhanceLevel() + 1).FailureNum.ToString());
                            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(content);
                            //提示条end

                            break;
                        }
                    }
                }
            }
        }
    }
}
