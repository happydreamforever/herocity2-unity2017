using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class UIRegularPage : MonoBehaviour
{
	/// <summary>
	/// The strength of the spring.
	/// </summary>

	public float springStrength = 8f;

    /// <summary>
    /// The items' num which show in the the clip panel.
    /// </summary>
    public int showItemNum = 1;

    public UIPageTurning previousBtn;
    public UIPageTurning nextBtn;

    private CheckSideTool cst;
	/// <summary>
	/// Callback to be triggered when the centering operation completes.
	/// </summary>

	public SpringPanel.OnFinished onFinished;

	protected UIDraggablePanel mDrag;
    protected UIGrid mGrid;
	GameObject mCenteredObject;

    void Awake()
    {
        cst = new CheckSideTool(transform, showItemNum); 
    }

	/// <summary>
	/// Game object that the draggable panel is currently centered on. If 显示区域为奇数则为界面中间那一个，为偶数则为界面中第num/2个
	/// </summary>

	public GameObject centeredObject { get { return mCenteredObject; } }

    void OnEnable() {
        BeforeEnable();
        if (previousBtn)
            UIEventListener.Get(previousBtn.gameObject).onClick = (GameObject go) => TurnPage(false);
        if (nextBtn)
            UIEventListener.Get(nextBtn.gameObject).onClick = (GameObject go) => TurnPage(true);
        Recenter();
    }
	void OnDragFinished () { if (enabled) Recenter(); }

	/// <summary>
	/// Recenter the draggable list on the center-most child.
	/// </summary>

	public virtual void Recenter ()
	{
		if (mDrag == null)
		{
			mDrag = NGUITools.FindInParents<UIDraggablePanel>(gameObject);

			if (mDrag == null)
			{
				Debug.LogWarning(GetType() + " requires " + typeof(UIDraggablePanel) + " on a parent object in order to work", this);
				enabled = false;
				return;
			}
			else
			{
				mDrag.onDragFinished = OnDragFinished;
				
				if (mDrag.horizontalScrollBar != null)
					mDrag.horizontalScrollBar.onDragFinished = OnDragFinished;

				if (mDrag.verticalScrollBar != null)
					mDrag.verticalScrollBar.onDragFinished = OnDragFinished;
			}
		}
		if (mDrag.panel == null) return;

		// Calculate the panel's center in world coordinates
		Vector4 clip = mDrag.panel.clipRange;
		Transform dt = mDrag.panel.cachedTransform;
		Vector3 center = dt.localPosition;
		center.x += clip.x;
		center.y += clip.y;
        if (showItemNum % 2 == 0)
        {
            if (mGrid == null) mGrid = transform.GetComponent<UIGrid>();
            if (mGrid == null)
            {
                Debug.LogWarning(GetType() + " requires " + typeof(UIGrid) + " on the same object in order to work", this);
                enabled = false;
                return;
            }
            //if (mGrid.arrangement == UIGrid.Arrangement.Horizontal)
            if (mDrag.scale.x != 0)
                center.x = center.x - clip.z * 0.5f + mGrid.cellWidth * ((showItemNum * 0.5f - 1) + 0.5f);
            else if (mDrag.scale.y != 0)
                center.y = center.y - clip.w * 0.5f + mGrid.cellHeight * ((showItemNum * 0.5f - 1) + 0.5f);
        }
		center = dt.parent.TransformPoint(center);

		// Offset this value by the momentum
		Vector3 offsetCenter = center - mDrag.currentMomentum * (mDrag.momentumAmount * 0.1f);
		mDrag.currentMomentum = Vector3.zero;

        //float min = float.MaxValue;
        //Transform closest = null;
        //Transform trans = transform;

        //int bi = (showItemNum - 1)/ 2;
        //// Determine the closest child
        //for (int i = bi, imax = showItemNum % 2 != 0 ? trans.childCount - bi : trans.childCount - bi - 1; i < imax; ++i)
        //{
        //    Transform t = trans.GetChild(i);
        //    float sqrDist = Vector3.SqrMagnitude(t.position - offsetCenter);
        //    //Debug.Log(t.name + " de sqrDist = " + sqrDist);
        //    if (sqrDist < min)
        //    {
        //        min = sqrDist;
        //        closest = t;
        //    }
        //}

        Transform closest = FindClosest(offsetCenter);

		if (closest != null)
		{
            bool didChange = false;
            if (mCenteredObject != closest.gameObject)
                didChange = true;
			mCenteredObject = closest.gameObject;

			// Figure out the difference between the chosen child and the panel's center in local coordinates
			Vector3 cp = dt.InverseTransformPoint(closest.position);
			Vector3 cc = dt.InverseTransformPoint(center);
			Vector3 offset = cp - cc;

			// Offset shouldn't occur if blocked by a zeroed-out scale
			if (mDrag.scale.x == 0f) offset.x = 0f;
			if (mDrag.scale.y == 0f) offset.y = 0f;
			if (mDrag.scale.z == 0f) offset.z = 0f;
            if (offset != Vector3.zero)
                BeforeSpringStart(didChange);
			// Spring the panel to this calculated position
            SpringPanel.Begin(mDrag.gameObject, dt.localPosition - offset, springStrength).onFinished = () =>
            {
                //SetTurnPageBtn(true, true);
                //SetTurnPageBtn(false, true);
                if (onFinished != null)
                    onFinished();
            };
		}
		else mCenteredObject = null;
	}

    protected virtual Transform FindClosest(Vector3 offsetCenter)
    {
        float min = float.MaxValue;
        Transform closest = null;
        Transform trans = transform;

        int bi = (showItemNum - 1) / 2;
        // Determine the closest child
        for (int i = bi, imax = showItemNum % 2 != 0 ? trans.childCount - bi : trans.childCount - bi - 1; i < imax; ++i)
        {
            Transform t = trans.GetChild(i);
            float sqrDist = Vector3.SqrMagnitude(t.position - offsetCenter);
            //Debug.Log(t.name + " de sqrDist = " + sqrDist);
            if (sqrDist < min)
            {
                min = sqrDist;
                closest = t;
            }
        }
        return closest;
    }
    protected virtual void BeforeEnable()
    {

    }
    protected virtual void BeforeSpringStart(bool didChangeItem) 
    {
        SetTurnPageBtn(false, !cst.CheckSide(false, centeredObject.transform, mGrid.sorted,mGrid.hideInactive));
        SetTurnPageBtn(true, !cst.CheckSide(true, centeredObject.transform, mGrid.sorted, mGrid.hideInactive));
    }
    protected virtual void AllSpringEnd() { }

    public void TurnPage(bool isNext, int itemNum = 1)
    {
        //if (mDrag == null)
        //{
        //    mDrag = NGUITools.FindInParents<UIDraggablePanel>(gameObject);

        //    if (mDrag == null)
        //    {
        //        Debug.LogWarning(GetType() + " requires " + typeof(UIDraggablePanel) + " on a parent object in order to work", this);
        //        enabled = false;
        //        return;
        //    }
        //}
        //if (mDrag.panel == null) return;
        //if (mGrid == null) mGrid = transform.GetComponent<UIGrid>();
        //if (mGrid == null)
        //{
        //    Debug.LogWarning(GetType() + " requires " + typeof(UIGrid) + " on the same object in order to work", this);
        //    enabled = false;
        //    return;
        //}
        if (mDrag.scale.x != 0f) //mGrid.arrangement == UIGrid.Arrangement.Horizontal && 
        {
            SetTurnPageBtn(isNext, false);
            SpringPanel.Begin(mDrag.gameObject, isNext ? mDrag.panel.cachedTransform.localPosition + Vector3.left * mGrid.cellWidth * itemNum : mDrag.panel.cachedTransform.localPosition + Vector3.right * mGrid.cellWidth * itemNum, springStrength).onFinished = () =>
            {
                //SetTurnPageBtn(isNext, true);
                bool anotherSide;
                SetTurnPageBtn(isNext, !cst.CheckSide(isNext, centeredObject.transform, isNext ? 1 : -1, mGrid.sorted, mGrid.hideInactive, out anotherSide));
                SetTurnPageBtn(!isNext, !anotherSide);
                if(onFinished != null)
                    onFinished();
            };
        }
        else if (mDrag.scale.y != 0f)//mGrid.arrangement == UIGrid.Arrangement.Vertical &&
        {
            SetTurnPageBtn(isNext, false);
            SpringPanel.Begin(mDrag.gameObject, isNext ? mDrag.panel.cachedTransform.localPosition + Vector3.down * mGrid.cellHeight * itemNum : mDrag.panel.cachedTransform.localPosition + Vector3.up * mGrid.cellHeight * itemNum, springStrength).onFinished = () =>
            {
                //SetTurnPageBtn(isNext, true);
                bool anotherSide;
                SetTurnPageBtn(isNext, !cst.CheckSide(isNext, centeredObject.transform, isNext ? 1 : -1, mGrid.sorted, mGrid.hideInactive, out anotherSide));
                SetTurnPageBtn(!isNext, !anotherSide);
                if (onFinished != null)
                    onFinished();
            };
        }
    }

    private void SetTurnPageBtn(bool isNext, bool enable)
    {
        if (isNext && nextBtn != null)
            nextBtn.IsEnabled(enable);
        else if (!isNext && previousBtn != null)
            previousBtn.IsEnabled(enable);
    }
}

public class CheckSideTool
{
    private Transform parent;
    private Transform firstItem;
    private Transform lastItem;
    private int showNum;
    private int childCount;
    private int lastOffset;

    public CheckSideTool(Transform parent, int showNum)
    {
        this.showNum = showNum;
        this.parent = parent;
        lastOffset = 0;
    }

    public bool CheckSide(bool isNext, Transform checkItem, bool sorted, bool hideInactive)
    {
        if (parent.childCount != childCount)
        {

            List<Transform> list = new List<Transform>();

            for (int i = 0; i < parent.childCount; ++i)
            {
                Transform t = parent.GetChild(i);
                if (t && (!hideInactive || NGUITools.GetActive(t.gameObject))) list.Add(t);
            }
            if(sorted)
                list.Sort(UIGrid.SortByName);
            firstItem = list[0];
            int tmp = showNum % 2 == 0 ? showNum / 2 : (showNum - 1) / 2;
            lastItem = list[list.Count - 1 - tmp];
        }
        lastOffset = 0;
        return isNext ? lastItem == checkItem : firstItem == checkItem;
    }

    public bool CheckSide(bool isNext, Transform checkItem, int offset, bool sorted, bool hideInactive, out bool anotherSide)
    {
        if (parent.childCount != childCount || offset != 0)
        {

            List<Transform> list = new List<Transform>();

            for (int i = 0; i < parent.childCount; ++i)
            {
                Transform t = parent.GetChild(i);
                if (t && (!hideInactive || NGUITools.GetActive(t.gameObject))) list.Add(t);
            }
            if (sorted)
                list.Sort(UIGrid.SortByName);
            if (parent.childCount != childCount)
            {
                firstItem = list[0];
                int tmp = showNum % 2 == 0 ? showNum / 2 : (showNum - 1) / 2;
                lastItem = list[list.Count - 1 - tmp];
            }
            if (offset != 0)
            {
                lastOffset += offset;
                checkItem = list[list.IndexOf(checkItem) + lastOffset];
            }
        }
        anotherSide = !isNext ? lastItem == checkItem : firstItem == checkItem;
        return isNext ? lastItem == checkItem : firstItem == checkItem;
    }
}