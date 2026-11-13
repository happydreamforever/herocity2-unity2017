using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ReceiveMessageOfGift :  ControlBase, EventManager.EventProcessInterface {

    public ReceiveMessageOfGift()
        : base()
    {
        
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        
    }

    public void OnCodeGiftGetResp(MessageBody messageBody)
    {
        ActiveCodeResp response = messageBody as ActiveCodeResp;
        if (response != null)
        {
            Debug.Log("OnCodeGiftGetResp---result: " + response.getResult());
        }
    }

    public void OnDailyGiftInfoResp(MessageBody messageBody)
    {
        Debug.Log("OnDailyGiftInfoResp");
        SuccessionGiftInfoResp response = messageBody as SuccessionGiftInfoResp;
        GiftPanelControl giftPanelControl = GiftPanelControl.GetInstance();

        if (response != null)
        {
             if (string.Compare(Application.loadedLevelName, "3_GameCity") == 0)
                EventManager.PostEvent(ObjectEvent.GIFT_TWINKLE, new GiftTwinkle{giftType = 0, hasGiftFlag = (response.getGetFlag() == 0) });
            Debug.Log("response.getGetGiftDay() = " + response.getGetGiftDay() + "response.getGetFlag() = " + response.getGetFlag());
            if (giftPanelControl != null)
            {
                giftPanelControl.SetDailyPanel(response.getGetGiftDay() - 1, response.getGetFlag() == 0 ? false : true);
            }
            //else
            //{
            //    if (response.getGetFlag() == 0)
            //    {
            //        Debug.Log("denglu -- qingqiu -- fanhui -- linshi ");
            //        if (RoleInfo.giftOpenFlag == 1)
            //        {
            //            RoleInfo.giftOpenFlag = 2;
            //            RoleInfo.giftDay = response.getGetGiftDay();
            //            RoleInfo.giftGetFlag = response.getGetFlag();
            //        }
            //        else if (RoleInfo.giftOpenFlag == 0)
            //        {
            //            if (string.Compare(Application.loadedLevelName, "3_GameCity") == 0 && (GUIManager.Instance.mUIViewDic != null))
            //            {
            //                //GUIManager.Instance.GetUIView(UIConfig.CityPanel).GetComponent<CityUIControl>().UpdateGiftBtn();
            //                GUIManager.Instance.AddUIView(UIConfig.GiftPanel);
            //                giftPanelControl = GUIManager.Instance.GetUIView(UIConfig.GiftPanel).GetComponent<GiftPanelControl>();
            //                giftPanelControl.SetDailyPanel(response.getGetGiftDay() - 1, response.getGetFlag() == 0 ? false : true);
            //            }
            //            else
            //            {
            //                RoleInfo.giftOpenFlag = 2;
            //                RoleInfo.giftDay = response.getGetGiftDay();
            //                RoleInfo.giftGetFlag = response.getGetFlag();
            //            }
            //        }
            //    }
            //}
        }
    }

    public void OnLevelGiftInfoResp(MessageBody messageBody)
    {
        Debug.Log("OnDailyGiftInfoResp");
        QueryCanGetGiftResp response = messageBody as QueryCanGetGiftResp;
        GiftPanelControl giftPanelControl = GiftPanelControl.GetInstance();
        if (response != null)
        {
            Debug.Log(response.getGot() + response.getCan() + response.getUnreach());
            string[] gots = response.getGot().Split(';');
            string[] cans = response.getCan().Split(';');
            string[] unreach = response.getUnreach().Split(';');
            bool hasLevelGift = false;
            int tmp;
            foreach (string s in cans)
            {
                if (int.TryParse(s, out tmp))
                {
                    hasLevelGift = true;
                    break;
                }
            }
            if (string.Compare(Application.loadedLevelName, "3_GameCity") == 0)
                EventManager.PostEvent(ObjectEvent.GIFT_TWINKLE, new GiftTwinkle { giftType = 1, hasGiftFlag = hasLevelGift });
            if (giftPanelControl != null)
            {
                giftPanelControl.SetLevelPanel(gots, cans, unreach);
            }
        }
    }

    public void OnGetGiftResp(MessageBody messageBody)
    {
        Debug.Log("OnGetGiftResp");
        GiftPanelControl giftPanelControl = GiftPanelControl.GetInstance();
        if(giftPanelControl != null)
            giftPanelControl.DailyGiftDoGet();
    }

    public void OnGetLevelGiftResp(MessageBody messageBody)
    {
        Debug.Log("OnGetLevelGiftResp");
        GiftPanelControl giftPanelControl = GiftPanelControl.GetInstance();
        if (giftPanelControl != null)
            giftPanelControl.LevelGiftDoGet();
    }

    public void OnQuerySpreadResp(MessageBody messageBody)
    {
        Debug.Log("ReceiveMessageOfGift.OnQuerySpreadResp");
        SpreadGiftQueryResp response = messageBody as SpreadGiftQueryResp;
        GiftPanelControl giftPanelControl = GiftPanelControl.GetInstance();
        if (response != null && giftPanelControl)
        {
            giftPanelControl.SetSpreadPanel(response.getSelfSpreadFlag());
        }
    }

    public void OnSpreadSetFlagResp(MessageBody messageBody)
    {
        Debug.Log("ReceiveMessageOfGift.OnSpreadSetFlagResp");
        GiftPanelControl giftPanelControl = GiftPanelControl.GetInstance();
        if (giftPanelControl)
        {
            giftPanelControl.SetSpreadPanel(1);
        }
    }

    public void OnSpreadGiftGotResp(MessageBody messageBody)
    {
        Debug.Log("ReceiveMessageOfGift.OnSpreadGiftGotResp");
        GiftPanelControl giftPanelControl = GiftPanelControl.GetInstance();
        if (giftPanelControl)
        {
            giftPanelControl.SetSpreadPanel(2);
        }
    }
}
