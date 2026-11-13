using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ReceiveMessageOfShop : ControlBase, EventManager.EventProcessInterface {

    public ReceiveMessageOfShop()
        : base()
    {
        //ios 和pc都不会报错的~~
#if UNITY_IPHONE && !UNITY_EDITOR && !PLATFORM_PP
        IAPBehaviour.Instance.verifyTransaction += VerifyTranaction;
#endif
    }

    private void VerifyTranaction(string pid, int amount, int price, string verifyStr)
    {
        APPVerifyReq request = new APPVerifyReq();
        request.setPid(pid);
        request.setAmount(amount);
        request.setPrice(price);
        request.setJsonDate(verifyStr);
        Utility.SendNetPacket(MSGID_C2S.C2S_IAP_VERIFY_TRANSACTION_REQ, request);
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        
    }

    public void OnGetItemListResp(MessageBody messageBody)
    {
        GetBuyTimesResp response = messageBody as GetBuyTimesResp;
        ShopPanelControl shopPanelControl = ShopPanelControl.GetInstance();
        ContractShopPanelControl contractShopPanelControl = ContractShopPanelControl.GetInstance();
        if (response != null)
        {
            Debug.Log(response.getCount());
            string[] rawStrs = response.getCount().Split(new char[]{';'}, System.StringSplitOptions.RemoveEmptyEntries);
            Dictionary<int, int> limitCount = new Dictionary<int, int>();
            foreach (string rawStr in rawStrs)
            {
                string[] pair = rawStr.Split(':');
                int tmpNo = 0;
                int tmpCount = 0;
                if (pair.Length == 2 && int.TryParse(pair[0], out tmpNo) && int.TryParse(pair[1], out tmpCount))
                {
                    limitCount.Add(tmpNo, tmpCount);
                }
            }
            if (shopPanelControl)
            {
                List<ShopItem> shopItems = new List<ShopItem>();
                List<ShopInfo> shopInfos = new List<ShopInfo>();
                if (shopPanelControl.panelType == ShopPanelControl.PanelType.Goods)
                    shopInfos = XMLManager.ShopInfo.GetAllGoods();
                else if (shopPanelControl.panelType == ShopPanelControl.PanelType.Recharge)
                    shopInfos = XMLManager.ShopInfo.GetAllRecharges();
                foreach (ShopInfo shopInfo in shopInfos)
                {
                    if (limitCount.ContainsKey(shopInfo.No))
                        shopItems.Add(new ShopItem(shopInfo.No, limitCount[shopInfo.No]));
                    else
                        shopItems.Add(new ShopItem(shopInfo));
                }
                shopPanelControl.RefreshList(shopItems);
            }
            else if (contractShopPanelControl)
            {
                List<ContractShopItem> shopItems = new List<ContractShopItem>();
                List<ContractShopInfo> shopInfos = new List<ContractShopInfo>();
                shopInfos = XMLManager.ContractShopInfo.GetTypeGoods((contractShopPanelControl.panelType));
                if (shopInfos != null)
                {
                    foreach (ContractShopInfo shopInfo in shopInfos)
                    {
                        if (limitCount.ContainsKey(shopInfo.No))
                            shopItems.Add(new ContractShopItem(shopInfo.No, limitCount[shopInfo.No]));
                        else
                            shopItems.Add(new ContractShopItem(shopInfo));
                    }
                }
                contractShopPanelControl.RefreshList(shopItems);
            }
        }
    }

    public void OnBuyGoodsResp(MessageBody messageBody)
    {
        BuyGoodsResp response = messageBody as BuyGoodsResp;
        ShopPanelControl shopPanelControl = ShopPanelControl.GetInstance();
        ContractShopPanelControl contractShopPanelControl = ContractShopPanelControl.GetInstance();
        if (response != null)
        {
            if (shopPanelControl)
            {
                shopPanelControl.SetLimitBuyNum(response.getNo(), response.getCount());
            }
            else if (contractShopPanelControl)
            {
                contractShopPanelControl.SetLimitBuyNum(response.getNo(), response.getCount());
            }
            Debug.Log("response.getCount() = " + response.getCount());
        }
    }

    public void VerifyTransactionResp(MessageBody messageBody)
    {
        APPVerifyResp response = messageBody as APPVerifyResp;
        if (response != null)
        {
            DialogBoxControl dialogBox = GUIManager.Instance.AddAndGetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
            if (dialogBox != null)
            {
                dialogBox.ShowButton(true, 1);
                dialogBox.SetDialogBoxTitle("");
                dialogBox.SetDialogBoxType(DialogBoxControl.Type.Prompt);
                if (response.getResult() == 1)
                    dialogBox.SetDialogBoxContent(Global.Text.GetText("Prompt_TransactSuccess"));
                else
                    dialogBox.SetDialogBoxContent(Global.Text.GetText("Prompt_TransactFailed"));      
            }
        }
        
    }
    /// <summary>
    /// 生成订单响应
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnGenerateBillResp(MessageBody messageBody)
    {
        ChargeServiceResp response = messageBody as ChargeServiceResp;
        ShopInfo shopInfo = XMLManager.ShopInfo.GetShopItemById(response.getItemId());
        Debug.Log("response.getInfo() = " + response.getInfo());
        //PPHelperLink.exchangeGoods(shopInfo.Price, response.getInfo(), shopInfo.Name, RoleInfo.roleId.ToString(), 0);
        PlatformLink.Pay(new ShopItem(shopInfo), response.getInfo());
    }

    public void OnNotifyTransactSuccessResp(MessageBody messageBody)
    {
        DialogBoxControl dialogBox = GUIManager.Instance.AddAndGetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        if (dialogBox != null)
        {
            dialogBox.ShowButton(true, 1);
            dialogBox.SetDialogBoxTitle("");
            dialogBox.SetDialogBoxType(DialogBoxControl.Type.Prompt);
            dialogBox.SetDialogBoxContent(Global.Text.GetText("Prompt_TransactSuccess"));
        }
    }
}
