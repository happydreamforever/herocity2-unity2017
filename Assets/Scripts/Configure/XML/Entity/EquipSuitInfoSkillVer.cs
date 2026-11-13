using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class EquipSuitInfoSkillVer
{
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
    private List<int> equipmentIds = new List<int>();
    private bool sort = false;
    public void AddSuitEquipmentId(int equipmentId)
    {
        if (!equipmentIds.Contains(equipmentId))
            equipmentIds.Add(equipmentId);
    }
    //public List<int> EquipmentIds
    //{
    //    get { return equipmentIds; }
    //    set { equipmentIds = value; }
    //}
    private string desc;

    public string Desc
    {
        get { return desc; }
        set { desc = value; }
    }

    public string GetFullDesc(List<int> equipmentIds)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("[E16A28]" + Name + (equipmentIds == null ? ("(1/" + this.equipmentIds.Count + ")[-]\n") : ("(" + equipmentIds.Count + "/" + this.equipmentIds.Count + ")[-]\n")));
        //string num = equipmentIds == null ? "[-]\n" : ("(" + equipmentIds.Count + "/" + this.equipmentIds.Count + ")[-]\n");
        //sb.Append(num);
        if (equipmentIds == null)
            equipmentIds = new List<int>();
        if (!sort)
        {
            this.equipmentIds.Sort(SortById);
            sort = true;
        }
        sb.Append("\n");
        foreach (int equipmentId in this.equipmentIds)
        {
            //Debug.Log(equipmentId);
            //sb.Append(" ");
            sb.Append((equipmentIds.Contains(equipmentId) ? "[5E1093]" : ("[" + NGUITools.EncodeColor(Color.grey) + "]")) + XMLManager.Item.GetItemById(equipmentId).Name + "[-]\n");
        }
        sb.Append("\n");
        sb.Append((this.equipmentIds.Count == equipmentIds.Count ? "[E16A28]" : ("[" + NGUITools.EncodeColor(Color.grey) + "]" )) + UITextConfig.Instance.GetUIText("EquipInfoSuitEffect")+ desc + "[-]");
        return sb.ToString();
    }

    public static int SortById(int a, int b)
    {
        if (a == null || b == null)
        {
            return 0;
        }
        if (a > b)
            return 1;
        else if (a < b)
            return -1;
        else
            return 0;
    }
}
