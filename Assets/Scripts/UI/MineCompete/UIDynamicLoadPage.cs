using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class UIDynamicLoadPage : UIRegularPage
{
    //public GameObject itemPrefab;
    //例：首先玩家按按钮或输入页数或滑动，发送请求 -> 接受返回数据，设置下一页显示，并开始spring位置 -> 结束后，重整item
    
    // n+ 2个循环命名规则：做左移则去掉第一项其他全减1，最后第一项变为最后一项；做右移则除去最后一项其他全加1,最后一项再变为第一项
    
    public enum LoadType
    {
        Eager = 0,
        Lazy = 1
    }

    public int maxPageNum = 50;
    public int centerIndex = 1;

    public event Action reqPageData;//Action<int>

    private PageIndexManager pageIndexManager;
    //这个列表维持了item的顺序，一切以该列表的排序为准
    private LinkedList<Transform> itemList = null;
    //该队列为需要重新赋值并显示内容的item，先请求则先处理
    private Queue<Transform> initDataItem = new Queue<Transform>();
    //该队列为需要请求的item的索引，这样可以在本组件代码外进行顺序处理
    private Queue<int> reqItemIndex = new Queue<int>();
    private bool listInit = false;

    void Awake()
    {
        Init();
    }

    protected override void BeforeEnable()
    {
        pageIndexManager = new PageIndexManager(maxPageNum, showItemNum, centerIndex);
    }

    public int CenterIndex
    {
        get
        {
            return pageIndexManager.CenterIndex;
        }
    }

    void Init()
    {
        if (!listInit)
        {
            if (mGrid == null)
                mGrid = transform.GetComponent<UIGrid>();
            if (mGrid == null)
                return;
            mGrid.sorted = true;
            mGrid.Reposition();
            List<Transform> list = new List<Transform>();
            Transform myTrans = transform;
            for (int i = 0; i < myTrans.childCount; ++i)
            {
                Transform t = myTrans.GetChild(i);
                if (t && (NGUITools.GetActive(t.gameObject))) list.Add(t);
            }
            list.Sort(SortByName);
            itemList = new LinkedList<Transform>(list);
            listInit = true;
        }
    }

    void Reset()
    {

    }

    /// <summary>
    /// 这个值取得后必须自己保存，因为这里会在客户端取到元素后将其从队列里移除
    /// </summary>
    public Transform ItemNeedInit
    {
        get
        {
            if (initDataItem.Count == 0)
                return null;
            return initDataItem.Dequeue();
        }
    }

    public int ReqItemIndex
    {
        get
        {
            if (reqItemIndex.Count == 0)
                return -1;
            return reqItemIndex.Dequeue();
        }
    }
    //IEnumerator WaitDataLoading()
    //{
    //    yield return null;
    //}

    static public int SortByName(Transform a, Transform b) { return string.Compare(a.name, b.name); }

    public void SingleLineMove(bool isNext)
    {

        if (isNext)
        {
            Transform tmp = itemList.First.Value;
            float depth = tmp.localPosition.z;
            Vector3 tmpV3 = itemList.Last.Value.localPosition;
            tmp.localPosition = (mGrid.arrangement == UIGrid.Arrangement.Horizontal) ?
                new Vector3(tmpV3.x + mGrid.cellWidth, tmpV3.y, depth) :
                new Vector3(tmpV3.x, tmpV3.y - mGrid.cellHeight, depth);

            itemList.RemoveFirst();
            itemList.AddLast(tmp);

        }
        else
        {
            Transform tmp = itemList.Last.Value;
            float depth = tmp.localPosition.z;
            Vector3 tmpV3 = itemList.First.Value.localPosition;
            tmp.localPosition = (mGrid.arrangement == UIGrid.Arrangement.Horizontal) ?
                new Vector3(tmpV3.x - mGrid.cellWidth, tmpV3.y, depth) :
                new Vector3(tmpV3.x, tmpV3.y + mGrid.cellHeight, depth);

            itemList.RemoveLast();
            itemList.AddFirst(tmp);

        }
        //int count = 0;
        //foreach (Transform node in itemList)
        //    node.name = "XX" + count++;

        //int x = 0;
        //int y = 0;       
        //for (int i = 0; i < myTrans.childCount; ++i)
        //{
        //    Transform t = myTrans.GetChild(i);

        //    if (!NGUITools.GetActive(t.gameObject) && hideInactive) continue;

        //    float depth = t.localPosition.z;
        //    t.localPosition = (arrangement == Arrangement.Horizontal) ?
        //        new Vector3(cellWidth * x, -cellHeight * y, depth) :
        //        new Vector3(cellWidth * y, -cellHeight * x, depth);

        //    if (++x >= maxPerLine && maxPerLine > 0)
        //    {
        //        x = 0;
        //        ++y;
        //    }
        //}
        //UIDraggablePanel drag = NGUITools.FindInParents<UIDraggablePanel>(gameObject);
        //if (drag != null) drag.UpdateScrollbars(true);
    }

    protected override Transform FindClosest(Vector3 offsetCenter)
    {
        float min = float.MaxValue;
        Transform closest = null;
        Transform trans = transform;

        LinkedListNode<Transform> tmpNode = itemList.First;

        while ((tmpNode = tmpNode.Next) != itemList.Last)
        {
            float sqrDist = Vector3.SqrMagnitude(tmpNode.Value.position - offsetCenter);
            if (sqrDist < min)
            {
                min = sqrDist;
                closest = tmpNode.Value;
            }
        }
        return closest;
    }

    protected override void BeforeSpringStart(bool didChangeItem)
    {
        RefreshItemListByCenteredObject();
        if (reqPageData != null)
            reqPageData();
        //发送消息，
        //重整item列表并空间排序
        //找出需要赋值的item
    }

    private void RefreshItemListByCenteredObject()
    {
        int nextNum = 0;
        int previousNum = 0;
        LinkedListNode<Transform> centerNode = itemList.Find(centeredObject.transform);
        LinkedListNode<Transform> tmpNode = centerNode;
        while ((tmpNode = tmpNode.Next) != null)
            nextNum++;
        tmpNode = centerNode;
        while ((tmpNode = tmpNode.Previous) != null)
            previousNum++;
        int flag = nextNum - previousNum;
        flag = (showItemNum % 2 == 0) ? flag - 1 : flag;
        //为正数则代表需要往之前“翻”，为负往next“翻”；且其值也代表需要“翻”页的页数。注：此处的翻是指更新item引用列表的排序并使左右两边仍保证各有(一个,暂定，现扩充至显示个数个)隐藏的item；
        flag /= 2;
        tmpNode = centerNode;
        if (flag < 0)
        {
            //这里的边界是指以新的居中对象情况下的新边界内的对象
            int nextEdge = showItemNum % 2 == 0 ? showItemNum / 2 : (showItemNum - 1) / 2;
            for (int i = 0; i < nextEdge; i++)
                tmpNode = tmpNode.Next;
            int pageNum = Math.Abs(flag);
            int index = pageIndexManager.TurnPage(true, ref pageNum);
            int tmpBack = pageNum;
            while (--tmpBack > 0)
                tmpNode = tmpNode.Previous;
            while (pageNum-- > 0)
            {
                initDataItem.Enqueue(tmpNode.Value);
                reqItemIndex.Enqueue(index++);
                tmpNode = tmpNode.Next;
                SingleLineMove(true);
            }
        }
        else if (flag > 0)
        {
            int previousEdge = showItemNum % 2 == 0 ? (showItemNum / 2 - 1) : (showItemNum - 1) / 2;
            for (int i = 0; i < previousEdge; i++)
                tmpNode = tmpNode.Previous;
            int pageNum = flag;
            int index = pageIndexManager.TurnPage(false, ref pageNum);
            int tmpBack = pageNum;
            while (--tmpBack > 0)
                tmpNode = tmpNode.Next;
            while (pageNum-- > 0)
            {
                initDataItem.Enqueue(tmpNode.Value);
                reqItemIndex.Enqueue(index--);
                tmpNode = tmpNode.Previous;
                SingleLineMove(false);
            }
        }

    }
}

public class PageIndexManager
{
    private LinkedList<int> showItemIndex;
    private int maxPageNum = int.MaxValue;

    public int MaxPageNum
    {
        get
        {
            return maxPageNum;
        }
    }

    public void RaiseMaxPageNum()
    {
        maxPageNum++;
    }

    public PageIndexManager(int maxPageNum, int showItemNum, int centerIndex)
    {
        showItemIndex = new LinkedList<int>();
        this.maxPageNum = maxPageNum;
        showItemIndex.AddLast(centerIndex);
        int tmpIndex = centerIndex;
        int nextEdge = showItemNum % 2 == 0 ? showItemNum / 2 : (showItemNum - 1) / 2;
        for (int i = 0; i < nextEdge; i++)
            showItemIndex.AddFirst(--tmpIndex);
        tmpIndex = centerIndex;
        int previousEdge = showItemNum % 2 == 0 ? (showItemNum / 2 - 1) : (showItemNum - 1) / 2;
        for (int i = 0; i < previousEdge; i++)
            showItemIndex.AddLast(--tmpIndex);
    }

    public PageIndexManager(IEnumerable<int> collection, int maxPageNum)
    {
        showItemIndex = new LinkedList<int>(collection);
        this.maxPageNum = maxPageNum;
    }

    public int CenterIndex
    {
        get
        {
            LinkedListNode<int> centerNode = showItemIndex.First;
            for (int i = 0; i < (showItemIndex.Count % 2 == 0 ? (showItemIndex.Count / 2 - 1) : (showItemIndex.Count - 1) / 2); i++)
                centerNode = centerNode.Next;
            return centerNode.Value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="isNext">表示翻页方向，为真则向next翻，否则就向previous翻</param>
    /// <param name="pageNum">表示想要翻页的页数，这里做为引用类型以判断是否达到边界——是，则组件停止循环填充</param>
    /// <returns>不管一次翻几页，都返回从不可见变为可见的第一个页码，如要始终获取边界页码则可根据该页码和页数算出，另：如超出范围则返回-1</returns>
    public int TurnPage(bool isNext,ref int pageNum)
    {
        int initDataIndex = -1;
        if (isNext)
        {
            for (int i = 0; i < pageNum; i++)
            {
                if (showItemIndex.Last.Value + 1 > maxPageNum)
                {
                    pageNum = i;
                    break;
                }
                if (i == 0)
                    initDataIndex = showItemIndex.Last.Value + 1;

                showItemIndex.AddLast(showItemIndex.Last.Value + 1);
                showItemIndex.RemoveFirst();
            }
        }
        else
        {
            for (int i = 0; i < pageNum; i++)
            {

                if (showItemIndex.First.Value - 1 < 1)
                {
                    pageNum = i;
                    break;
                }
                if (i == 0)
                    initDataIndex = showItemIndex.First.Value - 1;

                showItemIndex.AddFirst(showItemIndex.First.Value - 1);
                showItemIndex.RemoveLast();
            }
        }
        return initDataIndex;
    }
}
