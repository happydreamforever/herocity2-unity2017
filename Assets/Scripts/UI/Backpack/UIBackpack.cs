using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class UIBackpack : MonoBehaviour {
    //public enum Arrangement
    //{
    //    Horizontal = 0,
    //    Vertical = 1
    //}

    //public Arrangement arrangement = Arrangement.Horizontal;

    public int maxItemCount = 100;

    private static int activeSlotCount = 10;
    private static bool hasGetPackageSize = false;

    public int maxRows = 20;//行数

    public int maxColumns = 5;//列数

    public GameObject itemPrefab;

    public UIWidget background;

    public UILabel sumText;
    //public int spacing = 120;
    //public int padding = 10;

    public int cellWidth = 120;//每单位宽度
    public int cellHeight = 120;//每单位高度


    private static UIBackpack mInstance;

    private static int equipIndex = -1;

    List<GameItem> mItems = new List<GameItem>();
    List<int> itemsIndex = new List<int>();
    List<GameItem> allItems = new List<GameItem>();
    bool isAll = true;
    BaseItem.Category subCategory;
    BackpackCategory category = BackpackCategory.All;
    public BackpackCategory Category
    {
        get
        {
            return this.category;
        }
    }
    private int openLockNum = 0;

    public static UIBackpack GetInstance()
    {
        if (mInstance == null)
            mInstance = Object.FindObjectOfType(typeof(UIBackpack)) as UIBackpack;
        return mInstance;
    }

    public static int EquipIndex
    {
        set
        {
            equipIndex = value;
        }
        get
        {
            return equipIndex;
        }
    }

    public bool IsAll
    {
        get
        {
            return this.isAll;
        }
    }

    public List<int> ItemsIndex
    {
        get
        {
            return this.itemsIndex;
        }
    }

    public List<GameItem> AllItems
    {
        get
        {
            return allItems; 
        }
    }

    public List<GameItem> Items
    {
        get
        {
            while (mItems.Count < maxItemCount)
            {
                mItems.Add(null);
                allItems.Add(null);
            }
            return mItems; 
        }
    }

    //public int ActiveSlotCount
    //{
    //    set
    //    {
    //        this.activeSlotCount = value;
    //    }
    //    get
    //    {
    //        return this.activeSlotCount;
    //    }

    //}

    void Awake()
    {
        mInstance = this;
    }
    // Use this for initialization
	IEnumerator Start () {
        //if (!hasGetPackageSize)
        //{
        activeSlotCount = BackpackCache.ActiveNum;//ModelManager.GetModel<RoleModelManager>().MainRoleModel.RolePackageSize;
        hasGetPackageSize = true;
        //}
        sumText.text = activeSlotCount + "/" + maxItemCount;
        //Debug.Log("activeSlotCount = " + activeSlotCount);
        if (itemPrefab != null)
        {
            int count = 0;
            Bounds b = new Bounds();

            for (int y = 0; y < maxRows; ++y)
            {
                for (int x = 0; x < maxColumns; ++x)
                {
                    GameObject go = NGUITools.AddChild(gameObject, itemPrefab);
                    Transform t = go.transform;
                    t.localPosition = new Vector3((x + 0.6f) * cellWidth, -(y + 0.6f) * cellHeight, 0f);
                    go.SetActive(true);
                    UIBackpackItem item = go.GetComponent<UIBackpackItem>();
                    if (item != null)
                    {
                        item.backpack = this;
                        item.index = count;
                        //增加锁显示
                        if (count >= activeSlotCount)
                        {
                            item.active = false;
                            item.icon.spriteName = "Lock";
                            item.icon.MakePixelPerfect();
                            item.icon.enabled = true;
                            //增加锁点击事件监听， 以上锁显示以及将来可能扩充的其他功能代码需要在另一个“扩充背包刷新”函数中有相同实现
                            UIEventListener.Get(item.gameObject).onClick = OnLockItemClick;
                            UIEventListener.Get(item.gameObject).onDrop = OnLockItemDrop;
                        }
                    }

                    b.Encapsulate(new Vector3( (x + 1.2f) * cellWidth, -(y + 1.2f) * cellHeight, 0f) );

                    if (++count >= maxItemCount)
                    {
                        if (background != null)
                        {
                            background.transform.localScale = b.size;
                        }

                        yield break;
                        //return;
                    }
                    yield return new WaitForSeconds(Global.AsyncLoadDelayTime);
                }
            }
            if (background != null)
                background.transform.localScale = b.size;
        }
	}

    void OnDestroy() { mInstance = null; }

    public void OnLockItemClick(GameObject go)
    {
        //需求变动，由原来的只允许点击第一个未解锁格子进行解锁，滑动解锁 改为 点击任意一个未解锁格子进行解锁
        //if (go.GetComponent<UIBackpackItem>().index == activeSlotCount)
        //{
        //    openLockNum = 1;
        //    //OpenLock(1);
        //    //BackpackExpendReq ber = new BackpackExpendReq();
        //    //ber.setCount(1);
        //    //Utility.SendNetPacket(MSGID_C2S.C2S_EXPEND_BACKPACK_REQ, ber);
        //    ShowDialog();
        //}
        openLockNum = go.GetComponent<UIBackpackItem>().index + 1 - activeSlotCount;
        ShowDialog();    
        //UIEventListener.Get(go).onClick = null;
    }

    //public void OnLockItemDrag(GameObject go, Vector2 delta)
    //{
    //    UIBackpackItem uibi = go.GetComponent<UIBackpackItem>();
    //    if ( uibi && !uibi.active)
    //    {
    //        UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
    //        dragLockStart = uibi.index;
    //    }
    //}

    public void OnLockItemDrop(GameObject go, GameObject draggedObject)
    {
        UIBackpackItem uibi0 = draggedObject.GetComponent<UIBackpackItem>();
        UIBackpackItem uibi1 = go.GetComponent<UIBackpackItem>();
        if (uibi0 && !uibi0.active && uibi1 && !uibi1.active)
        {
            UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
            int dragCount = uibi1.index - uibi0.index;
            if (dragCount >= 1 && dragCount < 5)
            {
                openLockNum = dragCount + 1;
                //OpenLock(dragCount + 1);
                //BackpackExpendReq ber = new BackpackExpendReq();
                //ber.setCount(dragCount + 1);
                //Utility.SendNetPacket(MSGID_C2S.C2S_EXPEND_BACKPACK_REQ, ber);
                ShowDialog();
            }
        }
    }

    private void ShowDialog()
    {
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        //GUIManager.Instance.SwapView(UIConfig.DialogBoxPanel);
        DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        int consume = XMLManager.baseInfo.GetBaseInfo().CalculateConsume(activeSlotCount, ref openLockNum);
        string content = Global.Text.GetText("Question_BackpackExpend0") + openLockNum + Global.Text.GetText("Question_BackpackExpend1") + consume + Global.Text.GetText("Question_BackpackExpend2");
        
        dbc.SetDialogBoxContent(content);
        dbc.ShowButton(true);
        if(consume > RoleInfo.diamondNum)
            dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnOpenFail);
        else
            dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, OnOpenLockEnsure);
    }

    private void OnOpenFail(GameObject go)
    {
        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Prompt_JewelNotEnough"));
    }
    private void OnOpenLockEnsure(GameObject go)
    {
        BackpackExpendReq ber = new BackpackExpendReq();
        if (openLockNum <= 0)
            return;
        ber.setCount(openLockNum);
        Utility.SendNetPacket(MSGID_C2S.C2S_EXPEND_BACKPACK_REQ, ber);
        openLockNum = 0;
    }

    public void OpenLock(int count)
    {
        //有待优化，如果是按顺序则不用foreach
        UIBackpackItem[] uibis = GetComponentsInChildren<UIBackpackItem>();
        foreach (UIBackpackItem uibi in uibis)
        {
            if (uibi.index >= activeSlotCount && uibi.index < activeSlotCount + count)
            {
                uibi.active = true;
                uibi.icon.enabled = false;
                UIEventListener.Get(uibi.gameObject).onClick = null;
            }
        }
        activeSlotCount += count;
        sumText.text = activeSlotCount + "/" + maxItemCount;
        //Debug.Log("you open " + count + " grids !");
    }

    public void RefreshItemShow(List<GameItem> gameItemList)
    {
        mItems.Clear();
        allItems.Clear();
        if (gameItemList.Count > maxItemCount)
            return;
        int i = 0;
        foreach (GameItem gi in gameItemList)
        {
            //Debug.Log("add the num "+ i + " item");
            
            Items[i] = gi;
            allItems[i] = gi;
            i++;
        }
        if (!isAll)
        {
            RefreshItemShow(this.subCategory);
        }
    }

    //ok
    public void RefreshShow(BackpackCategory category)
    {
        this.category = category;
    }

    public void RefreshItemShow(BaseItem.Category category)
    {
        if (category == BaseItem.Category.UnKnown)
        {
            mItems.Clear();
            mItems.AddRange(allItems);
            isAll = true;
        }
        else
        {
            this.subCategory = category;
            Dictionary<BaseItem.Category, List<int>> itemIndex;
            Dictionary<BaseItem.Category, List<GameItem>> cateList = ArrangeCategoryList(out itemIndex);
            mItems.Clear();
            this.itemsIndex.Clear();
            if (cateList.ContainsKey(category))
            {
                mItems.AddRange(cateList[category]);
                this.itemsIndex.AddRange(itemIndex[category]);
                //int i = 0;
                //foreach (int ii in this.itemsIndex)
                //    Debug.Log("this.itemsIndex at " + (i++) + " = " + ii);
                isAll = false;
            }
        }
    }

    Dictionary<BaseItem.Category, List<GameItem>> ArrangeCategoryList(out Dictionary<BaseItem.Category, List<int>> itemsIndex)
    {
        itemsIndex = new Dictionary<BaseItem.Category, List<int>>();
        Dictionary<BaseItem.Category, List<GameItem>> cateList = new Dictionary<BaseItem.Category, List<GameItem>>();
        int i = 0;
        foreach (GameItem gi in allItems)
        {
            if (gi != null && gi.BaseItem != null)
            {
                if (!cateList.ContainsKey(gi.BaseItem.Sort))
                {
                    if (gi.BaseItem.Sort != BaseItem.Category.ImageBook && gi.BaseItem.Sort != BaseItem.Category.ScriptProp && gi.BaseItem.Sort != BaseItem.Category.TreasureBox)
                    {
                        cateList.Add(gi.BaseItem.Sort, new List<GameItem>());
                        itemsIndex.Add(gi.BaseItem.Sort, new List<int>());
                    }
                    else
                    {
                        if (!cateList.ContainsKey(BaseItem.Category.Other))
                        {
                            itemsIndex.Add(BaseItem.Category.Other, new List<int>());
                            cateList.Add(BaseItem.Category.Other, new List<GameItem>());
                        }
                    }
                    
                }
                if (gi.BaseItem.Sort != BaseItem.Category.ImageBook && gi.BaseItem.Sort != BaseItem.Category.ScriptProp && gi.BaseItem.Sort != BaseItem.Category.TreasureBox)
                {
                    cateList[gi.BaseItem.Sort].Add(gi);
                    itemsIndex[gi.BaseItem.Sort].Add(i);
                    //Debug.Log(gi.BaseItem.Name + "----" + gi.BaseItem.Sort.ToString() + "----- index" + i);
                }
                else
                {
                    cateList[BaseItem.Category.Other].Add(gi);
                    itemsIndex[BaseItem.Category.Other].Add(i);
                }
            }
            i++;
        }
        return cateList;
    }

    //ok
    public GameItem GetItem(int index)
    {
        return BackpackCache.Contains(index, this.category) ? BackpackCache.GetPackageItemByIndex(index, this.category) : null;
        //return (index < Items.Count) ? mItems[index] : null;
    }

    public GameItem Replace(int index, GameItem item)
    {
        if (index < maxItemCount)
        {
            GameItem prev = Items[index];
            mItems[index] = item;
            return prev;
        }
        return item;
    }

    public void Swap(int oneIndex, int twoIndex)
    {
        if (oneIndex < maxItemCount && twoIndex < maxItemCount)
        {
            GameItem prev = Items[oneIndex];
            Items[oneIndex] = Items[twoIndex];
            Items[twoIndex] = prev;
        }
    }

    public void SetItem(int index, GameItem gameItem)
    {
        if (isAll)
        {
            Items[index] = gameItem;
            
        }
        else
        {
            int i = ItemsIndex.IndexOf(index);
            if (i == -1)
            {
                Items[FindCategoryNextEmpty()] = gameItem;
                ItemsIndex.Add(index);
            }
            else
                Items[ItemsIndex.IndexOf(index)] = gameItem;
        }
        allItems[index] = gameItem;
        
    }

    private int FindCategoryNextEmpty()
    {
        int index = -1; //allItems.FindIndex(null);
        int find = 0;
        foreach (GameItem gi in Items)
        {
            if (gi == null)
            {
                index = find;
                break;
            }
            find++;
        }
        return index;
    }

    public int FindNextEmptySlot()
    {
        int index = -1; //allItems.FindIndex(null);
        int find = 0;
        foreach (GameItem gi in allItems)
        {
            if (gi == null)
            {
                index = find;
                break;
            }
            find++;
        }
        if (index > activeSlotCount - 1)
            return -1;
        return index;
    }

    public void AddItem(int itemId)
    {
        
    }

    public void AddItem(int itemId, int index)
    {
        //BaseItem newItem = XMLManager.Item.GetItemById(itemId);
    }
}

public enum BackpackCategory
{
    All = 0,
    Equipment = 1,
    //Stuff = 2,
    //TaskStuff = 3,
    //Other = 4
    //新分类模式
    Item = 2
}

/// <summary>
/// 仅是静态数据类，而数据是否发生更改交由消息接收类进行消息的再派发，使各界面刷新显示新的数据
/// </summary>
public static class BackpackCache
{
    //index -> GameItem
    private static int maxNum = 100;
    private static int activeNum = 20;
    private static SortedDictionary<int, GameItem> mItems = new SortedDictionary<int, GameItem>();
    private static Dictionary<BackpackCategory, SortedDictionary<int, GameItem>> typeItems = new Dictionary<BackpackCategory, SortedDictionary<int, GameItem>>();

    /// <summary>
    /// 初始化开启格子数
    /// </summary>
    /// <param name="num"></param>
    public static void InitActiveNum(int num)
    {
        activeNum = num;// > activeNum ? num : activeNum;
    }

    public static int ActiveNum
    {
        get
        {
            return activeNum;
        }
    }
    /// <summary>
    /// 扩充可用格子数
    /// </summary>
    /// <param name="num"></param>
    public static void AppendActiveNum(int num)
    {
        activeNum += num;
    }
    /// <summary>
    /// 获取已占用格子数
    /// </summary>
    public static int OccupyNum
    {
        get
        {
            return mItems == null ? 0 : mItems.Count;
        }
    }

    /// <summary>
    /// 清除所有数据，在更新整个数据前必须使用，否在由于旧数据的残留，该缓存会出错（整理背包等，物品不变但索引变了）
    /// </summary>
    public static void ClearData()
    {
        mItems.Clear();
        typeItems.Clear();
    }
    /// <summary>
    /// 设置(增加，更改，删除)指定index的格子中的道具，同时也更新typeItems
    /// </summary>
    /// <param name="index">整体数据的索引</param>
    /// <param name="gameItem">道具对象</param>
    /// <returns></returns>
    public static GameItem SetItem(int index, GameItem gameItem)
    {
        if (mItems.ContainsKey(index))
        {
            GameItem tmpItem = mItems[index];
            if (gameItem != null)
            {
                mItems[index] = gameItem;
                BackpackCategory category = ReCategory(gameItem.BaseItem.Sort);
                if (!typeItems.ContainsKey(category))
                    typeItems.Add(category, new SortedDictionary<int, GameItem>());
                if (typeItems[category].ContainsKey(index))
                    typeItems[category][index] = gameItem;
                else
                    typeItems[category].Add(index, gameItem);
            }
            else
            {
                ///顺序的重要性：因为RemoveCategoryItem是通过mItems中对应道具的分类取得分类的
                RemoveCategoryItem(index);
                mItems.Remove(index);
            }
            return tmpItem;
        }
        else if (gameItem != null)
        {
            mItems.Add(index, gameItem);
            BackpackCategory category = ReCategory(gameItem.BaseItem.Sort);
            if (!typeItems.ContainsKey(category))
                typeItems.Add(category, new SortedDictionary<int, GameItem>());
            if (typeItems[category].ContainsKey(index))
                typeItems[category][index] = gameItem;
            else
                typeItems[category].Add(index, gameItem);
        }
        return null;
    }

    public static bool Contains(int index, BackpackCategory category)
    {
        if (category == BackpackCategory.All)
            return mItems.ContainsKey(index);
        else
        {
            if (!typeItems.ContainsKey(category))
                return false;
            return index < typeItems[category].Count;
        }
    }

    /// <summary>
    /// 取得背包显示位置在总数据中的实际位置（当显示分类时其背包位置必须转换为总体中位置后方可使用）
    /// </summary>
    /// <param name="index">显示格子的index</param>
    /// <param name="category">分类</param>
    /// <returns>总数据中的实际索引</returns>
    public static int GetAllIndex(int index, BackpackCategory category)
    {
        if (category == BackpackCategory.All)
            return index;
        else
        {
            if (!typeItems.ContainsKey(category))
                return -1;
            int count = 0;
            foreach (int ind in typeItems[category].Keys)
            {
                if (index == count)
                    return ind;
                count++;
            }
            return -1;
        }
    }

    /// <summary>
    /// 根据总数据索引查找得到其所在分类和分类项中的索引（第几个）
    /// </summary>
    /// <param name="index"></param>
    /// <param name="category"></param>
    /// <returns></returns>
    public static int GetCategoryIndex(int index, out BackpackCategory category)
    {
        //category = BackpackCategory.All;
        //foreach (KeyValuePair<BackpackCategory, SortedDictionary<int, GameItem>> pair in typeItems)
        //{
        //    if (pair.Value.ContainsKey(index))
        //    {
        //        category = pair.Key;
        //        break;
        //    }
        //}
        category = ReCategory(mItems[index].BaseItem.Sort);
        int count = 0;
        if (category != BackpackCategory.All)
        {
            foreach (int ind in typeItems[category].Keys)
            {
                if (ind == index)
                    return count;
                count++;
            }
        }
        return -1;
    }

    /// <summary>
    /// 根据背包中索引位置获取道具对象（ALL时）
    /// </summary>
    /// <param name="index">总数据中的索引</param>
    /// <returns>道具对象</returns>
    public static GameItem GetPackageItemByIndex(int index)
    {
        if (mItems.ContainsKey(index))
            return mItems[index];
        return null;
    }

    /// <summary>
    /// 根据背包中索引位置获取道具对象（分类时）
    /// </summary>
    /// <param name="index">显示中的指定背包索引</param>
    /// <param name="category">背包显示分类</param>
    /// <returns>道具对象</returns>
    public static GameItem GetPackageItemByIndex(int index, BackpackCategory category)
    {
        if (category == BackpackCategory.All)
            return GetPackageItemByIndex(index);
        else
        {
            if (!typeItems.ContainsKey(category))
                return null;
            int count = 0;
            foreach (GameItem gi in typeItems[category].Values)
            {
                if (index == count)
                    return gi;
                count++;
            }
            return null;
        }
    }

    /// <summary>
    /// 获取指定类别的所有道具的对象（拓展型gameitem，含位置信息）
    /// </summary>
    /// <param name="category"></param>
    /// <returns></returns>
    public static List<GameItemEx> GetCategoryItems(BackpackCategory category)
    {
        List<GameItemEx> list = new List<GameItemEx>();
        if (!typeItems.ContainsKey(category))
            return list;
        foreach (KeyValuePair<int, GameItem> pair in typeItems[category])
        {
            list.Add(new GameItemEx(pair.Value.BaseItem.ID, pair.Value.EnhancedLevel, pair.Value.ItemNum, pair.Key + 1));
        }
        return list;
    }
    /// <summary>
    /// 根据道具id遍历背包中所有，返回道具所在的背包索引值表和总个数
    /// </summary>
    /// <param name="id">道具id</param>
    /// <param name="totalNum">返回参数， 该道具id在背包中存在的总数量</param>
    /// <returns>该道具在总数据中的索引列表</returns>
    public static List<int> GetPackageItemById(int id, out int totalNum)
    {
        List<int> itemIndex = new List<int>();
        totalNum = 0;
        foreach (KeyValuePair<int, GameItem> cell in mItems)
        {
            if (cell.Value.BaseItem.ID == id)
            {
                itemIndex.Add(cell.Key);
                totalNum += cell.Value.ItemNum;
            }
        }
        return itemIndex;
    }

    /// <summary>
    /// 查找背包中第一个空格子（ALL时）
    /// </summary>
    /// <returns>总数据中第一个无道具的空索引</returns>
    public static int FindNextEmpty()
    {
        if (activeNum <= OccupyNum)
            return -1;
        for (int i = 0; i < maxNum; i++)
        {
            if (!mItems.ContainsKey(i))
                return i;
        }
        return -1;
    }

    /// <summary>
    /// 查找背包中第一个空格子（分类时）
    /// </summary>
    /// <param name="category">背包显示分类</param>
    /// <returns>显示分类时的第一个无道具空索引，用于显示</returns>
    public static int FindNextEmpty(BackpackCategory category)
    {
        if (activeNum <= OccupyNum)
            return -1;
        if (category == BackpackCategory.All)
            return FindNextEmpty();
        else
        {
            if (!typeItems.ContainsKey(category))
                return 0;
            return typeItems[category].Count;
        }
    }

    /// <summary>
    /// 通过索引值删除分类集合中的某一对象,提取自SetItem方法
    /// </summary>
    /// <param name="index"></param>
    private static void RemoveCategoryItem(int index)
    {
        //BackpackCategory category = BackpackCategory.All;
        //foreach (KeyValuePair<BackpackCategory, SortedDictionary<int, GameItem>> pair in typeItems)
        //{
        //    if (pair.Value.ContainsKey(index))
        //    {
        //        category = pair.Key;
        //        break;
        //    }
        //}
        
        BackpackCategory category = ReCategory(mItems[index].BaseItem.Sort);
        Debug.Log("RemoveCategoryItem() - " + category.ToString());
        if (category != BackpackCategory.All)
            typeItems[category].Remove(index);
    }

    /// <summary>
    /// 根据道具分类映射到背包中的分类
    /// </summary>
    /// <param name="itemCategory"></param>
    /// <returns></returns>
    private static BackpackCategory ReCategory(BaseItem.Category itemCategory)
    {
        //switch (itemCategory)
        //{
        //    case BaseItem.Category.Equipment:
        //        return BackpackCategory.Equipment;
            
        //    case BaseItem.Category.Stuff:
        //        return BackpackCategory.Stuff;

        //    case BaseItem.Category.TaskProp:
        //        return BackpackCategory.TaskStuff;

        //    case BaseItem.Category.UnKnown:
        //    case BaseItem.Category.ImageBook:
        //    case BaseItem.Category.TreasureBox:
        //    case BaseItem.Category.ScriptProp:
        //    case BaseItem.Category.Other:
        //    default:
        //        return BackpackCategory.Other;
        //}
        ///新分类模式
        switch (itemCategory)
        {
            case BaseItem.Category.Equipment:
                return BackpackCategory.Equipment;
            case BaseItem.Category.UnKnown:
            case BaseItem.Category.ImageBook:
            case BaseItem.Category.Stuff:
            case BaseItem.Category.TaskProp:
            case BaseItem.Category.TreasureBox:
            case BaseItem.Category.ScriptProp:
            case BaseItem.Category.Other:
            default:
                return BackpackCategory.Item;
        }
    } 
}
