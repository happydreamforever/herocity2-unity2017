using UnityEngine;
using System.Collections;
using System.Collections.Generic;
//中间界面
public class EmbattleFightArmyControl : MonoBehaviour {
    private GameObject fightArmy;
    private List<GameObject> item;
    private List<GameObject> fightArmyList;
    private int maxArmyCommmandNum;
	// Use this for initialization
    //private List<EmbattleArmyInfo> attackListInfo;
    //private List<EmbattleArmyInfo> protectListInfo;
    //ModelManager.GetModel<Model>().SendNetPacket((int)msgType, messageBody);
    private Dictionary<GameObject, EmbattleArmyInfo> protectListInfo;
    private Dictionary<GameObject, string> attackListInfo;
    void Start()
    {
        
	}

    private void init()
    {
        attackListInfo = new Dictionary<GameObject, string>();
        protectListInfo = new Dictionary<GameObject, EmbattleArmyInfo>();
        item = new List<GameObject>();
        fightArmyList = new List<GameObject>();
        fightArmy = transform.Find("GongJiFangShou").gameObject;
        fightArmyList.Add(fightArmy.transform.Find("Item0").gameObject);
        fightArmyList.Add(fightArmy.transform.Find("Item1").gameObject);
        fightArmyList.Add(fightArmy.transform.Find("Item2").gameObject);
        fightArmyList.Add(fightArmy.transform.Find("Item3").gameObject);
        fightArmyList.Add(fightArmy.transform.Find("Item4").gameObject);
        for (int idx = 0; idx < fightArmy.transform.childCount; idx++)
        {
            GameObject child = fightArmy.transform.GetChild(idx).gameObject;
            item.Add(child);
            UISlider slider = child.transform.Find("Progress Bar").gameObject.GetComponent<UISlider>();
            slider.onValueChange += OnSliderChanger;
            GameObject touxiang = child.transform.Find("TouXiang").gameObject;
            attackListInfo.Add(touxiang, null);//初始化攻击部队数组
            UIEventListener.Get(touxiang).onDrop += DropEvent;//鼠标在另外一个物体上提起的事件
            UIEventListener.Get(touxiang).onClick += ClickEvent;
            UIEventListener.Get(touxiang).onPress += PressEvent;
            UIEventListener.Get(touxiang).onDrag += DragEvent;
        }
        updateItems(attackListInfo);
    }

    public string GetAttackInfo(GameObject go)
    {
        return attackListInfo.ContainsKey(go) ? attackListInfo[go] : null;
    }
    /// <summary>
    /// 获得攻击部队队形
    /// </summary>
    /// <returns></returns>
    public string GetAttackMessage()
    {
        string message = "";
        if (attackListInfo == null)
        {
            return "";
        }
        foreach (GameObject go in attackListInfo.Keys)
        {
            if (attackListInfo[go] != null)
            {
                if (GetEmbattleInfo(attackListInfo[go]).AttackArmyNum == 0)
                {
                    continue;
                }
                string index = (int.Parse(go.transform.parent.gameObject.name.Substring(4)) + 1).ToString();
                message += GetEmbattleInfo(attackListInfo[go]).ArmyId + ":" + GetEmbattleInfo(attackListInfo[go]).AttackArmyNum + ":" + index + ";";
            }
        }
        if (!message.Equals(""))
        {
            message = message.Substring(0, message.Length - 1);
        }
        return message;
    }
    private void OnSliderChanger(float value, GameObject goSlider)
    {
        int armyNum = 0;
        foreach (GameObject go in attackListInfo.Keys)
        {
            if (attackListInfo[go] == null)
            {
                continue;
            }
            if (go != goSlider.transform.parent.Find("TouXiang").gameObject)
            {
                EmbattleArmyInfo info = GetEmbattleInfo(attackListInfo[go]);
                if (info == null)
                {
                    return;
                }
                if (attackListInfo[go] != null)
                {
                    GameObject itemTemp = go.transform.parent.gameObject;
                    UISlider slider = itemTemp.transform.Find("Progress Bar").gameObject.GetComponent<UISlider>();
                    int tempNum = (int)(slider.sliderValue * (maxArmyCommmandNum / info.ArmyLeaderNum));
                    armyNum += tempNum * info.ArmyLeaderNum;
                }
            }
        }
        UISlider cureenSlider = goSlider.GetComponent<UISlider>();
        EmbattleArmyInfo cureenInfo = GetEmbattleInfo(attackListInfo[goSlider.transform.parent.Find("TouXiang").gameObject]);
        if (cureenInfo != null)
        {
            int tempNum = (int)(cureenSlider.sliderValue * (maxArmyCommmandNum / cureenInfo.ArmyLeaderNum));
            if (tempNum > cureenInfo.MaxArmyNum || armyNum + (tempNum * cureenInfo.ArmyLeaderNum) > maxArmyCommmandNum)
            {
                //cureenSlider.sliderValue = value - (float)(1f / cureenInfo.ArmyNum);
                //算出来他应该有的最大值 
                if (tempNum > cureenInfo.MaxArmyNum)//本身数量过大
                {
                    cureenInfo.AttackArmyNum = cureenInfo.MaxArmyNum;
                    EmbattleControl.instance.UpdateArmyDate();
                    cureenSlider.sliderValue = (float)(cureenInfo.MaxArmyNum * cureenInfo.ArmyLeaderNum) / maxArmyCommmandNum;
                }
                else if (armyNum + (tempNum * cureenInfo.ArmyLeaderNum) > maxArmyCommmandNum)//超过最大统御值 
                {
                    cureenSlider.sliderValue = (float)(float)((maxArmyCommmandNum - armyNum)) / maxArmyCommmandNum;
                }
            }
            else
            {
                armyNum += tempNum * cureenInfo.ArmyLeaderNum;
            }
        }
        else
        {
            //cureenSlider.sliderValue = value;
            return;
        }
        //给数据重新赋值,后面要修改，改成只给拖动的滑动条赋值
        if (attackListInfo.ContainsKey(goSlider.transform.parent.Find("TouXiang").gameObject))
        {
            GameObject go = goSlider.transform.parent.Find("TouXiang").gameObject;
            EmbattleArmyInfo info = GetEmbattleInfo(attackListInfo[go]);
            if (info != null)
            {
                GameObject itemTemp = go.transform.parent.gameObject;
                UISlider slider = itemTemp.transform.Find("Progress Bar").gameObject.GetComponent<UISlider>();
                info.AttackArmyNum = (int)(slider.sliderValue * (maxArmyCommmandNum / info.ArmyLeaderNum));
                if (info.RecruitArmyNum == 0 && info.MaxArmyNum - info.AttackArmyNum != 0)
                {
                    EmbattleControl.instance.UpdateArmyDate();
                    EmbattleControl.instance.RecruitControl.Init(EmbattleControl.instance.EmbattleArmyInfo);
                }
                EmbattleControl.instance.UpdateArmyDate();
                if (info.AttackArmyNum == info.MaxArmyNum)
                {
                    EmbattleControl.instance.RecruitControl.Init(EmbattleControl.instance.EmbattleArmyInfo);
                }
            }
        }
        //foreach (GameObject go in attackListInfo.Keys)
        //{
        //    if (go == goSlider.transform.parent.FindChild("TouXiang").gameObject)
        //    {
        //        EmbattleArmyInfo info = GetEmbattleInfo(attackListInfo[go]);
        //        if (info != null)
        //        {
        //            GameObject itemTemp = go.transform.parent.gameObject;
        //            UISlider slider = itemTemp.transform.FindChild("Progress Bar").gameObject.GetComponent<UISlider>();
        //            info.AttackArmyNum = (int)(slider.sliderValue * (maxArmyCommmandNum / info.ArmyLeaderNum));
        //            if (info.RecruitArmyNum == 0 && info.MaxArmyNum - info.AttackArmyNum != 0)
        //            {
        //                EmbattleControl.instance.UpdateArmyDate();
        //                EmbattleControl.instance.RecruitControl.Init(EmbattleControl.instance.EmbattleArmyInfo);
        //            }
        //            EmbattleControl.instance.UpdateArmyDate();
        //            if (info.AttackArmyNum == info.MaxArmyNum)
        //            {
        //                EmbattleControl.instance.RecruitControl.Init(EmbattleControl.instance.EmbattleArmyInfo);
        //            }
        //        }
        //    }
        //}
        //更新显示
        updateItems(attackListInfo);
        
    }
    //拖拽事件
    private void DragEvent(GameObject go, Vector2 delta)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel) == null)
        {
            GUIManager.Instance.AddUIView(UIConfig.ArmyItemCursorIconPanel);
        }
        else
        {
            GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).SetActive(true);
        }
        GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).GetComponent<ArmyItemCursorIconControl>().Set(go);
        ArmyItemCursorIconControl.type = ArmyItemCursorIconControl.ArmyItemCursorType.FightArmy;//修改ICON类型
        //Transform t = GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).transform;
    }
    //鼠标按下事件
    private void PressEvent(GameObject go, bool isPress)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel) != null)
        {
            GUIManager.Instance.RemoveUIView(UIConfig.ArmyItemCursorIconPanel);
            //GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).SetActive(false);
        }
    }
    private void ClickEvent(GameObject go)
    {

    }
    private void DropEvent(GameObject go, GameObject n_DropItem)
    {
        if (ArmyItemCursorIconControl.type == ArmyItemCursorIconControl.ArmyItemCursorType.FightArmy)//自己内部拖动
        {   
            //EmbattleArmyInfo info = attackListInfo[n_DropItem];
            //attackListInfo[n_DropItem] = attackListInfo[go];
            //attackListInfo[go] = info;
            if (!attackListInfo.ContainsKey(n_DropItem) || !attackListInfo.ContainsKey(go))
            {
                return;
            }
            string tempId = attackListInfo[n_DropItem];
            attackListInfo[n_DropItem] = attackListInfo[go];
            attackListInfo[go] = tempId;
            //foreach (GameObject xx in attackListInfo.Keys)
            //{
            //    if (attackListInfo[xx] != null)
            //    {
            //        Debug.Log(GetEmbattleInfo(attackListInfo[xx]).AttackArmyNum + "%%%%%%%" + GetEmbattleInfo(attackListInfo[xx]).ArmyId);
            //    }
            //}
            //if (attackListInfo[go] != null)
            //{
            //    //attackListInfo[go].AttackArmyNum = 0;
            //    GetEmbattleInfo(attackListInfo[go]).AttackArmyNum = 0;
            //}
            //if (attackListInfo[n_DropItem] != null)
            //{
            //    //attackListInfo[n_DropItem].AttackArmyNum = 0;
            //    GetEmbattleInfo(attackListInfo[n_DropItem]).AttackArmyNum = 0;
            //}
            EmbattleControl.instance.UpdateArmyDate();
        }
        else if (ArmyItemCursorIconControl.type == ArmyItemCursorIconControl.ArmyItemCursorType.Recruit)//右边拖过来的
        {
            //attackListInfo[go] = EmbattleControl.instance.RecruitControl.GetArmyInfo(n_DropItem);
            string tempid = EmbattleControl.instance.RecruitControl.GetArmyInfo(n_DropItem);
            if (tempid != null)
            {
                EmbattleArmyInfo info = GetEmbattleInfo(tempid);
                int armyNum = 0;
                List<GameObject> nullGameObject = new List<GameObject>();
                foreach (GameObject item in attackListInfo.Keys)
                {
                    if (attackListInfo[item] != null)
                    {
                        if (GetEmbattleInfo(attackListInfo[item]).ArmyId == info.ArmyId)
                        {
                            //attackListInfo[item] = null;
                            nullGameObject.Add(item);
                        } 
                    }
                    if (item != go && attackListInfo[item] != null)
                    {
                        GameObject itemTemp = item.transform.parent.gameObject;
                        UISlider slider = itemTemp.transform.Find("Progress Bar").gameObject.GetComponent<UISlider>();
                        int tempNum = (int)(slider.sliderValue * (maxArmyCommmandNum / GetEmbattleInfo(attackListInfo[item]).ArmyLeaderNum));
                        armyNum += tempNum * GetEmbattleInfo(attackListInfo[item]).ArmyLeaderNum;
                    }
                }
                foreach (GameObject nullgo in nullGameObject)
                {
                    attackListInfo[nullgo] = null;
                }
                if (armyNum >= maxArmyCommmandNum)
                {
                    return;
                }
                attackListInfo[go] = tempid;
                GetEmbattleInfo(attackListInfo[go]).AttackArmyNum = 0;
                EmbattleControl.instance.UpdateArmyDate();
            }
        }
        ArmyItemCursorIconControl.type = ArmyItemCursorIconControl.ArmyItemCursorType.Other;
        updateItems(attackListInfo);
    }

    //初始化界面
    public void Init(int num, Dictionary<string, EmbattleArmyInfo> embattleArmyInfo)
    {
        init();
        maxArmyCommmandNum = num;
        if (maxArmyCommmandNum <= 0)
        {
            GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
            GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>().SetDialogBoxContent("the army MaxArmyCommand is zero!");
            GUIManager.Instance.RemoveUIView(UIConfig.EmbattlePanel);
            return;
        }
        foreach (EmbattleArmyInfo attack in embattleArmyInfo.Values)
        {
            if (attack.Index != -1)
            {
                GameObject attackItem = fightArmyList[attack.Index];
                attackListInfo[attackItem.transform.Find("TouXiang").gameObject] = attack.ArmyId;
                UISprite sprite = attackItem.transform.Find("TouXiang").gameObject.transform.Find("touxiang").GetComponent<UISprite>();
                sprite.atlas = EmbattleControl.instance.RecruitControl.GetUIAtlas();
                sprite.spriteName = attack.ArmySpriteName;
                attackItem.transform.Find("Progress Bar").GetComponent<UISlider>().sliderValue = (float)(attack.AttackArmyNum * attack.ArmyLeaderNum) / maxArmyCommmandNum;
            }
        }
    }
    private EmbattleArmyInfo GetEmbattleInfo(string id)
    {
        if (EmbattleControl.instance.EmbattleArmyInfo == null || id == null)
        {
            return null;
        }
        //return EmbattleControl.instance.EmbattleArmyInfo.ContainsKey(id) ? EmbattleControl.instance.EmbattleArmyInfo[id] : null;
        if (EmbattleControl.instance.EmbattleArmyInfo.ContainsKey(id))
        {
            return EmbattleControl.instance.EmbattleArmyInfo[id];
        }
        return null;
    }
    public void RemoveItem(GameObject go)
    {
        EmbattleArmyInfo em = GetEmbattleInfo(attackListInfo[go]);
        //attackListInfo[go].AttackArmyNum = 0;
        em.AttackArmyNum = 0;
        EmbattleControl.instance.UpdateArmyDate();
        attackListInfo[go] = null;
        updateItems(attackListInfo);
    }
    //更新显示攻击部队页面
    public void updateAttackArmy()
    {
        updateItems(attackListInfo);
    }
    //更新显示防守部队页面
    public void updateProtectArmy()
    {
        //updateItems(protectListInfo);
    }
    //更新页面
    private void updateItems(Dictionary<GameObject, string> list)
    {
        int armyNum = 0;
        if (list == null)
        {
            return;
        }
        foreach (GameObject go in list.Keys)
        {
            if (go != null)
            {
                GameObject itemTemp = go.transform.parent.gameObject;
                UISlider slider = itemTemp.transform.Find("Progress Bar").GetComponent<UISlider>();
                UILabel num = itemTemp.transform.Find("NumLabel").GetComponent<UILabel>();
                UISprite sprite = go.transform.Find("touxiang").GetComponent<UISprite>();
                Transform spriteTransform = go.transform.Find("touxiang");
                if (list[go] != null)
                {
                    
                    EmbattleArmyInfo info = GetEmbattleInfo(list[go]);
                    num.text = info.AttackArmyNum.ToString();
                    sprite.atlas = EmbattleControl.instance.RecruitControl.GetUIAtlas();
                    sprite.spriteName = info.ArmySpriteName;
                    slider.sliderValue = (float)(info.AttackArmyNum * info.ArmyLeaderNum) / maxArmyCommmandNum;
                    armyNum += info.AttackArmyNum * info.ArmyLeaderNum;
                    spriteTransform.localPosition = new Vector3(spriteTransform.localPosition.x, spriteTransform.localPosition.y, -0.01f);
                    continue;
                }
                else
                {
                    sprite.atlas = null;
                    slider.sliderValue = 0f;
                    num.text = "0";
                }
            }
        }
        EmbattleControl.instance.RecruitControl.updateArmyList();
        //显示剩余统御值
        if (maxArmyCommmandNum - armyNum >= 0)
        {
            EmbattleControl.instance.ShowLevingCommandNum(maxArmyCommmandNum - armyNum);
        }
        else
        {
            EmbattleControl.instance.ShowLevingCommandNum(0);
        }
    }
}
