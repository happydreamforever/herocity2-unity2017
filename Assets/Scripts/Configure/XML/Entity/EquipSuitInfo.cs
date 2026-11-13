using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class EquipSuitInfo 
{
    private int id;
    private string name;

    private Dictionary<int, Dictionary<Equipment.Property, int>> suitProps;

    public int ID
    {
        set
        {
            this.id = value;
        }
        get 
        {
            return this.id;
        }
    }

    public string Name
    {
        set
        {
            this.name = value;
        }
        get
        {
            return this.name;
        }
    }

    public void AddSuitProp(int condition, Equipment.Property property, int amount)
    {
        if (suitProps == null)
            suitProps = new Dictionary<int, Dictionary<Equipment.Property, int>>();
        if(!suitProps.ContainsKey(condition))
            suitProps.Add(condition, new Dictionary<Equipment.Property, int>());
        suitProps[condition].Add(property, amount);
    }

    public int MinCondition
    {
        get
        {
            int min = (int)Equipment.Slot._LastDoNotUse;
            foreach (int value in suitProps.Keys)
            {
                if (value < min)
                    min = value;
            }
            return min;
        }
    }

    public string GetFullDesc(int condition)
    {
        StringBuilder sb = new StringBuilder();
        string colorCode = "[" + NGUITools.EncodeColor(Color.green) + "]";
        bool colorEnd = true;
        if (condition > MinCondition)
        {
            colorEnd = false;
            sb.Append(colorCode);
        }
        sb.Append(name + "\n");
        
        foreach (KeyValuePair<int, Dictionary<Equipment.Property, int>> condProp in suitProps)
        {
            bool first = true;
            foreach (KeyValuePair<Equipment.Property, int> prop in condProp.Value)
            {
                if (condition >= condProp.Key)
                {
                    if (colorEnd == true)
                    {
                        sb.Append(colorCode);
                    }
                    if (first)
                    {
                        Debug.Log("first --- color " + condProp.Key);
                        sb.Append(condProp.Key + UITextConfig.Instance.GetUIText("EquipInfoSuit"));
                        first = false;
                    }
                    else
                    {
                        sb.Append(' ', 12);
                    }
                    sb.Append(UITextConfig.Instance.GetUIText("EquipInfo" + prop.Key.ToString()));
                    sb.Append(" +" + prop.Value + "\n");
                }
                else
                {
                    if (colorEnd == false)
                    {
                        sb.Append("[-]");
                    }
                    if (first)
                    {
                        Debug.Log("first --- uncolor " + condProp.Key);
                        sb.Append(condProp.Key + UITextConfig.Instance.GetUIText("EquipInfoSuit"));
                        first = false;
                    }
                    else
                    {
                        sb.Append(' ', 12);
                    }
                    sb.Append(UITextConfig.Instance.GetUIText("EquipInfo" + prop.Key.ToString()));
                    sb.Append(" +" + prop.Value + "\n");
                }
            }
        }
        sb.Remove(sb.Length - 1, 1);
        if (colorEnd == false)
            sb.Append("[-]");
        return sb.ToString();
    }
}
