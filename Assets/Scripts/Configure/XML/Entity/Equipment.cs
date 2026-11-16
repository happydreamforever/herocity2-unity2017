using UnityEngine;
using System.Collections;
using System;
using System.Text;
using System.Collections.Generic;

public class Equipment : BaseItem {

    public enum Slot
    {
        None = 0,
        Weapon = 1,
        Helm = 2,
        Clothes = 3,
        Necklace = 4,
        Bracers = 5,
        Ring = 6,
        _LastDoNotUse,

    }

    public enum Property
    {
        //Strength,
        //Constitution,
        //Agility,
        //Intelligence,
        Command = 1,
        Damage = 2,
        Armor = 3,
        //Crit,
        //Health,
        //Mana,
        //Other,
    }
	
//	private const int maxPosition = 6;
	
    private Slot position;
    private Dictionary<Property, int> properties;
    private int setNo;
	
	public Slot Position {
		get {
			return this.position;	
		}
	}

    public void AddProperty(Property property, int amount)
    {
        if (properties == null)
            properties = new Dictionary<Property, int>();
        if (!properties.ContainsKey(property))
            properties.Add(property, amount);
        else
            properties[property] = amount;
    }
    //TODO暴露权限过多（可修改集合）， 可尝试枚举接口
    public Dictionary<Property, int> Properties
    {
        get
        {
            return this.properties;
        }
    }

    public void SetPosition(string position)
    {
        int temp = Convert.ToInt32(position);
        if(temp >=0 && temp < (int)Slot._LastDoNotUse)
        {
            this.position = (Slot)temp;
        }
    }
	
    //public string Property1 {
    //    set {
    //        this.property1 = value;
    //    }
    //    get {
    //        return this.property1;
    //    }
    //}
    //public string Property2 {
    //    set {
    //        this.property2 = value;
    //    }
    //    get {
    //        return this.property2;
    //    }
    //}
	
    //public string Property3 {
    //    set {
    //        this.property3 = value;
    //    }
    //    get {
    //        return this.property3;
    //    }
    //}
	
    //public string Property4 {
    //    set {
    //        this.property4 = value;
    //    }
    //    get {
    //        return this.property4;
    //    }
    //}
	
    //public string Property5 {
    //    set {
    //        this.property5 = value;
    //    }
    //    get {
    //        return this.property5;
    //    }
    //}

    //public int PropNum1
    //{
    //    set
    //    {
    //        this.propNum1 = value;
    //    }
    //    get
    //    {
    //        return this.propNum1;
    //    }
    //}

    //public int PropNum2
    //{
    //    set
    //    {
    //        this.propNum2 = value;
    //    }
    //    get
    //    {
    //        return this.propNum2;
    //    }
    //}

    //public int PropNum3
    //{
    //    set
    //    {
    //        this.propNum3 = value;
    //    }
    //    get
    //    {
    //        return this.propNum3;
    //    }
    //}

    //public int PropNum4
    //{
    //    set
    //    {
    //        this.propNum4 = value;
    //    }
    //    get
    //    {
    //        return this.propNum4;
    //    }
    //}

    //public int PropNum5
    //{
    //    set
    //    {
    //        this.propNum5 = value;
    //    }
    //    get
    //    {
    //        return this.propNum5;
    //    }
    //}

    public int SetNo
    {
        set
        {
            this.setNo = value;
        }
        get
        {
            return this.setNo;
        }
    }

    public override string GetFullDesc()
    {
        return GetFullDesc(0);
    }

    public override string GetFullDesc(int enhancedLevel)
    {
        //return base.GetFullDesc();
        StringBuilder sb = new StringBuilder();

        sb.Append(ColorName + "\n");

        sb.Append(UITextConfig.Instance.GetUIText("EquipInfo" + this.Position.ToString()));
        sb.Append("\n");

        if (enhancedLevel >= 1)
        {
            sb.Append(UITextConfig.Instance.GetUIText("EnhancedLevel"));
            sb.Append("[FFA000]");
            sb.Append(enhancedLevel);
            sb.Append("[-]\n");
        }
        sb.Append("[BE1919]");
        foreach (KeyValuePair<Property, int> pair in properties)
        {
            if (pair.Value > 0)
            {
                sb.Append(UITextConfig.Instance.GetUIText("EquipInfo" + pair.Key.ToString()));
                if(enhancedLevel > 0 && enhancedLevel <= XMLManager.Enhance.MaxLevel())
                    sb.Append(" +" + (int)(pair.Value * (XMLManager.Enhance.GetByLevel(enhancedLevel).EnhanceFactor + 1)) + "\n");
                else
                    sb.Append(" +" + pair.Value + "\n");
            }
        }
        sb.Remove(sb.Length - 1, 1);
        sb.Append("[-]");
        //sb.Append(UITextConfig.Instance.GetUIText("ItemInfoPrice"));
        //sb.Append(this.SellMoney);

        //sb.Append(this.SellMoneyDesc);
        //sb.Append("\n");
        return sb.ToString();
    }

    public string DescThird()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(UITextConfig.Instance.GetUIText("ItemInfoPrice"));
        sb.Append(this.SellMoney);

        string currency = this.SellMoneyDesc;
        if (!string.IsNullOrEmpty(currency)) sb.Append(" ").Append(currency);
        
        if (this.UseLevel != 0)
        {
            sb.Append("\n");
            string useLevel = this.UseLevel.ToString();
            int heroIndex = HeroBackpackPanelControl.GetCurrentHeroIndex();
            if (HeroListManager.mHeroList.Count > heroIndex)
            {
                if (HeroListManager.mHeroList[0].Level < this.UseLevel)
                    useLevel = EncodeColor(useLevel, "[FF0000]");
            }
            sb.Append(UITextConfig.Instance.GetUIText("ItemInfoUseLevel") + useLevel);//this.UseLevel + UITextConfig.Instance.GetUIText("ItemInfoLevel"));
        }
        if (this.RankLevel != 0)
        {
            sb.Append("\n");
            string rankLevel = XMLManager.Titles.GetTitleInfo(this.RankLevel).Name;
            if (RoleInfo.title < this.RankLevel)
                rankLevel = EncodeColor(rankLevel, "[FF0000]");
            sb.Append(UITextConfig.Instance.GetUIText("ItemInfoRankLevel") + rankLevel);//XMLManager.Titles.GetTitleInfo(this.RankLevel).Name);
        }
        return sb.ToString();
    }

    public string EncodeColor(string content, string colorCode)
    {
        return colorCode + content + "[-]";
    }
}
