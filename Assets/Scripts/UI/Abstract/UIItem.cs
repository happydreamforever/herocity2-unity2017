using UnityEngine;
using System.Collections;
using System;

public abstract class UIItem<T> : MonoBehaviour {
    public Action<T> action;
    public T info { get; protected set; }
    public abstract void SetContent(ItemData itemData);
}


public interface ItemData
{

}
