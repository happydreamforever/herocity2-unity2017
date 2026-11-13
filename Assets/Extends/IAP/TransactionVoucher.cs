using UnityEngine;
using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
//using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

[Serializable]
public class TransactionVoucher{

    public enum StatusEnum
    {
        None = 0,//无
        Paid_Notsubmit = 1,//已支付，未提交服务器
        Submited_Unsubstantiated = 2,//提交给服务器了，之后未得到响应
        Substantiated = 3//已支付并由服务器验证成功
    }
    protected StatusEnum status;
    private string productId;
    /// <summary>
    /// 商品ID，请求付费和服务器交易验证使用的参数
    /// </summary>
    public string ProductId
    {
        get { return productId; }
    }
    private int price;
    /// <summary>
    /// 该交易总价格
    /// </summary>
    public int Price
    {
        get { return price; }
    }
    private int amount;
    /// <summary>
    /// 商品数量，一般为1
    /// </summary>
    public int Amount
    {
        get { return amount; }
    }
    private string voucherData;
    /// <summary>
    /// 交易凭证串
    /// </summary>
    public string VoucherData
    {
        get { return voucherData; }
    }
	protected int size;

    public TransactionVoucher(StatusEnum status)
    {
		this.status = status;
	}
    public TransactionVoucher(StatusEnum status, string productId, int amount, string data, int size)
    {
		this.status = status;
        this.productId = productId;
		this.amount = amount;
		this.voucherData = data;
		this.size = size;
	}

    public StatusEnum Status
	{
		get
		{
			return this.status;
		}
		set
		{
			this.status = value;
		}
	}
	bool IsInvaild()
	{
		return this.voucherData.Trim().Length == 0 ? false:true;
	}
	public void SetVoucherData(string productId,int amount,string data,int size)
	{
		if(string.IsNullOrEmpty(voucherData))
		{
			this.voucherData = data.Substring(0,size);
			this.productId = productId;
			this.amount = amount;
            if(TransactionInfoManager.Instance.prices.ContainsKey(productId))
                this.price = TransactionInfoManager.Instance.prices[productId];
		}
	}
	
	public void Clear()
	{
		this.voucherData = null;
        this.status = StatusEnum.None;
	}
}

class TransactionInfoManager
{
    private static TransactionInfoManager mInstance;
    public static TransactionInfoManager Instance
    {
        get
        {
            if (mInstance == null)
                mInstance = new TransactionInfoManager();
            return mInstance;
        }
    }
    private bool isConnectServer = false;
    /// <summary>
    /// 在网络连接建立后（可能 需要验证登陆）后调用该索引器，以处理apple那边已成交但游戏服务器尚未处理的交易
    /// </summary>
    public bool IsConnectServer
    {
        set
        {
            if (!isConnectServer)
            {
                isConnectServer = true;
                HandleAllUnSubmitTransactions();
            }
        }
        get
        {
            return isConnectServer;
        }
    }
    private void HandleAllUnSubmitTransactions()
    {
        List<string> handledRecordMd5s = new List<string>();
        foreach ( KeyValuePair<string, TransactionVoucher> record in records)
        {
            if (record.Value.Status == TransactionVoucher.StatusEnum.Paid_Notsubmit)
            {
                IAPBehaviour.Instance.HandleVerifyTransaction(record.Value.ProductId, record.Value.Amount, record.Value.Price, record.Value.VoucherData);
                handledRecordMd5s.Add(record.Key);
            }
        }
        //暂时认为提交验证请求后就算是处理完一笔交易，即移除。实际上需要等待服务器发放道具后再删除完成的交易
        foreach (string recordKey in handledRecordMd5s)
        {
            records.Remove(recordKey);
        }
    }
    private const string fileName = "transactionRecords.bin";
    private Dictionary<string, TransactionVoucher> records = new SerializableDictionary<string, TransactionVoucher>();// Serializable
    public Dictionary<string, int> prices = new Dictionary<string,int>(); //productId -> single price
    public void AddTransactionRecord(TransactionVoucher transaction)
    {
        string md5Key = GetMd5Str(transaction.VoucherData);
        if (!records.ContainsKey(md5Key))
            records.Add(md5Key, transaction);
        else
            records[md5Key] = transaction;
    }

    public TransactionVoucher GetVoucherByVerifyData(string verifyData)
    {
        string md5Key = GetMd5Str(verifyData);
        if (records.ContainsKey(md5Key))
            return records[md5Key];
        return null;
    }

    public void UpdateTransaction(string md5, TransactionVoucher.StatusEnum status)
    {
        if (records.ContainsKey(md5))
        {
            records[md5].Status = status;
        }
    }

    public bool ContainsRecord(string verifyData)
    {
        return this.records.ContainsKey(GetMd5Str(verifyData));
    }

    public static string GetMd5Str(string strData)
    {
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(strData);
        MD5 md5 = MD5.Create();
        byte[] mdss = md5.ComputeHash(bytes);
        byte[] mds = md5.ComputeHash(mdss);
        string md5Str = "";
        for (int i = 0; i < mds.Length; i++)
        {
            md5Str = md5Str + mds[i].ToString("X");
        }
        return md5Str;
    }
    //save
    public void SaveTransactionRecord()
    {
        string rootPath = "";
#if UNITY_IPHONE
         rootPath = Application.persistentDataPath;
#elif UNITY_STANDALONE_WIN || UNITY_EDITOR
        rootPath = Application.dataPath + "/../../AssetBundle";
#endif
        using (FileStream fileStream = new FileStream(rootPath + "/" + fileName, FileMode.Create))
            {
                //XmlSerializer xmlFormatter = new XmlSerializer(typeof(SerializableDictionary<string, TransactionVoucher>));
                //xmlFormatter.Serialize(fileStream, this.records);
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fileStream, this.records);
            }


    }
    //load
    public void LoadTransactionRecord()
    {
        string rootPath = "";
#if UNITY_IPHONE
         rootPath = Application.persistentDataPath;
#elif UNITY_STANDALONE_WIN || UNITY_EDITOR
        rootPath = Application.dataPath + "/../../AssetBundle";
#endif
        if (!System.IO.File.Exists(rootPath + "/" + fileName))
            return;
        using (FileStream fileStream = new FileStream(rootPath + "/" + fileName, FileMode.Open))
        {
            //XmlSerializer xmlFormatter = new XmlSerializer(typeof(SerializableDictionary<string, TransactionVoucher>));
            //this.records = (SerializableDictionary<string, TransactionVoucher>)xmlFormatter.Deserialize(fileStream);
            this.records.Clear();
            BinaryFormatter bf = new BinaryFormatter();
            this.records = bf.Deserialize(fileStream) as SerializableDictionary<string, TransactionVoucher>;
        }
    }
}
