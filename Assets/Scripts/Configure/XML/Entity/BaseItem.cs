using UnityEngine;
using System.Collections;
using System.Text;

public class BaseItem {
	public enum Category {
		UnKnown = 0,
		Equipment = 1,
		ImageBook = 2,
		Stuff = 3,
		TaskProp = 4,
		TreasureBox = 5,
		ScriptProp = 6,
        Other = 7,
        ArmyPackage = 8,
        BattleMedal = 9,
        MagicItem = 10,
        Chip = 11,
        VipCard = 12
	}
	
	public enum Quality
	{
		Normal = 1,
		Superior = 2,
		Crafted = 3,
		Epic = 4,
		Legendary = 5,	// Flash export doesn't support Enum.GetNames :(
	}
	
	public enum Currency {
		Coin = 1,
		Wood = 2,
		Mercury = 3,
		Brenstone = 4,
		Jewel = 5
	}
	private string name;
	private int id;
	private Category sort;// property's category
	private string iconID; // icon id
	private string desc; // a format like "Desc_8位数字（道具ID）"
	private Quality quality;
	private int useLevel;
	private int rankLevel;
	private int stackNum;//max number per grid
	private Currency purchaseType;
	private int purchaseMoney;
	private bool canSell;
	private Currency sellType;
	private int sellMoney;
	private int needKey;
	
	public string Name {
		set {
			this.name = value;	
		}
		get {
			return this.name;	
		}
	}
	
	public int ID {
		set {
			//if(value > 10000000 && value < 99999999)
				this.id = value;
		}
		get {
			return this.id;	
		}
	}
	
	public Category Sort {
		get {
			return this.sort;
		}	
	}
	
	public void SetSort(int sort)
	{
		if (sort >= 1 && sort <= 12)
			this.sort = (Category)sort;
	}
	
	public string IconID {
		set {
			//if(value > 10000000 && value < 99999999)
				this.iconID = value;
		}
		get {
			return this.iconID;	
		}
	}
	
	public string Desc {
		set {
			//if(value.Contains("Desc_"))
				this.desc = value;
		}
		get {
			return this.desc;	
		}
	}
	
	public Quality GetQuality()
	{
		return 	this.quality;
	}
	
	public void SetQuality(int quality)
	{
		if (quality	>=1 && quality <= 5)
		{
			this.quality = (Quality)quality;	
		}
	}
	
	public int UseLevel {
		set {
			if (value >= 0 && value <= 200)
				this.useLevel = value;
		}
		get {
			return this.useLevel;
		}
	}
	
	//need review the document
	public int RankLevel {
		set {
			this.rankLevel = value;	
		}
		get {
			return this.rankLevel;	
		}
	}
	
	public int StackNum {
		set {
			if(value >= 1 && value <= 99)
				this.stackNum = value;
		}
		get {
			return this.stackNum;	
		}
	}
	
	public Currency PurchaseType {
		get {
			return this.purchaseType;	
		}
	}
	
	public void SetPurchaseType(int purchaseType)
	{
		if (purchaseType >= 1 && purchaseType <=5)
			this.purchaseType = (Currency)purchaseType;
	}
	
	public int PurchaseMoney {
		set {
			if (value >=0 && value <= 2147483647) 
				this.purchaseMoney = value;
		}
		
		get {
			return this.purchaseMoney;	
		}
	}
	
	public bool CanSell
	{
		get {
			return this.canSell;
		}	
	}
	
	public void SetCanSell (byte canSell)
	{
        //0 可出售1 不可出售
		switch (canSell) {
		case 0:
			this.canSell = true;
			break;
		case 1:
			this.canSell = false;
			break;
		}
        //UITextConfig.Instance.GetUIText();
	}

	public Currency SellType {
		get {
			return this.sellType;	
		}
	}
	
	public void SetSellType(int sellType)
	{
		if (sellType >= 1 && sellType <=5)
			this.sellType = (Currency)sellType;
	}
	
	public int SellMoney {
		set {
			if (value >=0 && value <= 2147483647) 
				this.sellMoney = value;
		}
		
		get {
			return this.sellMoney;	
		}
	}
	
	public int NeedKey
	{
		set {
			if ((value >= 10000000 && value <= 99999999) || value == 0)
				this.needKey = value;
		}
		
		get {
			return this.needKey;
		}
	}

    public string QualityColor
    {
        get
        {
            string color;
            switch (quality)
            {
                case Quality.Normal:
                    color = "White";
                    break;
                case Quality.Superior:
                    color = "Green";
                    break;
                case Quality.Crafted:
                    color = "Blue";
                    break;
                case Quality.Epic:
                    color = "Purple";
                    break;
                case Quality.Legendary:
                    color = "Orange";
                    break;
                default:
                    color = "White";
                    break;
            }
            return color;
        }
    }

    public string SellMoneyDesc
    {
        
        get
        {
            string currencyName;
            switch (this.sellType)
            {
                case Currency.Coin:
                    currencyName = UITextConfig.Instance.GetUIText("ItemInfoCoin");
                    break;
                case Currency.Wood:
                    currencyName = UITextConfig.Instance.GetUIText("ItemInfoWood");
                    break;
                case Currency.Mercury:
                    currencyName = UITextConfig.Instance.GetUIText("ItemInfoMercury");
                    break;
                case Currency.Brenstone:
                    currencyName = UITextConfig.Instance.GetUIText("ItemInfoBrenstone");
                    break;
                case Currency.Jewel:
                    currencyName = UITextConfig.Instance.GetUIText("ItemInfoJewel");
                    break;
                default:
                    currencyName = "";
                    break;

            }
            return currencyName;
        }
    }

    public string ColorName
    {
        get
        {
            string color;
            switch (this.quality)
            {
                case Quality.Normal:
                    color = "[BCB6B6]";
                    break;
                case Quality.Superior:
                    color = "[78BB30]";
                    break;
                case Quality.Crafted:
                    color = "[30A9BB]";
                    break;
                case Quality.Epic:
                    color = "[7153BE]";
                    break;
                case Quality.Legendary:
                    color = "[BB8230]";
                    break;
                default:
                    color = "[FFFFFF]";
                    break;
            }
            return color  + this.name + "[-]";
        }
    }

    public virtual string GetFullDesc()
    {
        return GetFullDesc(0);
    }

    public virtual string GetFullDesc(int enhancedLevel)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append(ColorName + "\n");

        string sortName = UITextConfig.Instance.GetUIText("ItemInfo" + sort.ToString());
        switch (sort)
        {
            case Category.UnKnown:
                sortName = UITextConfig.Instance.GetUIText("");
                break;
            case Category.Equipment:
                sortName = UITextConfig.Instance.GetUIText("ItemInfoEquipment");
                break;
            case Category.ImageBook:
                sortName = UITextConfig.Instance.GetUIText("ItemInfoImageBook");
                break;
            case Category.Stuff:
                sortName = UITextConfig.Instance.GetUIText("ItemInfoStuff");
                break;
            case Category.TaskProp:
                sortName = UITextConfig.Instance.GetUIText("ItemInfoTaskProp");
                break;
            case Category.TreasureBox:
                sortName = UITextConfig.Instance.GetUIText("ItemInfoTreasureBox");
                break;
            case Category.ScriptProp:
                sortName = UITextConfig.Instance.GetUIText("ItemInfoScriptProp");
                break;
            default:
                //sortName = "";
                break;
        }
        sb.Append(sortName);
        sb.Append("\n");
        sb.Append("[" + NGUITools.EncodeColor(Color.white) + "]");
        sb.Append(this.desc);
        sb.Append("[-]\n");
        sb.Append(UITextConfig.Instance.GetUIText("ItemInfoPrice"));
        if (canSell)
        {
            sb.Append(this.sellMoney);
            string currency = this.SellMoneyDesc;
            if (!string.IsNullOrEmpty(currency)) sb.Append(" ").Append(currency);
        }
        else
            sb.Append(UITextConfig.Instance.GetUIText("ItemInfoCanntSell"));
        //sb.Append("\n");
//        if (this.useLevel != 0)
//            sb.Append("使用等级 " + this.useLevel + "级");
	
		return sb.ToString();
    }

}
