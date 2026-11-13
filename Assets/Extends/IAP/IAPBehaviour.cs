using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Text;

public class IAPBehaviour : MonoBehaviour {
	
	private static IAPBehaviour mInstance;
	public static IAPBehaviour Instance
	{
		get{
			if(mInstance == null)
			{
				mInstance = UnityEngine.Object.FindObjectOfType(typeof(IAPBehaviour)) as IAPBehaviour;
			}
			if(mInstance == null)
			{
				GameObject iapObejct = new GameObject("IAPManager");
				UnityEngine.Object.DontDestroyOnLoad(iapObejct);
				mInstance = iapObejct.AddComponent<IAPBehaviour>();
                //取一下本地保存的交易未完成数据
                TransactionInfoManager.Instance.LoadTransactionRecord();
			}
			return mInstance;
		}
	}
	
	public Action<List<IAPProductInfo>> getProductsInfoHandle;
    public Action<string, int, int, string> verifyTransaction;
	
	void Awake()
	{
		if(mInstance == null)
			mInstance = this;
#if UNITY_IPHONE && !UNITY_EDITOR
		IAPPlugin._initIAP();
		IAPPlugin._setUnityObejctName(this.gameObject.name);
#endif
	}
	
	public void GetProductsInfo(List<string> pids)
	{
		StringBuilder sb = new StringBuilder();
		foreach(string pid in pids)
		{
            sb.Append(pid);
			sb.Append(';');
		}
		sb.Remove(sb.Length-1,1);
#if UNITY_IPHONE && !UNITY_EDITOR
		IAPPlugin._getProductsInfo(sb.ToString());
#endif
	}
	
	public void PayForProduct(string pid, int num)
	{
#if UNITY_IPHONE && !UNITY_EDITOR
		IAPPlugin._payForProduct(pid, num);
#endif
		
	}
	
	public void HandleVerifyTransaction(string pid, int amount, int price, string transactionData)
	{
        if (verifyTransaction != null)
        {
            verifyTransaction(pid, amount, price, transactionData);
            TransactionInfoManager.Instance.UpdateTransaction(TransactionInfoManager.GetMd5Str(transactionData), TransactionVoucher.StatusEnum.Submited_Unsubstantiated);
            //update状态为Submited_Unsubstantiated
        }
	}
	
	/// <summary>
	/// Gets the products info resp.
	/// </summary>
	/// <param name='pInfos'>
	/// P infos. ID&Price&Title&Description&LocalizedPriceDes#
	/// </param>
	void Message_ProductsInfo(string pInfos)
	{
        string[] productInfosRaw = pInfos.Split(new char[] { '#' }, StringSplitOptions.RemoveEmptyEntries);
		List<IAPProductInfo> productInfos = new List<IAPProductInfo>();
		foreach(string productInfoRaw in productInfosRaw)
		{
            string[] productInfo = productInfoRaw.Split(new char[] { '&' }, StringSplitOptions.RemoveEmptyEntries);
			if(productInfo.Length >= 5) 
			{
				productInfos.Add(new IAPProductInfo(productInfo[0], productInfo[2],productInfo[3], productInfo[1], productInfo[4]));
                if (TransactionInfoManager.Instance.prices.ContainsKey(productInfo[0]))
                    TransactionInfoManager.Instance.prices[productInfo[0]] =Mathf.CeilToInt(float.Parse(productInfo[1]));
                else
                    TransactionInfoManager.Instance.prices.Add(productInfo[0], Mathf.CeilToInt(float.Parse(productInfo[1])));
			}
		}
        productInfos.Sort();
		if(getProductsInfoHandle != null)
			getProductsInfoHandle(productInfos);
	}
	
    //static void Message_VerifyTransaction(int amount, int dataLength, string pid, string transactionData)
    //{
    void Message_VerifyTransaction(string rawStr){
        string[] splitStr = rawStr.Split(new string[] { "[divi]" }, StringSplitOptions.RemoveEmptyEntries);
        int amount = int.Parse(splitStr[0]);
        int dataLength = int.Parse(splitStr[1]);
        string pid = splitStr[2];
        string transactionData = splitStr[3];

        //去除最后一个回车符（如果有的话）
        if (transactionData.Length > 0 && transactionData[transactionData.Length - 1] == '\n')
        {
            transactionData = transactionData.Substring(0, transactionData.Length - 1);
            dataLength--;
        }
        TransactionVoucher voucher = TransactionInfoManager.Instance.GetVoucherByVerifyData(transactionData);
        int price = 0;
        if (voucher != null)
            price = voucher.Price;
        else
        {
            voucher = new TransactionVoucher(TransactionVoucher.StatusEnum.Paid_Notsubmit);
            voucher.SetVoucherData(pid, amount, transactionData, dataLength);
            TransactionInfoManager.Instance.AddTransactionRecord(voucher);
        }
        Instance.HandleVerifyTransaction(voucher.ProductId, voucher.Amount, voucher.Price * voucher.Amount, voucher.VoucherData);
	}
}

public class IAPProductInfo : IComparable<IAPProductInfo>
{
	private string pId;
	private string title;
	private string desc;
	private string price;
	private string priceDesc;
	public string PId {
		get {
			return this.pId;
		}
	}
	public string Title {
		get {
			return this.title;
		}
	}
	public string Desc {
		get {
			return this.desc;
		}
	}
	
	public string Price {
		get {
			return this.price;	
		}
	}
	
	public string PriceDesc {
		get {
			return this.priceDesc;
		}
	}
	
	public IAPProductInfo(string pId, string title, string desc, string price, string priceDesc)
	{
		this.pId = pId;
		this.title = title;
		this.desc = desc;
		this.price = price;
		this.priceDesc = priceDesc;
	}

    public int CompareTo(object obj)
    {
        throw new NotImplementedException();
    }

    int IComparable<IAPProductInfo>.CompareTo(IAPProductInfo other)
    {
        if (float.Parse(this.price) < float.Parse(other.Price))
            return -1;
        else if (float.Parse(this.price) > float.Parse(other.Price))
            return 1;
        else
            return 0;
        //throw new NotImplementedException();
    }
}
