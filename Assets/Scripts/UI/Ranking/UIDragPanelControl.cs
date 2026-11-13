using UnityEngine;
using System.Collections;

public class UIDragPanelControl : MonoBehaviour {
    private int minIndex = 1;
    public int MinIndex
    {
        get { return this.minIndex; }
        set { this.minIndex = value; }
    }
    private int maxIndex = 1;
    public int MaxIndex
    {
        get { return this.maxIndex; }
        set { this.maxIndex = value; }
    }

    private Vector3 minItemPos = Vector3.zero;
    public Vector3 MinItemPos
    {
        get { return this.minItemPos; }
        set { this.minItemPos = value; }
    }

    private Vector3 maxItemPos = Vector3.zero;
    public Vector3 MaxItemPos
    {
        get { return this.maxItemPos; }
        set { this.maxItemPos = value; }
    }
    public Transform parent;
    public UIDraggablePanel dragg;

    public delegate void UpDataItem();//     1前一个        2后一个

    public UpDataItem MinEvent;
    public UpDataItem MaxEvent;
    private float tempHeight = 0f;
	// Use this for initialization
	void Awake () {
        if (parent == null)
            return;
        if (dragg == null)
            dragg = gameObject.GetComponent<UIDraggablePanel>();
        dragg.onDragFinished += OnDragFinished;
        
	}
    //如果手动给minItemPos,maxItemPos赋值，就不需要更新
    public void UpdataItemPos()
    {
        if (parent == null || dragg == null)
            return;
        for (int idx = 0; idx < parent.childCount; idx++)
        { 
            Transform t = parent.GetChild(idx);
            if (minItemPos.x > t.localPosition.x || minItemPos.y > t.localPosition.y)
            {
                minItemPos = new Vector3(t.localPosition.x, t.localPosition.y, minItemPos.z);
            }
            if (maxItemPos.x < t.localPosition.x || maxItemPos.y < t.localPosition.y)
            {
                maxItemPos = new Vector3(t.localPosition.x, t.localPosition.y, minItemPos.z);
            }
        }
    }
    private void OnDragFinished()
    {
        if (!gameObject.active)
            return;
        Transform t = parent.parent;
        tempHeight = (t.localPosition.y - 172f) * -1f;
        if (((t.localPosition.y - 172f) * -1f) > minItemPos.y)
        {
            if (MinEvent != null)
            {
                MinEvent();
            }
        }
        if ((t.localPosition.y + 172f) * -1f < maxItemPos.y)
        {
            if (MaxEvent != null)
            {
                MaxEvent();
            }
        }
    }
}
