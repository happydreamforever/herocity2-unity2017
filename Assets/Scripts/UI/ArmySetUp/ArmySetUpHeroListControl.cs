using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArmySetUpHeroListControl : MonoBehaviour {

    private int cellWidth = 130;
    private int cellHeight = 130;


    private GameObject prefab;
    private GameObject prefabParent;
	// Use this for initialization
	void Awake () {
        prefabParent = transform.Find("heroPanel/items").gameObject;
        prefab = transform.Find("heroPanel/heroItem").gameObject;
        UIEventListener.Get(transform.Find("bg").gameObject).onDrop += DropEvent;
	}

    public void UpdateHeroList()
    {
        while (prefabParent.transform.childCount > 0)
        {
            Debug.Log("xxxx" + prefabParent.transform.GetChild(0).gameObject.name);
            NGUITools.Destroy(prefabParent.transform.GetChild(0).gameObject);
        }
        if (ArmySetUpControl.Instance.HeroListInfo == null)
            return;
        Dictionary<string, ArmySetUpUnitHeroInfo> heroListInfo = ArmySetUpControl.Instance.HeroListInfo;
        if (heroListInfo == null || heroListInfo.Count <= 0)
        {
            return;
        }
        int index = 0;
        foreach (ArmySetUpUnitHeroInfo info in heroListInfo.Values)
        {
            GameObject child = NGUITools.AddChild(prefabParent, prefab);
            child.name = info.HeroId;
            child.SetActive(true);
            child.transform.localPosition = new Vector3((index % 1) * cellWidth, -(index / 1) * cellHeight, 0f);
            index++;
            if (XMLManager.HeroInfo.GetHeroInfoByNo(int.Parse(info.HeroId)) != null)
            {
                child.transform.Find("touxiang").GetComponent<UISprite>().spriteName = XMLManager.HeroInfo.GetHeroInfoByNo(int.Parse(info.HeroId)).HeadImage;
                child.transform.Find("touxiang").GetComponent<UISprite>().MakePixelPerfect();


                HeroCurInfo heroInfo = HeroListManager.GetHeroInfo(int.Parse(info.HeroId));
                child.transform.Find("heroInfo").GetComponent<UILabel>().text = heroInfo.ColoredName + " Lv." + heroInfo.Level;
                Transform t = child.transform.Find("touxiang").transform;
                t.localPosition = new Vector3(t.localPosition.x, t.localPosition.y, -0.1f);
            }
            else
            {
                child.transform.Find("touxiang").gameObject.SetActive(false);
            }
            UIEventListener.Get(child).onDrop += DropEvent;//鼠标在另外一个物体上提起的事件
            //UIEventListener.Get(child).onClick += ClickEvent;
            UIEventListener.Get(child).onPress += PressEvent;
            UIEventListener.Get(child).onDrag += DragEvent;
        }
    }
    private void DropEvent(GameObject go, GameObject n_DropItem)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null && ArmySetUpControl.GameObjectIsDrag)
        {
             ArmySetUpControl.GameObjectIsDrag = false;
             CurosrIconControl control = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
             control.CurosrIconType = "";
             if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                 GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
             GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("ArmySetUpHeroError"));
             return;//屏蔽从上往下拖英雄的功能
             if (control.CurosrIconType == ArmySetUpControl.HeroDragUnit)
             {
                 string currentStringType = ArmySetUpControl.Instance.UnitControl.CurrentStringType;
                 ArmySetUpUnitInfo info = ArmySetUpControl.Instance.UnitInfo[currentStringType];
                 if (info != null)
                 {
                     ArmySetUpUnitHeroInfo removeInfo = info.HeroInfo;
                     if (removeInfo != null)
                     {
                         Dictionary<string, ArmySetUpUnitHeroInfo> heroListInfo = ArmySetUpControl.Instance.HeroListInfo;
                         if (!heroListInfo.ContainsKey(removeInfo.HeroId))
                         {
                             ArmySetUpUnitHeroInfo temp = new ArmySetUpUnitHeroInfo();
                             temp.HeroId = removeInfo.HeroId;
                             temp.TotalFight = removeInfo.TotalFight;
                             heroListInfo.Add(temp.HeroId, temp);
                         }
                     }
                 }
                 info.HeroInfo = null;
                 control.CurosrIconType = "";
                 ArmySetUpControl.Instance.UpDatePanel();
             }
        }
    }
    private void DragEvent(GameObject go, Vector2 delta)
    {
       // OnSetDrag(go);
        isDragMove = false;
    }

    private void OnSetDrag(GameObject go)
    {
        if (!ArmySetUpControl.IsDragStart)
            return;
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
        icon.SetGameObject(go);
        icon.CurosrIconType = ArmySetUpControl.HeroDragList;
    }
    private bool onIsPress = false;
    private bool isDragMove = false;
    private void PressEvent(GameObject go, bool isPress)
    {
        onIsPress = isPress;
        if (isPress)
        {
            isDragMove = true;
            UnityTimer.Start(this, ArmySetUpControl.DragWaitTime, delegate { 
                    if (onIsPress && isDragMove)
                    {
                        ArmySetUpControl.IsDragStart = true;
                        OnSetDrag(go);
                        SetDragPanelEnable(false);
                    }
                });
        }
        else if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            ArmySetUpControl.IsDragStart = false;
            SetDragPanelEnable(true);
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(false);
        }
    }

    private void SetDragPanelEnable(bool isDrag)
    {
        Transform t = transform.Find("heroPanel/items");
        for (int idx = 0; idx < t.childCount; idx++)
        {
            UIDragPanelContents content = t.GetChild(idx).GetComponent<UIDragPanelContents>();
            if (content != null)
                content.draggablePanel.enabled = isDrag;
                //content.enabled = isDrag;
        }
    }
}
