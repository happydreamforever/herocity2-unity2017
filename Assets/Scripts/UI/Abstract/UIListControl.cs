using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class UIListControl
{
    private GameObject prefab;
    private GameObject parent;

    public UIListControl(GameObject parent, GameObject prefab)
    {
        this.parent = parent;
        this.prefab = prefab;
    }

    private List<T> SetBase<T,U>(int count) where T : UIItem<U>
    {
        T[] mItems = parent.GetComponentsInChildren<T>(true);
        List<T> returnItems = new List<T>();
        if (mItems.Length > count)
        {
            for (int i = 0; i < count; ++i)
            {
                returnItems.Add(mItems[i]);
                mItems[i].gameObject.SetActive(true);
            }
            for (int j = count; j < mItems.Length; ++j)
            {
                mItems[j].gameObject.SetActive(false);
            }
        }
        else
        {

            if (mItems != null && mItems.Length >= 1)
            {
                for (int i = 0; i < mItems.Length; ++i)
                {
                    mItems[i].gameObject.SetActive(true);
                }
                returnItems.AddRange(mItems);
            }
            int forEnd = (mItems != null) ? count - mItems.Length : count;
            for (int i = 0; i < forEnd; ++i)
            {
                GameObject go = NGUITools.AddChild(parent, prefab);
                //TODO检测是否有UICheckbox
                go.GetComponent<UICheckbox>().radioButtonRoot = parent.transform;
                go.SetActive(true);
                returnItems.Add(go.GetComponent<T>());
            }
        }
        return returnItems;
    }

    public  void RefreshList<T, U, V>(List<U> itemDatas, Action<V> action) where T : UIItem<V> where U : ItemData
    {
        List<T> items = SetBase<T, V>(itemDatas.Count);
        //UICheckbox checkbox = null;
        //int checkedIndex = -1;
        for (int i = 0; i < items.Count; ++i)
        {
            items[i].SetContent(itemDatas[i]);
            items[i].action = action;
            items[i].gameObject.name = "item" + i.ToString().PadLeft(3, '0');
            //if (checkbox == null && ((checkbox = items[i].GetComponent<UICheckbox>()) != null) && checkbox.isChecked == true)
            //    checkedIndex = i;
            ////ItemAdditionSet<T, V>(items[i]);
            ItemAdditionSet(items[i]);
        }
        //TODO检测是否有UICheckbox
        //if (items.Count > 0)
        //{
        //    parent.AddComponent<MonoBehaviour>().StartCoroutine(waitToEnd(() => {
        //        if (checkedIndex == -1)
        //            items[0].GetComponent<UICheckbox>().isChecked = true;
        //        else
        //            items[checkedIndex].action(items[checkedIndex].info);
        //    }));
        //    //items[checkedIndex].action(items[checkedIndex].info);
        //    //Debug.Log(items[checkedIndex].info.ToString());
        //}
        if (items.Count > 0)
            items[0].GetComponent<UICheckbox>().isChecked = true;
        UIGrid grid = parent.GetComponent<UIGrid>();
        if (grid)
            grid.Reposition();
        UIDraggablePanel dragPanel = parent.transform.parent.GetComponent<UIDraggablePanel>();
        dragPanel.ResetPosition();
    }
    IEnumerator waitToEnd(Action something)
    {
        yield return new WaitForEndOfFrame();
        something();
    }
    //protected virtual void ItemAdditionSet<T, V>(T item) where T : UIItem<V>
    //{

    //}
    protected virtual void ItemAdditionSet(MonoBehaviour item)
    {

    }
}
