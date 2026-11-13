using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArmySetUpArmyListControl : MonoBehaviour {
    private GameObject prefab;
    private GameObject prefabParent;

    private int cellWidth = 98;
    private int cellHeight = 110;
	// Use this for initialization
	void Awake () {
        prefabParent = transform.Find("armyPanel/items").gameObject;
        prefab = transform.Find("armyPanel/armyItem").gameObject;
        UIEventListener.Get(transform.Find("bg").gameObject).onDrop += DropEvent;
	}
    public void UpdateArmyList()
    {
        while (prefabParent.transform.childCount > 0)
        {
            NGUITools.Destroy(prefabParent.transform.GetChild(0).gameObject);
        }
        if (ArmySetUpControl.Instance.ArmyListInfo == null)
            return;
        Dictionary<string, ArmySetUpUnitArmyInfo> armyListInfo = ArmySetUpControl.Instance.ArmyListInfo;
        if (armyListInfo == null || armyListInfo.Count < 1)
        {
            return;
        }
        int index = 0;
        foreach (ArmySetUpUnitArmyInfo info in armyListInfo.Values)
        {
            GameObject child = NGUITools.AddChild(prefabParent, prefab);
            child.name = info.ArmyId;
            child.transform.Find("Label").GetComponent<UILabel>().text = info.ArmyNum.ToString();
            if (XMLManager.ArmyInfo.GetArmyById(int.Parse(info.ArmyId)) != null)
            {
                UISprite armyIcon = child.transform.Find("drag/touxiang").GetComponent<UISprite>();
                armyIcon.spriteName = XMLManager.ArmyInfo.GetArmyById(int.Parse(info.ArmyId)).getFullImage();
                UITools.NomalizeSpriteSize(armyIcon, 72, 0);
            }
            else
                child.transform.Find("drag/touxiang").gameObject.SetActive(false);
            //child.transform.FindChild("touxiang").GetComponent<UISprite>().MakePixelPerfect();
            child.SetActive(true);
            //Transform t = child.transform.FindChild("touxiang");
            //t.localPosition = new Vector3(t.localPosition.x, t.localPosition.y, -0.1f);
            child.transform.localPosition = new Vector3((index % 5) * cellWidth, -(index / 5) * cellHeight, 0f);
            index++;
            UIEventListener.Get(child).onDrop += DropEvent;//鼠标在另外一个物体上提起的事件
            UIEventListener.Get(child).onClick += ClickEvent;
            UIEventListener.Get(child).onPress += PressEvent;
            UIEventListener.Get(child).onDrag += DragEvent;
        }
    }
    private void ClickEvent(GameObject go)
    {
        if(GUIManager.Instance.GetUIView(UIConfig.ArmInfoPanel))
            GUIManager.Instance.RemoveUIView(UIConfig.ArmInfoPanel);
        GUIManager.Instance.AddUIView(UIConfig.ArmInfoPanel);
        GUIManager.Instance.GetUIView(UIConfig.ArmInfoPanel).GetComponent<ArmInfoPanel>().SetArmyInfo(XMLManager.ArmyInfo.GetArmyById(int.Parse(go.name)),0,0);
        GUIManager.Instance.GetUIView(UIConfig.ArmInfoPanel).GetComponent<ArmInfoPanel>().SetMBuyArmyBtn(false);
    }
    private bool onIsPress = false;
    private bool isDragMove = false;
    private void PressEvent(GameObject go, bool isPress)
    {
        onIsPress = isPress;
        if (isPress)
        {
            isDragMove = true;
            UnityTimer.Start(this, ArmySetUpControl.DragWaitTime, delegate 
            {
                if (onIsPress && isDragMove)
                {
                    ArmySetUpControl.IsDragStart = true;
                    SetDragPanelEnable(false);
                    OnSetDrag(go);
                }
            });
        }
        else if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            //GUIManager.Instance.RemoveUIView(UIConfig.CurosrIconPanel);
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(false);
            ArmySetUpControl.IsDragStart = false;
            SetDragPanelEnable(true);
        }
    }

    private void SetDragPanelEnable(bool isDrag)
    {
        Transform t = transform.Find("armyPanel/items");
        for (int idx = 0; idx < t.childCount; idx++)
        {
            UIDragPanelContents content = t.GetChild(idx).GetComponent<UIDragPanelContents>();
            if (content != null)
                content.enabled = isDrag;
        }
    }

    private void DropEvent(GameObject go, GameObject n_DropItem)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null && ArmySetUpControl.GameObjectIsDrag)
        {
            ArmySetUpControl.GameObjectIsDrag = false;
            CurosrIconControl control = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
            if (control.CurosrIconType == ArmySetUpControl.ArmyDragUnit)
            { 
                //移除兵种
                string currentStringType = ArmySetUpControl.Instance.UnitControl.CurrentStringType;
                ArmySetUpUnitInfo info = ArmySetUpControl.Instance.UnitInfo[currentStringType];
                string n_DropItemName = n_DropItem.name.Substring(n_DropItem.name.Length - 1, 1);

                Dictionary<string, ArmySetUpUnitArmyInfo> armyListInfo = ArmySetUpControl.Instance.ArmyListInfo;

                for (int idx = 0; idx < info.ArmyList.Count; idx++)
                {
                    ArmySetUpUnitArmyInfo unit = info.ArmyList[idx];
                    if (n_DropItemName == unit.ArmyPos.ToString())
                    {
                        if (armyListInfo[unit.ArmyId] != null)
                        {
                            armyListInfo[unit.ArmyId].ArmyNum += unit.ArmyNum;
                            //info.ArmyList[idx] = null;
                            info.ArmyList.Remove(unit);
                        }
                    }
                }
                ArmySetUpControl.Instance.UpDatePanel();
            }
        }
    }
    private void DragEvent(GameObject go, Vector2 delta)
    {
        //OnSetDrag(go);
        isDragMove = false;
    }

    private void OnSetDrag(GameObject go)
    {
        if (!ArmySetUpControl.IsDragStart)
        {
            return;
        }
        ArmySetUpControl.GameObjectIsDrag = true;
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) == null)
        {
            GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
        }
        else
        {
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(true);
        }
        CurosrIconControl icon = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
        GameObject drag = go.transform.Find("drag").gameObject;
        icon.SetGameObject(drag);
        icon.CurosrIconType = ArmySetUpControl.ArmyDragList;
    }
}
