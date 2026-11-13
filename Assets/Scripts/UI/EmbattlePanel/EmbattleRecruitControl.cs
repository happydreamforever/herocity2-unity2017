using UnityEngine;
using System.Collections;
using System.Collections.Generic;
//最左边界面
public class EmbattleRecruitControl : MonoBehaviour {
    private GameObject recruitGrid;
    private GameObject recruitGridItem;
    private List<GameObject> gridList;
    private Dictionary<GameObject, string> armyInfoDic;

    private int cellWidth = 70;
    private int cellHeight = 66;
	// Use this for initialization
    public string GetArmyInfo(GameObject go)
    {
        return armyInfoDic.ContainsKey(go) ? armyInfoDic[go] : null;
    }
    public UIAtlas GetUIAtlas()
    {
        return recruitGridItem.transform.Find("touxiang").gameObject.GetComponent<UISprite>().atlas;
    }
    void Awake()
    {
        gridList = new List<GameObject>();
        armyInfoDic = new Dictionary<GameObject, string>();
        recruitGrid = transform.Find("ZhaoMu/GridPanel/Grid").gameObject;
        recruitGridItem = recruitGrid.transform.Find("ArmyItem").gameObject;
        if (transform.Find("EmbattleBgs/ZhaoMuShiBingBG").gameObject.GetComponent<BoxCollider>() == null)
        {
            transform.Find("EmbattleBgs/ZhaoMuShiBingBG").gameObject.AddComponent<BoxCollider>();
        }
        UIEventListener.Get(transform.Find("EmbattleBgs/ZhaoMuShiBingBG").gameObject).onDrop += DropEvent;
	}

    public void Init(Dictionary<string, EmbattleArmyInfo> embattleArmyInfo)
    {
        for (int idx = 0; idx < gridList.Count; idx++)
        {
            GameObject child = gridList[idx];
            UIEventListener.Get(child).onDrop -= DropEvent;//鼠标在另外一个物体上提起的事件
            UIEventListener.Get(child).onClick -= ClickEvent;
            UIEventListener.Get(child).onPress -= PressEvent;
            UIEventListener.Get(child).onDrag -= DragEvent;
            NGUITools.Destroy(child);
        }
        gridList.Clear();
        armyInfoDic.Clear();
        if (embattleArmyInfo.Count < 1)
        {
            return;
        }
        int index = 0;
        foreach (EmbattleArmyInfo army in embattleArmyInfo.Values)
        {
            if (army.RecruitArmyNum > 0)
            {
                index++;
            }
        }
        //if (embattleArmyInfo.Count <= 6)
        int temp = 0;
        if(index <= 6)
        {
            foreach (EmbattleArmyInfo army in embattleArmyInfo.Values)
            {
                if (army.RecruitArmyNum > 0)
                {
                    EmbattleArmyInfo info = army;
                    GameObject child = AddChild(info, false, temp);
                    temp++;
                    if (child != null)
                    {
                        gridList.Add(child);
                        armyInfoDic.Add(child, army.ArmyId);
                    }
                }
            }
        }
        else
        {
            foreach (EmbattleArmyInfo army in embattleArmyInfo.Values)
            {
                if (army.RecruitArmyNum > 0)
                {
                    GameObject child = AddChild(army, true, temp);
                    temp++;
                    if (child != null)
                    {
                        gridList.Add(child);
                        armyInfoDic.Add(child, army.ArmyId);
                    }
                }
            }
        }
        updateArmyList();
        repositionNow();
    }

    private GameObject AddChild(EmbattleArmyInfo army, bool isOnEvent, int index)
    {
        if (army.RecruitArmyNum > 0)
        {
            GameObject child = NGUITools.AddChild(recruitGrid, recruitGridItem);
            child.transform.Find("Label").GetComponent<UILabel>().text = army.RecruitArmyNum.ToString();
            child.transform.Find("touxiang").GetComponent<UISprite>().spriteName = army.ArmySpriteName;
            child.SetActive(true);
            //Debug.Log(index + "         &&&&&&&&&&&&7           " + (index % 2) + "   ********8 " + (index / 2));
            child.transform.localPosition = new Vector3((index % 2) * cellWidth, -(index / 2) * cellHeight, 0f);
            child.name = "armyItem" + army.ArmyId;
            if (!isOnEvent)
            {
                child.GetComponent<UIDragObject>().enabled = false;
            }
            UIEventListener.Get(child).onDrop += DropEvent;//鼠标在另外一个物体上提起的事件
            UIEventListener.Get(child).onClick += ClickEvent;
            UIEventListener.Get(child).onPress += PressEvent;
            UIEventListener.Get(child).onDrag += DragEvent;
            return child;
        }
        return null;
    }

    public void updateArmyList()
    {
        if (armyInfoDic == null)
        {
            return;
        }
        foreach (GameObject go in armyInfoDic.Keys)
        {
            //go.transform.FindChild("Label").GetComponent<UILabel>().text = armyInfoDic[go].RecruitArmyNum.ToString();
            go.transform.Find("Label").GetComponent<UILabel>().text = EmbattleControl.instance.EmbattleArmyInfo[armyInfoDic[go]].RecruitArmyNum.ToString();
        }
    }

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
        //显示数组 
        GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).GetComponent<ArmyItemCursorIconControl>().Set(go);
        ArmyItemCursorIconControl.type = ArmyItemCursorIconControl.ArmyItemCursorType.Recruit;
        //Init(EmbattleControl.instance.EmbattleArmyInfo);
        //EmbattleControl.armyInfo = armyInfoDic[go];
        //Transform t = GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).transform;
    }

    private void PressEvent(GameObject go, bool isPress)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel) != null)
        {
            //GUIManager.Instance.RemoveUIView(UIConfig.ArmyItemCursorIconPanel);
            GUIManager.Instance.GetUIView(UIConfig.ArmyItemCursorIconPanel).SetActive(false);
        }
    }

    private void ClickEvent(GameObject go)
    { 
        
    }

    public string GetArmyMessage()
    {
        string message = "";
        if(armyInfoDic == null)
        {
            return message; 
        }
        foreach (GameObject go in armyInfoDic.Keys)
        {
            if (armyInfoDic[go] != null)
            {
                EmbattleArmyInfo info = EmbattleControl.instance.EmbattleArmyInfo[armyInfoDic[go]];
                message += info.ArmyId + ":" + info.RecruitArmyNum + ";";
            }
        }
        if (!message.Equals(""))
        {
            message = message.Substring(0, message.Length - 1);
        }
        return message;
    }

    private void DropEvent(GameObject go, GameObject n_DropItem)
    {
        if (ArmyItemCursorIconControl.type == ArmyItemCursorIconControl.ArmyItemCursorType.FightArmy)
        {
            if (n_DropItem != null && EmbattleControl.instance.EmbattleArmyInfo[EmbattleControl.instance.FightArmyControl.GetAttackInfo(n_DropItem)] != null)
            {
                EmbattleControl.instance.EmbattleArmyInfo[EmbattleControl.instance.FightArmyControl.GetAttackInfo(n_DropItem)].AttackArmyNum = 0;
                EmbattleControl.instance.UpdateArmyDate();
                //updateArmyList();
                Init(EmbattleControl.instance.EmbattleArmyInfo);
                EmbattleControl.instance.FightArmyControl.RemoveItem(n_DropItem);//移除中间场景的item
            }
        }
        ArmyItemCursorIconControl.type = ArmyItemCursorIconControl.ArmyItemCursorType.Other;
    }

    private void repositionNow()//刷新grid
    {
        recruitGrid.GetComponent<UIGrid>().repositionNow = true;
    }
}
