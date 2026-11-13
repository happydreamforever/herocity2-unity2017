using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;

public class NewMagicTowerCollocateControl : MonoBehaviour {
    private GameObject MagicItem0 = null;
    private GameObject MagicItem1 = null;
    private GameObject MagicItem2 = null;
	// Use this for initialization
    void Awake()
    {
        MagicItem0 = transform.Find("pos/MagicItem0").gameObject;
        MagicItem1 = transform.Find("pos/MagicItem1").gameObject;
        MagicItem2 = transform.Find("pos/MagicItem2").gameObject;
    }

    void Start()
    {
        //监听配置技能事件
        UIEventListener.Get(MagicItem0).onClick += OnButtonClick;
        UIEventListener.Get(MagicItem1).onClick += OnButtonClick;
        UIEventListener.Get(MagicItem2).onClick += OnButtonClick;

        UIEventListener.Get(MagicItem0).onDrop += OnSkillDrop;
        UIEventListener.Get(MagicItem1).onDrop += OnSkillDrop;
        UIEventListener.Get(MagicItem2).onDrop += OnSkillDrop;
        RefreshControl();
    }
    /// <summary>
    /// 刷新界面
    /// </summary>
    public void RefreshControl()
    {
        //Debug.Log("3？..............");
        if (!NGUITools.GetActive(gameObject))
            return;
        Dictionary<int, SkillInfo> levelUpEquipedSkills = new Dictionary<int, SkillInfo>();
        foreach (int key in NewMagicTowerModel.Instance.CollocateSkill.Keys)
        {
            GameObject item = null;
            if (key == 1)
                item = MagicItem0;
            else if (key == 2)
                item = MagicItem1;                      
            else if (key == 3)
                item = MagicItem2;
            else
                return;
            if (NewMagicTowerModel.Instance.CollocateSkill[key] != null)
            {
                SkillInfo info = NewMagicTowerModel.Instance.CollocateSkill[key];
                foreach (SkillInfo si in NewMagicTowerModel.Instance.MagicPool)
                {
                    if ((si.SkillId == info.SkillId) && (si.No != info.No))
                    {
                        levelUpEquipedSkills.Add(key, si);
                        info = si;
                        continue;
                    }

                }
                item.transform.Find("skill").gameObject.SetActive(true);
                GameObject icon = item.transform.Find("skill/icon").gameObject;
                icon.transform.localPosition = new Vector3(icon.transform.localPosition.x, icon.transform.localPosition.y, -0.5F);
                icon.GetComponent<UISprite>().spriteName = info.SkillImage;
                icon.GetComponent<UISprite>().MakePixelPerfect();
                item.transform.Find("skill/Label").GetComponent<UILabel>().text = info.Name;

                if (info.Level >= 10)
                {
                    int temp_01 = info.Level / 10;
                    int temp_02 = info.Level % 10;
                    item.transform.Find("skill/lv1").gameObject.SetActive(true);
                    item.transform.Find("skill/lv1").GetComponent<UISprite>().spriteName = "hero_mainui_number_" + temp_01;
                    item.transform.Find("skill/lv2").GetComponent<UISprite>().spriteName = "hero_mainui_number_" + temp_02;
                }
                else
                {
                    item.transform.Find("skill/lv1").gameObject.SetActive(false);
                    item.transform.Find("skill/lv2").GetComponent<UISprite>().spriteName = "hero_mainui_number_" + info.Level;
                }
            }
            else
            {
                item.transform.Find("skill").gameObject.SetActive(false);
            }
        }
        foreach (KeyValuePair<int, SkillInfo> pair in levelUpEquipedSkills)
        {
            NewMagicTowerModel.Instance.CollocateSkill[pair.Key] = pair.Value;
        }
    }

    private void OnSkillDrop(GameObject go, GameObject n_DropItem)
    {
        Debug.Log("OnSkillDrop" + go.name);
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            NewMagicTowerControl.GameObjectIsDrag = false;
            CurosrIconControl control = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
            if (control.CurosrIconType == NewMagicTowerPoolControl.MagicTowerPoolType)
            {
                string n_dropItemName = n_DropItem.name;
                if (!go.name.StartsWith("MagicItem"))
                    return;
                //处理数据并刷新界面
                if (NewMagicTowerModel.Instance.CheckUpMagic(n_dropItemName))
                {
                    int index = 1;
                    switch (go.name)
                    {
                        case "MagicItem0":
                            index = 1;
                            break;
                        case "MagicItem1":
                            index = 2;
                            break;
                        case "MagicItem2":
                            index = 3;
                            break;
                        default:
                            index = 1;
                            break;
                    }
                    SkillInfo info = XMLManager.Skill.GetSkillById(n_dropItemName);
                    if(info != null)
                    {
                        //if (NewMagicTowerModel.Instance.CollocateSkill[index] != null)
                        //    NewMagicTowerModel.Instance.AddMagicPool(NewMagicTowerModel.Instance.CollocateSkill[index].No);
                        int keyIndex = -1;
                        foreach (KeyValuePair<int, SkillInfo>  pair  in NewMagicTowerModel.Instance.CollocateSkill)
                        {
                            if ((pair.Value != null) && (pair.Value.SkillId == info.SkillId))
                            {
                                keyIndex = pair.Key;
                                break;
                            }
                        }
                        if (keyIndex >= 0)
                        {
                            //GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>().EquipSkillDarkShow(NewMagicTowerModel.Instance.CollocateSkill[keyIndex].No, false);
                            NewMagicTowerModel.Instance.CollocateSkill[keyIndex] = null;
                            SendMessage(keyIndex, 0);
                        }
                        if (NewMagicTowerModel.Instance.CollocateSkill[index] != null)
                        {
                            GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>().EquipSkillDarkShow(NewMagicTowerModel.Instance.CollocateSkill[index].No, false);
                        }
                        NewMagicTowerModel.Instance.CollocateSkill[index] = info;
                        GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>().EquipSkillDarkShow(info.No, true);
                        //NewMagicTowerModel.Instance.RemoveMagicPool(info.No);
                        SendMessage(index, Convert.ToInt32(n_dropItemName));
                    }
                }
            }
        }
    }

    private void SendMessage(int index, int skillId)
    {
        ReceiveMessageOfMagicTower.SendEquipSkill(index, skillId);
        RefreshControl();
        //GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>().RefreshMagicPool(null);
    }

    private void OnButtonClick(GameObject go)
    {
        int index = 1;
        Debug.Log("2？..............");
        switch (go.name)
        { 
            case "MagicItem0":
                break;
            case "MagicItem1":
                index = 2;
                break;
            case "MagicItem2":
                index = 3;
                break;
        }
        if (NewMagicTowerModel.Instance.CollocateSkill[index] != null)
        {
            //NewMagicTowerModel.Instance.AddMagicPool(NewMagicTowerModel.Instance.CollocateSkill[index].No);
            GUIManager.Instance.GetUIView(UIConfig.NewMagicTower).GetComponent<NewMagicTowerControl>().EquipSkillDarkShow(NewMagicTowerModel.Instance.CollocateSkill[index].No, false);
            NewMagicTowerModel.Instance.CollocateSkill[index] = null;
            SendMessage(index, 0);
        }
    }
}
