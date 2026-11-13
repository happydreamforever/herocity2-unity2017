using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class UIListExControl : UIListControl
{
    public UIListExControl(GameObject parent, GameObject prefab) : base(parent, prefab) { }
    //public virtual void RefreshList<T, U, V>(List<U> itemDatas, System.Action<V> action) where T : UIItem<V> where U : ItemData
    //{
    //    //List<U> itemData = new List<U>(itemDatas);
    //    //itemData.Add(null);
    //    //base.RefreshList<T, U, V>(itemData, action);
    //}
}
