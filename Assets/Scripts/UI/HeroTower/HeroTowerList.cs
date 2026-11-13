using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
public class HeroTowerList : MonoBehaviour {

    public GameObject prefab;
    private bool hasInit = false;

    public GameObject listArea;//拖回响应区域

    void Awake()
    {
        hasInit = false;
        if (prefab == null)
            prefab = transform.parent.Find("HeroPrefab").gameObject;
        if (listArea == null)
            listArea = transform.parent.Find("ListArea").gameObject;
        UIEventListener.Get(listArea).onDrop = (GameObject go, GameObject draggedObject) => DropDown(go, draggedObject);
    }


    private void DropDown(GameObject go, GameObject draggedObject)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null && draggedObject != null && HeroTowerPanelControl.customDragging)
        {
            if (draggedObject.name.Equals("Icon"))
                HeroTowerPanelControl.GetInstance().InheritControl.DropOut();
        }
    }

    /// <summary>
    /// 该函数根据不同的分栏页（训练场，传承池）设定不同的操作方式（checkbox单选 或者 拖动），并设置 事件函数（仅为了checkbox事件）
    /// </summary>
    /// <param name="heroList"></param>
    /// <param name="category"></param>
    public void SetActionAndShow(List<HeroCurInfo> heroList, HeroTowerCategory.TowerCategory category)
    {

        if (heroList.Count == 0)
            return;

        HeroItem[] uiHeros = GetComponentsInChildren<HeroItem>(true);
        if (uiHeros.Length != 0)
            hasInit = true;
        List<HeroItem> heros;
        if (heroList.Count <= uiHeros.Length)
        {
            heros = new List<HeroItem>(heroList.Count);
            for (int i = 0; i < heroList.Count; ++i)
            {
                heros.Add(uiHeros[i]);
                heros[i].gameObject.SetActive(true);
            }
            for (int j = heroList.Count; j < uiHeros.Length; ++j)
            {
                uiHeros[j].gameObject.SetActive(false);
            }
        }
        else
        {
            heros = new List<HeroItem>();
            if (uiHeros != null && uiHeros.Length >= 1)
            {
                heros.AddRange(uiHeros);
            }
            int end = uiHeros != null ? heroList.Count - uiHeros.Length : heroList.Count;
            for (int i = 0; i < end; i++)
            {
                GameObject go = NGUITools.AddChild(gameObject, prefab);
                go.SetActive(true);
                HeroItem tmp = go.GetComponent<HeroItem>();
                heros.Add(tmp);
            }
        }

        int count = 0;
        foreach (HeroCurInfo info in heroList)
        {
            //
            //这里根据category设置列表的不同操作功能：单选的checkbox 或者 拖动
            //
            heros[count].headImage.spriteName = info.HeadImage;
            heros[count].heroId = info.ID;
            if (category == HeroTowerCategory.TowerCategory.Train)
            {
                UIEventListener.Get(heros[count].gameObject).onPress = null;
                UIEventListener.Get(heros[count].gameObject).onDrag = null;
                int index = count;
                heros[count].checkAction = new Action<bool>((bool isActive) =>
                {
                    if (isActive)
                    {
                        HeroTowerPanelControl.GetInstance().TrainControl.SetHeroInfo(heroList[index]);
                        //请求英雄训练信息
                        HeroTowerPanelControl.GetInstance().TrainControl.TrainInfoReq(heroList[index].ID);
                    }
                });
            }
            else
            {
                UIEventListener.Get(heros[count].gameObject).onPress = CustomDragTrigger;
                UIEventListener.Get(heros[count].gameObject).onDrag = TrueDragEventAvoid;
                UIEventListener.Get(heros[count].gameObject).onDrop = DropDown;
                heros[count].checkAction = null;
            }
                
            //heros[count].manager = this;
            heros[count].name = "Item" + count.ToString().PadLeft(2, '0');
            count++;
            
        }
        if (hasInit && category == HeroTowerCategory.TowerCategory.Train)
        {
            for(int i = 0; i < heros.Count; i++) 
            {
                if (heros[i].GetComponent<UICheckbox>().isChecked == true)
                {
                    HeroTowerPanelControl.GetInstance().TrainControl.SetHeroInfo(heroList[i]);
                    HeroTowerPanelControl.GetInstance().TrainControl.TrainInfoReq(heroList[i].ID);
                    return;
                }
            }
            //如果没找到，就让最后一个item为选中状态
            heros[heros.Count - 1].GetComponent<UICheckbox>().isChecked = true;
            HeroTowerPanelControl.GetInstance().TrainControl.SetHeroInfo(heroList[heros.Count - 1]);
            HeroTowerPanelControl.GetInstance().TrainControl.TrainInfoReq(heroList[heros.Count - 1].ID);
        }

        UIGrid grid = GetComponent<UIGrid>();
        if (grid != null)
            grid.repositionNow = true;
        //if (mHeroList.Count == HeroPanelControl.GetCurrentHeroIndex())
        //{
        //    heros[mHeroList.Count - 1].GetComponent<UICheckbox>().isChecked = true;
        //    HeroPanelControl.SetCurrentHeroIndex(mHeroList.Count - 1);
        //}
    }

    #region 传承池拖动图标相关函数
    //这个变量 记录 当前 是否处于 drag事件
    bool isDragMove = false;
    //这个变量 记录 当前 press 的状态，之所以记录是因为在延迟执行时需判断当前的press值 而不是计时开始时的press值
    bool isPressing = false;

    void CustomDragTrigger(GameObject go, bool isDown)
    {
        isPressing = isDown;
        if (isDown)
        {
            HeroTowerPanelControl.customDragging = false;
            isDragMove = false;
            UnityTimer.Start(this, HeroTowerPanelControl.DragWaitTime, () =>
            {
                if ((!isDragMove) && isPressing)
                {
                    CustomDragBegin(go);
                }
            });
        }
        else if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            SetDragPanelEnable(true);
            //HeroTowerPanelControl.customDragging = false;
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(false);
        }
    }

    void CustomDragBegin(GameObject go)
    {
        ShowCursor(go);
        SetDragPanelEnable(false);
        HeroTowerPanelControl.customDragging = true;
        //HeroTowerPanelControl.GetInstance().InheritControl.comingHeroId = heroId;
    }

    void ShowCursor(GameObject go)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) == null)
            GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
        else
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(true);

        CurosrIconControl icon = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
        icon.SetGameObject(go);
    }

    void SetDragPanelEnable(bool enabled)
    {
        UIDraggablePanel dp = transform.parent.GetComponent<UIDraggablePanel>();
        if (dp)
            dp.enabled = enabled;
    }

    void TrueDragEventAvoid(GameObject go, Vector2 delta)
    {
        if (!isDragMove)
            isDragMove = true;
    }
    #endregion
}
