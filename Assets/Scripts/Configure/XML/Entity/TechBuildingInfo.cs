using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TechBuildingInfo
{
    public enum Cost
    {
        Gold,
        Wood,
        Rock,
        Crystal
    }
    private int no;

    public int No
    {
        get { return no; }
        set { no = value; }
    }
    private string name;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    private int technologyType;

    public int TechnologyType
    {
        get { return technologyType; }
        set { technologyType = value; }
    }
    private string desc;

    public string Desc
    {
        get { return desc; }
        set { desc = value; }
    }
    private int level;

    public int Level
    {
        get { return level; }
        set { level = value; }
    }
    private int nextLevelNo;

    public int NextLevelNo
    {
        get { return nextLevelNo; }
        set { nextLevelNo = value; }
    }
    private int propertyType1;

    public int PropertyType1
    {
        get { return propertyType1; }
        set { propertyType1 = value; }
    }
    private int value1;

    public int Value1
    {
        get { return value1; }
        set { value1 = value; }
    }
    private int propertyType2;

    public int PropertyType2
    {
        get { return propertyType2; }
        set { propertyType2 = value; }
    }
    private int value2;

    public int Value2
    {
        get { return value2; }
        set { value2 = value; }
    }
    private Dictionary<Cost, int> costSources = new Dictionary<Cost, int>();

    public Dictionary<Cost, int> CostSources
    {
        get { return costSources; }
    }

    public void AddCostSource(Cost type, int value)
    {
        if (value > 0)
        {
            if (costSources.ContainsKey(type))
                costSources[type] = value;
            else
                costSources.Add(type, value);
        }
    }

    private int needHonor;

    public int NeedHonor
    {
        get { return needHonor; }
        set { needHonor = value; }
    }

    private string imgIcon;

    public string ImgIcon
    {
        get { return imgIcon; }
        set { imgIcon = value; }
    }

    public TechBuildingInfo NextLevelInfo
    {
        get
        {
            return XMLManager.TechBuildingInfos.GetInfoByNo(this.nextLevelNo);
        }
    }
}
